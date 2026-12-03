#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    public sealed class ShotMetrics
    {
        public string SceneName;
        public string ShotName;
        public string FilePath;
        public float MeanLuminance;
        public float P05;
        public float P95;
        public float DynamicRange;
        public float RmsContrast;
        public float HistogramEntropy;
        public float FlatPixelRatio;
        public float VignetteDrop;
        public float GrainEnergy;
    }

    public sealed class SceneQaSummary
    {
        public string SceneName;
        public bool IsReference;
        public int ShotCount;
        public int TriangleCount;
        public int RendererCount;
        public int ShadowLights;
        public float AvgLuminance;
        public float AvgRange;
        public float AvgContrast;
        public float AvgFlatRatio;
        public float AvgVignette;
        public float AvgGrain;
        public string Verdict;
        public string Flags;
    }

    /// <summary>
    /// Compuerta automática ScreenshotQA: compara capturas de cada escena con las de referencia
    /// (MainMenu, PR01_Casa, PR03_Restos) en luminancia, rango, contraste, histograma,
    /// píxeles planos, viñeta y grano de película.
    /// </summary>
    public static class ScreenshotQA
    {
        public static ShotMetrics AnalyzeTexture(string sceneName, string shotName, string filePath, Texture2D tex)
        {
            Color32[] pixels = tex.GetPixels32();
            int w = tex.width;
            int h = tex.height;
            int n = pixels.Length;
            float[] lum = new float[n];
            int[] hist = new int[16];

            double sum = 0.0;
            for (int i = 0; i < n; i++)
            {
                Color32 c = pixels[i];
                float l = (0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b) / 255f;
                lum[i] = l;
                sum += l;
                int bin = Mathf.Clamp((int)(l * 15.999f), 0, 15);
                hist[bin]++;
            }

            float mean = (float)(sum / n);
            double varSum = 0.0;
            for (int i = 0; i < n; i++)
            {
                double d = lum[i] - mean;
                varSum += d * d;
            }
            float rms = (float)Math.Sqrt(varSum / n);

            float[] sorted = (float[])lum.Clone();
            Array.Sort(sorted);
            float p05 = sorted[Mathf.Clamp((int)(n * 0.05f), 0, n - 1)];
            float p95 = sorted[Mathf.Clamp((int)(n * 0.95f), 0, n - 1)];

            double entropy = 0.0;
            for (int b = 0; b < 16; b++)
            {
                if (hist[b] <= 0) continue;
                double p = (double)hist[b] / n;
                entropy -= p * Math.Log(p, 2.0);
            }

            int flatCount = 0;
            int sampleCount = 0;
            double grainSum = 0.0;
            for (int y = 1; y < h - 1; y += 2)
            {
                int row = y * w;
                for (int x = 1; x < w - 1; x += 2)
                {
                    int idx = row + x;
                    float c0 = lum[idx];
                    float dx = Math.Abs(lum[idx + 1] - lum[idx - 1]);
                    float dy = Math.Abs(lum[idx + w] - lum[idx - w]);
                    if (dx < 0.008f && dy < 0.008f) flatCount++;
                    float lap = Math.Abs(4f * c0 - lum[idx + 1] - lum[idx - 1] - lum[idx + w] - lum[idx - w]);
                    grainSum += lap;
                    sampleCount++;
                }
            }

            float centerSum = 0f; int centerN = 0;
            float cornerSum = 0f; int cornerN = 0;
            for (int y = 0; y < h; y += 4)
            {
                int row = y * w;
                for (int x = 0; x < w; x += 4)
                {
                    float nx = (x / (float)w) - 0.5f;
                    float ny = (y / (float)h) - 0.5f;
                    float r2 = nx * nx + ny * ny;
                    if (r2 < 0.04f) { centerSum += lum[row + x]; centerN++; }
                    else if (r2 > 0.28f) { cornerSum += lum[row + x]; cornerN++; }
                }
            }
            float vignetteDrop = (centerN > 0 && cornerN > 0)
                ? (centerSum / centerN) - (cornerSum / cornerN)
                : 0f;

            return new ShotMetrics
            {
                SceneName = sceneName,
                ShotName = shotName,
                FilePath = filePath,
                MeanLuminance = mean,
                P05 = p05,
                P95 = p95,
                DynamicRange = p95 - p05,
                RmsContrast = rms,
                HistogramEntropy = (float)(entropy / 4.0),
                FlatPixelRatio = sampleCount > 0 ? (float)flatCount / sampleCount : 1f,
                VignetteDrop = vignetteDrop,
                GrainEnergy = sampleCount > 0 ? (float)(grainSum / sampleCount) : 0f
            };
        }

        public static List<SceneQaSummary> EvaluateAndWriteReport(
            List<ShotMetrics> shots,
            Dictionary<string, (int tris, int renderers, int shadowLights)> perfStats,
            string reportPath)
        {
            var byScene = new Dictionary<string, List<ShotMetrics>>(StringComparer.Ordinal);
            var order = new List<string>();
            for (int i = 0; i < shots.Count; i++)
            {
                if (!byScene.TryGetValue(shots[i].SceneName, out List<ShotMetrics> list))
                {
                    list = new List<ShotMetrics>();
                    byScene[shots[i].SceneName] = list;
                    order.Add(shots[i].SceneName);
                }
                list.Add(shots[i]);
            }

            float refContrast = 0.14f;
            float refFlat = 0.62f;
            float refGrain = 0.015f;
            int refCount = 0;
            double rc = 0, rf = 0, rg = 0;
            foreach (string s in order)
            {
                if (s != "MainMenu" && s != "PR01_Casa" && s != "PR03_Restos") continue;
                foreach (var m in byScene[s]) { rc += m.RmsContrast; rf += m.FlatPixelRatio; rg += m.GrainEnergy; refCount++; }
            }
            if (refCount > 0)
            {
                refContrast = (float)(rc / refCount);
                refFlat = (float)(rf / refCount);
                refGrain = (float)(rg / refCount);
            }

            var summaries = new List<SceneQaSummary>();
            var sb = new StringBuilder();
            sb.AppendLine("# MUUKIA — ScreenshotQA Report");
            sb.AppendLine();
            sb.AppendLine($"- **Fecha:** `{DateTime.Now:yyyy-MM-dd HH:mm:ss}`");
            sb.AppendLine($"- **Referencia (MainMenu + PR01 + PR03):** contraste RMS `{refContrast:F3}`, plano `{refFlat * 100f:F1}%`, grano `{refGrain:F4}`.");
            sb.AppendLine();
            sb.AppendLine("| Escena | Tomas | Tris | Renderers | Sombras | Lum | Rango | Contraste | % Plano | Viñeta | Grano | Veredicto | Banderas |");
            sb.AppendLine("|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|---|");

            foreach (string sceneName in order)
            {
                List<ShotMetrics> list = byScene[sceneName];
                bool isRef = sceneName == "MainMenu" || sceneName == "PR01_Casa" || sceneName == "PR03_Restos";
                float sumL = 0, sumR = 0, sumC = 0, sumF = 0, sumV = 0, sumG = 0, minP05 = 1f;
                for (int i = 0; i < list.Count; i++)
                {
                    sumL += list[i].MeanLuminance; sumR += list[i].DynamicRange;
                    sumC += list[i].RmsContrast; sumF += list[i].FlatPixelRatio;
                    sumV += list[i].VignetteDrop; sumG += list[i].GrainEnergy;
                    if (list[i].P05 < minP05) minP05 = list[i].P05;
                }
                int cnt = Mathf.Max(1, list.Count);
                float aL = sumL / cnt, aR = sumR / cnt, aC = sumC / cnt, aF = sumF / cnt, aV = sumV / cnt, aG = sumG / cnt;

                var flags = new List<string>();
                if (!isRef && sceneName != "CH01_End")
                {
                    if (aF > Mathf.Min(0.72f, refFlat + 0.14f) || aC < refContrast * 0.65f) flags.Add("PLANA");
                    if (aR < 0.24f || (minP05 > 0.14f && aC < 0.13f)) flags.Add("LAVADA");
                    if (aG < refGrain * 0.45f) flags.Add("SIN_GRANO");
                    if (aV < 0.015f) flags.Add("SIN_VINETA");
                }
                string verdict = isRef ? "REFERENCIA" : (flags.Count == 0 ? "PASS" : "FAIL");
                string flagText = flags.Count == 0 ? "OK" : string.Join(", ", flags);
                perfStats.TryGetValue(sceneName, out var perf);

                summaries.Add(new SceneQaSummary
                {
                    SceneName = sceneName, IsReference = isRef, ShotCount = list.Count,
                    TriangleCount = perf.tris, RendererCount = perf.renderers, ShadowLights = perf.shadowLights,
                    AvgLuminance = aL, AvgRange = aR, AvgContrast = aC, AvgFlatRatio = aF, AvgVignette = aV, AvgGrain = aG,
                    Verdict = verdict, Flags = flagText
                });

                sb.AppendLine($"| `{sceneName}` | {list.Count} | {perf.tris:N0} | {perf.renderers} | {perf.shadowLights} | {aL:F3} | {aR:F3} | {aC:F3} | {aF * 100f:F1}% | {aV:F3} | {aG:F4} | **{verdict}** | {flagText} |");
            }

            sb.AppendLine();
            sb.AppendLine("## Detalle por captura");
            sb.AppendLine("| Escena | Toma | Lum | P05..P95 | Contraste | % Plano | Entropía | Viñeta | Grano |");
            sb.AppendLine("|---|---|---:|---|---:|---:|---:|---:|---:|");
            for (int i = 0; i < shots.Count; i++)
            {
                ShotMetrics s = shots[i];
                sb.AppendLine($"| `{s.SceneName}` | `{s.ShotName}` | {s.MeanLuminance:F3} | `{s.P05:F2}..{s.P95:F2}` | {s.RmsContrast:F3} | {s.FlatPixelRatio * 100f:F1}% | {s.HistogramEntropy:F2} | {s.VignetteDrop:F3} | {s.GrainEnergy:F4} |");
            }

            BuildReflect.EnsureDir(Path.GetDirectoryName(reportPath).Replace('\\', '/'));
            File.WriteAllText(reportPath, sb.ToString(), new UTF8Encoding(false));
            return summaries;
        }
    }
}
#endif
