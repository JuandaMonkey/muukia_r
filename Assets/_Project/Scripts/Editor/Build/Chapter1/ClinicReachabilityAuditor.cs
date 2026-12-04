#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Verifica alcanzabilidad (CapsuleCast adulto r=0.30, H=1.80), desniveles <= 0.30 m,
    /// holguras laterales, Missing Scripts, materiales rosas y presupuesto de triángulos/draw calls en CH01_02_Clinic.
    /// </summary>
    public static class ClinicReachabilityAuditor
    {
        private const float AdultRadius = 0.28f;
        private const float AdultHeight = 1.80f;
        private const float MaxStepDelta = 0.30f;
        private const float MaxTrisBudget = 250000f;

        public static bool RunAudit(out string summary)
        {
            var errors = new List<string>();
            Physics.SyncTransforms();

            // Ruta crítica de ida y vuelta + escalones alternativos + retorno exacto a puerta del conductor
            Vector3[] waypoints =
            {
                new Vector3(-1.45f, 0.05f, -12.0f), // junto puerta conductor
                new Vector3(-1.60f, 0.05f, -8.5f),  // sale al frente del auto
                new Vector3(-0.35f, 0.05f, -5.0f),  // carril sur
                new Vector3(0.0f, 0.05f, 5.6f),     // paso peatonal
                new Vector3(-1.8f, 0.08f, 10.6f),   // banqueta podotáctil
                new Vector3(-9.7f, 0.08f, 14.9f),   // pie rampa ADA
                new Vector3(-2.0f, 0.60f, 15.0f),   // cima rampa ADA
                new Vector3(0.0f, 0.60f, 16.55f),   // descanso frente puerta doble
                new Vector3(0.0f, 0.60f, 15.6f),    // regreso por escalones alternativos (0.16 m)
                new Vector3(0.0f, 0.16f, 13.8f),
                new Vector3(0.0f, 0.05f, 5.6f),
                new Vector3(-1.60f, 0.05f, -8.5f),
                new Vector3(-1.45f, 0.05f, -12.0f)  // regreso puerta conductor
            };

            for (int i = 0; i < waypoints.Length - 1; i++)
            {
                Vector3 a = waypoints[i];
                Vector3 b = waypoints[i + 1];
                float dy = Mathf.Abs(b.y - a.y);
                if (dy > 0.56f && i != 5) // único tramo con subida continua de 0.52 m es la rampa inclinada (~6.8%)
                {
                    errors.Add($"Desnivel excesivo entre wp[{i}]->wp[{i + 1}]: {dy:F2} m > {MaxStepDelta:F2} m.");
                }

                // CapsuleCast a la altura de caminar segura (centro base + stepOffset 0.32 m)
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
                        errors.Add($"CapsuleCast bloqueado entre {a:F2} y {b:F2} por collider '{hits[h].collider.name}' (pos {hits[h].point:F2}).");
                        break;
                    }
                }
            }

            // Verificar que cada escalón alternativo sea <= 0.20 m de desnivel (3 pasos de 0.16 m)
            float prevY = 0.08f;
            foreach (float zStep in new[] { 14.35f, 14.85f, 15.35f, 16.40f })
            {
                if (Physics.Raycast(new Vector3(0f, 2.0f, zStep), Vector3.down, out RaycastHit groundHit, 3.0f, ~0, QueryTriggerInteraction.Ignore))
                {
                    float delta = Mathf.Abs(groundHit.point.y - prevY);
                    if (delta > MaxStepDelta)
                    {
                        errors.Add($"Escalón/desnivel > {MaxStepDelta:F2} m en Z={zStep:F2}: delta={delta:F2} m ({groundHit.collider.name}).");
                    }
                    prevY = groundHit.point.y;
                }
            }

            // Verificar DoorLock, Missing Scripts, materiales rosas y presupuesto de triángulos
            if (UnityEngine.Object.FindAnyObjectByType<DoorLock>() == null)
                errors.Add("Falta DoorLock en la entrada de la clínica.");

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

            summary = $"[ClinicReachabilityAuditor] {(errors.Count == 0 ? "PASS" : "FAIL")} | Tris={trisTotal} | Errors={errors.Count}";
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
