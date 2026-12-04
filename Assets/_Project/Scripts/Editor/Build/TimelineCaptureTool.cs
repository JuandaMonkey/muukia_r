#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Captura MONTAGE_01 cuadro a cuadro a 2 fps (0.5 s) evaluando PlayableDirector y beats,
    /// genera hojas de contacto por beat y un resumen TIMELINE_SUMMARY.md en Docs/captures/montage/&lt;tag&gt;/.
    /// </summary>
    public static class TimelineCaptureTool
    {
        private const int FrameWidth = 640;
        private const int FrameHeight = 360;
        private const int ThumbWidth = 320;
        private const int ThumbHeight = 180;
        private const int SheetCols = 5;
        private const float StepSeconds = 0.5f; // 2 fps

        private struct CapturedFrame
        {
            public int Index;
            public float TimeSec;
            public int BeatIndex;
            public Texture2D Thumb;
            public ShotMetrics Metrics;
        }

        [MenuItem("MUUKIA/QA/Capturar Timeline Montaje (2 fps)")]
        public static void RunFromMenu()
        {
            string tag = DateTime.Now.ToString("yyyy-MM-dd_HHmmss") + "_despues";
            RunInternal(tag);
        }

        public static void RunBatch()
        {
            string tag = Environment.GetEnvironmentVariable("MUUKIA_TIMELINE_TAG");
            if (string.IsNullOrWhiteSpace(tag)) tag = DateTime.Now.ToString("yyyy-MM-dd");
            bool ok = RunInternal(tag);
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        public static bool RunInternal(string tag)
        {
            string scenePath = MontageSceneBuilder.ScenePath;
            if (!File.Exists(scenePath))
            {
                Debug.LogError($"[MUUKIA TimelineCapture] No existe la escena: {scenePath}");
                return false;
            }

            string outRoot = $"Assets/_Project/Docs/captures/montage/{tag}";
            string framesDir = $"{outRoot}/frames";
            BuildReflect.EnsureDir(framesDir);

            string prevScene = SceneManager.GetActiveScene().path;
            var frames = new List<CapturedFrame>();
            var timelineReport = new StringBuilder();

            try
            {
                EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                PlayableDirector pd = UnityEngine.Object.FindAnyObjectByType<PlayableDirector>();
                Camera cam = FindMontageCamera();
                if (pd == null || pd.playableAsset == null || cam == null)
                {
                    Debug.LogError("[MUUKIA TimelineCapture] Falta PlayableDirector, TimelineAsset o Camera en MONTAGE_01.");
                    return false;
                }

                var urp = cam.GetComponent<UniversalAdditionalCameraData>();
                if (urp == null) urp = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
                urp.renderPostProcessing = true;

                TimelineAsset tl = pd.playableAsset as TimelineAsset;
                double duration = pd.playableAsset.duration;
                AppendTimelineStructure(timelineReport, pd, tl, duration);

                var director = UnityEngine.Object.FindAnyObjectByType<MontageDirector>();
                var beatCues = ReadBeatCues(director);

                var rt = new RenderTexture(FrameWidth, FrameHeight, 24, RenderTextureFormat.ARGB32);
                var tex = new Texture2D(FrameWidth, FrameHeight, TextureFormat.RGB24, false);
                RenderTexture prevActive = RenderTexture.active;

                try
                {
                    cam.targetTexture = rt;
                    int stepCount = Mathf.Max(1, Mathf.FloorToInt((float)(duration / StepSeconds)));
                    for (int i = 0; i < stepCount; i++)
                    {
                        float t = i * StepSeconds;
                        pd.time = t;
                        pd.Evaluate();
                        int beatIdx;
                        if (director != null && director.ShotList != null && director.ShotList.shots.Count > 0)
                        {
                            director.EvaluateAtTimeForCapture(t);
                            int sIdx = director.ShotList.GetShotIndexAtTime(t, out _, out _);
                            beatIdx = sIdx >= 0 ? director.ShotList.shots[sIdx].beatIndex : 1;
                        }
                        else
                        {
                            beatIdx = ApplyCuePreviewForTime(t, beatCues, cam);
                        }
                        Physics.SyncTransforms();

                        cam.Render();
                        RenderTexture.active = rt;
                        tex.ReadPixels(new Rect(0, 0, FrameWidth, FrameHeight), 0, 0);
                        tex.Apply(false, false);

                        string fileName = $"frame_{i:000}_t{t.ToString("00.0", CultureInfo.InvariantCulture)}s.png";
                        string filePath = $"{framesDir}/{fileName}";
                        File.WriteAllBytes(filePath, tex.EncodeToPNG());

                        ShotMetrics metrics = ScreenshotQA.AnalyzeTexture("MONTAGE_01", $"t={t:F1}s", filePath, tex);
                        frames.Add(new CapturedFrame
                        {
                            Index = i,
                            TimeSec = t,
                            BeatIndex = beatIdx,
                            Thumb = Downsample(tex, ThumbWidth, ThumbHeight),
                            Metrics = metrics
                        });
                    }
                    RenderTexture.active = prevActive;
                }
                finally
                {
                    cam.targetTexture = null;
                    rt.Release();
                    UnityEngine.Object.DestroyImmediate(rt);
                    UnityEngine.Object.DestroyImmediate(tex);
                }

                WriteContactSheets(outRoot, frames);
                WriteSummary(outRoot, timelineReport.ToString(), frames);
                AssetDatabase.Refresh();
                Debug.Log($"[MUUKIA TimelineCapture] {frames.Count} fotogramas (2 fps) y hojas de contacto en {outRoot}/");
                return true;
            }
            finally
            {
                for (int i = 0; i < frames.Count; i++)
                    if (frames[i].Thumb != null) UnityEngine.Object.DestroyImmediate(frames[i].Thumb);

                if (!string.IsNullOrEmpty(prevScene) && File.Exists(prevScene) && prevScene != scenePath)
                    EditorSceneManager.OpenScene(prevScene, OpenSceneMode.Single);
            }
        }

        private static Camera FindMontageCamera()
        {
            if (Camera.main != null) return Camera.main;
            return UnityEngine.Object.FindAnyObjectByType<Camera>();
        }

        private struct CuePreview
        {
            public float TriggerTime;
            public int BeatGroup; // 1, 2 or 3
            public Transform CameraPose;
            public GameObject SetRoot;
        }

        private static List<CuePreview> ReadBeatCues(MontageDirector director)
        {
            var list = new List<CuePreview>();
            if (director == null) return list;
            var so = new SerializedObject(director);
            SerializedProperty prop = so.FindProperty("beats");
            if (prop == null || !prop.isArray) return list;

            for (int i = 0; i < prop.arraySize; i++)
            {
                SerializedProperty el = prop.GetArrayElementAtIndex(i);
                float t = el.FindPropertyRelative("triggerTimeSeconds")?.floatValue ?? 0f;
                int group = t < 25f ? 1 : (t < 50f ? 2 : 3);
                list.Add(new CuePreview
                {
                    TriggerTime = t,
                    BeatGroup = group,
                    CameraPose = el.FindPropertyRelative("cameraPose")?.objectReferenceValue as Transform,
                    SetRoot = el.FindPropertyRelative("activeSetRoot")?.objectReferenceValue as GameObject
                });
            }
            return list;
        }

        private static int ApplyCuePreviewForTime(float t, List<CuePreview> cues, Camera cam)
        {
            if (cues == null || cues.Count == 0) return t < 25f ? 1 : (t < 50f ? 2 : 3);
            int chosen = 0;
            for (int i = 0; i < cues.Count; i++)
            {
                if (t >= cues[i].TriggerTime) chosen = i;
            }
            CuePreview active = cues[chosen];
            for (int i = 0; i < cues.Count; i++)
            {
                if (cues[i].SetRoot != null)
                    cues[i].SetRoot.SetActive(cues[i].SetRoot == active.SetRoot);
            }
            if (cam != null && active.CameraPose != null)
                cam.transform.SetPositionAndRotation(active.CameraPose.position, active.CameraPose.rotation);
            return active.BeatGroup;
        }

        private static void AppendTimelineStructure(StringBuilder sb, PlayableDirector pd, TimelineAsset tl, double duration)
        {
            sb.AppendLine($"- **Duración total PlayableAsset:** `{duration:F2} s`");
            if (tl == null) return;
            sb.AppendLine($"- **FPS editor:** `{tl.editorSettings.frameRate:F1}`");
            sb.AppendLine("\n## Tracks y Clips Reales");
            foreach (TrackAsset track in tl.GetOutputTracks())
            {
                UnityEngine.Object bound = pd.GetGenericBinding(track);
                string boundName = bound != null ? bound.name : "sin binding";
                sb.AppendLine($"- Track `{track.name}` ({track.GetType().Name}) -> `{boundName}`");
                foreach (TimelineClip clip in track.GetClips())
                {
                    sb.AppendLine($"  - Clip `{clip.displayName}`: `start={clip.start:F2}s`, `duration={clip.duration:F2}s`, `end={clip.end:F2}s`");
                }
            }
        }

        private static Texture2D Downsample(Texture2D src, int w, int h)
        {
            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(src, rt);
            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            var dst = new Texture2D(w, h, TextureFormat.RGB24, false);
            dst.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            dst.Apply(false, false);
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            return dst;
        }

        private static void WriteContactSheets(string outRoot, List<CapturedFrame> frames)
        {
            WriteBeatSheet($"{outRoot}/CONTACT_BEAT1_Tragedia.png", FilterBeat(frames, 1));
            WriteBeatSheet($"{outRoot}/CONTACT_BEAT2_Desaparicion.png", FilterBeat(frames, 2));
            WriteBeatSheet($"{outRoot}/CONTACT_BEAT3_Consecuencias.png", FilterBeat(frames, 3));
        }

        private static List<CapturedFrame> FilterBeat(List<CapturedFrame> frames, int beat)
        {
            var list = new List<CapturedFrame>();
            for (int i = 0; i < frames.Count; i++)
                if (frames[i].BeatIndex == beat) list.Add(frames[i]);
            return list;
        }

        private static void WriteBeatSheet(string path, List<CapturedFrame> beatFrames)
        {
            if (beatFrames.Count == 0) return;
            int cols = SheetCols;
            int rows = Mathf.CeilToInt(beatFrames.Count / (float)cols);
            int pad = 6;
            int sheetW = cols * ThumbWidth + (cols + 1) * pad;
            int sheetH = rows * ThumbHeight + (rows + 1) * pad;

            var sheet = new Texture2D(sheetW, sheetH, TextureFormat.RGB24, false);
            Color32[] bg = new Color32[sheetW * sheetH];
            for (int i = 0; i < bg.Length; i++) bg[i] = new Color32(18, 18, 20, 255);
            sheet.SetPixels32(bg);

            for (int i = 0; i < beatFrames.Count; i++)
            {
                if (beatFrames[i].Thumb == null) continue;
                int c = i % cols;
                int r = i / cols;
                int px = pad + c * (ThumbWidth + pad);
                int py = sheetH - pad - (r + 1) * ThumbHeight - r * pad;
                sheet.SetPixels32(px, py, ThumbWidth, ThumbHeight, beatFrames[i].Thumb.GetPixels32());
            }
            sheet.Apply(false, false);
            File.WriteAllBytes(path, sheet.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(sheet);
        }

        private static void WriteSummary(string outRoot, string structureMd, List<CapturedFrame> frames)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# MUUKIA — Captura de Timeline `MONTAGE_01` (2 fps)");
            sb.AppendLine();
            sb.AppendLine($"- **Fecha:** `{DateTime.Now:yyyy-MM-dd HH:mm:ss}`");
            sb.AppendLine($"- **Fotogramas capturados:** `{frames.Count}` (paso `{StepSeconds:F1} s`)");
            sb.AppendLine(structureMd);
            sb.AppendLine();
            sb.AppendLine("## Métricas por Beat");
            for (int b = 1; b <= 3; b++)
            {
                List<CapturedFrame> sub = FilterBeat(frames, b);
                if (sub.Count == 0) continue;
                float lum = 0f, ctr = 0f, flt = 0f, rng = 0f;
                int black = 0;
                for (int i = 0; i < sub.Count; i++)
                {
                    lum += sub[i].Metrics.MeanLuminance;
                    ctr += sub[i].Metrics.RmsContrast;
                    flt += sub[i].Metrics.FlatPixelRatio;
                    rng += sub[i].Metrics.DynamicRange;
                    if (sub[i].Metrics.P95 < 0.015f) black++;
                }
                int n = sub.Count;
                sb.AppendLine($"- **Beat {b}**: frames={n}, Lum={lum / n:F3}, Rango={rng / n:F3}, Contraste={ctr / n:F3}, Plano={flt / n * 100f:F1}%, Negros={black}");
            }
            File.WriteAllText($"{outRoot}/TIMELINE_SUMMARY.md", sb.ToString());
        }
    }
}
#endif
