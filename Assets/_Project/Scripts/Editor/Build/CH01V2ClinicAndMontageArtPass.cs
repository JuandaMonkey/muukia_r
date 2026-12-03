#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Pase artístico V2 para MONTAGE_01 y CH01_02_Clinic aplicando el estándar V1/PR01:
    /// materiales PrologueMaterialLibrarySO, VolumeProfile URP, pórtico de clínica luminoso y digno,
    /// rampas con barandales, jardineras con palmeras/naranjos, recepción y 3 beats de Montaje cerrados.
    /// </summary>
    public static class CH01V2ClinicAndMontageArtPass
    {
        public static void ApplyMontage(Transform envRoot, MaterialFactory.MaterialLibrary oldMats, PrefabFactory_Props.PropsPrefabLibrary props)
        {
            if (envRoot == null || !PrologueArtPassUtil.LoadStyleAndMaterials(out MUUKIA_StyleProfile style, out PrologueMaterialLibrarySO mats))
                return;

            Material foliage = oldMats != null && oldMats.FoliageDesert != null ? oldMats.FoliageDesert : mats.YaquiStatueStone;
            Material skin = oldMats != null && oldMats.SkinNatural != null ? oldMats.SkinNatural : mats.BrickAdobePlaster;
            Material shirt = oldMats != null && oldMats.ShirtOchre != null ? oldMats.ShirtOchre : mats.FabricCanvas;
            Material pants = oldMats != null && oldMats.DenimJeans != null ? oldMats.DenimJeans : mats.AsphaltRoad;

            Transform old = envRoot.Find("Visual_Montage_ArtPass");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var vis = new GameObject("Visual_Montage_ArtPass").transform;
            vis.SetParent(envRoot, false);

            // Beat 1: La Tragedia (carretera accidentada sin gore, ambulancia, rescatistas y sala de espera)
            Transform b1 = envRoot.Find("Set_Beat1_LaTragedia");
            if (b1 != null)
            {
                CH01V2EnvHelper.ApplyMaterialOnNamed(b1, "Road_Asphalt", mats.AsphaltRoad);
                CH01V2EnvHelper.ApplyMaterialOnNamed(b1, "Ground_Desert", mats.SonoraDirtStone);
                for (float rz = -10f; rz <= 18f; rz += 4f)
                    PrologueArtPassUtil.AddVisualPrim(b1, $"Visual_Dash_{rz:F0}", PrimitiveType.Cube, new Vector3(0f, 0.008f, rz), Vector3.zero, new Vector3(0.14f, 0.006f, 1.8f), mats.BrickAdobePlaster, true, false);
                PrologueArtPassUtil.AddVisualPrim(b1, "Visual_HospitalWall", PrimitiveType.Cube, new Vector3(2.8f, 1.4f, -1.8f), Vector3.zero, new Vector3(4.5f, 2.8f, 0.25f), mats.BrickAdobePlaster, true);
                PrologueArtPassUtil.AddVisualPrim(b1, "Visual_HospitalFloor", PrimitiveType.Cube, new Vector3(2.2f, 0.01f, -3.4f), Vector3.zero, new Vector3(3.6f, 0.02f, 3.0f), mats.TileFloor, true, false);
                CH01V2EnvHelper.AddHumanSilhouette(b1, "Rescuer_A", new Vector3(-2.6f, 0f, 5.5f), 25f, 1.76f, mats.PaintedMetalRust, pants, skin, mats.AsphaltRoad);
                CH01V2EnvHelper.AddHumanSilhouette(b1, "Rescuer_B", new Vector3(1.8f, 0f, 8.2f), -40f, 1.78f, mats.FabricCanvas, pants, skin, mats.AsphaltRoad);
                CH01V2EnvHelper.AddDesertFlora(b1, foliage, mats.WoodDarkWorn, props, new[] { new Vector3(-6.5f, 0f, -2f), new Vector3(6.8f, 0f, 4f) }, new[] { new Vector3(-8.5f, 0f, 12f) });
            }

            // Beat 2: La Desaparición (poste con cables, carteles, tierra sonorense y matorrales)
            Transform b2 = envRoot.Find("Set_Beat2_LaDesaparicion");
            if (b2 != null)
            {
                CH01V2EnvHelper.ApplyMaterialOnNamed(b2, "Ground_Roadside", mats.SonoraDirtStone);
                CH01V2EnvHelper.ApplyMaterialOnNamed(b2, "MissingChildren_Board", mats.WoodDarkWorn);
                CH01V2EnvHelper.ApplyMaterialOnNamed(b2, "SearchFlyer_", mats.BrickAdobePlaster, prefix: true);
                PrologueArtPassUtil.AddVisualPrim(b2, "Visual_RoadStrip", PrimitiveType.Cube, new Vector3(0f, -0.02f, -3.5f), Vector3.zero, new Vector3(22f, 0.04f, 4.5f), mats.AsphaltRoad, true, false);
                PrologueArtPassUtil.AddVisualPrim(b2, "Visual_Crossarm", PrimitiveType.Cube, new Vector3(-0.8f, 4.1f, 0.4f), Vector3.zero, new Vector3(1.4f, 0.12f, 0.12f), mats.WoodDarkWorn, true);
                CH01V2EnvHelper.AddDesertFlora(b2, foliage, mats.WoodDarkWorn, props, new[] { new Vector3(-4.2f, 0f, 3.5f), new Vector3(3.8f, 0f, 4.2f) }, new[] { new Vector3(5.5f, 0f, 7f) });
            }

            // Beat 3: Las Consecuencias (cuarto cerrado de Sofi con techo, persiana y rayo de luz + polvo)
            Transform b3 = envRoot.Find("Set_Beat3_LasConsecuencias");
            if (b3 != null)
            {
                CH01V2EnvHelper.ApplyMaterialOnNamed(b3, "Floor", mats.TileFloor);
                CH01V2EnvHelper.ApplyMaterialOnNamed(b3, "Wall_", mats.BrickAdobePlaster, prefix: true);
                PrologueArtPassUtil.AddVisualPrim(b3, "Visual_SofiCeiling", PrimitiveType.Cube, new Vector3(0f, 2.75f, 0f), Vector3.zero, new Vector3(4.3f, 0.16f, 4.3f), mats.BrickAdobePlaster, true);
                PrologueArtPassUtil.AddVisualPrim(b3, "Visual_SofiBeam", PrimitiveType.Cube, new Vector3(0f, 2.60f, 0f), Vector3.zero, new Vector3(4.0f, 0.12f, 0.16f), mats.WoodDarkWorn, true);
                PrologueArtPassUtil.AddVisualPrim(b3, "Visual_SofiRug", PrimitiveType.Cube, new Vector3(0.2f, 0.01f, 0.1f), Vector3.zero, new Vector3(1.6f, 0.014f, 1.9f), mats.FabricCanvas, true, false);
                PrologueArtPassUtil.AddVisualPrim(b3, "Visual_SofiQuilt", PrimitiveType.Cube, new Vector3(-0.95f, 0.44f, 0.85f), Vector3.zero, new Vector3(0.92f, 0.05f, 1.25f), mats.YaquiCeremonialCloth, true);
                GameObject blinds = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Environment/PF_ENV_WindowBlindsSet.prefab");
                if (blinds != null) PrologueArtPassUtil.SpawnVisualPrefab(blinds, b3, "Visual_SofiBlinds", new Vector3(0.4f, 1.35f, 1.88f), Vector3.zero, Vector3.one * 0.85f, true);
                GameObject shaftPrefab = CH01V2EnvHelper.LoadSharedSunShaft();
                GameObject dustPrefab = CH01V2EnvHelper.LoadSharedPixelDust();
                if (shaftPrefab != null)
                    PrologueArtPassUtil.SpawnVisualPrefab(shaftPrefab, b3, "Visual_SofiShaft", new Vector3(0.4f, 1.65f, 1.65f), new Vector3(28f, 180f, 0f), Vector3.one * 0.8f, true, false);
                if (dustPrefab != null)
                    PrologueArtPassUtil.SpawnVisualPrefab(dustPrefab, b3, "Visual_SofiDust", new Vector3(0.2f, 1.35f, 0.5f), Vector3.zero, Vector3.one, false, false);
                var b3Light = new GameObject("Light_Beat3_Soft").AddComponent<Light>();
                b3Light.transform.SetParent(b3, false); b3Light.transform.localPosition = new Vector3(0f, 2.3f, 0f);
                b3Light.type = LightType.Point; b3Light.range = 8f; b3Light.intensity = 1.85f; b3Light.color = new Color(1f, 0.88f, 0.70f);
            }

            CH01V2EnvHelper.ApplyMoodAtmosphere(
                LightingSetup.VolumeDir + "/VP_MONTAGE_01.asset", "Sun_Montage_Dusk",
                22f, -35f, new Color(0.26f, 0.24f, 0.22f), new Color(0.18f, 0.16f, 0.14f), new Color(0.10f, 0.09f, 0.08f),
                new Color(0.30f, 0.26f, 0.22f), 0.010f, new Color(0.98f, 0.80f, 0.56f), 2.1f, 0.72f, true,
                0.08f, 16f, -22f, new Color(1.00f, 0.94f, 0.86f), 0.30f, 0.38f, 0.24f, 0.04f);
        }

        public static void ApplyClinic(Transform envRoot, MaterialFactory.MaterialLibrary oldMats, PrefabFactory_Props.PropsPrefabLibrary props)
        {
            if (envRoot == null || !PrologueArtPassUtil.LoadStyleAndMaterials(out MUUKIA_StyleProfile style, out PrologueMaterialLibrarySO mats))
                return;

            Material foliage = oldMats != null && oldMats.FoliageDesert != null ? oldMats.FoliageDesert : mats.YaquiStatueStone;
            Material skin = oldMats != null && oldMats.SkinNatural != null ? oldMats.SkinNatural : mats.BrickAdobePlaster;
            Material pants = oldMats != null && oldMats.DenimJeans != null ? oldMats.DenimJeans : mats.AsphaltRoad;

            // Reemplazar materiales planos base por PrologueMaterialLibrarySO
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Parking_Asphalt", mats.AsphaltRoad);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Sidewalk_Ramp", mats.PedestalConcrete);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Lobby_Floor", mats.TileFloor);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Lobby_Ceiling", mats.BrickAdobePlaster);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Clinic_Wall", mats.BrickAdobePlaster, prefix: true);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Reception_Desk", mats.WoodDarkWorn);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Perimeter_Fence_", mats.PedestalConcrete, prefix: true);

            Transform old = envRoot.Find("Visual_Clinic_ArtPass");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var vis = new GameObject("Visual_Clinic_ArtPass").transform;
            vis.SetParent(envRoot, false);

            // 1. Pórtico luminoso, marco puerta cristalera, barandales de rampa y topes estacionamiento
            PrologueArtPassUtil.AddVisualPrim(vis, "Portico_Canopy", PrimitiveType.Cube, new Vector3(5.0f, 2.95f, 6.95f), Vector3.zero, new Vector3(4.8f, 0.16f, 2.3f), mats.BrickAdobePlaster, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "Portico_ColL", PrimitiveType.Cylinder, new Vector3(2.9f, 1.48f, 6.0f), Vector3.zero, new Vector3(0.22f, 1.40f, 0.22f), mats.PedestalConcrete, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "Portico_ColR", PrimitiveType.Cylinder, new Vector3(7.1f, 1.48f, 6.0f), Vector3.zero, new Vector3(0.22f, 1.40f, 0.22f), mats.PedestalConcrete, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "Clinic_BaseBand", PrimitiveType.Cube, new Vector3(5.0f, 0.30f, 7.86f), Vector3.zero, new Vector3(10.1f, 0.50f, 0.04f), mats.PedestalConcrete, true);
            // Barandales laterales lejos del eje X=5.0
            foreach (float rx in new[] { 3.2f, 6.8f })
            {
                PrologueArtPassUtil.AddVisualPrim(vis, $"RailBar_{rx:F1}", PrimitiveType.Cube, new Vector3(rx, 0.96f, 5.8f), Vector3.zero, new Vector3(0.05f, 0.05f, 3.6f), mats.PaintedMetalRust, true);
                PrologueArtPassUtil.AddVisualPrim(vis, $"RailPostA_{rx:F1}", PrimitiveType.Cylinder, new Vector3(rx, 0.52f, 4.2f), Vector3.zero, new Vector3(0.04f, 0.45f, 0.04f), mats.PaintedMetalRust, true);
                PrologueArtPassUtil.AddVisualPrim(vis, $"RailPostB_{rx:F1}", PrimitiveType.Cylinder, new Vector3(rx, 0.52f, 7.4f), Vector3.zero, new Vector3(0.04f, 0.45f, 0.04f), mats.PaintedMetalRust, true);
            }
            // Rayas estacionamiento y 2 sedanes de visitantes estacionados fuera de la ruta a pie
            for (float px = -6f; px <= 13f; px += 3.2f)
                PrologueArtPassUtil.AddVisualPrim(vis, $"BayLine_{px:F1}", PrimitiveType.Cube, new Vector3(px, 0.01f, 0.8f), Vector3.zero, new Vector3(0.10f, 0.006f, 4.2f), mats.BrickAdobePlaster, true, false);
            CH01V2EnvHelper.AddSedanVisual(vis, "VisitorSedan_W", new Vector3(-4.8f, 0.02f, -1.6f), 0f, mats.BusVinylSeat, mats.AsphaltRoad);
            CH01V2EnvHelper.AddSedanVisual(vis, "VisitorSedan_E", new Vector3(11.6f, 0.02f, 1.2f), 180f, mats.FabricCanvas, mats.AsphaltRoad);

            // 2. Jardineras con vegetación, palmeras y personas tranquilas a lo lejos (ambiente digno Sonora)
            foreach (float jx in new[] { 1.2f, 8.8f })
            {
                PrologueArtPassUtil.AddVisualPrim(vis, $"PlanterBox_{jx:F0}", PrimitiveType.Cube, new Vector3(jx, 0.34f, 6.8f), Vector3.zero, new Vector3(2.2f, 0.48f, 0.9f), mats.PedestalConcrete, true);
                PrologueArtPassUtil.AddVisualPrim(vis, $"PlanterSoil_{jx:F0}", PrimitiveType.Cube, new Vector3(jx, 0.56f, 6.8f), Vector3.zero, new Vector3(2.0f, 0.08f, 0.72f), mats.SonoraDirtStone, true, false);
                PrologueArtPassUtil.AddVisualPrim(vis, $"PlanterBush_{jx:F0}", PrimitiveType.Sphere, new Vector3(jx, 0.85f, 6.8f), Vector3.zero, new Vector3(1.2f, 0.75f, 0.8f), foliage, true);
            }
            CH01V2EnvHelper.AddPalmVisual(vis, "ClinicPalm_W", new Vector3(-6.2f, 0f, 6.2f), 7.6f, mats.WoodDarkWorn, foliage);
            CH01V2EnvHelper.AddPalmVisual(vis, "ClinicPalm_E", new Vector3(13.8f, 0f, 6.8f), 8.2f, mats.WoodDarkWorn, foliage);
            CH01V2EnvHelper.AddHumanSilhouette(vis, "Visitor_Distant_A", new Vector3(11.4f, 0.05f, 5.8f), -130f, 1.72f, mats.FabricCanvas, pants, skin, mats.WoodDarkWorn);
            CH01V2EnvHelper.AddHumanSilhouette(vis, "Visitor_Distant_B", new Vector3(-5.8f, 0.05f, 6.8f), 110f, 1.66f, mats.YaquiCeremonialCloth, pants, skin, mats.AsphaltRoad);

            // 3. Recepción interior luminosa (mostrador, sillas adicionales, cuadros, planta, haces solares)
            PrologueArtPassUtil.AddVisualPrim(vis, "Lobby_CounterTop", PrimitiveType.Cube, new Vector3(7.4f, 1.12f, 11.2f), Vector3.zero, new Vector3(2.35f, 0.06f, 0.85f), mats.PedestalConcrete, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "Lobby_Monitor", PrimitiveType.Cube, new Vector3(7.4f, 1.36f, 11.25f), new Vector3(0f, -15f, 0f), new Vector3(0.46f, 0.34f, 0.05f), mats.AsphaltRoad, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "Lobby_WallArt_N", PrimitiveType.Cube, new Vector3(4.5f, 1.65f, 12.84f), Vector3.zero, new Vector3(1.1f, 0.72f, 0.04f), mats.WoodDarkWorn, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "Lobby_WallCanvas_N", PrimitiveType.Cube, new Vector3(4.5f, 1.65f, 12.81f), Vector3.zero, new Vector3(0.95f, 0.58f, 0.02f), mats.YaquiCeremonialCloth, true, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Lobby_NoticeBoard", PrimitiveType.Cube, new Vector3(1.6f, 1.60f, 12.84f), Vector3.zero, new Vector3(1.3f, 0.85f, 0.04f), mats.FabricCanvas, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "Lobby_FloorRug", PrimitiveType.Cube, new Vector3(5.0f, 0.156f, 10.6f), Vector3.zero, new Vector3(2.4f, 0.01f, 2.2f), mats.FabricCanvas, true, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Exterior_HorizonGround", PrimitiveType.Cube, new Vector3(5.0f, -0.10f, 4.0f), Vector3.zero, new Vector3(160f, 0.10f, 160f), mats.SonoraDirtStone, true, false);
            GameObject shaftPrefab = CH01V2EnvHelper.LoadSharedSunShaft();
            GameObject dustPrefab = CH01V2EnvHelper.LoadSharedPixelDust();
            if (shaftPrefab != null)
                PrologueArtPassUtil.SpawnVisualPrefab(shaftPrefab, vis, "Visual_LobbyShaft", new Vector3(5.0f, 2.15f, 8.2f), new Vector3(32f, 0f, 0f), Vector3.one * 0.85f, true, false);
            if (dustPrefab != null)
                PrologueArtPassUtil.SpawnVisualPrefab(dustPrefab, vis, "Visual_LobbyDust", new Vector3(5.0f, 1.45f, 9.8f), Vector3.zero, Vector3.one, false, false);

            var lobbyLight = envRoot.Find("Light_ClinicLobby")?.GetComponent<Light>();
            if (lobbyLight != null) { lobbyLight.intensity = 3.2f; lobbyLight.range = 12f; lobbyLight.color = new Color(1f, 0.95f, 0.86f); }

            CH01V2EnvHelper.ApplyDaylightAtmosphere(
                LightingSetup.VolumeDir + "/VP_CH01_Clinic.asset", "Sun_Sonora_Clinic",
                36f, -35f, new Color(0.54f, 0.47f, 0.39f), 0.0038f, 3.2f, 0.14f, 15f, -12f, 0.26f, 0.34f);
        }
    }
}
#endif
