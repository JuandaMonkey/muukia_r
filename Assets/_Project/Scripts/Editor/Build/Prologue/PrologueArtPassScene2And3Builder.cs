#if UNITY_EDITOR
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Pasada artística 5C para PR02_Autobus y PR03_Restos:
    /// viste la carretera de Sonora, flora desértica, postes y tendido eléctrico, gasolinera genérica,
    /// autobús (en movimiento vs. destrozado), Danzante Yaqui (estatua 6.5 m vs. vivo con ojos rojos)
    /// y el pedestal fracturado y vacío sin escombros de estatua.
    /// </summary>
    public static class PrologueArtPassScene2And3Builder
    {
        public static void ApplyScene2()
        {
            if (!PrologueArtPassUtil.LoadStyleAndMaterials(out MUUKIA_StyleProfile style, out PrologueMaterialLibrarySO mats)) return;
            GameObject envGo = GameObject.Find("[PR02] Blockout_CarreteraYAutobus");
            if (envGo == null) return;
            Transform env = envGo.transform;

            PrologueArtPassUtil.HideDebugBlockoutVisuals(env);
            DressHighwayAndDesert(env, style, mats, damaged: false, -40f, 380f);
            DressGasStation(env.Find("GasStation_Blockout"), style, mats, damaged: false);

            GameObject ped = GameObject.Find("Statue_Pedestal_2x2");
            if (ped != null)
            {
                PrologueArtPassUtil.ApplyMat(ped, mats.PedestalConcrete);
                PrologueArtPassUtil.AddVisualPrim(ped.transform, "PedestalBase", PrimitiveType.Cube, new Vector3(0f, -0.44f, 0f), Vector3.zero, new Vector3(1.12f, 0.14f, 1.12f), mats.PedestalConcrete, true);
                PrologueArtPassUtil.AddVisualPrim(ped.transform, "PedestalCrown", PrimitiveType.Cube, new Vector3(0f, 0.45f, 0f), Vector3.zero, new Vector3(1.08f, 0.12f, 1.08f), mats.PedestalConcrete, true);
            }

            GameObject statue = GameObject.Find("Statue_DanzanteYaqui_6p5m");
            if (statue != null) PrologueYaquiDancerVisualBuilder.BuildStatueVisual(statue.transform, 6.50f, mats);

            GameObject bus = GameObject.Find("Bus_Moving_Blockout");
            if (bus != null)
            {
                PrologueBusVisualBuilder.DressBus(bus.transform, style, mats, damaged: false, isStatic: false);
                DressBusOccupants(bus.transform, mats);
                PrologueArtPassUtil.SetStaticRecursive(bus, false);
            }
        }

        public static void ApplyScene3()
        {
            if (!PrologueArtPassUtil.LoadStyleAndMaterials(out MUUKIA_StyleProfile style, out PrologueMaterialLibrarySO mats)) return;
            GameObject envGo = GameObject.Find("[PR03] Blockout_RestosDelAutobus");
            if (envGo == null) return;
            Transform env = envGo.transform;

            PrologueArtPassUtil.HideDebugBlockoutVisuals(env);
            DressHighwayAndDesert(env, style, mats, damaged: true, 250f, 410f);
            DressGasStation(env.Find("GasStation_Blockout"), style, mats, damaged: true);

            GameObject wreck = GameObject.Find("BusWreck_Root");
            if (wreck != null) PrologueBusVisualBuilder.DressBus(wreck.transform, style, mats, damaged: true, isStatic: true);

            DressEmptyShatteredPedestal(env.Find("GasStation_Blockout"), mats);
            DressWreckExterior(env.Find("Exterior_WreckPath"), mats);

            GameObject dancer = GameObject.Find("FIG_DanzanteYaqui_Distant");
            if (dancer != null) PrologueYaquiDancerVisualBuilder.BuildLivingDancerVisual(dancer.transform, 2.35f, style, mats);
        }

        private static void DressHighwayAndDesert(
            Transform env, MUUKIA_StyleProfile style, PrologueMaterialLibrarySO mats, bool damaged, float zMin, float zMax)
        {
            Transform road = env.Find("Highway_Sonora_2Lanes");
            if (road == null) return;

            Material asphalt = damaged ? mats.AsphaltRoadDamaged : mats.AsphaltRoad;
            Material dirt = damaged ? mats.SonoraDirtStoneDamaged : (style != null && style.PatioDirt != null ? style.PatioDirt : mats.SonoraDirtStone);
            Material shoulder = damaged ? mats.PedestalConcreteDamaged : mats.SonoraDirtStone;
            Material dash = damaged ? mats.BrickAdobePlasterDamaged : mats.BrickAdobePlaster;

            PrologueArtPassUtil.ApplyMat(road, "Asphalt_7p00m", asphalt);
            PrologueArtPassUtil.ApplyMat(road, "Shoulder_West_2p25m", shoulder);
            PrologueArtPassUtil.ApplyMat(road, "Shoulder_East_2p25m", shoulder);
            PrologueArtPassUtil.ApplyMat(road, "Desert_West", dirt);
            PrologueArtPassUtil.ApplyMat(road, "Desert_East", dirt);
            PrologueArtPassUtil.ApplyMatByPrefix(road, "LaneDash_", dash, recursive: false);

            Transform old = road.Find("Visual_DesertDressing");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var vis = new GameObject("Visual_DesertDressing").transform;
            vis.SetParent(road, false);

            float len = zMax - zMin;
            float zMid = (zMin + zMax) * 0.5f;
            PrologueArtPassUtil.AddVisualPrim(vis, "EdgeLine_W", PrimitiveType.Cube, new Vector3(-3.28f, 0.004f, zMid), Vector3.zero, new Vector3(0.11f, 0.006f, len), dash, true, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "EdgeLine_E", PrimitiveType.Cube, new Vector3(3.28f, 0.004f, zMid), Vector3.zero, new Vector3(0.11f, 0.006f, len), dash, true, false);

            GameObject polePrefab = PrologueArtPassUtil.LoadPrefab("Assets/_Project/Prefabs/Props/PF_EXT_UtilityPole.prefab");
            GameObject saguaro = PrologueArtPassUtil.LoadPrefab("Assets/_Project/Prefabs/Props/PF_EXT_Saguaro.prefab");
            GameObject mesquite = PrologueArtPassUtil.LoadPrefab("Assets/_Project/Prefabs/Props/PF_EXT_Mesquite.prefab");
            GameObject bush = PrologueArtPassUtil.LoadPrefab("Assets/_Project/Prefabs/Props/PF_EXT_DesertBush.prefab");
            GameObject horizon = PrologueArtPassUtil.LoadPrefab("Assets/_Project/Prefabs/Props/PF_EXT_SonoraHorizon.prefab");
            Material wireMat = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Props/M_Veh_Rubber.mat", asphalt);
            Material foliage = style != null && style.FoliageDesert != null ? style.FoliageDesert : dirt;
            Material bark = style != null && style.MesquiteBark != null ? style.MesquiteBark : mats.WoodDarkWorn;

            // Postes eléctricos y tendido a lo largo del lado oeste (X=-9.2, cruce paralelo a Z)
            Vector3? prevPole = null;
            for (float z = zMin + 14f; z <= zMax - 14f; z += 36f)
            {
                Vector3 pos = new Vector3(-9.2f, 0f, z);
                PrologueArtPassUtil.SpawnVisualPrefab(polePrefab, vis, $"Pole_{z:F0}", pos, Vector3.zero, Vector3.one, true);
                if (prevPole.HasValue)
                {
                    foreach (float wx in new[] { -0.58f, 0f, 0.58f })
                        AddWireSpan(vis, prevPole.Value + new Vector3(wx, 5.84f, 0f), pos + new Vector3(wx, 5.84f, 0f), 0.42f, wireMat);
                }
                prevPole = pos;
            }

            // Cerca rural al borde del desierto + flora determinista (cero colliders, fuera del paso y gasolinera)
            var rng = new System.Random(damaged ? 303 : 202);
            for (float z = zMin + 10f; z <= zMax - 12f; z += 18f)
            {
                float xW = -12.5f - (float)rng.NextDouble() * 24f;
                SpawnDesertCluster(vis, rng, saguaro, mesquite, bush, foliage, bark, dirt, xW, z + 3f);
                if (z < 284f || z > 332f)
                {
                    float xE = 12.0f + (float)rng.NextDouble() * 26f;
                    SpawnDesertCluster(vis, rng, saguaro, mesquite, bush, foliage, bark, dirt, xE, z + 7f);
                }
            }

            // Sierras de Sonora encuadrando ambos lados y horizonte norte
            for (float rz = zMin + 30f; rz <= zMax - 20f; rz += 160f)
            {
                PrologueArtPassUtil.SpawnVisualPrefab(horizon, vis, $"HorizonW_{rz:F0}", new Vector3(-34f, 0f, rz), new Vector3(0f, -90f, 0f), Vector3.one, true, false);
                PrologueArtPassUtil.SpawnVisualPrefab(horizon, vis, $"HorizonE_{rz:F0}", new Vector3(36f, 0f, rz + 40f), new Vector3(0f, 90f, 0f), Vector3.one, true, false);
            }
            PrologueArtPassUtil.SpawnVisualPrefab(horizon, vis, "Horizon_North", new Vector3(0f, 0f, zMax - 18f), Vector3.zero, Vector3.one, true, false);
        }

        private static void SpawnDesertCluster(
            Transform vis, System.Random rng, GameObject saguaro, GameObject mesquite, GameObject bush,
            Material foliage, Material bark, Material rockMat, float x, float z)
        {
            float yaw = (float)(rng.NextDouble() * 360.0);
            float sc = 0.85f + (float)rng.NextDouble() * 0.35f;
            int kind = rng.Next(5);
            if (kind == 0) PrologueArtPassUtil.SpawnVisualPrefab(saguaro, vis, $"Saguaro_{z:F0}", new Vector3(x, 0f, z), new Vector3(0f, yaw, 0f), Vector3.one * sc, true);
            else if (kind == 1) PrologueArtPassUtil.SpawnVisualPrefab(mesquite, vis, $"Mesquite_{z:F0}", new Vector3(x, 0f, z), new Vector3(0f, yaw, 0f), Vector3.one * sc, true);
            else if (kind == 2) PrologueArtPassUtil.BuildNopalVisual(vis, $"Nopal_{z:F0}", new Vector3(x, 0f, z), yaw, sc, foliage);
            else if (kind == 3) PrologueArtPassUtil.BuildOcotilloVisual(vis, $"Ocotillo_{z:F0}", new Vector3(x, 0f, z), yaw, sc, bark);
            else PrologueArtPassUtil.AddVisualPrim(vis, $"Rock_{z:F0}", PrimitiveType.Sphere, new Vector3(x, 0.14f, z), new Vector3(0f, yaw, 8f), new Vector3(0.85f * sc, 0.36f * sc, 0.65f * sc), rockMat, true);

            PrologueArtPassUtil.SpawnVisualPrefab(bush, vis, $"Bush_{z:F0}", new Vector3(x + 1.4f, 0f, z - 1.1f), new Vector3(0f, yaw + 40f, 0f), Vector3.one * (0.8f * sc), true);
        }

        private static void DressGasStation(Transform gs, MUUKIA_StyleProfile style, PrologueMaterialLibrarySO mats, bool damaged)
        {
            if (gs == null) return;
            Material sheet = damaged ? mats.GasStationSheetDamaged : mats.GasStationSheet;
            Material trim = damaged ? mats.PaintedMetalRustDamaged : mats.PaintedMetalRust;
            Material concrete = damaged ? mats.PedestalConcreteDamaged : mats.PedestalConcrete;
            Material wall = damaged ? mats.BrickAdobePlasterDamaged : mats.BrickAdobePlaster;
            Material glass = damaged ? mats.GlassShattered : mats.GlassDirty;
            Material darkScreen = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Props/M_Prop_CRTGlass.mat", mats.AsphaltRoadDamaged);
            Material hose = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Props/M_Veh_Rubber.mat", mats.AsphaltRoad);

            PrologueArtPassUtil.ApplyMat(gs, "Canopy_Roof", sheet);
            PrologueArtPassUtil.ApplyMatByPrefix(gs, "Canopy_Col_", sheet, recursive: false);
            PrologueArtPassUtil.ApplyMatByPrefix(gs, "PumpIsland_", concrete, recursive: false);
            PrologueArtPassUtil.ApplyMatByPrefix(gs, "PumpA_", trim, recursive: false);
            PrologueArtPassUtil.ApplyMatByPrefix(gs, "PumpB_", trim, recursive: false);
            PrologueArtPassUtil.ApplyMat(gs, "ConvenienceStore", wall);
            PrologueArtPassUtil.ApplyMat(gs, "Totem_Pole_8p5m", trim);
            PrologueArtPassUtil.ApplyMat(gs, "Totem_Sign", damaged ? mats.BrickAdobePlasterDamaged : mats.BrickAdobePlaster);

            Transform old = gs.Find("Visual_GasStationDetails");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var vis = new GameObject("Visual_GasStationDetails").transform;
            vis.SetParent(gs, false);

            // Fascias de marquesina, pavimento de cemento y tienda rural genérica
            PrologueArtPassUtil.AddVisualPrim(vis, "CanopyFascia", PrimitiveType.Cube, new Vector3(14.0f, 5.26f, 315.0f), new Vector3(0f, 0f, damaged ? -1.5f : 0f), new Vector3(8.18f, 0.22f, 14.18f), trim, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "StationConcreteApron", PrimitiveType.Cube, new Vector3(16.8f, 0.008f, 315.0f), Vector3.zero, new Vector3(15.5f, 0.016f, 22.0f), concrete, true, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "StoreAwning", PrimitiveType.Cube, new Vector3(19.15f, 2.75f, 315.0f), new Vector3(0f, 0f, 8f), new Vector3(1.20f, 0.08f, 8.20f), sheet, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "StoreWindow", PrimitiveType.Cube, new Vector3(19.48f, 1.55f, 312.6f), Vector3.zero, new Vector3(0.05f, 1.50f, 3.60f), glass, true, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "StoreDoorGlass", PrimitiveType.Cube, new Vector3(19.48f, 1.15f, 316.2f), Vector3.zero, new Vector3(0.06f, 2.15f, 1.50f), glass, true, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "StoreAcUnit", PrimitiveType.Cube, new Vector3(22.5f, 3.65f, 312.0f), Vector3.zero, new Vector3(1.4f, 0.55f, 1.4f), trim, true);

            foreach (float ix in new[] { 12.2f, 15.8f })
            foreach (float pz in new[] { 313.8f, 316.2f })
            {
                PrologueArtPassUtil.AddVisualPrim(vis, $"PumpCap_{ix:F0}_{pz:F0}", PrimitiveType.Cube, new Vector3(ix, 1.72f, pz), Vector3.zero, new Vector3(0.74f, 0.16f, 0.64f), sheet, true);
                PrologueArtPassUtil.AddVisualPrim(vis, $"PumpDial_{ix:F0}_{pz:F0}", PrimitiveType.Cube, new Vector3(ix, 1.24f, pz), Vector3.zero, new Vector3(0.68f, 0.34f, 0.42f), darkScreen, true, false);
                PrologueArtPassUtil.AddVisualPrim(vis, $"PumpHose_{ix:F0}_{pz:F0}", PrimitiveType.Cylinder, new Vector3(ix - 0.36f, 0.92f, pz), new Vector3(0f, 0f, 8f), new Vector3(0.04f, 0.42f, 0.04f), hose, true);
            }

            PrologueArtPassUtil.AddVisualPrim(vis, "Totem_Trim", PrimitiveType.Cube, new Vector3(8.8f, 7.60f, 294.0f), new Vector3(0f, 0f, damaged ? -12f : 0f), new Vector3(2.34f, 1.54f, 0.28f), trim, true);
        }

        private static void DressEmptyShatteredPedestal(Transform gs, PrologueMaterialLibrarySO mats)
        {
            if (gs == null) return;
            PrologueArtPassUtil.ApplyMat(gs, "Pedestal_Shattered_Empty", mats.PedestalConcreteDamaged);

            // Sin escombros de la estatua (decisión intencional de terror: solo pedestal vacío + grietas radiales de concreto)
            for (int i = 1; i <= 3; i++)
                PrologueArtPassUtil.HideRendererKeepCollider(gs.Find("Pedestal_Rubble_" + i)?.gameObject, mats.PedestalConcreteDamaged);

            Transform old = gs.Find("Visual_EmptyPedestalCracks");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var cracks = new GameObject("Visual_EmptyPedestalCracks").transform;
            cracks.SetParent(gs, false);
            cracks.localPosition = new Vector3(7.20f, 0.012f, 300.0f);

            PrologueArtPassUtil.AddVisualPrim(cracks, "ShatterCrown", PrimitiveType.Cube, new Vector3(-0.20f, 0.77f, 0.10f), new Vector3(6f, 14f, 8f), new Vector3(1.50f, 0.08f, 1.45f), mats.PedestalConcreteDamaged, true);
            PrologueArtPassUtil.AddVisualPrim(cracks, "GroundImpactDust", PrimitiveType.Quad, new Vector3(-0.40f, 0.002f, 0f), new Vector3(90f, 12f, 0f), new Vector3(3.40f, 3.20f, 1f), mats.DryOilStain, true, false);
            for (int r = 0; r < 4; r++)
            {
                float a = -15f + r * 35f;
                PrologueArtPassUtil.AddVisualPrim(cracks, "RadialCrack_" + r, PrimitiveType.Cube, new Vector3(-0.95f, 0.006f, (r - 1.5f) * 0.45f), new Vector3(0f, a, 0f), new Vector3(1.90f, 0.008f, 0.06f), mats.AsphaltRoadDamaged, true, false);
            }
        }

        private static void DressWreckExterior(Transform ext, PrologueMaterialLibrarySO mats)
        {
            if (ext == null) return;
            PrologueArtPassUtil.ApplyMat(ext, "SkidMark_Impact_1", mats.DryOilStain);
            PrologueArtPassUtil.ApplyMat(ext, "SkidMark_Impact_2", mats.DryOilStain);

            Transform old = ext.Find("Visual_WreckExteriorDetails");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var vis = new GameObject("Visual_WreckExteriorDetails").transform;
            vis.SetParent(ext, false);

            PrologueArtPassUtil.AddVisualPrim(vis, "OilStain_NoseAsphalt", PrimitiveType.Quad, new Vector3(0.45f, 0.014f, 304.6f), new Vector3(90f, -22f, 0f), new Vector3(2.40f, 2.80f, 1f), mats.DryOilStain, true, false);

            Mesh suitLow = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_Suitcase_Lower.asset");
            Mesh suitLid = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_Suitcase_Lid.asset");
            Mesh backpack = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_BackpackReporter.asset");
            Mesh paper = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_PaperCurled.asset");

            Transform lug1 = ext.Find("Debris_Luggage_1");
            if (lug1 != null)
            {
                PrologueArtPassUtil.HideRendererKeepCollider(lug1.gameObject, mats.FabricCanvasDamaged);
                PrologueArtPassUtil.AddVisualMesh(vis, "ExtSuitcase_1", suitLow, new Vector3(-3.60f, 0.01f, 308.8f), new Vector3(0f, 28f, 0f), new Vector3(1.05f, 1.3f, 1.05f), mats.FabricCanvasDamaged, true);
                PrologueArtPassUtil.AddVisualMesh(vis, "ExtSuitcase_1Lid", suitLid, new Vector3(-3.60f, 0.20f, 308.8f), new Vector3(-18f, 28f, 0f), new Vector3(1.05f, 1.1f, 1.05f), mats.FabricCanvasDamaged, true);
            }
            Transform lug2 = ext.Find("Debris_Luggage_2");
            if (lug2 != null)
            {
                PrologueArtPassUtil.HideRendererKeepCollider(lug2.gameObject, mats.BusVinylSeatDamaged);
                PrologueArtPassUtil.AddVisualMesh(vis, "ExtSuitcase_2", suitLow, new Vector3(4.40f, 0.01f, 309.6f), new Vector3(0f, -42f, 0f), new Vector3(1.18f, 1.6f, 1.15f), mats.BusVinylSeatDamaged, true);
            }
            Transform lug3 = ext.Find("Debris_Luggage_3");
            if (lug3 != null)
            {
                PrologueArtPassUtil.HideRendererKeepCollider(lug3.gameObject, mats.FabricCanvasDamaged);
                PrologueArtPassUtil.AddVisualMesh(vis, "ExtBackpack_3", backpack, new Vector3(-3.10f, 0.01f, 312.4f), new Vector3(84f, 45f, 0f), Vector3.one * 1.15f, mats.YaquiCeremonialClothDamaged, true);
            }
            PrologueArtPassUtil.AddVisualMesh(vis, "RoadPaper_A", paper, new Vector3(1.1f, 0.014f, 306.8f), new Vector3(0f, 48f, 0f), Vector3.one, mats.BrickAdobePlasterDamaged, true, false);
            PrologueArtPassUtil.AddVisualMesh(vis, "RoadPaper_B", paper, new Vector3(-0.6f, 0.014f, 308.5f), new Vector3(0f, -65f, 0f), Vector3.one, mats.BrickAdobePlasterDamaged, true, false);
        }

        private static void DressBusOccupants(Transform bus, PrologueMaterialLibrarySO mats)
        {
            Material skin = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Characters/M_Char_Skin.mat", mats.BrickAdobePlaster);
            Material hairDark = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Characters/M_Char_HairDark.mat", mats.WoodDarkWorn);
            Material momBlouse = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Characters/M_Char_MotherBlouse.mat", mats.YaquiCeremonialCloth);
            Material shirtOchre = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Characters/M_Char_GustavoShirt.mat", mats.BrickAdobePlaster);
            Material jeans = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Characters/M_Char_GustavoJeans.mat", mats.BusVinylSeat);
            Material sofaCloth = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Props/M_Prop_FabricSofa.mat", mats.FabricCanvas);

            PrologueArtPassUtil.DressPrologueNpc(bus.Find("NPC_Driver_1p75")?.gameObject, 1.75f, mats.FabricCanvas, mats.BusRubberFloor, skin, hairDark, seated: true, addCap: true);
            PrologueArtPassUtil.DressPrologueNpc(bus.Find("NPC_Sofi_1p32")?.gameObject, 1.32f, momBlouse, jeans, skin, hairDark, seated: true, hasSkirt: true);
            PrologueArtPassUtil.DressPrologueNpc(bus.Find("NPC_Kike_1p52")?.gameObject, 1.52f, shirtOchre, jeans, skin, hairDark, seated: true);
            PrologueArtPassUtil.DressPrologueNpc(bus.Find("NPC_Carlitos_1p44")?.gameObject, 1.44f, sofaCloth, mats.FabricCanvas, skin, hairDark, seated: true);
            PrologueArtPassUtil.DressPrologueNpc(bus.Find("NPC_Alexito_1p38")?.gameObject, 1.38f, momBlouse, jeans, skin, hairDark, seated: true);
            PrologueArtPassUtil.DressPrologueNpc(bus.Find("NPC_Juanda_1p50")?.gameObject, 1.50f, mats.PaintedMetalRust, jeans, skin, hairDark, seated: true);
        }

        private static void AddWireSpan(Transform parent, Vector3 a, Vector3 b, float sag, Material wireMat)
        {
            const int segs = 6;
            for (int i = 0; i < segs; i++)
            {
                float t0 = i / (float)segs;
                float t1 = (i + 1) / (float)segs;
                Vector3 p0 = Vector3.Lerp(a, b, t0) - Vector3.up * (4f * t0 * (1f - t0) * sag);
                Vector3 p1 = Vector3.Lerp(a, b, t1) - Vector3.up * (4f * t1 * (1f - t1) * sag);
                GameObject seg = PrologueArtPassUtil.AddVisualPrim(parent, "WireSeg_" + i, PrimitiveType.Cylinder,
                    (p0 + p1) * 0.5f, Vector3.zero,
                    new Vector3(0.016f, Vector3.Distance(p0, p1) * 0.5f + 0.002f, 0.016f),
                    wireMat, true, false);
                seg.transform.up = (p1 - p0).normalized;
            }
        }
    }
}
#endif
