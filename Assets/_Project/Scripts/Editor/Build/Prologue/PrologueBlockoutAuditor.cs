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
    /// Auditor geométrico y de alcanzabilidad de Fase 2 (Blockout con primitivas) para las 3 escenas del Prólogo.
    /// Verifica escalas de referencia, Gustavo niño (r=0.24 m), alcanzabilidad por CapsuleCast,
    /// bloqueador de puerta, bus, visibilidad y 0 materiales rosas.
    /// </summary>
    public static class PrologueBlockoutAuditor
    {
        public const string ReportPath = "Assets/_Project/Docs/PROLOGUE_BLOCKOUT_AUDIT.md";

        public static void BuildAllPrologueBlockoutScenes()
        {
            PrologueScene1BlockoutBuilder.Build();
            PrologueScene2BlockoutBuilder.Build();
            PrologueScene3BlockoutBuilder.Build();
        }

        [MenuItem("MUUKIA/Build/Regenerar y auditar Prólogo")]
        public static void BuildAndAuditPrologueBatch()
        {
            BuildAllPrologueBlockoutScenes();
            BuildAll.ConfigureBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            bool ok = RunAudit(showDialog: !Application.isBatchMode);
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        public static bool RunAudit(bool showDialog = true)
        {
            var findings = new List<string>();
            var info = new List<string>();
            string prev = SceneManager.GetActiveScene().path;

            try
            {
                AuditScene1(findings, info);
                AuditScene2(findings, info);
                AuditScene3(findings, info);
            }
            finally
            {
                if (!string.IsNullOrEmpty(prev) && File.Exists(prev))
                {
                    EditorSceneManager.OpenScene(prev, OpenSceneMode.Single);
                }
            }

            WriteReport(findings, info);
            string summary = findings.Count == 0
                ? $"AUDITORÍA BLOCKOUT PRÓLOGO OK (0 hallazgos). Reporte en {ReportPath}."
                : $"AUDITORÍA BLOCKOUT PRÓLOGO: {findings.Count} hallazgos. Ver {ReportPath}.";
            if (findings.Count == 0) Debug.Log("[MUUKIA PrologueAudit] " + summary);
            else Debug.LogError("[MUUKIA PrologueAudit] " + summary);
            if (showDialog) EditorUtility.DisplayDialog("MUUKIA — Auditar Blockout Prólogo", summary, "Aceptar");
            return findings.Count == 0;
        }

        private static void AuditScene1(List<string> findings, List<string> info)
        {
            if (!OpenAndCheckBase(PrologueScene1BlockoutBuilder.ScenePath, "PR01_Casa", findings)) return;
            CheckYoungGustavo(findings, "PR01_Casa");
            info.Add("PR01_Casa: Gustavo es solo primera persona; CharacterController=1.48 m, ojos=1.36 m (sin renderer corporal en el builder).");
            ReportVisualHeight(info, "NPC_Mama_1p64", PrologueMetrics.PrologueMotherHeight, "PR01_Casa · Mamá");
            ReportVisualHeight(info, "NPC_Sofi_1p32", 1.32f, "PR01_Casa · Sofi interior");
            ReportVisualHeight(info, "NPC_Sofi_Stop", 1.32f, "PR01_Casa · Sofi parada");
            ReportVisualHeight(info, "NPC_Kike_Stop", 1.52f, "PR01_Casa · Kike");
            ReportVisualHeight(info, "NPC_Carlitos_Stop", 1.44f, "PR01_Casa · Carlitos");
            ReportVisualHeight(info, "NPC_Alexito_Stop", 1.38f, "PR01_Casa · Alexito");
            ReportVisualHeight(info, "NPC_Juanda_Stop", 1.50f, "PR01_Casa · Juanda");
            ReportVisualHeight(info, "NPC_Driver_Parked", 1.75f, "PR01_Casa · Conductor sentado", seated: true);

            GameObject houseFloor = GameObject.Find("House_Floor");
            if (houseFloor == null)
                findings.Add("PR01_Casa: falta House_Floor.");
            else if (Mathf.Abs(houseFloor.transform.position.y - 0.175f) > 0.03f)
                findings.Add($"PR01_Casa: House_Floor centro Y={houseFloor.transform.position.y:F3} no enrasado con porche Y=0.35 m.");

            GameObject frontHinge = GameObject.Find("FrontExitDoor_Hinge");
            InteractiveDoor frontDoor = frontHinge != null ? frontHinge.GetComponent<InteractiveDoor>() : null;
            if (frontDoor == null)
            {
                findings.Add("PR01_Casa: FrontExitDoor_Hinge no existe o carece de InteractiveDoor.");
            }
            else
            {
                float initialYaw = Mathf.DeltaAngle(0f, frontHinge.transform.localEulerAngles.y);
                var doorSo = new SerializedObject(frontDoor);
                float openAngle = doorSo.FindProperty("openAngle")?.floatValue ?? 0f;
                if (Mathf.Abs(initialYaw) > 1.0f || frontDoor.IsOpen || openAngle <= 45f)
                {
                    findings.Add($"PR01_Casa: puerta salida mal configurada (yawIni={initialYaw:F1}°, isOpen={frontDoor.IsOpen}, openAngle={openAngle:F1}°).");
                }
                info.Add($"PR01_Casa: puerta salida inicia cerrada (yaw={initialYaw:F1}°) y abre hacia afuera (openAngle={openAngle:F1}°).");
            }

            GameObject bus = GameObject.Find("Bus_Stop_Parked");
            GameObject trig = GameObject.Find("Trigger_BoardBus_ExitPR01");
            if (bus == null || trig == null)
            {
                findings.Add("PR01_Casa: falta Bus_Stop_Parked o Trigger_BoardBus_ExitPR01.");
            }
            else
            {
                float hullNorthZ = bus.transform.position.z + (PrologueBlockoutUtil.BusWidth * 0.5f);
                float distToHull = Mathf.Abs(trig.transform.position.z - hullNorthZ);
                if (distToHull > 0.65f) findings.Add($"PR01_Casa: trigger puerta bus alejado del casco ({distToHull:F2}m).");
                info.Add($"PR01_Casa: puerta bus alineada al casco (hull Z={hullNorthZ:F2}, trigger Z={trig.transform.position.z:F2}).");
            }

            PrologueReachabilityChecks.AuditScene1Reachability(findings, info);
        }

        private static void ReportVisualHeight(List<string> info, string objectName, float expected, string label, bool seated = false)
        {
            GameObject root = GameObject.Find(objectName);
            if (root == null)
            {
                info.Add($"{label}: objeto ausente; altura visual no medida.");
                return;
            }

            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            bool hasBounds = false;
            Bounds bounds = default;
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null || renderer.GetComponent<TextMesh>() != null) continue;
                if (!hasBounds) { bounds = renderer.bounds; hasBounds = true; }
                else bounds.Encapsulate(renderer.bounds);
            }

            if (!hasBounds)
            {
                info.Add($"{label}: sin renderer visual medible; altura esperada={expected:F2} m.");
                return;
            }

            float measured = bounds.size.y;
            float footOffset = bounds.min.y - root.transform.position.y;
            string posture = seated ? " (postura sentada)" : string.Empty;
            info.Add($"{label}: esperada={expected:F2} m, bounds Renderer={measured:F3} m{posture}, base vs pivote={footOffset:+0.000;-0.000;0.000} m.");
            Transform head = root.transform.Find("Visual_Character/Visual_Head")
                          ?? root.transform.Find("Visual_Character/Hips/Spine/Chest/Neck/Head/HeadMesh");
            Renderer headRenderer = head != null ? head.GetComponent<Renderer>() : null;
            if (headRenderer != null && objectName == "NPC_Mama_1p64")
            {
                float eyeY = PrologueScene1BlockoutBuilder.HouseBaseY + PrologueMetrics.GustavoEyeHeight;
                info.Add($"PR01_Casa · Mamá: coronilla={headRenderer.bounds.max.y:F3} m, línea de ojos de Gustavo={eyeY:F3} m.");
                if (headRenderer.bounds.max.y <= eyeY)
                    info.Add("PR01_Casa · Mamá: la cabeza no supera la línea de ojos de Gustavo.");
            }
            if (!seated && (Mathf.Abs(measured - expected) > 0.04f || Mathf.Abs(footOffset) > 0.04f))
                info.Add($"{label}: REVISAR diferencia de altura o apoyo sobre el piso.");
        }

        private static void AuditScene2(List<string> findings, List<string> info)
        {
            if (!OpenAndCheckBase(PrologueScene2BlockoutBuilder.ScenePath, "PR02_Autobus", findings)) return;
            GameObject bus = GameObject.Find("Bus_Moving_Blockout");
            GameObject rig = GameObject.Find("Prologue_BusSeatRig");
            GameObject pivot = GameObject.Find("Pivot_StatueFall");
            if (bus == null) findings.Add("PR02_Autobus: falta Bus_Moving_Blockout.");
            if (rig == null) findings.Add("PR02_Autobus: falta Prologue_BusSeatRig.");
            if (pivot == null)
            {
                findings.Add("PR02_Autobus: falta Pivot_StatueFall.");
                return;
            }

            if (Mathf.Abs(pivot.transform.position.x - 6.20f) > 0.05f)
                findings.Add($"PR02_Autobus: Pivot_StatueFall X={pivot.transform.position.x:F2} (esperado 6.20).");

            Renderer[] statueRends = pivot.GetComponentsInChildren<Renderer>(true);
            int staticStatueParts = 0;
            for (int i = 0; i < statueRends.Length; i++)
            {
                if (statueRends[i].gameObject.isStatic) staticStatueParts++;
            }
            if (staticStatueParts > 0 || statueRends.Length == 0)
            {
                findings.Add($"PR02_Autobus: estatua bajo Pivot_StatueFall tiene {staticStatueParts} partes estáticas (deben ser dinámicas para animar su caída).");
            }

            AnimationCurve curve = PrologueBusMotionMath.CreateDefaultSpeedCurve();
            float dur = PrologueBusMotionMath.GetCurveDuration(curve);
            float distToImpact = PrologueBusMotionMath.IntegrateDistance(curve, 0f, PrologueBusMotionMath.ImpactTime);
            float expectedStartZ = PrologueBusMotionMath.ComputeInitialBusZ(curve);
            if (Mathf.Abs(dur - 23.50f) > 0.05f)
                findings.Add($"PR02_Autobus: duración curva={dur:F2} s (esperado 23.50 s).");

            if (bus != null)
            {
                float actualStartZ = bus.transform.position.z;
                float predictedImpactZ = actualStartZ + distToImpact;
                if (Mathf.Abs(actualStartZ - expectedStartZ) > 0.15f)
                    findings.Add($"PR02_Autobus: Z inicial={actualStartZ:F2} (integrada esperada {expectedStartZ:F2}).");
                if (Mathf.Abs(predictedImpactZ - PrologueBusMotionMath.ImpactBusCenterZ) > 0.20f)
                    findings.Add($"PR02_Autobus: Z impacto integrado={predictedImpactZ:F2} (esperado {PrologueBusMotionMath.ImpactBusCenterZ:F2}).");
                info.Add($"PR02_Autobus: curva={dur:F2}s, Z_ini={actualStartZ:F2}m, dist={distToImpact:F2}m, impactoZ={predictedImpactZ:F2}m.");
            }

            Vector3 statueMid = new Vector3(7.20f, 4.20f, 300.0f);
            bool blockedNear = Physics.Linecast(new Vector3(1.75f, 2.16f, 150.0f), statueMid, ~0, QueryTriggerInteraction.Ignore);
            bool blockedFar = Physics.Linecast(new Vector3(1.75f, 2.16f, 15.0f), statueMid, ~0, QueryTriggerInteraction.Ignore);
            if (blockedNear || blockedFar) findings.Add("PR02_Autobus: línea de vista hacia estatua obstruida (150-285 m).");
            info.Add($"PR02_Autobus: vista despejada (150m={!blockedNear}, 285m={!blockedFar}), pivote X={pivot.transform.position.x:F2} m.");

            PrologueReachabilityChecks.AuditScene2SeatedChecks(findings, info);
        }

        private static void AuditScene3(List<string> findings, List<string> info)
        {
            if (!OpenAndCheckBase(PrologueScene3BlockoutBuilder.ScenePath, "PR03_Restos", findings)) return;
            CheckYoungGustavo(findings, "PR03_Restos");

            GameObject wreck = GameObject.Find("BusWreck_Root");
            if (wreck == null) findings.Add("PR03_Restos: falta BusWreck_Root.");
            else
            {
                float x = wreck.transform.position.x;
                float yaw = Mathf.DeltaAngle(0f, wreck.transform.eulerAngles.y);
                if (x < 1.0f || x > 1.4f) findings.Add($"PR03_Restos: BusWreck_Root X={x:F2} fuera de [1.0, 1.4].");
                if (yaw >= -5.0f) findings.Add($"PR03_Restos: BusWreck_Root yaw={yaw:F1}° debe ser negativo (empuje hacia -X).");
                info.Add($"PR03_Restos: BusWreck_Root pose pos=({x:F2}, {wreck.transform.position.y:F2}, {wreck.transform.position.z:F2}), yaw={yaw:F1}°.");
            }

            if (GameObject.Find("Wall_Right_Dent_Impact") == null)
                findings.Add("PR03_Restos: falta abolladura derecha Wall_Right_Dent_Impact.");
            if (GameObject.Find("Pedestal_Shattered_Empty") == null)
                findings.Add("PR03_Restos: falta Pedestal_Shattered_Empty.");
            float crawlH = PrologueMetrics.GustavoCrawlHeight;
            float gapH = PrologueMetrics.CrawlGapHeight;
            if (crawlH >= gapH)
                findings.Add($"PR03_Restos: cápsula gateo ({crawlH:F2}m) >= hueco ({gapH:F2}m).");
            info.Add($"PR03_Restos: gateo unificado={crawlH:F2}m < hueco={gapH:F2}m, abolladura+pedestal vacío OK.");

            GameObject puntoC = GameObject.Find("Trigger_PuntoC_Faint");
            GameObject dancer = GameObject.Find("FIG_DanzanteYaqui_Distant");
            if (puntoC == null || dancer == null)
            {
                findings.Add("PR03_Restos: falta Trigger_PuntoC_Faint o FIG_DanzanteYaqui_Distant.");
            }
            else
            {
                Vector3 eyeC = new Vector3(puntoC.transform.position.x, PrologueMetrics.GustavoEyeHeight, puntoC.transform.position.z);
                Vector3 dancerHead = dancer.transform.position + Vector3.up * 1.65f;
                bool blocked = Physics.Linecast(eyeC, dancerHead, ~0, QueryTriggerInteraction.Ignore);
                if (blocked) findings.Add("PR03_Restos: vista de Punto C hacia Danzante Yaqui obstruida.");
                info.Add($"PR03_Restos: distancia Punto C -> Danzante = {Vector3.Distance(eyeC, dancerHead):F1} m (despejada={!blocked}).");
            }

            PrologueReachabilityChecks.AuditScene3Reachability(findings, info);
        }

        private static bool OpenAndCheckBase(string path, string label, List<string> findings)
        {
            if (!File.Exists(path)) { findings.Add($"{label}: no existe escena '{path}'."); return false; }
            Scene s = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            if (!s.IsValid() || s.rootCount == 0) { findings.Add($"{label}: escena vacía."); return false; }
            Physics.SyncTransforms();

            if (GameObject.Find("REF_Cube_1m") == null || GameObject.Find("REF_Mannequin_1p50m") == null)
                findings.Add($"{label}: faltan referencias métricas REF_Cube_1m / REF_Mannequin_1p50m.");

            GameObject[] gos = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
            for (int i = 0; i < gos.Length; i++)
                if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(gos[i]) > 0)
                    findings.Add($"{label}: Missing Script en '{gos[i].name}'.");

            Renderer[] rends = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include);
            for (int i = 0; i < rends.Length; i++)
            {
                foreach (Material m in rends[i].sharedMaterials)
                {
                    if (m == null || m.shader == null || m.shader.name == "Hidden/InternalErrorShader")
                    {
                        findings.Add($"{label}: material nulo/rosa en '{rends[i].name}'.");
                        break;
                    }
                }
            }
            return true;
        }

        private static void CheckYoungGustavo(List<string> findings, string label)
        {
            var cc = UnityEngine.Object.FindAnyObjectByType<CharacterController>();
            if (cc == null) { findings.Add($"{label}: falta Player con CharacterController."); return; }
            if (cc.radius > 0.28f || Mathf.Abs(cc.radius - PrologueBlockoutUtil.GustavoRadius) > 0.02f)
                findings.Add($"{label}: radio CharacterController={cc.radius:F2} (esperado {PrologueBlockoutUtil.GustavoRadius:F2} <= 0.28).");
            float effW = 2f * (cc.radius + cc.skinWidth);
            if (effW >= PrologueMetrics.BusAisleWidth)
                findings.Add($"{label}: ancho efectivo cápsula={effW:F2}m >= pasillo {PrologueMetrics.BusAisleWidth:F2}m.");
            if (Mathf.Abs(cc.height - PrologueBlockoutUtil.GustavoHeight) > 0.03f)
                findings.Add($"{label}: altura CharacterController={cc.height:F2} (esperado {PrologueBlockoutUtil.GustavoHeight:F2}).");
        }

        private static void WriteReport(List<string> findings, List<string> info)
        {
            BuildReflect.EnsureDir("Assets/_Project/Docs");
            var sb = new StringBuilder();
            sb.AppendLine("# MUUKIA — Auditoría Blockout Prólogo (Fase 2)");
            sb.AppendLine();
            sb.AppendLine($"- **Fecha:** `{DateTime.Now:yyyy-MM-dd HH:mm:ss}`");
            sb.AppendLine($"- **Estado:** {(findings.Count == 0 ? "PASS (0 hallazgos)" : $"FAIL ({findings.Count} hallazgos)")}");
            sb.AppendLine();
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
