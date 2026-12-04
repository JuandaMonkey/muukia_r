#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using MUUKIA;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye el laberinto subterráneo completo de CH01_06_Pursuit:
    /// Zona 0 túnel de cimbra (Ref. 2), Zona 1 cruce de amigos + callejón oeste, Zona 2 sala de pilares
    /// y rejas con luminarias frías (Ref. 3), Zona 3 pasillo sinuoso + callejón este, Zona 4 galería final
    /// del danzante con ojos rojos, muros desplazables y puerta metálica entreabierta hacia umbral de criptas (Ref. 1).
    /// </summary>
    public static class PursuitLabyrinthBuilder
    {
        public struct LabyrinthRefs
        {
            public Transform EntryDancerRoot;
            public Transform FinalDancerRoot;
            public Light FinalDancerRedLight;
            public Transform[] ShiftWalls;
            public Vector3[] ShiftTargetOffsets;
            public Light[] CorridorFluorescents;
            public Renderer[] FluorescentEmissives;
            public Transform ExitDoorPivot;
            public GameObject ExitDoorInteractTarget;
            public Light CryptThresholdAmberLight;
            public AudioSource VoiceSourceKike;
            public AudioSource VoiceSourceCarlitos;
            public AudioSource VoiceSourceAlexito;
            public AudioSource VoiceSourceJuanda;
            public AudioSource VoiceSourceSofiMain;
            public AudioSource VoiceSourceSofiExit;
            public AudioSource VoiceSourceDeadEndWarp;
            public AudioSource DancerTenabarisSource;
            public GameObject TriggerFriendsVoice;
            public GameObject TriggerPillarHall;
            public GameObject TriggerSofiFirst;
            public GameObject TriggerDeadEndEast;
            public GameObject TriggerVoicesMorph;
            public GameObject TriggerFinalDancer;
            public GameObject TriggerNearExitDoor;
        }

        public static LabyrinthRefs BuildLabyrinth(Transform root, PursuitMeshAndMaterialKit.PursuitMatSet mats, PursuitVoiceCueSO data)
        {
            var refs = new LabyrinthRefs();
            var lights = new List<Light>();
            var tubes = new List<Renderer>();

            // Suelo y techo maestro continuo bajo tierra
            var floor = PursuitMeshAndMaterialKit.SpawnBox(root, "Sub_FloorMaster", "MESH_P_Floor",
                new Vector3(0f, -0.20f, 56f), Vector3.zero, new Vector3(36f, 0.40f, 126f), 0.01f, 2.5f, mats.FloorDamp, true, true, 0.65f);
            floor.AddComponent<SurfaceTag>().Configure(SurfaceType.Concrete);

            BuildZone0EntryTunnel(root, mats, lights, tubes);
            BuildZone1JunctionAndWestDeadEnd(root, mats, lights, tubes, out Transform shift1);
            BuildZone2PillarAndRebarHall(root, mats, lights, tubes, out Transform shift2, out Transform shift3);
            BuildZone3WindingAndEastDeadEnd(root, mats, lights, tubes, out Transform shift4);
            BuildZone4FinalGalleryAndCryptsThreshold(root, mats, lights, tubes, out refs.ExitDoorPivot, out refs.ExitDoorInteractTarget, out refs.CryptThresholdAmberLight);

            refs.ShiftWalls = new[] { shift1, shift2, shift3, shift4 };
            refs.ShiftTargetOffsets = new[]
            {
                new Vector3(0f, 0f, -6.5f),   // sella desvío oeste al volver al eje principal
                new Vector3(0f, 0f, -6.8f),   // reubica tabique en sala de pilares
                new Vector3(0f, 0f, 6.8f),    // alterna carril paralelo en sala de pilares
                new Vector3(2.95f, 0f, 0f)    // cierra retroceso en X=0.05 tras cruzar pasillo sinuoso
            };
            refs.CorridorFluorescents = lights.ToArray();
            refs.FluorescentEmissives = tubes.ToArray();

            // Silueta inicial del danzante en el túnel 0 (sin ojos rojos todavía)
            var dEntry = new GameObject("Pursuit_Dancer_EntrySilhouette");
            dEntry.transform.SetParent(root, false);
            dEntry.transform.localPosition = new Vector3(0f, 0.02f, 15.5f);
            PrologueBlockoutUtil.BuildYaquiDancerSilhouette(dEntry.transform, 2.15f, mats.DancerSilhouette, mats.DancerRedEye, false, false);
            refs.EntryDancerRoot = dEntry.transform;

            // Danzante final inmóvil con ojos rojos al fondo de la galería
            var dFinal = new GameObject("Pursuit_Dancer_FinalStare");
            dFinal.transform.SetParent(root, false);
            dFinal.transform.SetPositionAndRotation(new Vector3(3.5f, 0.02f, 104.2f), Quaternion.Euler(0f, 180f, 0f));
            PrologueBlockoutUtil.BuildYaquiDancerSilhouette(dFinal.transform, 2.25f, mats.DancerSilhouette, mats.DancerRedEye, true, false);
            var eyeGlow = new GameObject("Dancer_RedEyes_PointLight");
            eyeGlow.transform.SetParent(dFinal.transform, false);
            eyeGlow.transform.localPosition = new Vector3(0f, 1.82f, 0.35f);
            Light rl = eyeGlow.AddComponent<Light>();
            rl.type = LightType.Point; rl.color = new Color(1f, 0.09f, 0.06f); rl.intensity = 4.6f; rl.range = 8.5f; rl.shadows = LightShadows.None;
            refs.FinalDancerRedLight = rl;
            dFinal.SetActive(false);
            refs.FinalDancerRoot = dFinal.transform;

            // Fuentes de audio espacial 3D para las voces y tenábaris
            refs.VoiceSourceKike = MakeVoiceSource(root, "VO_Anchor_Kike", new Vector3(-6.8f, 1.6f, 24.5f), data != null && data.cues.Count > 0 ? data.cues[0].normalClip : null);
            refs.VoiceSourceCarlitos = MakeVoiceSource(root, "VO_Anchor_Carlitos", new Vector3(6.8f, 1.6f, 28.0f), data != null && data.cues.Count > 1 ? data.cues[1].normalClip : null);
            refs.VoiceSourceAlexito = MakeVoiceSource(root, "VO_Anchor_Alexito", new Vector3(-4.6f, 1.6f, 45.0f), data != null && data.cues.Count > 3 ? data.cues[3].normalClip : null);
            refs.VoiceSourceJuanda = MakeVoiceSource(root, "VO_Anchor_Juanda", new Vector3(4.6f, 1.6f, 53.0f), data != null && data.cues.Count > 4 ? data.cues[4].normalClip : null);
            refs.VoiceSourceSofiMain = MakeVoiceSource(root, "VO_Anchor_SofiMain", new Vector3(3.5f, 1.6f, 82.0f), data != null && data.cues.Count > 6 ? data.cues[6].normalClip : null);
            refs.VoiceSourceSofiExit = MakeVoiceSource(root, "VO_Anchor_SofiBeyondDoor", new Vector3(3.5f, 1.6f, 110.5f), data != null && data.cues.Count > 12 ? data.cues[12].normalClip : null);
            refs.VoiceSourceDeadEndWarp = MakeVoiceSource(root, "VO_Anchor_DeadEndWarp", new Vector3(9.8f, 1.6f, 72.0f), data != null && data.cues.Count > 4 ? data.cues[4].distortedClip : null);
            refs.DancerTenabarisSource = MakeVoiceSource(root, "SFX_Anchor_Tenabaris", new Vector3(3.5f, 1.2f, 103.5f), data != null ? data.tenabarisShk : null, 34f);

            // Triggers de secuencia (volúmenes BoxCollider isTrigger)
            var trigRoot = new GameObject("Pursuit_Triggers").transform;
            trigRoot.SetParent(root, false);
            refs.TriggerFriendsVoice = MakeTrigger(trigRoot, "Trigger_01_Friends", new Vector3(0f, 1.5f, 20.5f), new Vector3(4.5f, 3f, 2.2f));
            refs.TriggerPillarHall = MakeTrigger(trigRoot, "Trigger_02_PillarHall", new Vector3(0f, 1.6f, 38.5f), new Vector3(11.5f, 3.2f, 2.4f));
            refs.TriggerSofiFirst = MakeTrigger(trigRoot, "Trigger_03_SofiFirst", new Vector3(0f, 1.5f, 65.5f), new Vector3(3.2f, 3f, 2.2f));
            refs.TriggerDeadEndEast = MakeTrigger(trigRoot, "Trigger_04_DeadEndEast", new Vector3(8.5f, 1.5f, 72.0f), new Vector3(3.5f, 3f, 3.0f));
            refs.TriggerVoicesMorph = MakeTrigger(trigRoot, "Trigger_05_VoicesMorph", new Vector3(3.5f, 1.5f, 79.0f), new Vector3(3.5f, 3f, 2.4f));
            refs.TriggerFinalDancer = MakeTrigger(trigRoot, "Trigger_06_FinalDancer", new Vector3(3.5f, 1.6f, 89.0f), new Vector3(4.6f, 3.2f, 2.4f));
            refs.TriggerNearExitDoor = MakeTrigger(trigRoot, "Trigger_07_NearExitDoor", new Vector3(3.5f, 1.6f, 102.0f), new Vector3(4.6f, 3.2f, 2.6f));

            return refs;
        }

        private static void BuildZone0EntryTunnel(Transform root, PursuitMeshAndMaterialKit.PursuitMatSet mats, List<Light> lights, List<Renderer> tubes)
        {
            var z0 = new GameObject("Zone0_EntryTunnel").transform; z0.SetParent(root, false);
            PursuitMeshAndMaterialKit.SpawnBox(z0, "Z0_Wall_S", "MESH_P_Z0S", new Vector3(0f, 1.6f, -2.5f), Vector3.zero, new Vector3(3.4f, 3.2f, 0.5f), 0.02f, 1.6f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z0, "Z0_Wall_W", "MESH_P_Z0W", new Vector3(-1.45f, 1.6f, 7.75f), Vector3.zero, new Vector3(0.5f, 3.2f, 20.5f), 0.02f, 1.8f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z0, "Z0_Wall_E", "MESH_P_Z0E", new Vector3(1.45f, 1.6f, 7.75f), Vector3.zero, new Vector3(0.5f, 3.2f, 20.5f), 0.02f, 1.8f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z0, "Z0_Ceil", "MESH_P_Z0C", new Vector3(0f, 3.4f, 7.75f), Vector3.zero, new Vector3(3.4f, 0.4f, 21.0f), 0.015f, 1.8f, mats.CeilingSlab);

            for (float z = 1f; z <= 16f; z += 5f)
            {
                PursuitMeshAndMaterialKit.SpawnBox(z0, $"Z0_Beam_{z:F0}", "MESH_P_BeamS", new Vector3(0f, 3.06f, z), Vector3.zero, new Vector3(2.4f, 0.24f, 0.28f), 0.015f, 1.2f, mats.PillarConcrete, true, false);
            }
            // Tubería eléctrica y luminaria fría lejana al estilo Ref. 2
            PursuitMeshAndMaterialKit.SpawnBox(z0, "Z0_Conduit", "MESH_P_Conduit", new Vector3(-1.12f, 2.86f, 7.8f), Vector3.zero, new Vector3(0.08f, 0.08f, 20f), 0.008f, 1f, mats.RebarSteel, true, false);
            AddFluorescentFixture(z0, "Z0_Light_Far", new Vector3(0f, 3.10f, 16.5f), false, mats, lights, tubes, 2.2f, 12f, new Color(0.68f, 0.90f, 0.96f));
        }

        private static void BuildZone1JunctionAndWestDeadEnd(Transform root, PursuitMeshAndMaterialKit.PursuitMatSet mats,
            List<Light> lights, List<Renderer> tubes, out Transform shiftWall1)
        {
            var z1 = new GameObject("Zone1_Junction").transform; z1.SetParent(root, false);
            PursuitMeshAndMaterialKit.SpawnBox(z1, "Z1_South_W", "MESH_P_Z1SW", new Vector3(-6.25f, 1.8f, 18f), Vector3.zero, new Vector3(10.1f, 3.6f, 0.5f), 0.02f, 1.8f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z1, "Z1_South_E", "MESH_P_Z1SE", new Vector3(6.25f, 1.8f, 18f), Vector3.zero, new Vector3(10.1f, 3.6f, 0.5f), 0.02f, 1.8f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z1, "Z1_Wall_W", "MESH_P_Z1W", new Vector3(-11.0f, 1.8f, 27f), Vector3.zero, new Vector3(0.5f, 3.6f, 18.5f), 0.02f, 1.8f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z1, "Z1_Wall_E", "MESH_P_Z1E", new Vector3(11.0f, 1.8f, 27f), Vector3.zero, new Vector3(0.5f, 3.6f, 18.5f), 0.02f, 1.8f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z1, "Z1_North_W", "MESH_P_Z1NW", new Vector3(-8.55f, 1.8f, 36f), Vector3.zero, new Vector3(5.4f, 3.6f, 0.5f), 0.02f, 1.8f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z1, "Z1_North_E", "MESH_P_Z1NE", new Vector3(8.55f, 1.8f, 36f), Vector3.zero, new Vector3(5.4f, 3.6f, 0.5f), 0.02f, 1.8f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z1, "Z1_Ceil", "MESH_P_Z1C", new Vector3(0f, 3.8f, 27f), Vector3.zero, new Vector3(22.5f, 0.4f, 18.5f), 0.015f, 2.2f, mats.CeilingSlab);

            // Tabique de callejón sin salida oeste + rejas de varilla
            PursuitMeshAndMaterialKit.SpawnBox(z1, "Z1_DeadEnd_Div", "MESH_P_Z1Div", new Vector3(-6.4f, 1.8f, 28.5f), Vector3.zero, new Vector3(8.5f, 3.6f, 0.45f), 0.02f, 1.6f, mats.PillarConcrete);
            AddRebarGrille(z1, "Z1_West_RebarBlock", new Vector3(-9.4f, 0f, 23.2f), 90f, 4.4f, 3.5f, mats.RebarSteel);
            PursuitMeshAndMaterialKit.SpawnBox(z1, "Z1_Pillar_1", "MESH_P_Col", new Vector3(-2.6f, 1.8f, 24.5f), Vector3.zero, new Vector3(0.8f, 3.6f, 0.8f), 0.02f, 1.4f, mats.PillarConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z1, "Z1_Pillar_2", "MESH_P_Col", new Vector3(2.8f, 1.8f, 25.0f), Vector3.zero, new Vector3(0.8f, 3.6f, 0.8f), 0.02f, 1.4f, mats.PillarConcrete);

            // Muro dinámico 1 (inicialmente apartado, luego sella desvío tras el avance)
            shiftWall1 = PursuitMeshAndMaterialKit.SpawnBox(z1, "ShiftWall_01_Junction", "MESH_P_ShiftWall",
                new Vector3(-3.2f, 1.8f, 31.5f), Vector3.zero, new Vector3(0.45f, 3.6f, 3.4f), 0.02f, 1.6f, mats.FormworkConcrete, isStatic: false).transform;

            AddFluorescentFixture(z1, "Z1_Light_Mid", new Vector3(0f, 3.48f, 24.0f), true, mats, lights, tubes, 2.3f, 11f, new Color(0.74f, 0.89f, 0.94f));
            AddFluorescentFixture(z1, "Z1_Light_West", new Vector3(-7.2f, 3.48f, 23.2f), false, mats, lights, tubes, 1.6f, 9f, new Color(0.76f, 0.85f, 0.88f));
        }

        private static void BuildZone2PillarAndRebarHall(Transform root, PursuitMeshAndMaterialKit.PursuitMatSet mats,
            List<Light> lights, List<Renderer> tubes, out Transform shift2, out Transform shift3)
        {
            var z2 = new GameObject("Zone2_LiminalPillarHall").transform; z2.SetParent(root, false);
            PursuitMeshAndMaterialKit.SpawnBox(z2, "Z2_Wall_W", "MESH_P_Z2W", new Vector3(-6.35f, 2.0f, 50f), Vector3.zero, new Vector3(0.5f, 4.0f, 28.5f), 0.02f, 2.0f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z2, "Z2_Wall_E", "MESH_P_Z2E", new Vector3(6.35f, 2.0f, 50f), Vector3.zero, new Vector3(0.5f, 4.0f, 28.5f), 0.02f, 2.0f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z2, "Z2_Ceil", "MESH_P_Z2C", new Vector3(0f, 4.2f, 50f), Vector3.zero, new Vector3(13.2f, 0.4f, 28.5f), 0.015f, 2.2f, mats.CeilingSlab);

            // Columnata simétrica + trabes + rejas verticales de varilla idénticas a la Ref. 3
            float[] rowZ = { 40f, 47f, 54f, 61f };
            float[] colX = { -4.4f, -1.75f, 1.75f, 4.4f };
            for (int rz = 0; rz < rowZ.Length; rz++)
            {
                PursuitMeshAndMaterialKit.SpawnBox(z2, $"Z2_CrossBeam_{rz}", "MESH_P_BeamL", new Vector3(0f, 3.75f, rowZ[rz]), Vector3.zero,
                    new Vector3(12.2f, 0.5f, 0.55f), 0.02f, 1.6f, mats.PillarConcrete, true, false);

                for (int cx = 0; cx < colX.Length; cx++)
                {
                    PursuitMeshAndMaterialKit.SpawnBox(z2, $"Z2_Pillar_{rz}_{cx}", "MESH_P_HallCol", new Vector3(colX[cx], 2.0f, rowZ[rz]), Vector3.zero,
                        new Vector3(0.76f, 4.0f, 0.76f), 0.02f, 1.6f, mats.PillarConcrete);
                }

                AddFluorescentFixture(z2, $"Z2_Fluo_{rz}", new Vector3(0f, 3.85f, rowZ[rz] - 1.8f), true, mats, lights, tubes, 2.6f, 11.5f, new Color(0.74f, 0.91f, 0.96f));
            }

            // Barras verticales metálicas entre columnas (crean ritmo de sombras como Ref. 3)
            AddRebarGrille(z2, "Z2_Rebar_L1", new Vector3(-3.08f, 0f, 47f), 0f, 2.1f, 3.8f, mats.RebarSteel);
            AddRebarGrille(z2, "Z2_Rebar_R1", new Vector3(3.08f, 0f, 54f), 0f, 2.1f, 3.8f, mats.RebarSteel);

            // Dos tabiques móviles en pasillos laterales (nunca obstruyen eje central X=0)
            shift2 = PursuitMeshAndMaterialKit.SpawnBox(z2, "ShiftWall_02_HallWest", "MESH_P_ShiftHall",
                new Vector3(-3.08f, 1.9f, 50.5f), Vector3.zero, new Vector3(2.3f, 3.8f, 0.42f), 0.02f, 1.5f, mats.PillarConcrete, isStatic: false).transform;
            shift3 = PursuitMeshAndMaterialKit.SpawnBox(z2, "ShiftWall_03_HallEast", "MESH_P_ShiftHall",
                new Vector3(3.08f, 1.9f, 43.5f), Vector3.zero, new Vector3(2.3f, 3.8f, 0.42f), 0.02f, 1.5f, mats.PillarConcrete, isStatic: false).transform;
        }

        private static void BuildZone3WindingAndEastDeadEnd(Transform root, PursuitMeshAndMaterialKit.PursuitMatSet mats,
            List<Light> lights, List<Renderer> tubes, out Transform shift4)
        {
            var z3 = new GameObject("Zone3_WindingCorridors").transform; z3.SetParent(root, false);
            PursuitMeshAndMaterialKit.SpawnBox(z3, "Z3_EntryGate_W", "MESH_P_Z3GW", new Vector3(-3.95f, 1.8f, 64f), Vector3.zero, new Vector3(5.3f, 3.6f, 0.5f), 0.02f, 1.8f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z3, "Z3_EntryGate_E", "MESH_P_Z3GE", new Vector3(3.95f, 1.8f, 64f), Vector3.zero, new Vector3(5.3f, 3.6f, 0.5f), 0.02f, 1.8f, mats.FormworkConcrete);

            // Tramo norte X=0 (Z=64..74), giro este hacia X=+3.5 (Z=70.35..74) + callejón sin salida a X=+11
            PursuitMeshAndMaterialKit.SpawnBox(z3, "Z3_Niche_W", "MESH_P_Z3W", new Vector3(-1.55f, 1.6f, 69f), Vector3.zero, new Vector3(0.5f, 3.2f, 10.5f), 0.02f, 1.6f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z3, "Z3_Corner_NW", "MESH_P_Z3CNW", new Vector3(0.22f, 1.6f, 74.0f), Vector3.zero, new Vector3(4.06f, 3.2f, 0.5f), 0.02f, 1.6f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z3, "Z3_InnerSplit_E", "MESH_P_Z3SE", new Vector3(1.65f, 1.6f, 67.2f), Vector3.zero, new Vector3(0.5f, 3.2f, 6.4f), 0.02f, 1.6f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z3, "Z3_SouthEastCorridor", "MESH_P_Z3SEC", new Vector3(6.2f, 1.6f, 70.1f), Vector3.zero, new Vector3(9.6f, 3.2f, 0.5f), 0.02f, 1.6f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z3, "Z3_DeadEnd_Bulkhead", "MESH_P_Z3Dead", new Vector3(11.0f, 1.6f, 72.2f), Vector3.zero, new Vector3(0.5f, 3.2f, 4.8f), 0.02f, 1.6f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z3, "Z3_DeadEnd_North", "MESH_P_Z3DEN", new Vector3(8.1f, 1.6f, 74.2f), Vector3.zero, new Vector3(6.4f, 3.2f, 0.5f), 0.02f, 1.6f, mats.FormworkConcrete);
            AddRebarGrille(z3, "Z3_DeadEnd_Rebar", new Vector3(10.3f, 0f, 72.0f), 90f, 3.2f, 3.1f, mats.RebarSteel);

            // Tramo principal norte X=+3.5 (Z=74..86)
            PursuitMeshAndMaterialKit.SpawnBox(z3, "Z3_ExitCor_W", "MESH_P_Z3EW", new Vector3(2.0f, 1.6f, 80f), Vector3.zero, new Vector3(0.5f, 3.2f, 12.2f), 0.02f, 1.6f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z3, "Z3_ExitCor_E", "MESH_P_Z3EE", new Vector3(5.0f, 1.6f, 80f), Vector3.zero, new Vector3(0.5f, 3.2f, 12.2f), 0.02f, 1.6f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z3, "Z3_CeilMaster", "MESH_P_Z3C", new Vector3(4.5f, 3.4f, 75f), Vector3.zero, new Vector3(14f, 0.4f, 23f), 0.015f, 2.0f, mats.CeilingSlab);

            shift4 = PursuitMeshAndMaterialKit.SpawnBox(z3, "ShiftWall_04_RearSeal", "MESH_P_ShiftSeal",
                new Vector3(-2.90f, 1.6f, 67.5f), Vector3.zero, new Vector3(2.4f, 3.2f, 0.42f), 0.02f, 1.4f, mats.PillarConcrete, isStatic: false).transform;

            AddFluorescentFixture(z3, "Z3_Light_Turn", new Vector3(3.5f, 3.10f, 72.2f), false, mats, lights, tubes, 2.1f, 10f, new Color(0.70f, 0.88f, 0.94f));
            AddFluorescentFixture(z3, "Z3_Light_DeadEnd", new Vector3(9.2f, 3.10f, 72.2f), false, mats, lights, tubes, 1.7f, 8f, new Color(0.75f, 0.86f, 0.82f));
            AddFluorescentFixture(z3, "Z3_Light_CorEnd", new Vector3(3.5f, 3.10f, 81.5f), false, mats, lights, tubes, 1.9f, 9f, new Color(0.72f, 0.88f, 0.94f));
        }

        private static void BuildZone4FinalGalleryAndCryptsThreshold(Transform root, PursuitMeshAndMaterialKit.PursuitMatSet mats,
            List<Light> lights, List<Renderer> tubes, out Transform exitDoorPivot, out GameObject interactTarget, out Light cryptAmber)
        {
            var z4 = new GameObject("Zone4_FinalGallery_CryptThreshold").transform; z4.SetParent(root, false);
            PursuitMeshAndMaterialKit.SpawnBox(z4, "Z4_Entry_W", "MESH_P_Z4EW", new Vector3(1.65f, 1.9f, 86f), Vector3.zero, new Vector3(1.1f, 3.8f, 0.5f), 0.02f, 1.4f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z4, "Z4_Entry_E", "MESH_P_Z4EE", new Vector3(5.35f, 1.9f, 86f), Vector3.zero, new Vector3(1.1f, 3.8f, 0.5f), 0.02f, 1.4f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z4, "Z4_Wall_W", "MESH_P_Z4W", new Vector3(1.15f, 1.9f, 97f), Vector3.zero, new Vector3(0.5f, 3.8f, 22.4f), 0.02f, 1.8f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z4, "Z4_Wall_E", "MESH_P_Z4E", new Vector3(5.85f, 1.9f, 97f), Vector3.zero, new Vector3(0.5f, 3.8f, 22.4f), 0.02f, 1.8f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z4, "Z4_Ceil", "MESH_P_Z4C", new Vector3(3.5f, 4.0f, 97f), Vector3.zero, new Vector3(5.4f, 0.4f, 22.8f), 0.015f, 1.8f, mats.CeilingSlab);

            foreach (float gz in new[] { 90f, 97f, 104f })
            {
                PursuitMeshAndMaterialKit.SpawnBox(z4, $"Z4_Rib_{gz:F0}", "MESH_P_Z4Rib", new Vector3(3.5f, 3.65f, gz), Vector3.zero, new Vector3(4.2f, 0.34f, 0.36f), 0.02f, 1.4f, mats.PillarConcrete, true, false);
                AddFluorescentFixture(z4, $"Z4_Fluo_{gz:F0}", new Vector3(3.5f, 3.68f, gz - 2.2f), true, mats, lights, tubes, 2.4f, 10.5f, new Color(0.74f, 0.90f, 0.95f));
            }

            // Marco metálico al fondo (Z=108) con hueco de puerta 1.35 m x 2.35 m
            PursuitMeshAndMaterialKit.SpawnBox(z4, "Z4_DoorWall_W", "MESH_P_Z4DWW", new Vector3(2.0f, 1.9f, 108f), Vector3.zero, new Vector3(1.65f, 3.8f, 0.45f), 0.02f, 1.4f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z4, "Z4_DoorWall_E", "MESH_P_Z4DWE", new Vector3(5.0f, 1.9f, 108f), Vector3.zero, new Vector3(1.65f, 3.8f, 0.45f), 0.02f, 1.4f, mats.FormworkConcrete);
            PursuitMeshAndMaterialKit.SpawnBox(z4, "Z4_DoorHeader", "MESH_P_Z4DWH", new Vector3(3.5f, 3.1f, 108f), Vector3.zero, new Vector3(1.5f, 1.4f, 0.45f), 0.02f, 1.4f, mats.FormworkConcrete);

            // Hoja de puerta metálica pivotada (cerrada al inicio o ligeramente entreabierta luego del apagón)
            var pivot = new GameObject("Pursuit_ExitMetalDoorPivot");
            pivot.transform.SetParent(z4, false);
            pivot.transform.localPosition = new Vector3(2.82f, 0f, 108f);
            exitDoorPivot = pivot.transform;

            GameObject doorLeaf = PursuitMeshAndMaterialKit.SpawnBox(pivot.transform, "Pursuit_ExitMetalDoorLeaf", "MESH_P_MetalDoor",
                new Vector3(0.68f, 1.18f, 0f), Vector3.zero, new Vector3(1.36f, 2.36f, 0.08f), 0.015f, 1.2f, mats.MetalDoor, isStatic: false);
            PursuitMeshAndMaterialKit.SpawnBox(pivot.transform, "Pursuit_ExitDoorHandle", "MESH_P_DoorHandle",
                new Vector3(1.22f, 1.05f, -0.07f), Vector3.zero, new Vector3(0.05f, 0.22f, 0.09f), 0.008f, 1f, mats.RebarSteel, false, false);
            interactTarget = doorLeaf;

            // Cámara oculta del umbral de Criptas (Z=108.5..115) con arcos de piedra y brasero ámbar (Ref. 1!)
            PursuitMeshAndMaterialKit.SpawnBox(z4, "Crypt_Wall_W", "MESH_P_CrW", new Vector3(1.1f, 1.9f, 111.8f), Vector3.zero, new Vector3(0.5f, 3.8f, 7.6f), 0.03f, 1.8f, mats.CryptStone);
            PursuitMeshAndMaterialKit.SpawnBox(z4, "Crypt_Wall_E", "MESH_P_CrE", new Vector3(5.9f, 1.9f, 111.8f), Vector3.zero, new Vector3(0.5f, 3.8f, 7.6f), 0.03f, 1.8f, mats.CryptStone);
            PursuitMeshAndMaterialKit.SpawnBox(z4, "Crypt_Back", "MESH_P_CrB", new Vector3(3.5f, 1.9f, 115.6f), Vector3.zero, new Vector3(5.4f, 3.8f, 0.5f), 0.03f, 1.8f, mats.CryptStone);
            PursuitMeshAndMaterialKit.SpawnBox(z4, "Crypt_Ceil", "MESH_P_CrC", new Vector3(3.5f, 3.9f, 111.8f), Vector3.zero, new Vector3(5.4f, 0.4f, 7.8f), 0.02f, 1.8f, mats.CryptStone);
            PursuitMeshAndMaterialKit.SpawnBox(z4, "Crypt_Arch_W", "MESH_P_CrP", new Vector3(1.65f, 1.6f, 111.0f), Vector3.zero, new Vector3(0.55f, 3.2f, 0.65f), 0.03f, 1.4f, mats.CryptStone, true, false);
            PursuitMeshAndMaterialKit.SpawnBox(z4, "Crypt_Arch_E", "MESH_P_CrP", new Vector3(5.35f, 1.6f, 111.0f), Vector3.zero, new Vector3(0.55f, 3.2f, 0.65f), 0.03f, 1.4f, mats.CryptStone, true, false);

            // Brasero estilizado de hierro y brillo ámbar cálido estilo Ref. 1 visible por la puerta entreabierta
            PursuitMeshAndMaterialKit.SpawnBox(z4, "Crypt_BrazierStand", "MESH_P_Braz", new Vector3(4.2f, 0.42f, 111.2f), Vector3.zero, new Vector3(0.45f, 0.84f, 0.45f), 0.02f, 1f, mats.RebarSteel, true, false);
            PursuitMeshAndMaterialKit.SpawnBox(z4, "Crypt_BrazierGlow", "MESH_P_BrazG", new Vector3(4.2f, 0.88f, 111.2f), Vector3.zero, new Vector3(0.28f, 0.14f, 0.28f), 0.02f, 1f, mats.AmberBrazierEmissive, false, false);
            var amberObj = new GameObject("Crypt_Threshold_AmberLight");
            amberObj.transform.SetParent(z4, false);
            amberObj.transform.localPosition = new Vector3(4.1f, 1.25f, 111.0f);
            cryptAmber = amberObj.AddComponent<Light>();
            cryptAmber.type = LightType.Point; cryptAmber.color = new Color(1.0f, 0.64f, 0.24f);
            cryptAmber.intensity = 7.8f; cryptAmber.range = 15f; cryptAmber.shadows = LightShadows.Soft;
            cryptAmber.enabled = false; // se enciende al abrir/entreabrir tras el apagón
        }

        private static void AddFluorescentFixture(Transform parent, string name, Vector3 pos, bool wide, PursuitMeshAndMaterialKit.PursuitMatSet mats,
            List<Light> lights, List<Renderer> tubes, float intensity, float range, Color lightCol)
        {
            var housing = PursuitMeshAndMaterialKit.SpawnBox(parent, name + "_Body", wide ? "MESH_P_FluoW" : "MESH_P_FluoS",
                pos, Vector3.zero, wide ? new Vector3(1.8f, 0.07f, 0.22f) : new Vector3(0.9f, 0.07f, 0.20f), 0.008f, 1f, mats.RebarSteel, true, false);
            var tube = PursuitMeshAndMaterialKit.SpawnBox(housing.transform, name + "_Tube", wide ? "MESH_P_TubeW" : "MESH_P_TubeS",
                new Vector3(0f, -0.04f, 0f), Vector3.zero, wide ? new Vector3(1.66f, 0.035f, 0.12f) : new Vector3(0.76f, 0.035f, 0.10f), 0.005f, 1f, mats.FluorescentEmissive, false, false);
            tubes.Add(tube.GetComponent<Renderer>());

            var lGo = new GameObject(name + "_PointLight");
            lGo.transform.SetParent(housing.transform, false);
            lGo.transform.localPosition = new Vector3(0f, -0.25f, 0f);
            Light l = lGo.AddComponent<Light>();
            l.type = LightType.Point; l.color = lightCol; l.intensity = intensity; l.range = range;
            l.shadows = LightShadows.None;
            lights.Add(l);
        }

        private static void AddRebarGrille(Transform parent, string name, Vector3 origin, float yawDeg, float width, float height, Material steelMat)
        {
            var g = new GameObject(name).transform; g.SetParent(parent, false);
            g.localPosition = origin; g.localEulerAngles = new Vector3(0f, yawDeg, 0f);
            int bars = Mathf.Max(3, Mathf.RoundToInt(width / 0.34f));
            for (int i = 0; i < bars; i++)
            {
                float bx = -width * 0.5f + (i + 0.5f) * (width / bars);
                PursuitMeshAndMaterialKit.SpawnBox(g, $"Bar_{i}", "MESH_P_RebarRod",
                    new Vector3(bx, height * 0.5f, 0f), Vector3.zero, new Vector3(0.045f, height, 0.045f), 0.006f, 1f, steelMat, true, false);
            }
            // Collider único limpio para toda la reja
            var col = g.gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, height * 0.5f, 0f);
            col.size = new Vector3(width, height, 0.14f);
        }

        private static AudioSource MakeVoiceSource(Transform parent, string name, Vector3 pos, AudioClip clip, float maxDist = 24f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false); go.transform.position = pos;
            var src = go.AddComponent<AudioSource>();
            src.clip = clip; src.playOnAwake = false; src.spatialBlend = 0.88f;
            src.rolloffMode = AudioRolloffMode.Linear; src.minDistance = 2.0f; src.maxDistance = maxDist;
            return src;
        }

        private static GameObject MakeTrigger(Transform parent, string name, Vector3 pos, Vector3 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false); go.transform.position = pos;
            var col = go.AddComponent<BoxCollider>(); col.isTrigger = true; col.size = size;
            var rb = go.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.useGravity = false;
            return go;
        }
    }
}
#endif
