#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Auditor espacial, de cápsula (CapsuleCast), luces y métricas para las escenas nuevas de S2–S4
    /// (MONTAGE_01, CH01_02_Clinic y siguientes). Mantiene MapAuditor <= 500 líneas.
    /// </summary>
    public static class Chapter1SceneAuditor
    {
        public const string ReportPath = "Assets/_Project/Docs/CH01_SCENES_AUDIT.md";

        public static bool RunAllAvailableAudits(out List<string> findings)
        {
            findings = new List<string>();
            var info = new List<string>();
            string prev = SceneManager.GetActiveScene().path;

            try
            {
                AuditMontageIfExists(findings, info);
                AuditClinicIfExists(findings, info);
            }
            finally
            {
                if (!string.IsNullOrEmpty(prev) && File.Exists(prev))
                {
                    EditorSceneManager.OpenScene(prev, OpenSceneMode.Single);
                }
            }

            WriteReport(findings, info);
            if (findings.Count > 0)
            {
                Debug.LogError($"[MUUKIA Chapter1Audit] {findings.Count} hallazgos. Ver {ReportPath}.");
                return false;
            }
            Debug.Log($"[MUUKIA Chapter1Audit] PASS (0 hallazgos). Reporte: {ReportPath}");
            return true;
        }

        private static void AuditMontageIfExists(List<string> findings, List<string> info)
        {
            if (!File.Exists(MontageSceneBuilder.ScenePath)) return;
            EditorSceneManager.OpenScene(MontageSceneBuilder.ScenePath, OpenSceneMode.Single);
            CheckBaseScene("MONTAGE_01", findings, info);

            MontageDirector dir = UnityEngine.Object.FindAnyObjectByType<MontageDirector>();
            if (dir == null)
            {
                findings.Add("MONTAGE_01: falta MontageDirector.");
            }
            else if (dir.TimelineDuration < 80f || dir.TimelineDuration > 120f)
            {
                findings.Add($"MONTAGE_01: duración Timeline {dir.TimelineDuration:F1}s fuera de [80..120]s.");
            }
            else
            {
                info.Add($"MONTAGE_01: Timeline duration = {dir.TimelineDuration:F1}s (objetivo 85s, tol <= 120s).");
            }
        }

        private static void AuditClinicIfExists(List<string> findings, List<string> info)
        {
            if (!File.Exists(CH01ClinicSceneBuilder.ScenePath)) return;
            EditorSceneManager.OpenScene(CH01ClinicSceneBuilder.ScenePath, OpenSceneMode.Single);
            Physics.SyncTransforms();
            CheckBaseScene("CH01_02_Clinic", findings, info);

            AuditWaypointChain(
                "CH01_02_Clinic",
                new[]
                {
                    new Vector3(0.35f, 0.05f, 2.5f),
                    new Vector3(1.5f, 0.10f, 4.0f),
                    new Vector3(5.0f, 0.15f, 7.6f),
                    new Vector3(5.0f, 0.15f, 10.6f)
                },
                findings,
                info);
        }

        public static void CheckBaseScene(string label, List<string> findings, List<string> info)
        {
            if (GameObject.Find("REF_Cube_1m") == null || GameObject.Find("REF_Mannequin_1p50m") == null)
            {
                findings.Add($"{label}: faltan REF_Cube_1m / REF_Mannequin_1p50m.");
            }

            GameObject[] gos = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
            int missing = 0;
            for (int i = 0; i < gos.Length; i++) missing += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(gos[i]);
            if (missing > 0) findings.Add($"{label}: {missing} Missing Script(s).");

            Renderer[] rends = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include);
            for (int i = 0; i < rends.Length; i++)
            {
                if (rends[i] == null || rends[i] is ParticleSystemRenderer) continue;
                Material[] mats = rends[i].sharedMaterials;
                for (int m = 0; m < mats.Length; m++)
                {
                    if (mats[m] == null || mats[m].shader == null || mats[m].shader.name == "Hidden/InternalErrorShader")
                    {
                        findings.Add($"{label}: material nulo/rosa en '{rends[i].name}'.");
                        break;
                    }
                }
            }

            Light[] lights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude);
            int shadowCount = 0;
            for (int i = 0; i < lights.Length; i++)
                if (lights[i].enabled && lights[i].shadows != LightShadows.None) shadowCount++;
            if (shadowCount > 4) findings.Add($"{label}: exceso de luces con sombra ({shadowCount} > 4).");
            info.Add($"{label}: luces={lights.Length}, sombras={shadowCount}/4, missing={missing}.");
        }

        public static void AuditWaypointChain(string label, Vector3[] waypoints, List<string> findings, List<string> info)
        {
            if (waypoints == null || waypoints.Length < 2) return;
            const float radius = 0.28f;
            float maxDelta = 0f;
            for (int i = 0; i < waypoints.Length - 1; i++)
            {
                Vector3 a = waypoints[i];
                Vector3 b = waypoints[i + 1];
                float dy = Mathf.Abs(b.y - a.y);
                if (dy > maxDelta) maxDelta = dy;
                if (dy > 0.30f)
                {
                    findings.Add($"{label}: desnivel {dy:F2}m > 0.30m entre WP{i} y WP{i + 1}.");
                }

                Vector3 p1 = a + Vector3.up * (radius + 0.35f);
                Vector3 p2 = a + Vector3.up * 1.55f;
                Vector3 dir = b - a;
                dir.y = 0f;
                float dist = dir.magnitude;
                if (dist < 0.01f) continue;

                RaycastHit[] hits = Physics.CapsuleCastAll(p1, p2, radius, dir / dist, dist, ~0, QueryTriggerInteraction.Ignore);
                for (int h = 0; h < hits.Length; h++)
                {
                    GameObject hitGo = hits[h].collider.gameObject;
                    if (hitGo.CompareTag("Player")) continue;
                    if (hitGo.GetComponentInParent<MotherNPC>() != null) continue;
                    if (hitGo.GetComponentInParent<GustavoController>() != null) continue;
                    findings.Add($"{label}: CapsuleCast bloqueado por '{hitGo.name}' entre WP{i} ({a:F1}) y WP{i + 1} ({b:F1}).");
                    break;
                }
            }
            info.Add($"{label}: ruta CapsuleCast ({waypoints.Length} waypoints) despejada, maxDeltaY={maxDelta:F3}m.");
        }

        private static void WriteReport(List<string> findings, List<string> info)
        {
            BuildReflect.EnsureDir("Assets/_Project/Docs");
            var sb = new StringBuilder();
            sb.AppendLine("# MUUKIA — Auditoría de Escenas de Capítulo 1 (S2–S4)");
            sb.AppendLine();
            sb.AppendLine($"- **Fecha:** `{DateTime.Now:yyyy-MM-dd HH:mm:ss}`");
            sb.AppendLine($"- **Estado:** {(findings.Count == 0 ? "PASS (0 hallazgos)" : $"FAIL ({findings.Count} hallazgos)")}");
            sb.AppendLine();
            sb.AppendLine("## Métricas");
            foreach (string line in info) sb.AppendLine("- " + line);
            sb.AppendLine();
            sb.AppendLine("## Hallazgos");
            if (findings.Count == 0) sb.AppendLine("- Ninguno (0).");
            else foreach (string f in findings) sb.AppendLine("- " + f);
            File.WriteAllText(ReportPath, sb.ToString(), new UTF8Encoding(false));
        }
    }
}
#endif
