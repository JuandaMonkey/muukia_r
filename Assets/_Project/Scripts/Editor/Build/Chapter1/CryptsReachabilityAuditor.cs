#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using MUUKIA;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Audita alcanzabilidad física (CapsuleCast adulto r=0.24, H=1.80) desde la llegada por los portones
    /// de hierro forjado, visita a la mesa de documentos de Miguel Maderos, corredor de marcas extrañas
    /// y aproximación al brocal del pozo descendente, además de presupuesto (< 250k tris).
    /// </summary>
    public static class CryptsReachabilityAuditor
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
                new Vector3(0.0f, 0.05f, -2.0f),   // llegada tras puerta metálica
                new Vector3(0.0f, 0.05f, 1.8f),    // cruce entre portones de hierro forjado (Ref. 1)
                new Vector3(0.0f, 0.05f, 24.0f),   // entrada nave antigua (Ref. 2)
                new Vector3(1.1f, 0.05f, 34.5f),   // frente a mesa de Miguel Maderos
                new Vector3(0.0f, 0.05f, 48.0f),   // salida de nave antigua
                new Vector3(0.0f, 0.05f, 52.0f),   // corredor marcas extrañas (Ref. 3)
                new Vector3(0.0f, 0.05f, 69.2f),   // portal ojival hacia pozo
                new Vector3(0.0f, 0.05f, 75.2f)    // borde seguro frente a abertura en suelo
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

            if (Object.FindAnyObjectByType<CryptsExplorer>() == null)
                errors.Add("Falta CryptsExplorer en CH01_07_Crypts.");
            if (Object.FindAnyObjectByType<CryptsSequenceDirector>() == null)
                errors.Add("Falta CryptsSequenceDirector en CH01_07_Crypts.");
            if (Object.FindAnyObjectByType<CryptsMaderosEvidenceInteractable>() == null)
                errors.Add("Falta CryptsMaderosEvidenceInteractable.");
            if (Object.FindObjectsByType<BatteryPickupInteractable>(FindObjectsInactive.Include).Length < 2)
                errors.Add("Faltan los 2 pickups de baterías de respaldo en CH01_07_Crypts.");

            int trisTotal = 0;
            MeshFilter[] mfs = Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Exclude);
            for (int i = 0; i < mfs.Length; i++)
                if (mfs[i].sharedMesh != null) trisTotal += mfs[i].sharedMesh.triangles.Length / 3;

            if (trisTotal > MaxTrisBudget)
                errors.Add($"Presupuesto de triángulos excedido: {trisTotal} > {MaxTrisBudget}.");

            summary = $"[CryptsReachabilityAuditor] {(errors.Count == 0 ? "PASS" : "FAIL")} | Tris={trisTotal} | Errors={errors.Count}";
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
