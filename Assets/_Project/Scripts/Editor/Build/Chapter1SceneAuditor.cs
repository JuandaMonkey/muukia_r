#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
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
                AuditRoadIfExists(findings, info);
                AuditObregonIfExists(findings, info);
                AuditCrashIfExists(findings, info);
                AuditPursuitIfExists(findings, info);
                AuditCryptsIfExists(findings, info);
                AuditEndIfExists(findings, info);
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

        private static void AuditRoadIfExists(List<string> findings, List<string> info)
        {
            if (!File.Exists(CH01OutdoorSceneBuilder.RoadPath)) return;
            EditorSceneManager.OpenScene(CH01OutdoorSceneBuilder.RoadPath, OpenSceneMode.Single);
            Physics.SyncTransforms();
            CheckBaseScene("CH01_03_Road", findings, info);
            RequireSceneObject("CH01_03_Road", "SpawnPoint_Road", findings);
            RequireSceneObject("CH01_03_Road", "Exit_To_" + SceneTransitionManager.SCENE_CH01_OBREGON, findings);
            AuditWaypointChain("CH01_03_Road", new[]
            {
                new Vector3(0f, 0.05f, -28f), new Vector3(0f, 0.05f, 8f), new Vector3(0f, 0.05f, 35f), new Vector3(0f, 0.05f, 57f)
            }, findings, info);
        }

        private static void AuditObregonIfExists(List<string> findings, List<string> info)
        {
            if (!File.Exists(CH01OutdoorSceneBuilder.ObregonPath)) return;
            EditorSceneManager.OpenScene(CH01OutdoorSceneBuilder.ObregonPath, OpenSceneMode.Single);
            Physics.SyncTransforms();
            CheckBaseScene("CH01_04_Obregon", findings, info);
            RequireSceneObject("CH01_04_Obregon", "SpawnPoint_Obregon", findings);
            RequireSceneObject("CH01_04_Obregon", "Location_Castillo_PLACEHOLDER", findings);
            RequireSceneObject("CH01_04_Obregon", "Vecino", findings);
            RequireSceneObject("CH01_04_Obregon", "[CH01_04_Obregon] Config", findings);
            RequireSceneObject("CH01_04_Obregon", "Site_Access_Blockout", findings);
            RequireSceneObject("CH01_04_Obregon", "Victim_PLACEHOLDER_NoBody", findings);
            EvidenceTarget[] evidence = UnityEngine.Object.FindObjectsByType<EvidenceTarget>(FindObjectsInactive.Include);
            if (evidence.Length < 2) findings.Add("CH01_04_Obregon: faltan objetivos de evidencia configurables (mínimo 2).");
            AuditWaypointChain("CH01_04_Obregon", new[]
            {
                new Vector3(-13f, 0.05f, -14f), new Vector3(-13f, 0.05f, 13f), new Vector3(14f, 0.05f, 13f), new Vector3(14f, 0.05f, 17f)
            }, findings, info);
        }

        private static void AuditCrashIfExists(List<string> findings, List<string> info)
        {
            if (!File.Exists(CH01S4SceneBuilder.CrashPath)) return;
            EditorSceneManager.OpenScene(CH01S4SceneBuilder.CrashPath, OpenSceneMode.Single); Physics.SyncTransforms();
            CheckBaseScene("CH01_05_Crash", findings, info);
            RequireSceneObject("CH01_05_Crash", "SpawnPoint_Crash", findings);
            RequireSceneObject("CH01_05_Crash", "Statue_Pivot_Restored", findings);
            RequireSceneObject("CH01_05_Crash", "Trigger_StatueFall", findings);
            if (UnityEngine.Object.FindAnyObjectByType<StatueFallSequence>() == null) findings.Add("CH01_05_Crash: falta StatueFallSequence.");
            AuditWaypointChain("CH01_05_Crash", new[]
            {
                new Vector3(-12f, 0.05f, -13f), new Vector3(-12f, 0.05f, 4f), new Vector3(-12f, 0.05f, 19f), new Vector3(8f, 0.05f, 19f)
            }, findings, info);
        }

        private static void AuditPursuitIfExists(List<string> findings, List<string> info)
        {
            if (!File.Exists(CH01S4SceneBuilder.PursuitPath)) return;
            EditorSceneManager.OpenScene(CH01S4SceneBuilder.PursuitPath, OpenSceneMode.Single); Physics.SyncTransforms();
            CheckBaseScene("CH01_06_Pursuit", findings, info);
            RequireSceneObject("CH01_06_Pursuit", "SpawnPoint_Pursuit", findings);
            RequireSceneObject("CH01_06_Pursuit", "Trigger_PursuitStart", findings);
            RequireSceneObject("CH01_06_Pursuit", "Trigger_PursuitEscape", findings);
            ChaseDirector chase = UnityEngine.Object.FindAnyObjectByType<ChaseDirector>();
            if (chase == null) findings.Add("CH01_06_Pursuit: falta ChaseDirector.");
            NavMeshSurface surface = UnityEngine.Object.FindAnyObjectByType<NavMeshSurface>();
            if (surface == null || surface.navMeshData == null) findings.Add("CH01_06_Pursuit: falta NavMeshSurface/NavMeshData bakeado.");
            else AuditNavMeshRoute("CH01_06_Pursuit", new Vector3(0f, 0.05f, -17f), new Vector3(0f, 0.05f, 36f), findings, info);
            AuditWaypointChain("CH01_06_Pursuit", new[]
            {
                new Vector3(0f, 0.05f, -17f), new Vector3(0f, 0.05f, -1f), new Vector3(0f, 0.05f, 9f), new Vector3(0f, 0.05f, 19f), new Vector3(0f, 0.05f, 29f), new Vector3(0f, 0.05f, 36f)
            }, findings, info);
        }

        private static void AuditCryptsIfExists(List<string> findings, List<string> info)
        {
            if (!File.Exists(CH01S4SceneBuilder.CryptsPath)) return;
            EditorSceneManager.OpenScene(CH01S4SceneBuilder.CryptsPath, OpenSceneMode.Single); Physics.SyncTransforms();
            CheckBaseScene("CH01_07_Crypts", findings, info);
            RequireSceneObject("CH01_07_Crypts", "SpawnPoint_Crypts", findings);
            if (UnityEngine.Object.FindAnyObjectByType<CryptsExplorer>() == null) findings.Add("CH01_07_Crypts: falta CryptsExplorer.");
            if (UnityEngine.Object.FindObjectsByType<BatteryPickupInteractable>(FindObjectsInactive.Include).Length < 2)
                findings.Add("CH01_07_Crypts: faltan pickups de baterías de respaldo.");
            AuditWaypointChain("CH01_07_Crypts", new[]
            {
                new Vector3(0f, 0.05f, -15f), new Vector3(0f, 0.05f, -5f), new Vector3(0f, 0.05f, 5f), new Vector3(0f, 0.05f, 15f), new Vector3(0f, 0.05f, 25f), new Vector3(0f, 0.05f, 30f)
            }, findings, info);
        }

        private static void AuditEndIfExists(List<string> findings, List<string> info)
        {
            if (!File.Exists(CH01S4SceneBuilder.EndPath)) return;
            EditorSceneManager.OpenScene(CH01S4SceneBuilder.EndPath, OpenSceneMode.Single); Physics.SyncTransforms();
            CheckBaseScene("CH01_End", findings, info);
            RequireSceneObject("CH01_End", "SpawnPoint_ChapterEnd", findings);
            if (UnityEngine.Object.FindAnyObjectByType<ChapterEndSequence>() == null) findings.Add("CH01_End: falta ChapterEndSequence.");
            if (UnityEngine.Object.FindAnyObjectByType<DialogueManager>() == null) findings.Add("CH01_End: falta DialogueManager/subtítulos para la VO placeholder de Sofi.");
        }

        private static void RequireSceneObject(string scene, string name, List<string> findings)
        {
            GameObject[] objects = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
            for (int i = 0; i < objects.Length; i++)
                if (objects[i].name == name) return;
            findings.Add($"{scene}: falta '{name}'.");
        }

        private static void AuditNavMeshRoute(string label, Vector3 start, Vector3 end, List<string> findings, List<string> info)
        {
            if (!NavMesh.SamplePosition(start, out NavMeshHit startHit, 1.0f, NavMesh.AllAreas)
                || !NavMesh.SamplePosition(end, out NavMeshHit endHit, 1.0f, NavMesh.AllAreas))
            {
                findings.Add($"{label}: el NavMesh no cubre spawn y salida de la persecución.");
                return;
            }
            var path = new NavMeshPath();
            if (!NavMesh.CalculatePath(startHit.position, endHit.position, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete)
            {
                findings.Add($"{label}: NavMesh sin ruta completa entre spawn y salida.");
                return;
            }
            info.Add($"{label}: NavMeshPath completo ({path.corners.Length} corners).");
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
                    if (hitGo.GetComponentInParent<ChaseDirector>() != null) continue;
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
