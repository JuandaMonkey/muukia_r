#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Pruebas reales de alcanzabilidad por Physics.CapsuleCast y muestreo continuo de piso/escalones
    /// para PR01_Casa, PR02_Autobus y PR03_Restos.
    /// </summary>
    public static class PrologueReachabilityChecks
    {
        public static void AuditScene1Reachability(List<string> findings, List<string> info)
        {
            GameObject blocker = GameObject.Find("Door_Exterior_Blocker");
            if (blocker == null)
            {
                findings.Add("PR01_Casa: falta GameObject separado Door_Exterior_Blocker en el vano exterior.");
            }
            else
            {
                DoorLock dl = blocker.GetComponent<DoorLock>();
                Collider bCol = blocker.GetComponent<Collider>();
                if (dl == null)
                    findings.Add("PR01_Casa: Door_Exterior_Blocker sin componente DoorLock.");
                else if (!dl.StartsLocked || dl.DebugUnlockInBlockout)
                    findings.Add("PR01_Casa: Door_Exterior_Blocker debe iniciar bloqueado sin bypass de blockout.");
                if (bCol == null || !bCol.enabled)
                    findings.Add("PR01_Casa: el bloqueador debe iniciar activo para exigir los beats narrativos.");
                info.Add($"PR01_Casa: Door_Exterior_Blocker OK (startsLocked={dl != null && dl.StartsLocked}, debugUnlock={dl != null && dl.DebugUnlockInBlockout}, colliderEnabled={bCol != null && bCol.enabled}); se prueba la ruta con el bloqueador temporalmente retirado como estado posterior al desbloqueo.");
            }

            float y0 = PrologueScene1BlockoutBuilder.HouseBaseY;
            Vector3[] waypoints =
            {
                new Vector3(1.80f, y0, 6.00f),     // Spawn recámara
                new Vector3(2.25f, y0, 4.50f),     // Puerta recámara
                new Vector3(2.25f, y0, 3.90f),     // Pasillo oeste
                new Vector3(3.75f, y0, 3.90f),     // Pasillo centro
                new Vector3(3.75f, y0, 1.60f),     // Sala frente a salida
                new Vector3(3.75f, y0, 0.00f),     // Vano puerta exterior
                new Vector3(3.75f, y0, -0.90f),    // Porche
                new Vector3(3.75f, y0, -1.75f),    // Peldaño superior
                new Vector3(3.75f, 0.175f, -2.075f), // Peldaño inferior 0.175m
                new Vector3(3.75f, 0.00f, -3.20f), // Jardín exterior
                new Vector3(3.75f, 0.04f, -7.20f), // Banqueta
                new Vector3(2.30f, 0.04f, -7.90f), // Frente a puerta del bus
                new Vector3(2.30f, 0.04f, -8.20f)  // Trigger_BoardBus_ExitPR01
            };

            float maxDelta = CheckRoute(
                "PR01_Casa", waypoints, Vector3.up,
                PrologueMetrics.GustavoRadius, PrologueMetrics.GustavoHeight, 0.185f, 0.03f,
                blocker != null ? blocker.GetComponent<Collider>() : null, findings);
            info.Add($"PR01_Casa: barrido CapsuleCast tras desbloqueo (r={PrologueMetrics.GustavoRadius:F2}, H={PrologueMetrics.GustavoHeight:F2}) completo Spawn->PuertaExterior->Trigger_BoardBus_ExitPR01 (maxStepDelta={maxDelta:F3} m <= 0.185 m).");
        }

        public static void AuditScene2SeatedChecks(List<string> findings, List<string> info)
        {
            if (UnityEngine.Object.FindAnyObjectByType<PlayerMovement>() != null)
                findings.Add("PR02_Autobus: no debe existir PlayerMovement libre en secuencia sentada.");

            GameObject rig = GameObject.Find("Prologue_BusSeatRig");
            if (rig == null) return;

            PlayerLook look = rig.GetComponent<PlayerLook>();
            if (look == null)
            {
                findings.Add("PR02_Autobus: falta PlayerLook en Prologue_BusSeatRig.");
                return;
            }

            var so = new UnityEditor.SerializedObject(look);
            bool clampH = so.FindProperty("clampHorizontal")?.boolValue ?? false;
            float minYaw = so.FindProperty("minHorizontalAngle")?.floatValue ?? 0f;
            float maxYaw = so.FindProperty("maxHorizontalAngle")?.floatValue ?? 0f;
            float minPitch = so.FindProperty("minVerticalAngle")?.floatValue ?? -90f;
            float maxPitch = so.FindProperty("maxVerticalAngle")?.floatValue ?? 90f;

            if (!clampH || minYaw >= -10f || maxYaw <= 10f)
                findings.Add($"PR02_Autobus: clamp horizontal inválido (clamp={clampH}, yaw=[{minYaw:F0},{maxYaw:F0}]).");
            info.Add($"PR02_Autobus: secuencia sentada sin movimiento libre; clamp yaw=[{minYaw:F0}°, {maxYaw:F0}°], pitch=[{minPitch:F0}°, {maxPitch:F0}°].");
        }

        public static void AuditScene3Reachability(List<string> findings, List<string> info)
        {
            GameObject wreckGo = GameObject.Find("BusWreck_Root");
            if (wreckGo == null) return;
            Transform w = wreckGo.transform;

            var cc = UnityEngine.Object.FindAnyObjectByType<CharacterController>();
            float rad = cc != null ? cc.radius : PrologueMetrics.GustavoRadius;
            float skin = cc != null ? cc.skinWidth : PrologueMetrics.GustavoSkinWidth;
            float rEff = rad + skin;
            float hStandEff = (cc != null ? cc.height : PrologueMetrics.GustavoHeight) + 2f * skin;
            float hCrouchEff = PrologueMetrics.GustavoCrouchHeight + 2f * skin;
            float hCrawlEff = PrologueMetrics.GustavoCrawlHeight + 2f * skin;

            Vector3 pA = w.TransformPoint(PrologueMetrics.LocalPuntoA);
            Vector3 pPreCrawl = w.TransformPoint(new Vector3(0f, PrologueMetrics.BusFloorY, -0.55f));
            Vector3 pPostCrawl = w.TransformPoint(new Vector3(0f, PrologueMetrics.BusFloorY, 1.00f));
            Vector3 pPreObs2 = w.TransformPoint(new Vector3(0f, PrologueMetrics.BusFloorY, 2.05f));
            Vector3 pAisleEnd = w.TransformPoint(new Vector3(0f, PrologueMetrics.BusFloorY, 3.55f));
            Vector3 pCabin = w.TransformPoint(new Vector3(0.15f, PrologueMetrics.BusFloorY, 4.45f));
            Vector3 pRamp = w.TransformPoint(new Vector3(0.15f, 0.90f, 5.45f));
            Vector3 pB = w.TransformPoint(PrologueMetrics.LocalPuntoB);
            Vector3 pMidExt = new Vector3(0.00f, 0.00f, 310.00f);
            Vector3 pC = new Vector3(PrologueMetrics.WorldTriggerCPos.x, 0.00f, PrologueMetrics.WorldTriggerCPos.z);

            float d1 = CheckRoute("PR03_Restos [A->PreGateo]", new[] { pA, pPreCrawl }, Vector3.up,
                rEff, hStandEff, 0.30f, 0.01f, null, findings);

            float dCrawl = CheckRoute("PR03_Restos [Hueco Gateo PhysX]", new[] { pPreCrawl, pPostCrawl }, Vector3.up,
                rEff, hCrawlEff, 0.30f, 0.01f, null, findings);

            // Confirmar que agachado normal (0.90 + 2*skin) SÍ topa con Overhead_Beam y exige gateo
            var crouchProbeFindings = new List<string>();
            CheckRoute("PR03_Restos [Check Crouch Bloqueado]", new[] { pPreCrawl, pPostCrawl }, Vector3.up,
                rEff, hCrouchEff, 0.30f, 0.01f, null, crouchProbeFindings);
            if (crouchProbeFindings.Count == 0)
                findings.Add("PR03_Restos: Overhead_Beam no bloquea postura agachada normal (0.90 m); debe exigir gateo (0.64 m).");

            float d3 = CheckRoute("PR03_Restos [PostGateo->PreObs2]", new[] { pPostCrawl, pPreObs2 }, Vector3.up,
                rEff, hStandEff, 0.30f, 0.01f, null, findings);

            GameObject obs2 = GameObject.Find("Obstacle2_PushableLuggage");
            Collider obs2Col = obs2 != null ? obs2.GetComponent<Collider>() : null;
            if (obs2 == null || obs2.GetComponent<ProloguePushableObstacle>() == null)
                findings.Add("PR03_Restos: Obstacle2_PushableLuggage sin componente ProloguePushableObstacle.");

            float d4 = CheckRoute("PR03_Restos [Obs2 apartado->Cabina]", new[] { pPreObs2, pAisleEnd, pCabin }, Vector3.up,
                rEff, hStandEff, 0.30f, 0.01f, obs2Col, findings);

            float d5 = CheckRoute("PR03_Restos [Rampa->B->C]", new[] { pCabin, pRamp, pB, pMidExt, pC }, Vector3.up,
                rEff, hStandEff, 0.30f, 0.04f, null, findings);

            float maxD = Mathf.Max(d1, Mathf.Max(dCrawl, Mathf.Max(d3, Mathf.Max(d4, d5))));
            info.Add($"PR03_Restos: CapsuleCast vertical PhysX (rEff={rEff:F3}m, crawlEff={hCrawlEff:F3}m, crouchBlocked={crouchProbeFindings.Count > 0}) Punto A -> gateo -> Obs2 -> rampa -> Punto B -> Punto C OK (maxDelta={maxD:F3} m <= 0.30 m).");
        }

        private static float CheckRoute(
            string routeLabel, Vector3[] waypoints, Vector3 upAxis,
            float radius, float height, float maxStepDelta, float liftClearance, Collider extraIgnoreCol, List<string> findings)
        {
            var disabledCols = new List<Collider>();
            float maxObservedDelta = 0f;

            try
            {
                var cc = UnityEngine.Object.FindAnyObjectByType<CharacterController>();
                if (cc != null && cc.enabled) { cc.enabled = false; disabledCols.Add(cc); }
                if (extraIgnoreCol != null && extraIgnoreCol.enabled) { extraIgnoreCol.enabled = false; disabledCols.Add(extraIgnoreCol); }
                Physics.SyncTransforms();

                for (int w = 0; w < waypoints.Length - 1; w++)
                {
                    Vector3 a = waypoints[w];
                    Vector3 b = waypoints[w + 1];
                    float segLen = Vector3.Distance(a, b);
                    int samples = Mathf.Max(2, Mathf.CeilToInt(segLen / 0.14f) + 1);
                    Vector3[] groundPts = new Vector3[samples];
                    string[] groundNames = new string[samples];

                    for (int s = 0; s < samples; s++)
                    {
                        Vector3 probe = Vector3.Lerp(a, b, s / (float)(samples - 1));
                        if (!Physics.Raycast(probe + upAxis * 0.70f, -upAxis, out RaycastHit gHit, 1.80f, ~0, QueryTriggerInteraction.Ignore))
                        {
                            findings.Add($"{routeLabel}: sin suelo en muestra {s} del tramo {w}->{w + 1} pos=({probe.x:F2},{probe.y:F2},{probe.z:F2}).");
                            groundPts[s] = probe;
                            groundNames[s] = "NONE";
                        }
                        else
                        {
                            groundPts[s] = gHit.point;
                            groundNames[s] = gHit.collider.name;
                        }

                        if (s > 0 && groundNames[s] != "NONE" && groundNames[s - 1] != "NONE")
                        {
                            float stepDelta = Mathf.Abs(Vector3.Dot(groundPts[s] - groundPts[s - 1], upAxis));
                            if (stepDelta > maxObservedDelta) maxObservedDelta = stepDelta;
                            if (stepDelta > maxStepDelta)
                            {
                                findings.Add($"{routeLabel}: desnivel {stepDelta:F3}m (> {maxStepDelta:F2}m) entre '{groundNames[s - 1]}' y '{groundNames[s]}' en ({groundPts[s].x:F2},{groundPts[s].y:F2},{groundPts[s].z:F2}).");
                            }
                        }
                    }

                    for (int s = 0; s < samples - 1; s++)
                    {
                        Vector3 g0 = groundPts[s];
                        Vector3 g1 = groundPts[s + 1];
                        float h0 = Vector3.Dot(g0, upAxis);
                        float h1 = Vector3.Dot(g1, upAxis);
                        float baseElev = Mathf.Max(h0, h1) + liftClearance;
                        Vector3 lateral0 = g0 - upAxis * h0;
                        Vector3 sweepStartBase = lateral0 + upAxis * baseElev;
                        Vector3 dir = (g1 - upAxis * h1) - lateral0;
                        float dist = dir.magnitude;
                        if (dist < 0.002f) continue;
                        dir /= dist;

                        Vector3 p1 = sweepStartBase + upAxis * radius;
                        Vector3 p2 = sweepStartBase + upAxis * Mathf.Max(radius + 0.01f, height - radius);
                        if (Physics.CapsuleCast(p1, p2, radius, dir, out RaycastHit hit, dist, ~0, QueryTriggerInteraction.Ignore))
                        {
                            findings.Add($"{routeLabel}: colisión bloqueante en tramo {w}->{w + 1} con collider '{hit.collider.name}' pos=({hit.collider.transform.position.x:F2},{hit.collider.transform.position.y:F2},{hit.collider.transform.position.z:F2}) puntoHit=({hit.point.x:F2},{hit.point.y:F2},{hit.point.z:F2}).");
                            break;
                        }
                    }
                }
            }
            finally
            {
                for (int i = 0; i < disabledCols.Count; i++)
                {
                    if (disabledCols[i] != null) disabledCols[i].enabled = true;
                }
                Physics.SyncTransforms();
            }

            return maxObservedDelta;
        }
    }
}
#endif
