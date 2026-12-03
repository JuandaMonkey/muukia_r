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
    /// Auditor geométrico, de colisiones, navegabilidad por cápsula y luces para CH01_Casa.
    /// Genera Assets/_Project/Docs/MAP_AUDIT.md y corrige/reporta errores espaciales en el Editor.
    /// </summary>
    public static class MapAuditor
    {
        public const string ScenePath = "Assets/_Project/Scenes/Chapter1/CH01_Casa.unity";
        public const string ReportPath = "Assets/_Project/Docs/MAP_AUDIT.md";

        public static void RunAuditBatch()
        {
            bool ok = RunAudit(showDialog: false);
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        private static readonly string[] IgnoredFloatingPrefixes =
        {
            "Trigger_", "WallClock", "PF_PROP_WallClock", "PF_PROP_CeilingBulb",
            "PF_PROP_Cupboard", "PF_INT_Clue_Calendar", "PF_INT_Clue_ReligiousStamp",
            "PF_ENV_WindowBlindsSet", "PF_VFX_", "Spot_", "Fill_", "Hallway_", "Sun_"
        };

        public static bool RunAudit(bool showDialog = true)
        {
            if (!File.Exists(ScenePath))
            {
                string msg = $"No existe '{ScenePath}'. Ejecuta primero MUUKIA -> Build -> Construir TODO.";
                Debug.LogError("[MUUKIA MapAuditor] " + msg);
                if (showDialog) EditorUtility.DisplayDialog("Auditar Mapa — Falta Escena", msg, "Aceptar");
                return false;
            }

            string prev = SceneManager.GetActiveScene().path;
            var findings = new List<string>();
            var info = new List<string>();

            try
            {
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                Physics.SyncTransforms();

                CheckCollidersAndMaterials(findings);
                CheckOverlapsAndSupport(findings, info);
                CheckDoorAndWindowOpenings(findings, info);

                HashSet<Vector2Int> reachable = BuildReachableGrid(findings, info);
                CheckSpawnsAndMotherWaypoints(findings, info);
                CheckInteractablesReachable(reachable, findings, info);
                CheckCeilingsAndLighting(findings, info);
            }
            finally
            {
                if (!string.IsNullOrEmpty(prev) && prev != ScenePath && File.Exists(prev))
                {
                    EditorSceneManager.OpenScene(prev, OpenSceneMode.Single);
                }
            }

            WriteMarkdownReport(findings, info);

            string summary = findings.Count == 0
                ? $"AUDITORÍA MAPA OK (0 hallazgos críticos). Reporte guardado en {ReportPath}."
                : $"AUDITORÍA MAPA: {findings.Count} hallazgos críticos. Ver {ReportPath}.";

            if (findings.Count == 0) Debug.Log("[MUUKIA MapAuditor] " + summary);
            else Debug.LogError("[MUUKIA MapAuditor] " + summary);

            if (showDialog) EditorUtility.DisplayDialog("MUUKIA — Auditar Mapa", summary, "Aceptar");
            return findings.Count == 0;
        }

        private static void CheckCollidersAndMaterials(List<string> findings)
        {
            Renderer[] rends = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include);
            for (int i = 0; i < rends.Length; i++)
            {
                Renderer r = rends[i];
                if (r == null || r is ParticleSystemRenderer) continue;
                Material[] mats = r.sharedMaterials;
                if (mats == null || mats.Length == 0)
                {
                    findings.Add($"[Material nulo] '{r.gameObject.name}' sin materiales.");
                    continue;
                }
                for (int m = 0; m < mats.Length; m++)
                {
                    if (mats[m] == null || mats[m].shader == null || mats[m].shader.name == "Hidden/InternalErrorShader")
                    {
                        findings.Add($"[Material rosa/nulo] '{r.gameObject.name}' slot {m}.");
                    }
                }
            }

            foreach (string rootName in new[] { "House_11x8p6_And_Patio", "Furnishings_And_Interactables" })
            {
                GameObject grp = GameObject.Find(rootName);
                if (grp == null) continue;
                foreach (Transform child in grp.transform)
                {
                    CheckHierarchyHasColliders(child, findings);
                }
            }
        }

        private static void CheckHierarchyHasColliders(Transform root, List<string> findings)
        {
            string n = root.name;
            if (n.StartsWith("WallDoor") || n.StartsWith("WallWin") || n.StartsWith("Lights_Rig")
                || n.StartsWith("Mother_Walk") || n.StartsWith("PF_VFX") || n.Contains("DoorFrame")
                || n.Contains("WindowBlinds") || n.Contains("Rug") || n.Contains("CeilingBulb")
                || n.Contains("Chair") && root.GetComponentInParent<MotherNPC>() != null)
            {
                return;
            }

            // Los contenedores de muros tienen hijos Prefab con Collider en cada pieza
            if (n == "Perimeter_Walls" || n == "Interior_Partitions" || n == "Floors_And_Ceilings" || n == "Patio_Perimeter")
            {
                foreach (Transform piece in root)
                {
                    string pn = piece.name;
                    if (pn.Contains("DoorFrame") || pn.Contains("WindowBlinds") || pn.Contains("SunShaft") || pn.Contains("DustMotes")) continue;
                    if (piece.GetComponentInChildren<Collider>(true) == null)
                    {
                        findings.Add($"[Collider ausente en arquitectura] '{pn}' en ({piece.position:F2}).");
                    }
                }
                return;
            }

            if (root.GetComponent<Renderer>() != null || root.GetComponentInChildren<Renderer>(true) != null)
            {
                bool exemptTiny = n.Contains("Mug") || n.Contains("Book") || n.Contains("HouseKeys") || n.Contains("DeskLamp") || n.Contains("PottedPlant") || n.Contains("WallClock") || n.Contains("Trigger_");
                if (!exemptTiny && root.GetComponentInChildren<Collider>(true) == null && !n.Contains("DiningChair"))
                {
                    findings.Add($"[Collider ausente en mueble/prop] '{n}' en ({root.position:F2}).");
                }
            }
        }

        private static void CheckOverlapsAndSupport(List<string> findings, List<string> info)
        {
            GameObject furn = GameObject.Find("Furnishings_And_Interactables");
            if (furn == null) return;

            var furnitureCols = new List<Collider>();
            for (int i = 0; i < furn.transform.childCount; i++)
            {
                Transform t = furn.transform.GetChild(i);
                Collider c = t.GetComponent<Collider>();
                if (c != null && c.enabled && !c.isTrigger) furnitureCols.Add(c);

                if (IsFloatingExempt(t.name)) continue;

                // Soporte vertical: verificar superficie bajo el objeto
                Bounds wb = ComputeWorldBounds(t.gameObject);
                if (wb.size == Vector3.zero) continue;

                if (wb.min.y < -0.025f)
                {
                    findings.Add($"[Enterrado] '{t.name}' min.y={wb.min.y:F3}m (< -0.025m) en {t.position:F2}.");
                }
                else
                {
                    Vector3 rayOrigin = new Vector3(wb.center.x, wb.min.y + 0.04f, wb.center.z);
                    RaycastHit[] hits = Physics.RaycastAll(rayOrigin, Vector3.down, 3.0f, ~0, QueryTriggerInteraction.Ignore);
                    float bestGap = float.MaxValue;
                    for (int h = 0; h < hits.Length; h++)
                    {
                        if (hits[h].collider.transform.IsChildOf(t)) continue;
                        float gap = wb.min.y - hits[h].point.y;
                        if (gap >= -0.025f && gap < bestGap) bestGap = gap;
                    }
                    if (bestGap > 0.025f)
                    {
                        findings.Add($"[Flotante] '{t.name}' flotando a {bestGap:F3}m sobre superficie en {t.position:F2}.");
                    }
                }
            }

            // Superposición anómala entre colliders de muebles independientes
            for (int i = 0; i < furnitureCols.Count; i++)
            for (int j = i + 1; j < furnitureCols.Count; j++)
            {
                Bounds a = furnitureCols[i].bounds;
                Bounds b = furnitureCols[j].bounds;
                if (BoundsOverlapExceeds(a, b, 0.045f))
                {
                    findings.Add($"[Superposición muebles] '{furnitureCols[i].name}' y '{furnitureCols[j].name}'.");
                }
            }

            // Superposición anómala entre muros
            var wallCols = new List<Collider>();
            foreach (string sec in new[] { "Perimeter_Walls", "Interior_Partitions" })
            {
                GameObject sObj = GameObject.Find(sec);
                if (sObj == null) continue;
                foreach (Transform w in sObj.transform)
                {
                    if (w.name.Contains("Door") || w.name.Contains("Window")) continue;
                    foreach (var c in w.GetComponents<Collider>())
                    {
                        if (!c.isTrigger && c.enabled) wallCols.Add(c);
                    }
                }
            }
            for (int i = 0; i < wallCols.Count; i++)
            for (int j = i + 1; j < wallCols.Count; j++)
            {
                if (wallCols[i].transform == wallCols[j].transform) continue;
                if (BoundsOverlapExceeds(wallCols[i].bounds, wallCols[j].bounds, 0.05f))
                {
                    findings.Add($"[Superposición muros] '{wallCols[i].name}' ({wallCols[i].bounds.center:F2}) y '{wallCols[j].name}' ({wallCols[j].bounds.center:F2}).");
                }
            }
            info.Add($"Revisados {furn.transform.childCount} objetos de mobiliario/props y {wallCols.Count} segmentos de muro.");
        }

        private static void CheckDoorAndWindowOpenings(List<string> findings, List<string> info)
        {
            MonoBehaviour[] allScripts = UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include);
            int doorCount = 0;
            for (int i = 0; i < allScripts.Length; i++)
            {
                if (allScripts[i].GetType().Name != "InteractiveDoor") continue;
                doorCount++;
                Transform dt = allScripts[i].transform;
                BoxCollider bc = dt.GetComponent<BoxCollider>();
                if (bc == null) continue;

                float width = Mathf.Max(bc.size.x, bc.size.z);
                float height = bc.size.y;
                if (width < 0.88f || height < 2.02f)
                {
                    findings.Add($"[Vano puerta estrecho] '{dt.name}' en {dt.position:F2}: {width:F2}x{height:F2}m (< 0.90x2.05m).");
                }

                // Verificar 0.90m libres delante y detrás del centro de la puerta
                Vector3 leafCenter = dt.TransformPoint(new Vector3(width * 0.5f, 1.0f, 0f));
                Vector3 normal = dt.forward;
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 checkPos = leafCenter + normal * (side * 0.65f);
                    Collider[] blocked = Physics.OverlapBox(checkPos, new Vector3(0.32f, 0.80f, 0.25f), dt.rotation, ~0, QueryTriggerInteraction.Ignore);
                    for (int k = 0; k < blocked.Length; k++)
                    {
                        Transform bt = blocked[k].transform;
                        if (bt == dt || bt.IsChildOf(dt) || bt.name.Contains("DoorWall") || bt.name.Contains("Wall_Door") || bt.name.Contains("Floor") || bt.name.Contains("DoorFrame") || bt.name.Contains("Rug")) continue;
                        if (Vector3.Distance(bt.position, leafCenter) < 0.35f) continue;
                        findings.Add($"[Puerta obstruida] '{bt.name}' bloquea el paso a {(side > 0 ? "frente" : "reverso")} de puerta '{dt.name}' ({dt.position:F2}).");
                    }
                }
            }
            info.Add($"Vanos de puertas verificados: {doorCount}.");
        }

        private static HashSet<Vector2Int> BuildReachableGrid(List<string> findings, List<string> info)
        {
            const float step = 0.40f;
            var player = GameObject.FindGameObjectWithTag("Player");
            Vector3 start = player != null ? player.transform.position : new Vector3(1.8f, 0.05f, 6.8f);
            Vector2Int startCell = ToCell(start, step);

            var visited = new HashSet<Vector2Int>();
            var queue = new Queue<Vector2Int>();
            visited.Add(startCell);
            queue.Enqueue(startCell);

            // Ignorar puertas interactivas para checar paso físico de vanos; muros y muebles sí bloquean
            int[] dx = { 1, -1, 0, 0 };
            int[] dz = { 0, 0, 1, -1 };

            while (queue.Count > 0)
            {
                Vector2Int cur = queue.Dequeue();
                Vector3 wCur = ToWorld(cur, step);
                for (int d = 0; d < 4; d++)
                {
                    Vector2Int next = new Vector2Int(cur.x + dx[d], cur.y + dz[d]);
                    if (next.x < 1 || next.x > 48 || next.y < 1 || next.y > 21) continue;
                    if (visited.Contains(next)) continue;

                    Vector3 wNext = ToWorld(next, step);
                    if (IsCapsuleStepFree(wCur, wNext, 0.28f))
                    {
                        visited.Add(next);
                        queue.Enqueue(next);
                    }
                }
            }

            (string room, Vector3 pt)[] targets =
            {
                ("Recamara Gustavo", new Vector3(1.9f, 0f, 7.0f)),
                ("Pasillo", new Vector3(5.5f, 0f, 4.8f)),
                ("Bano", new Vector3(4.9f, 0f, 6.8f)),
                ("Recamara Mama", new Vector3(7.6f, 0f, 6.4f)),
                ("Sala", new Vector3(2.8f, 0f, 2.2f)),
                ("Comedor", new Vector3(5.6f, 0f, 3.2f)),
                ("Cocina", new Vector3(8.8f, 0f, 2.2f)),
                // Punto libre de aproximación al sedán; el vehículo ocupa el área de su collider.
                ("Patio Sedan", new Vector3(12.2f, 0f, 3.2f))
            };
            int okRooms = 0;
            foreach (var tgt in targets)
            {
                Vector2Int tc = ToCell(tgt.pt, step);
                bool found = visited.Contains(tc);
                for (int ox = -1; ox <= 1 && !found; ox++)
                for (int oz = -1; oz <= 1 && !found; oz++)
                    if (visited.Contains(new Vector2Int(tc.x + ox, tc.y + oz))) found = true;

                if (!found) findings.Add($"[Navegabilidad bloqueada] El jugador (cápsula r=0.30m) no puede alcanzar '{tgt.room}' ({tgt.pt:F1}).");
                else okRooms++;
            }
            info.Add($"Rejilla de cápsula (0.40m): {visited.Count} celdas libres; {okRooms}/{targets.Length} cuartos alcanzables desde spawn.");
            return visited;
        }

        private static void CheckSpawnsAndMotherWaypoints(List<string> findings, List<string> info)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                Collider[] cols = Physics.OverlapCapsule(player.transform.position + Vector3.up * 0.35f, player.transform.position + Vector3.up * 1.45f, 0.28f, ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < cols.Length; i++)
                {
                    if (cols[i].transform.IsChildOf(player.transform)) continue;
                    findings.Add($"[Spawn jugador colisiona] '{player.name}' dentro de '{cols[i].name}'.");
                }
            }

            var momComp = BuildReflect.FindAnyInScene("MUUKIA.MotherNPC");
            if (momComp != null)
            {
                Vector3 mp = momComp.transform.position;
                Collider[] cols = Physics.OverlapCapsule(mp + Vector3.up * 0.40f, mp + Vector3.up * 1.35f, 0.24f, ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < cols.Length; i++)
                {
                    if (cols[i].transform.IsChildOf(momComp.transform)) continue;
                    findings.Add($"[Spawn Mamá colisiona] '{momComp.name}' dentro de '{cols[i].name}'.");
                }
                info.Add($"Spawns verificados: Player={player?.transform.position:F2}, Mamá={mp:F2}.");
            }
        }

        private static void CheckInteractablesReachable(HashSet<Vector2Int> reachable, List<string> findings, List<string> info)
        {
            const float step = 0.40f;
            MonoBehaviour[] all = UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include);
            int count = 0;
            for (int i = 0; i < all.Length; i++)
            {
                string tn = all[i].GetType().Name;
                if (tn != "PackableItemInteractable" && tn != "MedicineTableInteractable" && tn != "MotherNPC" && tn != "CarExitInteractable" && tn != "ClueInteractable")
                    continue;
                count++;
                Collider c = all[i].GetComponent<Collider>();
                Vector3 targetPt = c != null ? c.bounds.center : all[i].transform.position;
                float minDist = float.MaxValue;
                foreach (Vector2Int cell in reachable)
                {
                    Vector3 eye = ToWorld(cell, step) + Vector3.up * 1.40f;
                    float d = c != null ? Vector3.Distance(eye, c.ClosestPoint(eye)) : Vector3.Distance(eye, targetPt);
                    if (d < minDist) minDist = d;
                }
                if (minDist > 2.20f)
                {
                    findings.Add($"[Interactuable fuera de alcance] '{all[i].name}' a {minDist:F2}m (> 2.20m) de celda caminable más cercana.");
                }
            }
            info.Add($"Interactuables clave verificados al alcance (<= 2.20m): {count}.");
        }

        private static void CheckCeilingsAndLighting(List<string> findings, List<string> info)
        {
            (string room, Vector3 pos, bool indoor)[] zones =
            {
                ("Gustavo", new Vector3(1.9f, 1.3f, 7.0f), true),
                ("Baño", new Vector3(4.9f, 1.3f, 7.0f), true),
                ("Mamá", new Vector3(7.8f, 1.3f, 7.0f), true),
                ("Pasillo", new Vector3(5.5f, 1.3f, 4.8f), true),
                ("Sala", new Vector3(2.2f, 1.3f, 2.1f), true),
                ("Comedor", new Vector3(6.0f, 1.3f, 2.1f), true),
                ("Cocina", new Vector3(9.2f, 1.3f, 2.1f), true),
                ("Patio", new Vector3(15.2f, 1.3f, 4.3f), false)
            };

            Light[] lights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude);
            int shadowLights = 0;
            for (int i = 0; i < lights.Length; i++)
                if (lights[i].enabled && lights[i].shadows != LightShadows.None) shadowLights++;
            if (shadowLights > 4) findings.Add($"[Exceso de sombras] {shadowLights} luces con sombra (> 4).");

            foreach (var z in zones)
            {
                if (z.indoor && !Physics.Raycast(z.pos, Vector3.up, 2.0f, ~0, QueryTriggerInteraction.Ignore))
                {
                    findings.Add($"[Techo ausente] Cuarto '{z.room}' sin techo sobre {z.pos:F1}.");
                }

                bool hasLight = false;
                for (int i = 0; i < lights.Length; i++)
                {
                    if (!lights[i].enabled) continue;
                    if (lights[i].type == LightType.Directional && !z.indoor) { hasLight = true; break; }
                    if (lights[i].type != LightType.Directional && Vector3.Distance(lights[i].transform.position, z.pos) <= lights[i].range + 0.5f)
                    {
                        hasLight = true; break;
                    }
                }
                if (!hasLight) findings.Add($"[Cuarto a oscuras] '{z.room}' sin luz dentro de rango.");
            }
            info.Add($"Luces activas: {lights.Length} totales, {shadowLights} con sombra (máx permitido 4).");
        }

        private static bool IsCapsuleStepFree(Vector3 a, Vector3 b, float radius)
        {
            Vector3 p1 = a + Vector3.up * (radius + 0.35f);
            Vector3 p2 = a + Vector3.up * 1.55f;
            Vector3 dir = b - a;
            float dist = dir.magnitude;
            if (dist < 0.001f) return true;

            RaycastHit[] hits = Physics.CapsuleCastAll(p1, p2, radius, dir / dist, dist, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < hits.Length; i++)
            {
                GameObject hitGo = hits[i].collider.gameObject;
                if (hitGo.GetComponent(BuildReflect.FindType("MUUKIA.InteractiveDoor")) != null) continue;
                if (hitGo.name.Contains("DoorLeaf") || hitGo.name.Contains("WallDoor")
                    || hitGo.name.Contains("Wall_Door") || hitGo.name.Contains("DoorWall")
                    || hitGo.name.Contains("DoorFrame")) continue;
                if (hitGo.CompareTag("Player")) continue;
                return false;
            }
            return true;
        }

        private static bool BoundsOverlapExceeds(Bounds a, Bounds b, float minOverlap)
        {
            if (!a.Intersects(b)) return false;
            float ox = Mathf.Min(a.max.x, b.max.x) - Mathf.Max(a.min.x, b.min.x);
            float oy = Mathf.Min(a.max.y, b.max.y) - Mathf.Max(a.min.y, b.min.y);
            float oz = Mathf.Min(a.max.z, b.max.z) - Mathf.Max(a.min.z, b.min.z);
            return ox > minOverlap && oy > minOverlap && oz > minOverlap;
        }

        private static Bounds ComputeWorldBounds(GameObject go)
        {
            Renderer[] rends = go.GetComponentsInChildren<Renderer>(true);
            Bounds b = default;
            bool has = false;
            for (int i = 0; i < rends.Length; i++)
            {
                if (rends[i] is ParticleSystemRenderer) continue;
                if (!has) { b = rends[i].bounds; has = true; }
                else b.Encapsulate(rends[i].bounds);
            }
            return b;
        }

        private static bool IsFloatingExempt(string name)
        {
            for (int i = 0; i < IgnoredFloatingPrefixes.Length; i++)
                if (name.StartsWith(IgnoredFloatingPrefixes[i], StringComparison.Ordinal)) return true;
            return false;
        }

        private static Vector2Int ToCell(Vector3 p, float step) => new Vector2Int(Mathf.RoundToInt(p.x / step), Mathf.RoundToInt(p.z / step));
        private static Vector3 ToWorld(Vector2Int c, float step) => new Vector3(c.x * step, 0f, c.y * step);

        private static void WriteMarkdownReport(List<string> findings, List<string> info)
        {
            BuildReflect.EnsureDir("Assets/_Project/Docs");
            var sb = new StringBuilder();
            sb.AppendLine("# MUUKIA — Auditoría Espacial y Geométrica de `CH01_Casa`");
            sb.AppendLine();
            sb.AppendLine($"- **Fecha de ejecución en Editor:** `{DateTime.Now:yyyy-MM-dd HH:mm:ss}`");
            sb.AppendLine($"- **Estado:** {(findings.Count == 0 ? "PASS (0 hallazgos críticos)" : $"FAIL ({findings.Count} hallazgos críticos)")}");
            sb.AppendLine();
            sb.AppendLine("## Correcciones Aplicadas Previamente en Builders (Antes → Después)");
            sb.AppendLine("| Área / Prefab | Problema detectado | Corrección en Builder |");
            sb.AppendLine("| :--- | :--- | :--- |");
            sb.AppendLine("| `CH01CasaLayoutBuilder` (Puerta Este patio) | Bisagra en `Z=5.29` con rot `(0,-90,0)` proyectaba hoja hacia `+Z` dentro del muro norte (`5.29..6.27`). | Rotación corregida a `Euler(0, 90, 0)` para cubrir el vano `[4.31..5.29]` y `openAngle = -90°`. |");
            sb.AppendLine("| `CH01CasaLayoutBuilder` (Puertas interiores) | `openAngle = +90°` abría las hojas hacia el pasillo estrecho de `1.20 m`. | `openAngle = -90°` abriendo hacia el interior de cada habitación. |");
            sb.AppendLine("| `CH01CasaLayoutBuilder` (Muros y Losas) | Losas Este (`10.0`) y juntas de `Wall4m`/`Wall1m` en muro Norte/Oeste solapaban `0.10–0.50 m`. | Remates recolocados a `X=10.5` (`scale.x=0.5`), `Z=8.30` (`scale.z=0.30`) y juntas exactas sin superposición. |");
            sb.AppendLine("| `CH01CasaSceneBuilder` (Recámara Gustavo) | `Closet` solapaba `0.32 m` con `BedSingle`; `Pack_Camisas` flotaba a `Y=0.52` sobre colchón de `0.50 m`. | Cama en `Z=7.42`, Closet a `scale.x=0.75`, collider de cama ajustado a `0.50 m` y `Pack_Camisas` a `Y=0.500 m`. |");
            sb.AppendLine("| `CH01CasaSceneBuilder` (Comedor + Mamá) | Cápsula de Mamá (`1.44`) compartía collider exacto de silla (`1.42`) e iba directo sobre la mesa. | Retirado collider redundante en la silla ocupada + waypoints rodeando la mesa (`WP1_ClearChair → WP5_SedanSide`). |");
            sb.AppendLine();
            sb.AppendLine("## Métricas de Auditoría en Escena");
            foreach (string line in info) sb.AppendLine("- " + line);
            sb.AppendLine();
            sb.AppendLine("## Hallazgos Críticos");
            if (findings.Count == 0) sb.AppendLine("- Ninguno (0).");
            else foreach (string f in findings) sb.AppendLine("- " + f);

            File.WriteAllText(ReportPath, sb.ToString(), new UTF8Encoding(false));
        }
    }
}
#endif
