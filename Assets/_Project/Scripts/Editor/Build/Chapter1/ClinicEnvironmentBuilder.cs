#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye el terreno 64×50 m, calle exterior sur (Z=-26) con tráfico distante, bardas 2.2 m con reja,
    /// caseta de vigilancia, 22 cajones de estacionamiento con 11 vehículos LOD, postes de luz, jardín sonorense
    /// (palmeras, naranjos agrios, mezquites, bugambilia, nopales, piedra de río, riego, bancas, letrero ficticio),
    /// calcomanías de desgaste y reverberación de calor.
    /// </summary>
    public static class ClinicEnvironmentBuilder
    {
        public static ClinicAmbientAgents.TrafficCarEntry[] BuildEnvironment(
            Transform parent,
            ClinicMeshAndMaterialKit.ClinicMaterialSet mats,
            Material woodBark,
            Material desertRidge,
            out Transform[] heatHazeQuads)
        {
            var root = new GameObject("Clinic_Parking_And_Gardens").transform;
            root.SetParent(parent, false);

            // Terreno base 64 × 50 m (X=-32..+32, Z=-22..+30) + entorno lejano + cerros de Hermosillo
            var lotAsphalt = ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Parking_Asphalt_Floor", "MESH_Env_Asphalt",
                new Vector3(0f, -0.05f, 4.0f), Vector3.zero, new Vector3(64f, 0.10f, 52f), 0.01f, 3.0f, mats.Asphalt, true, true, 0.96f);
            lotAsphalt.AddComponent<SurfaceTag>().Configure(SurfaceType.Asphalt);

            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Horizon_DesertBase", "MESH_Env_Horizon",
                new Vector3(0f, -0.22f, 8f), Vector3.zero, new Vector3(190f, 0.12f, 190f), 0.02f, 12f, mats.PlanterSoil, true, false, 0.95f);

            // Calle exterior al sur (Z ≈ -26) y tráfico distante
            var southRoad = ClinicMeshAndMaterialKit.SpawnWorldBox(root, "SouthStreet_Asphalt", "MESH_Env_SouthRd",
                new Vector3(0f, -0.06f, -26.0f), Vector3.zero, new Vector3(160f, 0.10f, 8.2f), 0.01f, 3.0f, mats.Asphalt, true, true, 0.96f);
            southRoad.AddComponent<SurfaceTag>().Configure(SurfaceType.Asphalt);
            for (float rx = -50f; rx <= 50f; rx += 5.0f)
                ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"SouthStreet_Dash_{rx:F0}", "MESH_Env_RDash",
                    new Vector3(rx, 0.004f, -26.0f), Vector3.zero, new Vector3(2.2f, 0.008f, 0.16f), 0.002f, 1f, mats.AsphaltStripe, true, false, 0.95f);

            // Siluetas de cerros y edificios vecinos sin marcas para encuadre sin vacío
            SpawnHorizonAndNeighbors(root, mats, desertRidge);

            // Bardas perimetrales de 2.2 m con rejas metálicas y caseta de vigilancia cordial en acceso vehicular (X=-10.5..-4.5)
            BuildPerimeterFencesAndGuardBooth(root, mats);

            // Banqueta de 1.80+ m frente a la clínica con guía podotáctil + paso peatonal con rampa de guarnición rasante
            BuildSidewalkAndCrosswalk(root, mats);

            // 22 cajones (2.5 × 5.0 m), carriles 6.0 m, topes, cajón accesible, postes 6.0 m y 11 vehículos genéricos LOD
            BuildParkingStallsAndVehicles(root, mats);

            // Jardín frente a la clínica (jardineras, piedra de río, riego, palmeras, naranjos, mezquites, bugambilia, nopales, bancas, letrero)
            BuildFrontGardenAndProps(root, mats, woodBark);

            // Manchas secas, suciedad en zócalos y quads de reverberación de calor sobre el asfalto
            heatHazeQuads = BuildWearDecalsAndHeatHaze(root, mats);

            // 4 autos en bucle sobre calle sur Z=-24.3 / -27.7
            return SpawnDistantTraffic(root, mats);
        }

        private static void BuildSidewalkAndCrosswalk(Transform root, ClinicMeshAndMaterialKit.ClinicMaterialSet mats)
        {
            // Banqueta principal (Z=8.0..14.4, top Y=0.08 m) con rebaje suave en paso peatonal X=-1.8..+1.8
            var swW = ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Sidewalk_Main_W", "MESH_Env_SW_W",
                new Vector3(-13.9f, 0.04f, 11.2f), Vector3.zero, new Vector3(24.2f, 0.08f, 6.4f), 0.015f, 1.5f, mats.ConcreteSidewalk, true, true, 0.92f);
            swW.AddComponent<SurfaceTag>().Configure(SurfaceType.Concrete);
            var swE = ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Sidewalk_Main_E", "MESH_Env_SW_E",
                new Vector3(13.9f, 0.04f, 11.2f), Vector3.zero, new Vector3(24.2f, 0.08f, 6.4f), 0.015f, 1.5f, mats.ConcreteSidewalk, true, true, 0.92f);
            swE.AddComponent<SurfaceTag>().Configure(SurfaceType.Concrete);
            var swCenter = ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Sidewalk_CenterWalk", "MESH_Env_SW_C",
                new Vector3(0f, 0.04f, 11.2f), Vector3.zero, new Vector3(3.6f, 0.08f, 6.4f), 0.015f, 1.5f, mats.ConcreteSidewalk, true, true, 0.92f);
            swCenter.AddComponent<SurfaceTag>().Configure(SurfaceType.Concrete);

            // Rampa de transición suave en banqueta (deltaY=0.08 m sobre 0.8 m -> <10% pendiente sin tropiezo)
            var curbRamp = ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Sidewalk_CrosswalkApron", "MESH_Env_CWApron",
                new Vector3(0f, 0.03f, 7.65f), new Vector3(-5.5f, 0f, 0f), new Vector3(3.6f, 0.06f, 0.85f), 0.01f, 1f, mats.ConcreteSidewalk, true, true, 0.90f);
            curbRamp.AddComponent<SurfaceTag>().Configure(SurfaceType.Concrete);

            // Guía podotáctil continua desde paso peatonal hacia rampa y escalones
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "TactileGuide_Main", "MESH_Env_TactM",
                new Vector3(-4.2f, 0.083f, 10.6f), Vector3.zero, new Vector3(11.6f, 0.012f, 0.48f), 0.004f, 0.5f, mats.ConcreteTactile, true, false, 0.95f);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "TactileGuide_North", "MESH_Env_TactN",
                new Vector3(0f, 0.083f, 12.2f), Vector3.zero, new Vector3(0.48f, 0.012f, 3.6f), 0.004f, 0.5f, mats.ConcreteTactile, true, false, 0.95f);

            // Paso peatonal cebrado sobre carril norte (Z=4.0..7.2)
            for (int c = -2; c <= 2; c++)
            {
                ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"Crosswalk_Bar_{c + 2}", "MESH_Env_CWBar",
                    new Vector3(c * 0.68f, 0.005f, 5.6f), Vector3.zero, new Vector3(0.36f, 0.01f, 3.0f), 0.002f, 1f, mats.AsphaltStripe, true, false, 0.94f);
            }
        }

        private static void BuildParkingStallsAndVehicles(Transform root, ClinicMeshAndMaterialKit.ClinicMaterialSet mats)
        {
            // Fila Sur (12 cajones a Z=-12.0, X en paso 3.2m excluyendo pasillo entrada sur): cajón central X=0 es de Gustavo
            float[] southXs = { -21.0f, -17.6f, -14.2f, -3.4f, 0f, 3.4f, 6.8f, 10.2f, 13.6f, 17.0f, 20.4f, 23.8f };
            // Fila Central Norte (10 cajones a Z=-0.2, divididos dejando corredor limpio X=-2.4..+2.4 para cruzar al paso peatonal)
            float[] midXs = { -21.0f, -17.6f, -14.2f, -10.8f, -7.4f, -4.0f, 4.0f, 7.4f, 10.8f, 14.2f };

            SpawnStallRow(root, "South", southXs, -12.0f, 1f, mats);
            SpawnStallRow(root, "Mid", midXs, -0.2f, -1f, mats);

            // Cajón accesible cerca del paso peatonal (X=-4.0, Z=-0.2)
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "AccessibleStall_Mark", "MESH_Env_AccSt",
                new Vector3(-4.0f, 0.006f, -0.2f), Vector3.zero, new Vector3(1.1f, 0.008f, 1.1f), 0.002f, 1f, mats.StaffScrubs, true, false, 0.95f);

            // Postes de alumbrado de 6.0 m
            foreach (Vector3 lp in new[] { new Vector3(-16f, 0f, -6f), new Vector3(16f, 0f, -6f), new Vector3(-16f, 0f, 7.8f), new Vector3(16f, 0f, 7.8f) })
            {
                ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"LightPole_{lp.x:F0}_{lp.z:F0}", "MESH_Env_LPole",
                    lp + new Vector3(0f, 3.0f, 0f), Vector3.zero, new Vector3(0.14f, 6.0f, 0.14f), 0.02f, 1f, mats.DoorFrameMetal, true, true);
                ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"LightHead_{lp.x:F0}_{lp.z:F0}", "MESH_Env_LHead",
                    lp + new Vector3(0f, 5.95f, 0f), Vector3.zero, new Vector3(0.55f, 0.10f, 0.28f), 0.01f, 1f, mats.HandrailSteel, true, false);
            }

            // 11 vehículos genéricos sin marcas (sedanes, pickup, SUV) fuera del pasillo central X=-2.4..+2.4
            (Vector3 p, float y, ClinicVehicleBuilder.ClinicVehicleType v, Material c)[] parked =
            {
                (new Vector3(-21.0f, 0.02f, -12.0f), 0f, ClinicVehicleBuilder.ClinicVehicleType.Sedan, mats.StuccoWarmWhite),
                (new Vector3(-14.2f, 0.02f, -12.0f), 180f, ClinicVehicleBuilder.ClinicVehicleType.PickupTruck, mats.PlinthDark),
                (new Vector3(6.8f, 0.02f, -12.0f), 0f, ClinicVehicleBuilder.ClinicVehicleType.Suv, mats.StaffScrubs),
                (new Vector3(13.6f, 0.02f, -12.0f), 0f, ClinicVehicleBuilder.ClinicVehicleType.Sedan, mats.ConcreteSidewalk),
                (new Vector3(20.4f, 0.02f, -12.0f), 180f, ClinicVehicleBuilder.ClinicVehicleType.PickupTruck, mats.WoodBench),
                (new Vector3(-21.0f, 0.02f, -0.2f), 180f, ClinicVehicleBuilder.ClinicVehicleType.Suv, mats.PlinthDark),
                (new Vector3(-14.2f, 0.02f, -0.2f), 180f, ClinicVehicleBuilder.ClinicVehicleType.Sedan, mats.StuccoOchre),
                (new Vector3(-7.4f, 0.02f, -0.2f), 180f, ClinicVehicleBuilder.ClinicVehicleType.PickupTruck, mats.RedAccent),
                (new Vector3(4.0f, 0.02f, -0.2f), 180f, ClinicVehicleBuilder.ClinicVehicleType.Sedan, mats.SecurityShirt),
                (new Vector3(10.8f, 0.02f, -0.2f), 180f, ClinicVehicleBuilder.ClinicVehicleType.Suv, mats.ConcreteSidewalk),
                (new Vector3(14.2f, 0.02f, -0.2f), 0f, ClinicVehicleBuilder.ClinicVehicleType.Sedan, mats.AmberAccent)
            };
            for (int i = 0; i < parked.Length; i++)
                ClinicVehicleBuilder.SpawnParkedVehicleWithLod(root, $"ParkedVeh_{i}", parked[i].v, parked[i].p, parked[i].y, parked[i].c, mats);

            // Basurero metálico, bicicletero y carrito de limpieza cerca del muro este de banqueta (fuera de ruta)
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Prop_TrashBin_E", "MESH_Env_Trash", new Vector3(4.8f, 0.48f, 13.4f), Vector3.zero, new Vector3(0.52f, 0.88f, 0.52f), 0.02f, 1f, mats.CanopyMetal, true, true);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Prop_BikeRack_Base", "MESH_Env_Bike", new Vector3(7.4f, 0.12f, 14.8f), Vector3.zero, new Vector3(1.8f, 0.06f, 0.58f), 0.01f, 1f, mats.DoorFrameMetal, true, true);
            for (int b = 0; b < 4; b++)
                ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"Prop_BikeArch_{b}", "MESH_Env_BArch", new Vector3(6.75f + b * 0.42f, 0.45f, 14.8f), Vector3.zero, new Vector3(0.05f, 0.62f, 0.48f), 0.01f, 1f, mats.HandrailSteel, true, false);

            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Prop_CleaningCart_Base", "MESH_Env_Cart", new Vector3(10.4f, 0.42f, 16.4f), new Vector3(0f, -14f, 0f), new Vector3(0.56f, 0.62f, 0.96f), 0.02f, 1f, mats.SecurityShirt, true, true);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Prop_CleaningCart_Handle", "MESH_Env_CartH", new Vector3(10.4f, 0.88f, 16.0f), new Vector3(0f, -14f, 0f), new Vector3(0.52f, 0.24f, 0.05f), 0.01f, 1f, mats.HandrailSteel, true, false);
        }

        private static void SpawnStallRow(Transform root, string tag, float[] xs, float zCenter, float stopSign, ClinicMeshAndMaterialKit.ClinicMaterialSet mats)
        {
            for (int i = 0; i < xs.Length; i++)
            {
                float x = xs[i];
                ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"Line_{tag}_{i}L", "MESH_Env_Line", new Vector3(x - 1.25f, 0.004f, zCenter), Vector3.zero, new Vector3(0.10f, 0.006f, 5.0f), 0.001f, 1f, mats.AsphaltStripe, true, false);
                ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"Line_{tag}_{i}R", "MESH_Env_Line", new Vector3(x + 1.25f, 0.004f, zCenter), Vector3.zero, new Vector3(0.10f, 0.006f, 5.0f), 0.001f, 1f, mats.AsphaltStripe, true, false);
                ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"Stop_{tag}_{i}", "MESH_Env_Stop", new Vector3(x, 0.06f, zCenter + stopSign * 2.0f), Vector3.zero, new Vector3(1.75f, 0.12f, 0.18f), 0.02f, 1f, mats.ConcreteCurb, true, false);
            }
        }

        private static void BuildFrontGardenAndProps(Transform root, ClinicMeshAndMaterialKit.ClinicMaterialSet mats, Material woodBark)
        {
            // Jardineras oeste y este (>= 1.2 m fuera de la ruta rampa/escalones) con piedra de río, loseta y riego por goteo
            (float cx, float sx, string tag)[] beds = { (-17.5f, 11.2f, "W"), (14.2f, 16.5f, "E") };
            for (int i = 0; i < beds.Length; i++)
            {
                float cx = beds[i].cx; float w = beds[i].sx; string t = beds[i].tag;
                ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"PlanterCurb_{t}", $"MESH_Env_PCurb{t}", new Vector3(cx, 0.22f, 15.8f), Vector3.zero, new Vector3(w, 0.36f, 3.2f), 0.02f, 1.5f, mats.ConcreteCurb, true, true);
                var gravel = ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"PlanterGravel_{t}", $"MESH_Env_PGrav{t}", new Vector3(cx, 0.38f, 15.8f), Vector3.zero, new Vector3(w - 0.36f, 0.08f, 2.84f), 0.01f, 1.5f, mats.RiverGravel, true, true);
                gravel.AddComponent<SurfaceTag>().Configure(SurfaceType.Gravel);
                ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"DripPipe_{t}", "MESH_Env_Drip", new Vector3(cx, 0.43f, 15.6f), Vector3.zero, new Vector3(w - 0.8f, 0.025f, 0.025f), 0.005f, 1f, mats.Asphalt, true, false);
                var tileWalk = ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"GardenTilePath_{t}", "MESH_Env_GPath", new Vector3(cx, 0.09f, 13.6f), Vector3.zero, new Vector3(w - 1.2f, 0.03f, 1.35f), 0.01f, 0.5f, mats.GardenTile, true, false);
                tileWalk.AddComponent<SurfaceTag>().Configure(SurfaceType.Tile);
            }

            // Bancas de concreto con asiento de madera
            foreach (float bx in new[] { -15.5f, 7.6f, 13.8f })
            {
                ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"Bench_Seat_{bx:F0}", "MESH_Env_BSeat", new Vector3(bx, 0.52f, 12.4f), Vector3.zero, new Vector3(1.85f, 0.09f, 0.52f), 0.015f, 1f, mats.WoodBench, true, true);
                ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"Bench_LegL_{bx:F0}", "MESH_Env_BLeg", new Vector3(bx - 0.72f, 0.28f, 12.4f), Vector3.zero, new Vector3(0.16f, 0.42f, 0.48f), 0.01f, 1f, mats.ConcreteCurb, true, false);
                ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"Bench_LegR_{bx:F0}", "MESH_Env_BLeg", new Vector3(bx + 0.72f, 0.28f, 12.4f), Vector3.zero, new Vector3(0.16f, 0.42f, 0.48f), 0.01f, 1f, mats.ConcreteCurb, true, false);
            }

            // Letrero informativo "Horario de citas" con datos ficticios (000-000-0000) junto a banqueta este
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "InfoSign_PostL", "MESH_Env_SPost", new Vector3(3.6f, 0.78f, 13.4f), Vector3.zero, new Vector3(0.07f, 1.45f, 0.07f), 0.01f, 1f, mats.CanopyMetal, true, true);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "InfoSign_PostR", "MESH_Env_SPost", new Vector3(4.9f, 0.78f, 13.4f), Vector3.zero, new Vector3(0.07f, 1.45f, 0.07f), 0.01f, 1f, mats.CanopyMetal, true, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "InfoSign_Board", "MESH_Env_SBrd", new Vector3(4.25f, 1.25f, 13.4f), Vector3.zero, new Vector3(1.36f, 0.72f, 0.06f), 0.015f, 1f, mats.SignSchedule, true, false);
            ClinicBuildingBuilder.AddWorldLabel(root, "Txt_ScheduleBoard", new Vector3(4.25f, 1.25f, 13.36f), "HORARIO DE CITAS\nLun–Sáb 08:00–17:00\nTel. 000-000-0000", 0.65f, new Color(0.16f, 0.14f, 0.12f), false);

            // Árboles de sombra (naranjos agrios, mezquites, palmeras) + bugambilia + nopales
            SpawnSonoraTree(root, "Palm_W1", new Vector3(-20.5f, 0.40f, 15.8f), 6.8f, true, mats, woodBark);
            SpawnSonoraTree(root, "Palm_E1", new Vector3(19.5f, 0.40f, 15.8f), 7.4f, true, mats, woodBark);
            SpawnSonoraTree(root, "Orange_W1", new Vector3(-14.2f, 0.40f, 15.6f), 3.6f, false, mats, woodBark, withOranges: true);
            SpawnSonoraTree(root, "Orange_E1", new Vector3(9.2f, 0.40f, 15.6f), 3.8f, false, mats, woodBark, withOranges: true);
            SpawnSonoraTree(root, "Mesquite_E2", new Vector3(15.2f, 0.40f, 15.9f), 4.2f, false, mats, woodBark, withOranges: false);
            SpawnSonoraTree(root, "Mesquite_SW", new Vector3(-25.5f, 0.0f, -15.5f), 4.4f, false, mats, woodBark, withOranges: false);
            SpawnSonoraTree(root, "Palm_SE", new Vector3(25.5f, 0.0f, -15.5f), 6.5f, true, mats, woodBark);

            foreach (Vector3 bp in new[] { new Vector3(-17.4f, 0.55f, 15.6f), new Vector3(11.8f, 0.55f, 15.6f), new Vector3(17.6f, 0.55f, 15.8f) })
            {
                var bush = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                bush.name = $"Bougainvillea_{bp.x:F0}";
                bush.transform.SetParent(root, false);
                bush.transform.localPosition = bp;
                bush.transform.localScale = new Vector3(1.35f, 0.85f, 1.15f);
                Object.DestroyImmediate(bush.GetComponent<Collider>());
                bush.GetComponent<Renderer>().sharedMaterial = mats.Bougainvillea;
            }
            foreach (Vector3 np in new[] { new Vector3(-12.6f, 0.42f, 16.1f), new Vector3(7.2f, 0.42f, 16.0f), new Vector3(-22.5f, 0.42f, 15.2f) })
            {
                for (int pad = 0; pad < 3; pad++)
                    ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"NopalPad_{np.x:F0}_{pad}", "MESH_Env_Nopal",
                        np + new Vector3((pad - 1) * 0.22f, 0.26f + (pad % 2) * 0.28f, 0f), new Vector3(0f, pad * 35f, (pad - 1) * 14f),
                        new Vector3(0.24f, 0.34f, 0.07f), 0.03f, 1f, mats.CactusGreen, true, false);
            }
        }

        private static void SpawnSonoraTree(Transform root, string name, Vector3 pos, float height, bool isPalm, ClinicMeshAndMaterialKit.ClinicMaterialSet mats, Material bark, bool withOranges = false)
        {
            var tree = new GameObject(name);
            tree.transform.SetParent(root, false);
            tree.transform.localPosition = pos;
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk"; trunk.transform.SetParent(tree.transform, false);
            trunk.transform.localPosition = new Vector3(0f, height * 0.42f, 0f);
            trunk.transform.localScale = isPalm ? new Vector3(0.32f, height * 0.44f, 0.32f) : new Vector3(0.28f, height * 0.28f, 0.28f);
            Object.DestroyImmediate(trunk.GetComponent<Collider>());
            trunk.GetComponent<Renderer>().sharedMaterial = bark;

            var rends = new List<Renderer> { trunk.GetComponent<Renderer>() };
            if (isPalm)
            {
                for (int f = 0; f < 6; f++)
                {
                    var frond = ClinicMeshAndMaterialKit.SpawnWorldBox(tree.transform, $"Frond_{f}", "MESH_Env_Frond",
                        new Vector3(0f, height * 0.84f, 0f), new Vector3(22f, f * 60f, 0f), new Vector3(0.42f, 0.06f, 2.25f), 0.02f, 1f, mats.OrangeFoliage, true, false);
                    rends.Add(frond.GetComponent<Renderer>());
                }
            }
            else
            {
                var canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                canopy.name = "Canopy"; canopy.transform.SetParent(tree.transform, false);
                canopy.transform.localPosition = new Vector3(0f, height * 0.68f, 0f);
                canopy.transform.localScale = new Vector3(2.8f, 1.95f, 2.6f);
                Object.DestroyImmediate(canopy.GetComponent<Collider>());
                canopy.GetComponent<Renderer>().sharedMaterial = mats.OrangeFoliage;
                rends.Add(canopy.GetComponent<Renderer>());
                if (withOranges)
                {
                    for (int o = 0; o < 5; o++)
                    {
                        var org = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        org.name = "Fruit_" + o; org.transform.SetParent(canopy.transform, false);
                        float ang = o * 1.25f;
                        org.transform.localPosition = new Vector3(Mathf.Cos(ang) * 0.42f, -0.18f + (o % 2) * 0.22f, Mathf.Sin(ang) * 0.42f);
                        org.transform.localScale = Vector3.one * 0.08f;
                        Object.DestroyImmediate(org.GetComponent<Collider>());
                        org.GetComponent<Renderer>().sharedMaterial = mats.AmberAccent;
                        rends.Add(org.GetComponent<Renderer>());
                    }
                }
            }
            var lod = tree.AddComponent<LODGroup>();
            lod.SetLODs(new[] { new LOD(0.04f, rends.ToArray()) });
            lod.RecalculateBounds();
        }

        private static void BuildPerimeterFencesAndGuardBooth(Transform root, ClinicMeshAndMaterialKit.ClinicMaterialSet mats)
        {
            // Bardas W, E, N (2.2 m) y barda frontal sur con abertura vehicular X=-10.5..-4.5 + reja
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Fence_West", "MESH_Env_FWall", new Vector3(-31.8f, 1.1f, 4.0f), Vector3.zero, new Vector3(0.32f, 2.2f, 52f), 0.02f, 2f, mats.StuccoOchre);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Fence_East", "MESH_Env_FWall", new Vector3(31.8f, 1.1f, 4.0f), Vector3.zero, new Vector3(0.32f, 2.2f, 52f), 0.02f, 2f, mats.StuccoOchre);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Fence_North", "MESH_Env_FWallN", new Vector3(0f, 1.1f, 30.2f), Vector3.zero, new Vector3(64f, 2.2f, 0.32f), 0.02f, 2f, mats.StuccoOchre);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Fence_South_W", "MESH_Env_FWallSW", new Vector3(-21.2f, 0.65f, -21.5f), Vector3.zero, new Vector3(21.4f, 1.3f, 0.32f), 0.02f, 2f, mats.StuccoOchre);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Fence_South_E", "MESH_Env_FWallSE", new Vector3(13.8f, 0.65f, -21.5f), Vector3.zero, new Vector3(36.4f, 1.3f, 0.32f), 0.02f, 2f, mats.StuccoOchre);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Fence_GrilleBar_SW", "MESH_Env_FBarW", new Vector3(-21.2f, 1.95f, -21.5f), Vector3.zero, new Vector3(21.4f, 0.08f, 0.08f), 0.01f, 1f, mats.CanopyMetal, true, true);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Fence_GrilleBar_SE", "MESH_Env_FBarE", new Vector3(13.8f, 1.95f, -21.5f), Vector3.zero, new Vector3(36.4f, 0.08f, 0.08f), 0.01f, 1f, mats.CanopyMetal, true, true);

            // Caseta de vigilancia cordial en acceso sur
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "GuardBooth_Body", "MESH_Env_Booth", new Vector3(-3.8f, 1.25f, -20.2f), Vector3.zero, new Vector3(1.8f, 2.5f, 1.8f), 0.03f, 1.2f, mats.StuccoWarmWhite);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "GuardBooth_Roof", "MESH_Env_BoothR", new Vector3(-3.8f, 2.58f, -20.2f), Vector3.zero, new Vector3(2.2f, 0.16f, 2.2f), 0.02f, 1f, mats.CanopyMetal, true, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "GuardBooth_Win", "MESH_Env_BoothW", new Vector3(-3.8f, 1.62f, -19.28f), Vector3.zero, new Vector3(1.1f, 0.72f, 0.04f), 0.01f, 1f, mats.GlassLobbyWindow, true, false);
        }

        private static void SpawnHorizonAndNeighbors(Transform root, ClinicMeshAndMaterialKit.ClinicMaterialSet mats, Material desertRidge)
        {
            foreach (Vector3 p in new[] { new Vector3(-42f, 5.5f, 8f), new Vector3(44f, 4.8f, 12f), new Vector3(-38f, 4.2f, -38f), new Vector3(34f, 5.0f, -38f) })
                ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"NeighborBldg_{p.x:F0}", "MESH_Env_Neigh", p, Vector3.zero, new Vector3(16f, p.y * 2f, 18f), 0.05f, 3f, mats.StuccoOchre, true, false, 0.9f);
            foreach (Vector3 r in new[] { new Vector3(-55f, 8f, 75f), new Vector3(20f, 12f, 92f), new Vector3(72f, 9f, 68f) })
                ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"HermosilloHill_{r.x:F0}", "MESH_Env_Hill", r, new Vector3(0f, r.x * 0.4f, 0f), new Vector3(85f, r.y * 2f, 32f), 0.5f, 10f, desertRidge, true, false, 0.95f);
        }

        private static Transform[] BuildWearDecalsAndHeatHaze(Transform root, ClinicMeshAndMaterialKit.ClinicMaterialSet mats)
        {
            foreach (Vector3 d in new[] { new Vector3(0f, 0.01f, -12.0f), new Vector3(6.8f, 0.01f, -12.0f), new Vector3(-7.4f, 0.01f, -0.2f), new Vector3(0f, 0.01f, 5.2f) })
                ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"Decal_Wear_{d.x:F0}_{d.z:F0}", "MESH_Env_Decal", d, Vector3.zero, new Vector3(1.8f, 0.005f, 2.6f), 0.001f, 1f, mats.StainDecal, true, false, 1f);

            var hazes = new List<Transform>();
            foreach (Vector3 hz in new[] { new Vector3(0f, 0.65f, -4.5f), new Vector3(-11f, 0.65f, -16.5f), new Vector3(12f, 0.65f, -14.0f) })
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                q.name = $"FX_HeatHaze_{hazes.Count}";
                q.transform.SetParent(root, false);
                q.transform.localPosition = hz;
                q.transform.localScale = new Vector3(9f, 1.2f, 1f);
                Object.DestroyImmediate(q.GetComponent<Collider>());
                q.GetComponent<Renderer>().sharedMaterial = mats.HeatHaze;
                hazes.Add(q.transform);
            }
            return hazes.ToArray();
        }

        private static ClinicAmbientAgents.TrafficCarEntry[] SpawnDistantTraffic(Transform root, ClinicMeshAndMaterialKit.ClinicMaterialSet mats)
        {
            var cars = new ClinicAmbientAgents.TrafficCarEntry[4];
            float[] zs = { -24.4f, -27.6f, -24.4f, -27.6f };
            float[] xs = { -36f, 28f, 12f, -18f };
            float[] dirs = { 1f, -1f, 1f, -1f };
            Material[] paints = { mats.ConcreteSidewalk, mats.SecurityShirt, mats.StuccoWarmWhite, mats.PlinthDark };
            for (int i = 0; i < 4; i++)
            {
                float yaw = dirs[i] > 0f ? 90f : -90f;
                GameObject c = ClinicVehicleBuilder.SpawnParkedVehicleWithLod(root, $"TrafficCar_{i}", i == 1 ? ClinicVehicleBuilder.ClinicVehicleType.PickupTruck : ClinicVehicleBuilder.ClinicVehicleType.Sedan,
                    new Vector3(xs[i], 0.02f, zs[i]), yaw, paints[i], mats, isStatic: false);
                cars[i] = new ClinicAmbientAgents.TrafficCarEntry { target = c.transform, speed = 8.5f + i * 1.1f, minX = -65f, maxX = 65f, direction = dirs[i] };
            }
            return cars;
        }
    }
}
#endif
