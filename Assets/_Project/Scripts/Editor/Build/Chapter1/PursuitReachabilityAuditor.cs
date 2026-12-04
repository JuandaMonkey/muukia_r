#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using MUUKIA;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Audita alcanzabilidad física (CapsuleCast r=0.24, H=1.80) por todo el laberinto subterráneo
    /// incluyendo desvíos sin salida y llegada a la puerta metálica final, así como presupuesto (< 250k tris).
    /// </summary>
    public static class PursuitReachabilityAuditor
    {
        private const float Radius = 0.24f;
        private const float Height = 1.80f;
        private const float MaxTrisBudget = 250000f;

        public static bool RunAudit(out string summary)
        {
            var errors = new List<string>();
            Physics.SyncTransforms();

            Vector3[] waypoints =
            {
                new Vector3(0.0f, 0.05f, 0.0f),     // túnel 0 inicio
                new Vector3(0.0f, 0.05f, 20.5f),    // zona 1 voces Kike/Carlitos
                new Vector3(-6.2f, 0.05f, 23.0f),   // desvío sin salida oeste
                new Vector3(0.0f, 0.05f, 21.0f),    // regreso cruce central
                new Vector3(0.0f, 0.05f, 38.5f),    // entrada sala de pilares (Ref. 3)
                new Vector3(0.0f, 0.05f, 64.0f),    // salida sala de pilares
                new Vector3(0.0f, 0.05f, 72.0f),    // giro sinuoso
                new Vector3(8.4f, 0.05f, 72.0f),    // callejón sin salida este
                new Vector3(3.5f, 0.05f, 72.0f),    // regreso eje norte pasillo 3
                new Vector3(3.5f, 0.05f, 89.0f),    // entrada galería final danzante
                new Vector3(3.5f, 0.05f, 106.5f)    // frente a puerta metálica entreabierta
            };

            for (int i = 0; i < waypoints.Length - 1; i++)
            {
                Vector3 a = waypoints[i];
                Vector3 b = waypoints[i + 1];
                Vector3 p1 = a + Vector3.up * (Radius + 0.30f);
                Vector3 p2 = a + Vector3.up * (Height - Radius);
                Vector3 dir = b - a;
                float dist = dir.magnitude;
                if (dist > 0.02f)
                {
                    RaycastHit[] hits = Physics.CapsuleCastAll(p1, p2, Radius, dir.normalized, dist, ~0, QueryTriggerInteraction.Ignore);
                    for (int h = 0; h < hits.Length; h++)
                    {
                        Collider col = hits[h].collider;
                        if (col == null || col.gameObject.name == "Player_Gustavo") continue;
                        errors.Add($"CapsuleCast bloqueado wp[{i}]->wp[{i + 1}] por '{col.name}' en {hits[h].point:F2}.");
                        break;
                    }
                }
            }

            if (Object.FindAnyObjectByType<PursuitSequenceDirector>() == null)
                errors.Add("Falta PursuitSequenceDirector en CH01_06_Pursuit.");
            if (Object.FindAnyObjectByType<PursuitExitDoorInteractable>() == null)
                errors.Add("Falta PursuitExitDoorInteractable en la puerta metálica.");

            int trisTotal = 0;
            MeshFilter[] mfs = Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Exclude);
            for (int i = 0; i < mfs.Length; i++)
                if (mfs[i].sharedMesh != null) trisTotal += mfs[i].sharedMesh.triangles.Length / 3;

            if (trisTotal > MaxTrisBudget)
                errors.Add($"Presupuesto de triángulos excedido: {trisTotal} > {MaxTrisBudget}.");

            summary = $"[PursuitReachabilityAuditor] {(errors.Count == 0 ? "PASS" : "FAIL")} | Tris={trisTotal} | Errors={errors.Count}";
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
