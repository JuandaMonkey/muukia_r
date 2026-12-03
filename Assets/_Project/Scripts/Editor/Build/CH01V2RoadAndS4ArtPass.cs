#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Pase artístico V2 para CH01_03_Road, CH01_04_Obregon, CH01_05_Crash,
    /// CH01_06_Pursuit, CH01_07_Crypts y CH01_End aplicando el estándar V1 sin alterar colliders clave ni NavMesh.
    /// </summary>
    public static class CH01V2RoadAndS4ArtPass
    {
        public static void ApplyRoad(Transform envRoot, MaterialFactory.MaterialLibrary oldMats, PrefabFactory_Props.PropsPrefabLibrary props)
        {
            if (envRoot == null || !PrologueArtPassUtil.LoadStyleAndMaterials(out _, out PrologueMaterialLibrarySO mats)) return;
            Material foliage = oldMats != null && oldMats.FoliageDesert != null ? oldMats.FoliageDesert : mats.YaquiStatueStone;

            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Highway_Roadbed", mats.AsphaltRoad);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Shoulder_", mats.SonoraDirtStone, prefix: true);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "UtilityPole_", mats.WoodDarkWorn, prefix: true);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Distant_Ridge_", mats.SonoraDirtStone, prefix: true);

            Transform old = envRoot.Find("Visual_Road_ArtPass");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var vis = new GameObject("Visual_Road_ArtPass").transform;
            vis.SetParent(envRoot, false);

            PrologueArtPassUtil.AddVisualPrim(vis, "Desert_VastFloor", PrimitiveType.Cube, new Vector3(0f, -0.25f, 18f), Vector3.zero, new Vector3(180f, 0.10f, 180f), mats.SonoraDirtStone, true, false);
            for (float z = -26f; z <= 58f; z += 4f)
            {
                PrologueArtPassUtil.AddVisualPrim(vis, $"GuardPost_W_{z:F0}", PrimitiveType.Cube, new Vector3(-6.2f, 0.35f, z), Vector3.zero, new Vector3(0.10f, 0.7f, 0.10f), mats.PaintedMetalRust, true);
                PrologueArtPassUtil.AddVisualPrim(vis, $"GuardPost_E_{z:F0}", PrimitiveType.Cube, new Vector3(6.2f, 0.35f, z), Vector3.zero, new Vector3(0.10f, 0.7f, 0.10f), mats.PaintedMetalRust, true);
            }
            PrologueArtPassUtil.AddVisualPrim(vis, "GuardRail_W", PrimitiveType.Cube, new Vector3(-6.12f, 0.56f, 16f), Vector3.zero, new Vector3(0.06f, 0.18f, 88f), mats.PaintedMetalRust, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "GuardRail_E", PrimitiveType.Cube, new Vector3(6.12f, 0.56f, 16f), Vector3.zero, new Vector3(0.06f, 0.18f, 88f), mats.PaintedMetalRust, true);
            for (int i = 0; i < 7; i++)
                CH01V2EnvHelper.AddOverheadWireSpan(vis, new Vector3(-10f, 0f, -20f + i * 12f), new Vector3(-10f, 0f, -8f + i * 12f), mats.AsphaltRoad);

            CH01V2EnvHelper.AddDesertFlora(vis, foliage, mats.WoodDarkWorn, props,
                new[] { new Vector3(-13f, 0f, -15f), new Vector3(14f, 0f, -5f), new Vector3(-16f, 0f, 18f), new Vector3(13f, 0f, 32f), new Vector3(-14f, 0f, 44f) },
                new[] { new Vector3(-18f, 0f, -2f), new Vector3(19f, 0f, 14f), new Vector3(-17f, 0f, 36f), new Vector3(16f, 0f, 52f) });

            CH01V2EnvHelper.ApplyDaylightAtmosphere(
                LightingSetup.VolumeDir + "/VP_CH01_Road.asset", "Sun_Road_Sonora",
                32f, -42f, new Color(0.56f, 0.48f, 0.38f), 0.0036f, 3.2f, 0.12f, 16f, -14f, 0.28f, 0.34f);
        }

        public static void ApplyObregon(Transform envRoot, MaterialFactory.MaterialLibrary oldMats, PrefabFactory_Props.PropsPrefabLibrary props)
        {
            if (envRoot == null || !PrologueArtPassUtil.LoadStyleAndMaterials(out _, out PrologueMaterialLibrarySO mats)) return;
            Material foliage = oldMats != null && oldMats.FoliageDesert != null ? oldMats.FoliageDesert : mats.YaquiStatueStone;
            Material skin = oldMats != null && oldMats.SkinNatural != null ? oldMats.SkinNatural : mats.BrickAdobePlaster;
            Material shirt = oldMats != null && oldMats.ShirtOchre != null ? oldMats.ShirtOchre : mats.FabricCanvas;
            Material pants = oldMats != null && oldMats.DenimJeans != null ? oldMats.DenimJeans : mats.AsphaltRoad;

            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Street_Surface", mats.AsphaltRoad);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Facade_North_1", mats.BrickAdobePlaster);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Facade_North_2", mats.BrickAdobePlasterDamaged);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Facade_East_1", mats.BrickAdobePlaster);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Facade_South_1", mats.BrickAdobePlasterDamaged);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "BlockoutVolume_Visual", mats.BrickAdobePlasterDamaged);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Site_Access_Blockout", mats.WoodDarkWorn);

            Transform vec = envRoot.Find("Vecino");
            if (vec != null)
            {
                PrologueArtPassUtil.HideRendererKeepCollider(vec.gameObject, shirt);
                CH01V2EnvHelper.AddHumanSilhouette(vec, "Visual_Vecino", Vector3.zero, 0f, 1.74f, shirt, pants, skin, mats.WoodDarkWorn);
            }

            Transform old = envRoot.Find("Visual_Obregon_ArtPass");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var vis = new GameObject("Visual_Obregon_ArtPass").transform;
            vis.SetParent(envRoot, false);

            // Banquetas urbanas, topes y fachadas con volados, tinacos, castillo vestido y palmeras (sin obstruir rutas)
            PrologueArtPassUtil.AddVisualPrim(vis, "Sidewalk_North", PrimitiveType.Cube, new Vector3(-4f, 0.04f, 15.8f), Vector3.zero, new Vector3(38f, 0.08f, 3.2f), mats.PedestalConcrete, true, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Sidewalk_South", PrimitiveType.Cube, new Vector3(-6f, 0.04f, -15.8f), Vector3.zero, new Vector3(32f, 0.08f, 3.2f), mats.PedestalConcrete, true, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Curb_North", PrimitiveType.Cube, new Vector3(-4f, 0.11f, 14.2f), Vector3.zero, new Vector3(38f, 0.14f, 0.24f), mats.PedestalConcrete, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "Tinaco_Roof1", PrimitiveType.Cylinder, new Vector3(-14f, 4.65f, 19f), Vector3.zero, new Vector3(1.1f, 0.65f, 1.1f), mats.AsphaltRoad, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "Tinaco_Roof2", PrimitiveType.Cylinder, new Vector3(3f, 5.15f, 20f), Vector3.zero, new Vector3(1.1f, 0.65f, 1.1f), mats.AsphaltRoad, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "Awning_N", PrimitiveType.Cube, new Vector3(2f, 2.9f, 18.0f), new Vector3(12f, 0f, 0f), new Vector3(11f, 0.12f, 1.4f), mats.PaintedMetalRust, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "Castillo_Cornice", PrimitiveType.Cube, new Vector3(13f, 7.12f, 5f), Vector3.zero, new Vector3(11.4f, 0.28f, 13.4f), mats.PedestalConcrete, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "Castillo_Plinth", PrimitiveType.Cube, new Vector3(13f, 0.30f, 5f), Vector3.zero, new Vector3(11.3f, 0.60f, 13.3f), mats.PedestalConcrete, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "Castillo_GateFrame", PrimitiveType.Cube, new Vector3(7.42f, 1.75f, 5f), Vector3.zero, new Vector3(0.22f, 3.4f, 2.8f), mats.WoodDarkWorn, true);
            for (float x = -14f; x <= 6f; x += 5f)
                PrologueArtPassUtil.AddVisualPrim(vis, $"StreetDash_{x:F0}", PrimitiveType.Cube, new Vector3(x, 0.008f, -5.5f), Vector3.zero, new Vector3(2.2f, 0.01f, 0.16f), mats.BrickAdobePlaster, true, false);
            CH01V2EnvHelper.AddOverheadWireSpan(vis, new Vector3(-16f, 0f, 15.6f), new Vector3(10f, 0f, 15.6f), mats.AsphaltRoad);
            CH01V2EnvHelper.AddRockScatter(vis, "StreetRubble", new[] { new Vector3(-9.2f, 0f, -6.5f), new Vector3(-5.8f, 0f, -8.0f), new Vector3(4.5f, 0f, -6.2f), new Vector3(6.2f, 0f, 12.2f) }, mats.PedestalConcrete);
            CH01V2EnvHelper.AddSedanVisual(vis, "PolicePatrol_Sedan", new Vector3(-10.5f, 0.02f, 9.2f), 70f, mats.AsphaltRoad, mats.WoodDarkWorn);
            CH01V2EnvHelper.AddPalmVisual(vis, "UrbanPalm_A", new Vector3(-16.5f, 0f, 13.5f), 7.8f, mats.WoodDarkWorn, foliage);
            CH01V2EnvHelper.AddPalmVisual(vis, "UrbanPalm_B", new Vector3(17.5f, 0f, -11.5f), 8.2f, mats.WoodDarkWorn, foliage);
            for (int c = 0; c < 4; c++)
                PrologueArtPassUtil.AddVisualPrim(vis, "CrimeCone_" + c, PrimitiveType.Cylinder, new Vector3(-6f + c * 4f, 0.25f, 6.2f), Vector3.zero, new Vector3(0.28f, 0.25f, 0.28f), mats.PaintedMetalRust, true);

            CH01V2EnvHelper.ApplyDaylightAtmosphere(
                LightingSetup.VolumeDir + "/VP_CH01_Obregon.asset", "Sun_Obregon_Afternoon",
                36f, -34f, new Color(0.56f, 0.47f, 0.37f), 0.0038f, 3.25f, 0.16f, 17f, -13f, 0.34f, 0.34f);
        }

        public static void ApplyCrash(Transform envRoot, MaterialFactory.MaterialLibrary oldMats, PrefabFactory_Props.PropsPrefabLibrary props)
        {
            if (envRoot == null || !PrologueArtPassUtil.LoadStyleAndMaterials(out _, out PrologueMaterialLibrarySO mats)) return;
            Material foliage = oldMats != null && oldMats.FoliageDesert != null ? oldMats.FoliageDesert : mats.YaquiStatueStone;

            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Crash_Roadbed", mats.AsphaltRoad);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Shoulder_West", mats.SonoraDirtStone);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "GasStation_Remnant", mats.BrickAdobePlasterDamaged);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Statue_Pedestal_Restored", mats.PedestalConcrete);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Statue_Visual_PrologueAsset", mats.YaquiStatueStone);

            Transform old = envRoot.Find("Visual_Crash_ArtPass");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var vis = new GameObject("Visual_Crash_ArtPass").transform;
            vis.SetParent(envRoot, false);

            PrologueArtPassUtil.AddVisualPrim(vis, "Desert_VastGround", PrimitiveType.Cube, new Vector3(0f, -0.26f, 8f), Vector3.zero, new Vector3(170f, 0.10f, 170f), mats.SonoraDirtStone, true, false);
            for (float z = -16f; z <= 32f; z += 5f)
                PrologueArtPassUtil.AddVisualPrim(vis, $"RoadDash_{z:F0}", PrimitiveType.Cube, new Vector3(0f, 0.01f, z), Vector3.zero, new Vector3(0.16f, 0.008f, 2.2f), mats.BrickAdobePlaster, true, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "RoadEdge_W", PrimitiveType.Cube, new Vector3(-6.5f, 0.009f, 8f), Vector3.zero, new Vector3(0.12f, 0.008f, 54f), mats.BrickAdobePlaster, true, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Pedestal_BaseStep", PrimitiveType.Cube, new Vector3(5f, 0.12f, 9f), Vector3.zero, new Vector3(2.6f, 0.24f, 2.6f), mats.PedestalConcrete, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "Pedestal_Cap", PrimitiveType.Cube, new Vector3(5f, 1.24f, 9f), Vector3.zero, new Vector3(2.25f, 0.12f, 2.25f), mats.BrickAdobePlasterDamaged, true);
            // Techumbre de gasolinera en ruinas + bomba surtidora + tótem PR03 + tambos
            PrologueArtPassUtil.AddVisualPrim(vis, "GasCanopy_Roof", PrimitiveType.Cube, new Vector3(-9.5f, 4.1f, 6.0f), Vector3.zero, new Vector3(6.2f, 0.28f, 9.5f), mats.GasStationSheet, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "GasCol_N", PrimitiveType.Cylinder, new Vector3(-9.5f, 2.0f, 9.2f), Vector3.zero, new Vector3(0.28f, 2.0f, 0.28f), mats.PaintedMetalRust, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "GasCol_S", PrimitiveType.Cylinder, new Vector3(-9.5f, 2.0f, 2.8f), Vector3.zero, new Vector3(0.28f, 2.0f, 0.28f), mats.PaintedMetalRust, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "GasPump_A", PrimitiveType.Cube, new Vector3(-9.5f, 0.72f, 6.0f), Vector3.zero, new Vector3(0.75f, 1.4f, 0.55f), mats.PaintedMetalRust, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "OilDrum_A", PrimitiveType.Cylinder, new Vector3(-11.8f, 0.48f, 3.2f), Vector3.zero, new Vector3(0.62f, 0.48f, 0.62f), mats.PaintedMetalRust, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "OilDrum_B", PrimitiveType.Cylinder, new Vector3(-11.9f, 0.48f, 8.8f), Vector3.zero, new Vector3(0.62f, 0.48f, 0.62f), mats.WoodDarkWorn, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "TotemPole", PrimitiveType.Cylinder, new Vector3(-11.2f, 2.8f, -1.5f), Vector3.zero, new Vector3(0.22f, 2.8f, 0.22f), mats.PaintedMetalRust, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "TotemSign", PrimitiveType.Cube, new Vector3(-11.2f, 4.8f, -1.5f), Vector3.zero, new Vector3(1.6f, 0.9f, 0.22f), mats.BrickAdobePlasterDamaged, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "SkidMark_Crash", PrimitiveType.Quad, new Vector3(1.8f, 0.014f, 3.5f), new Vector3(90f, 18f, 0f), new Vector3(1.4f, 6.5f, 1f), mats.DryOilStain, true, false);
            CH01V2EnvHelper.AddLanternFixture(vis, "GasCanopy_Lamp", new Vector3(-9.5f, 3.72f, 6.0f), 3.4f, 15f, new Color(1.0f, 0.80f, 0.52f), mats.PaintedMetalRust, (oldMats != null && oldMats.PillAmber != null ? oldMats.PillAmber : mats.GlassDirty));
            CH01V2EnvHelper.AddRockScatter(vis, "CrashStone", new[] { new Vector3(-3.2f, 0f, -7f), new Vector3(2.8f, 0f, -4f), new Vector3(-5.5f, 0f, 2f), new Vector3(7.2f, 0f, 13f), new Vector3(2.0f, 0f, 11f) }, mats.PedestalConcrete);
            CH01V2EnvHelper.AddDesertFlora(vis, foliage, mats.WoodDarkWorn, props,
                new[] { new Vector3(9.5f, 0f, -6f), new Vector3(11.5f, 0f, 15f), new Vector3(-21f, 0f, 14f) },
                new[] { new Vector3(13f, 0f, 2f), new Vector3(-22f, 0f, -8f) });

            CH01V2EnvHelper.ApplyMoodAtmosphere(
                LightingSetup.VolumeDir + "/VP_CH01_Crash.asset", "Sun_Crash_Dusk",
                22f, -38f, new Color(0.54f, 0.45f, 0.36f), new Color(0.38f, 0.31f, 0.25f), new Color(0.22f, 0.18f, 0.14f),
                new Color(0.48f, 0.39f, 0.32f), 0.0046f, new Color(1.00f, 0.78f, 0.54f), 3.3f, 0.76f, true,
                0.24f, 18f, -20f, new Color(1.00f, 0.92f, 0.84f), 0.38f, 0.36f, 0.26f, 0.03f);
        }

        public static void ApplyPursuit(Transform envRoot, MaterialFactory.MaterialLibrary oldMats, PrefabFactory_Props.PropsPrefabLibrary props)
        {
            if (envRoot == null || !PrologueArtPassUtil.LoadStyleAndMaterials(out _, out PrologueMaterialLibrarySO mats)) return;
            Material foliage = oldMats != null && oldMats.FoliageDesert != null ? oldMats.FoliageDesert : mats.YaquiStatueStone;

            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Pursuit_Path", mats.SonoraDirtStone);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Pursuit_Wall_", mats.BrickAdobePlasterDamaged, prefix: true);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Ridge_", mats.SonoraDirtStone, prefix: true);

            Transform old = envRoot.Find("Visual_Pursuit_ArtPass");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var vis = new GameObject("Visual_Pursuit_ArtPass").transform;
            vis.SetParent(envRoot, false);

            Material bulb = (oldMats != null && oldMats.PillAmber != null) ? oldMats.PillAmber : mats.GlassDirty;
            PrologueArtPassUtil.AddVisualPrim(vis, "Dado_W", PrimitiveType.Cube, new Vector3(-7.45f, 0.45f, 11f), Vector3.zero, new Vector3(0.35f, 0.9f, 68f), mats.PedestalConcrete, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "Dado_E", PrimitiveType.Cube, new Vector3(7.45f, 0.45f, 11f), Vector3.zero, new Vector3(0.35f, 0.9f, 68f), mats.PedestalConcrete, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "Curb_W", PrimitiveType.Cube, new Vector3(-4.1f, 0.08f, 11f), Vector3.zero, new Vector3(0.26f, 0.16f, 68f), mats.PedestalConcrete, true, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Curb_E", PrimitiveType.Cube, new Vector3(4.1f, 0.08f, 11f), Vector3.zero, new Vector3(0.26f, 0.16f, 68f), mats.PedestalConcrete, true, false);
            // Arcos con dintel, faroles guía cálidos en cada tramo y piedras laterales (ruta central libre)
            foreach (float z in new[] { -10f, 4f, 18f, 32f })
            {
                CH01V2EnvHelper.AddVaultRib(vis, $"LaneArch_{z:F0}", z, 11.6f, 3.9f, mats.PedestalConcrete, mats.WoodDarkWorn);
                float side = (Mathf.RoundToInt(z) % 4 == 0) ? -4.9f : 4.9f;
                CH01V2EnvHelper.AddLanternFixture(vis, $"GuideLantern_{z:F0}", new Vector3(side, 2.65f, z), 12.5f, 17f, new Color(1.0f, 0.78f, 0.46f), mats.PaintedMetalRust, bulb);
            }
            CH01V2EnvHelper.AddVaultRib(vis, "ExitGate", 42.5f, 7.6f, 3.8f, mats.PedestalConcrete, mats.PaintedMetalRust);
            PrologueArtPassUtil.AddVisualPrim(vis, "FarRuinBackdrop", PrimitiveType.Cube, new Vector3(0f, 2.3f, 52f), Vector3.zero, new Vector3(28f, 4.6f, 1.4f), mats.BrickAdobePlasterDamaged, true);
            CH01V2EnvHelper.AddRockScatter(vis, "LaneRock", new[] { new Vector3(-5.6f, 0f, -14f), new Vector3(5.6f, 0f, -6f), new Vector3(-5.8f, 0f, 2f), new Vector3(5.7f, 0f, 11f), new Vector3(-5.5f, 0f, 21f), new Vector3(5.8f, 0f, 29f), new Vector3(-5.4f, 0f, 36f) }, mats.PedestalConcrete);
            CH01V2EnvHelper.AddDesertFlora(vis, foliage, mats.WoodDarkWorn, props,
                new[] { new Vector3(-6.2f, 0f, -10f), new Vector3(6.2f, 0f, 3f), new Vector3(-6.2f, 0f, 15f), new Vector3(6.2f, 0f, 28f) },
                new[] { new Vector3(-6.8f, 0f, 12f), new Vector3(6.8f, 0f, 24f) });

            CH01V2EnvHelper.ApplyMoodAtmosphere(
                LightingSetup.VolumeDir + "/VP_CH01_Pursuit.asset", "Moon_Pursuit",
                32f, -24f, new Color(0.36f, 0.40f, 0.48f), new Color(0.28f, 0.29f, 0.34f), new Color(0.18f, 0.17f, 0.17f),
                new Color(0.22f, 0.25f, 0.32f), 0.0075f, new Color(0.80f, 0.86f, 1.00f), 3.15f, 0.76f, true,
                0.34f, 22f, -24f, new Color(0.94f, 0.95f, 1.00f), 0.48f, 0.38f, 0.28f, 0.04f);
        }

        public static void ApplyCrypts(Transform envRoot, MaterialFactory.MaterialLibrary oldMats)
        {
            if (envRoot == null || !PrologueArtPassUtil.LoadStyleAndMaterials(out _, out PrologueMaterialLibrarySO mats)) return;
            Material bulb = (oldMats != null && oldMats.PillAmber != null) ? oldMats.PillAmber : mats.GlassDirty;

            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Crypts_Floor", mats.TileFloorDamaged);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Crypts_Wall_", mats.BrickAdobePlasterDamaged, prefix: true);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Crypt_Niche_", mats.BrickAdobePlaster, prefix: true);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Crypts_Ceiling_", mats.PedestalConcrete, prefix: true);

            Transform old = envRoot.Find("Visual_Crypts_ArtPass");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var vis = new GameObject("Visual_Crypts_ArtPass").transform;
            vis.SetParent(envRoot, false);

            // Cierre hermético solapado (0.2m dentro de muros + testeros sur/norte: 0 filtraciones de cielo/sol)
            PrologueArtPassUtil.AddVisualPrim(vis, "Vault_SealCeiling", PrimitiveType.Cube, new Vector3(0f, 4.55f, 10f), Vector3.zero, new Vector3(14.0f, 0.70f, 64f), mats.PedestalConcrete, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "Vault_SouthWall", PrimitiveType.Cube, new Vector3(0f, 2.2f, -19.2f), Vector3.zero, new Vector3(13f, 4.8f, 0.8f), mats.BrickAdobePlasterDamaged, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "Vault_NorthWall", PrimitiveType.Cube, new Vector3(0f, 2.2f, 38.8f), Vector3.zero, new Vector3(13f, 4.8f, 0.8f), mats.BrickAdobePlasterDamaged, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "CryptDado_W", PrimitiveType.Cube, new Vector3(-5.5f, 0.45f, 10f), Vector3.zero, new Vector3(0.30f, 0.9f, 58f), mats.PedestalConcrete, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "CryptDado_E", PrimitiveType.Cube, new Vector3(5.5f, 0.45f, 10f), Vector3.zero, new Vector3(0.30f, 0.9f, 58f), mats.PedestalConcrete, true);
            for (float z = -14f; z <= 32f; z += 6.5f)
            {
                CH01V2EnvHelper.AddVaultRib(vis, $"CryptRib_{z:F0}", z, 11.1f, 4.35f, mats.PedestalConcrete, mats.BrickAdobePlaster);
                PrologueArtPassUtil.AddVisualPrim(vis, $"DampStain_{z:F0}", PrimitiveType.Quad, new Vector3((z % 13f == 0f ? -2.6f : 2.6f), 0.015f, z), new Vector3(90f, 0f, 0f), new Vector3(1.8f, 2.0f, 1f), mats.DryOilStain, true, false);
            }
            for (int b = -2; b <= 2; b++)
                PrologueArtPassUtil.AddVisualPrim(vis, "ExitGateBar_" + b, PrimitiveType.Cylinder, new Vector3(b * 0.55f, 1.8f, 36.2f), Vector3.zero, new Vector3(0.06f, 1.8f, 0.06f), mats.PaintedMetalRust, true);
            CH01V2EnvHelper.AddLanternFixture(vis, "Sconce_Entry", new Vector3(2.4f, 2.65f, -13.5f), 28f, 18f, new Color(1.0f, 0.72f, 0.42f), mats.PaintedMetalRust, bulb);
            CH01V2EnvHelper.AddLanternFixture(vis, "Sconce_A", new Vector3(-2.4f, 2.65f, -4.0f), 28f, 18f, new Color(1.0f, 0.70f, 0.38f), mats.PaintedMetalRust, bulb);
            CH01V2EnvHelper.AddLanternFixture(vis, "Sconce_B", new Vector3(2.4f, 2.65f, 5.5f), 28f, 18f, new Color(1.0f, 0.70f, 0.38f), mats.PaintedMetalRust, bulb);
            CH01V2EnvHelper.AddLanternFixture(vis, "Sconce_C", new Vector3(-2.4f, 2.65f, 15.0f), 28f, 18f, new Color(1.0f, 0.70f, 0.38f), mats.PaintedMetalRust, bulb);
            CH01V2EnvHelper.AddLanternFixture(vis, "Sconce_D", new Vector3(2.4f, 2.65f, 24.5f), 28f, 18f, new Color(1.0f, 0.72f, 0.42f), mats.PaintedMetalRust, bulb);
            CH01V2EnvHelper.AddLanternFixture(vis, "Sconce_Exit", new Vector3(-2.2f, 2.65f, 34.5f), 30f, 18f, new Color(1.0f, 0.74f, 0.44f), mats.PaintedMetalRust, bulb);
            CH01V2EnvHelper.AddRockScatter(vis, "CryptRubble", new[] { new Vector3(-4.6f, 0f, -8f), new Vector3(4.5f, 0f, -1f), new Vector3(-4.7f, 0f, 9f), new Vector3(4.6f, 0f, 21f), new Vector3(-4.4f, 0f, 31f) }, mats.PedestalConcrete);
            GameObject cryptDust = CH01V2EnvHelper.LoadSharedPixelDust();
            if (cryptDust != null)
                PrologueArtPassUtil.SpawnVisualPrefab(cryptDust, vis, "Visual_CryptDust", new Vector3(0f, 1.5f, 6f), Vector3.zero, Vector3.one, false, false);

            CH01V2EnvHelper.ApplyMoodAtmosphere(
                LightingSetup.VolumeDir + "/VP_CH01_Crypts.asset", "Sun_Crypts_Off",
                90f, 0f, new Color(0.28f, 0.24f, 0.20f), new Color(0.22f, 0.18f, 0.15f), new Color(0.12f, 0.10f, 0.09f),
                new Color(0.08f, 0.07f, 0.06f), 0.014f, Color.black, 0f, 0f, false,
                0.54f, 24f, -30f, new Color(0.96f, 0.91f, 0.85f), 0.70f, 0.42f, 0.30f, 0.05f);
        }

        public static void ApplyEnd(Transform envRoot, MaterialFactory.MaterialLibrary oldMats)
        {
            if (envRoot == null || !PrologueArtPassUtil.LoadStyleAndMaterials(out _, out PrologueMaterialLibrarySO mats)) return;
            Material bulb = (oldMats != null && oldMats.PillAmber != null) ? oldMats.PillAmber : mats.GlassDirty;

            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Crypts_Threshold", mats.TileFloorDamaged);
            CH01V2EnvHelper.ApplyMaterialOnNamed(envRoot, "Threshold_Wall_", mats.BrickAdobePlasterDamaged, prefix: true);

            Transform old = envRoot.Find("Visual_End_ArtPass");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var vis = new GameObject("Visual_End_ArtPass").transform;
            vis.SetParent(envRoot, false);

            PrologueArtPassUtil.AddVisualPrim(vis, "End_VaultCeiling", PrimitiveType.Cube, new Vector3(0f, 4.05f, 2.5f), Vector3.zero, new Vector3(14f, 0.70f, 24f), mats.PedestalConcrete, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "End_SouthWall", PrimitiveType.Cube, new Vector3(0f, 2.0f, -8.8f), Vector3.zero, new Vector3(13f, 4.4f, 0.8f), mats.BrickAdobePlasterDamaged, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "End_RearWall", PrimitiveType.Cube, new Vector3(0f, 2.0f, 12.0f), Vector3.zero, new Vector3(13f, 4.4f, 0.8f), mats.BrickAdobePlasterDamaged, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "EndDado_L", PrimitiveType.Cube, new Vector3(-5.9f, 0.45f, 2.5f), Vector3.zero, new Vector3(0.30f, 0.9f, 20f), mats.PedestalConcrete, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "EndDado_R", PrimitiveType.Cube, new Vector3(5.9f, 0.45f, 2.5f), Vector3.zero, new Vector3(0.30f, 0.9f, 20f), mats.PedestalConcrete, true);
            foreach (float z in new[] { -3f, 2f, 6.5f })
                CH01V2EnvHelper.AddVaultRib(vis, $"EndRib_{z:F0}", z, 11.8f, 3.85f, mats.PedestalConcrete, mats.BrickAdobePlaster);
            PrologueArtPassUtil.AddVisualPrim(vis, "End_ArchL", PrimitiveType.Cube, new Vector3(-2.4f, 1.9f, 9.5f), Vector3.zero, new Vector3(1.2f, 3.8f, 0.8f), mats.PedestalConcrete, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "End_ArchR", PrimitiveType.Cube, new Vector3(2.4f, 1.9f, 9.5f), Vector3.zero, new Vector3(1.2f, 3.8f, 0.8f), mats.PedestalConcrete, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "End_ArchLintel", PrimitiveType.Cube, new Vector3(0f, 3.4f, 9.5f), Vector3.zero, new Vector3(6.0f, 0.9f, 0.85f), mats.PedestalConcrete, true);
            for (int b = -2; b <= 2; b++)
                PrologueArtPassUtil.AddVisualPrim(vis, "EndGateBar_" + b, PrimitiveType.Cylinder, new Vector3(b * 0.55f, 1.8f, 9.5f), Vector3.zero, new Vector3(0.06f, 1.8f, 0.06f), mats.PaintedMetalRust, true);
            for (int s = 0; s < 3; s++)
                PrologueArtPassUtil.AddVisualPrim(vis, "Step_" + s, PrimitiveType.Cube, new Vector3(0f, 0.08f * (s + 1), 6.2f + s * 0.9f), Vector3.zero, new Vector3(4.2f, 0.16f, 0.9f), mats.PedestalConcrete, true);
            CH01V2EnvHelper.AddRockScatter(vis, "EndRubble", new[] { new Vector3(-4.5f, 0f, -2f), new Vector3(4.4f, 0f, 1f), new Vector3(-4.2f, 0f, 5f), new Vector3(4.5f, 0f, 7f) }, mats.PedestalConcrete);
            GameObject endDust = CH01V2EnvHelper.LoadSharedPixelDust();
            if (endDust != null)
                PrologueArtPassUtil.SpawnVisualPrefab(endDust, vis, "Visual_EndDust", new Vector3(0f, 1.6f, 4.0f), Vector3.zero, Vector3.one, false, false);
            GameObject shaft = CH01V2EnvHelper.LoadSharedSunShaft();
            if (shaft != null)
                PrologueArtPassUtil.SpawnVisualPrefab(shaft, vis, "Visual_EndShaft", new Vector3(0f, 2.2f, 7.2f), new Vector3(28f, 0f, 0f), new Vector3(1.1f, 1.3f, 1.1f), false, false);

            CH01V2EnvHelper.AddLanternFixture(vis, "EndSconce_Entry", new Vector3(4.8f, 2.45f, -5.2f), 15f, 15f, new Color(1.0f, 0.70f, 0.38f), mats.PaintedMetalRust, bulb);
            CH01V2EnvHelper.AddLanternFixture(vis, "EndSconce_L", new Vector3(-4.8f, 2.45f, -0.5f), 15f, 15f, new Color(1.0f, 0.68f, 0.36f), mats.PaintedMetalRust, bulb);
            CH01V2EnvHelper.AddLanternFixture(vis, "EndSconce_R", new Vector3(4.8f, 2.45f, 3.5f), 15f, 15f, new Color(1.0f, 0.68f, 0.36f), mats.PaintedMetalRust, bulb);
            CH01V2EnvHelper.AddLanternFixture(vis, "EndSconce_Gate", new Vector3(0f, 2.65f, 8.6f), 18f, 16f, new Color(1.0f, 0.74f, 0.44f), mats.PaintedMetalRust, bulb);

            CH01V2EnvHelper.ApplyMoodAtmosphere(
                LightingSetup.VolumeDir + "/VP_CH01_End.asset", "Sun_End_Off",
                90f, 0f, new Color(0.24f, 0.21f, 0.18f), new Color(0.18f, 0.15f, 0.13f), new Color(0.10f, 0.08f, 0.07f),
                new Color(0.08f, 0.07f, 0.06f), 0.016f, Color.black, 0f, 0f, false,
                0.42f, 24f, -32f, new Color(0.95f, 0.90f, 0.84f), 0.65f, 0.42f, 0.30f, 0.05f);
        }
    }
}
#endif
