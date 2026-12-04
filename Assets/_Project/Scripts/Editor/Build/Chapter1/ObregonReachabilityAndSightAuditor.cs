#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Auditoría de alcanzabilidad (CapsuleCast adulto r=0.28, H=1.80) por todos los puntos de interés de Obregón
    /// (auto -> perímetro -> POI 1..5 -> castillo -> vecino -> auto), raycast de línea de vista hacia El Castillo
    /// y presupuesto de triángulos (< 250k).
    /// </summary>
    public static class ObregonReachabilityAndSightAuditor
    {
        private const float AdultRadius = 0.28f;
        private const float AdultHeight = 1.80f;
        private const float MaxTrisBudget = 250000f;

        public static bool RunAudit(out string summary)
        {
            var errors = new List<string>();
            Physics.SyncTransforms();

            Vector3[] waypoints =
            {
                new Vector3(-19.5f, 0.05f, -3.4f), // bajando del sedán
                new Vector3(-12.0f, 0.08f, -4.4f), // banqueta sur oeste
                new Vector3(-10.2f, 0.08f, 4.2f),  // cruce banqueta norte (al oeste de Patrol_Unit_1)
                new Vector3(-6.0f, 0.08f, 4.2f),   // vista patrulla/perímetro (POI 3)
                new Vector3(0.0f, 0.08f, 4.4f),    // frente cinta y marcadores (POI 1 & 2)
                new Vector3(9.5f, 0.08f, 4.4f),    // esquina NE mirando calle y castillo (POI 5)
                new Vector3(12.2f, 0.08f, 4.4f),   // banqueta NE al este de Patrol_Unit_2
                new Vector3(12.2f, 0.08f, -3.8f),  // cruce al este de Patrol_Unit_2
                new Vector3(10.8f, 0.08f, -3.8f),  // banqueta sur curiosos (POI 4)
                new Vector3(9.2f, 0.08f, -3.9f),   // frente al Vecino
                new Vector3(0.0f, 0.05f, -2.5f),   // calle regreso
                new Vector3(-19.5f, 0.05f, -3.4f)  // regreso puerta conductor sedán
            };

            for (int i = 0; i < waypoints.Length - 1; i++)
            {
                Vector3 a = waypoints[i];
                Vector3 b = waypoints[i + 1];
                Vector3 p1 = a + Vector3.up * (AdultRadius + 0.35f);
                Vector3 p2 = a + Vector3.up * (AdultHeight - AdultRadius);
                Vector3 dir = b - a;
                float dist = dir.magnitude;
                if (dist > 0.02f)
                {
                    RaycastHit[] hits = Physics.CapsuleCastAll(p1, p2, AdultRadius, dir.normalized, dist, ~0, QueryTriggerInteraction.Ignore);
                    for (int h = 0; h < hits.Length; h++)
                    {
                        if (hits[h].collider == null || hits[h].collider.gameObject.name == "Player_Gustavo") continue;
                        errors.Add($"CapsuleCast bloqueado wp[{i}]->wp[{i + 1}] por '{hits[h].collider.name}' en {hits[h].point:F2}.");
                        break;
                    }
                }
            }

            // Verificar línea de visión despejada al Castillo desde llegada del auto, perímetro, tenábaris, POI 4 y POI 5
            Transform castleFocus = GameObject.Find("Castle_WindowFocus")?.transform;
            if (castleFocus != null)
            {
                Vector3[] eyes =
                {
                    new Vector3(-19.5f, 1.65f, -3.4f), // llegada auto
                    new Vector3(0.0f, 1.65f, 5.8f),    // perímetro crimen
                    new Vector3(0.0f, 1.65f, 4.4f),    // escucha tenábaris
                    new Vector3(10.8f, 1.65f, -3.8f),  // POI 4 curiosos
                    new Vector3(8.5f, 1.65f, 4.0f)     // POI 5 calle + castillo
                };
                foreach (Vector3 eye in eyes)
                {
                    Vector3 d = castleFocus.position - eye;
                    if (Physics.Raycast(eye, d.normalized, out RaycastHit losHit, d.magnitude - 1.5f, ~0, QueryTriggerInteraction.Ignore))
                    {
                        if (!losHit.collider.name.Contains("Castle_") && !losHit.collider.name.Contains("ArchWin"))
                        {
                            errors.Add($"Línea de vista al castillo obstruida desde {eye:F2} por '{losHit.collider.name}'.");
                        }
                    }
                }
            }

            int trisTotal = 0;
            MeshFilter[] mfs = UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Exclude);
            for (int i = 0; i < mfs.Length; i++)
            {
                if (mfs[i].sharedMesh != null) trisTotal += mfs[i].sharedMesh.triangles.Length / 3;
            }
            if (trisTotal > MaxTrisBudget)
            {
                errors.Add($"Presupuesto de triángulos excedido: {trisTotal} > {MaxTrisBudget}.");
            }

            summary = $"[ObregonReachabilityAndSightAuditor] {(errors.Count == 0 ? "PASS" : "FAIL")} | Tris={trisTotal} | Errors={errors.Count}";
            if (errors.Count > 0)
            {
                summary += "\n" + string.Join("\n", errors);
                Debug.LogError(summary);
                return false;
            }
            Debug.Log(summary);
            return true;
        }
    }
}
#endif
