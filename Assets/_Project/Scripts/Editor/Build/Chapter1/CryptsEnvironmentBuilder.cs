#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using MUUKIA;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye las 4 zonas de CH01_07_Crypts fieles a las 3 referencias:
    /// Zona 0 portones de hierro forjado y corredor de veladoras (Ref. 1);
    /// Zona 1 nave antigua con pilares tallados, nichos, ánforas, herramientas olvidadas y mesa de Miguel Maderos (Ref. 2);
    /// Zona 2 pasillo de arenisca con marcas extrañas geométricas, reja circular con sombra proyectada y arco ojival (Ref. 3);
    /// Zona 3 cámara del pozo con abertura en el suelo y escalera metálica hacia la oscuridad.
    /// </summary>
    public static class CryptsEnvironmentBuilder
    {
        public struct CryptsRefs
        {
            public Light[] GuideLights;
            public Light[] TorchLights;
            public GameObject MaderosEvidenceDesk;
            public GameObject TriggerDistantTenabaris;
            public GameObject TriggerPitEdgeEncounter;
            public Transform PitLookTarget;
            public AudioSource SourceDistantTenabaris;
            public AudioSource SourcePitSofi;
        }

        public static CryptsRefs BuildEnvironment(
            Transform root,
            CryptsMeshAndMaterialKit.CryptsMatSet mats,
            CryptsNarrativeDataSO data,
            ScriptableObjectFactory.SoLibrary so,
            MaterialFactory.MaterialLibrary baseMats)
        {
            var refs = new CryptsRefs();
            var guides = new List<Light>();
            var torches = new List<Light>();

            BuildZone0IronGatesAndCandles(root, mats, guides);
            BuildZone1AncientNaveAndMaderos(root, mats, so, baseMats, guides, torches, out refs.MaderosEvidenceDesk);
            BuildZone2MarkedSandstoneGallery(root, mats, guides, torches);
            BuildZone3AbyssShaftRoom(root, mats, guides, out refs.PitLookTarget);

            refs.GuideLights = guides.ToArray();
            refs.TorchLights = torches.ToArray();

            var sfxTen = new GameObject("SFX_Anchor_CryptsTenabaris");
            sfxTen.transform.SetParent(root, false); sfxTen.transform.position = new Vector3(0f, 1.8f, 76.5f);
            var tenSrc = sfxTen.AddComponent<AudioSource>();
            tenSrc.clip = data != null ? data.distantTenabarisShk : null;
            tenSrc.playOnAwake = false; tenSrc.spatialBlend = 0.85f; tenSrc.minDistance = 4f; tenSrc.maxDistance = 42f;
            refs.SourceDistantTenabaris = tenSrc;

            var sfxSofi = new GameObject("VO_Anchor_PitSofi");
            sfxSofi.transform.SetParent(root, false); sfxSofi.transform.position = new Vector3(0f, -6.5f, 77.6f);
            var sofiSrc = sfxSofi.AddComponent<AudioSource>();
            sofiSrc.playOnAwake = false; sofiSrc.spatialBlend = 0.80f; sofiSrc.minDistance = 5f; sofiSrc.maxDistance = 28f;
            refs.SourcePitSofi = sofiSrc;

            var tRoot = new GameObject("Crypts_Triggers").transform; tRoot.SetParent(root, false);
            refs.TriggerDistantTenabaris = MakeTrigger(tRoot, "Trigger_01_DistantTenabaris", new Vector3(0f, 1.5f, 52.0f), new Vector3(4.2f, 3.0f, 2.2f));
            refs.TriggerPitEdgeEncounter = MakeTrigger(tRoot, "Trigger_02_PitEdgeEncounter", new Vector3(0f, 1.5f, 74.6f), new Vector3(6.8f, 3.0f, 2.0f));

            return refs;
        }

        private static void BuildZone0IronGatesAndCandles(Transform root, CryptsMeshAndMaterialKit.CryptsMatSet mats, List<Light> guides)
        {
            var z0 = new GameObject("Zone0_IronGatesAndCandles").transform; z0.SetParent(root, false);
            // Vestíbulo metálico de llegada + suelo central de piedra cuarteada y aceras de tierra (Ref. 1)
            CryptsMeshAndMaterialKit.SpawnBox(z0, "Z0_Wall_Back", "MESH_Cr_Z0Back", new Vector3(0f, 2.0f, -4.2f), Vector3.zero, new Vector3(9.4f, 4.0f, 0.5f), 0.02f, 1.8f, mats.BrickVault);
            CryptsMeshAndMaterialKit.SpawnBox(z0, "Z0_ArrivalMetalDoor", "MESH_Cr_MetalBack", new Vector3(0f, 1.2f, -3.85f), Vector3.zero, new Vector3(1.5f, 2.4f, 0.12f), 0.015f, 1f, mats.WroughtIron, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(z0, "Z0_Wall_W", "MESH_Cr_Z0W", new Vector3(-4.5f, 2.0f, 10f), Vector3.zero, new Vector3(0.6f, 4.0f, 28.5f), 0.03f, 2.0f, mats.BrickVault);
            CryptsMeshAndMaterialKit.SpawnBox(z0, "Z0_Wall_E", "MESH_Cr_Z0E", new Vector3(4.5f, 2.0f, 10f), Vector3.zero, new Vector3(0.6f, 4.0f, 28.5f), 0.03f, 2.0f, mats.BrickVault);
            CryptsMeshAndMaterialKit.SpawnBox(z0, "Z0_Ceil", "MESH_Cr_Z0Ceil", new Vector3(0f, 4.1f, 10f), Vector3.zero, new Vector3(9.6f, 0.5f, 28.8f), 0.02f, 2.0f, mats.BrickVault);

            var cFloor = CryptsMeshAndMaterialKit.SpawnBox(z0, "Z0_FlagstoneCenter", "MESH_Cr_FlagZ0",
                new Vector3(0f, -0.18f, 10f), Vector3.zero, new Vector3(2.8f, 0.36f, 28.6f), 0.01f, 2.0f, mats.CrackedFlagstone);
            cFloor.AddComponent<SurfaceTag>().Configure(SurfaceType.Concrete);
            CryptsMeshAndMaterialKit.SpawnBox(z0, "Z0_Verge_W", "MESH_Cr_Verge", new Vector3(-2.8f, -0.20f, 10f), Vector3.zero, new Vector3(2.9f, 0.36f, 28.6f), 0.01f, 2.0f, mats.DirtVerge).AddComponent<SurfaceTag>().Configure(SurfaceType.Gravel);
            CryptsMeshAndMaterialKit.SpawnBox(z0, "Z0_Verge_E", "MESH_Cr_Verge", new Vector3(2.8f, -0.20f, 10f), Vector3.zero, new Vector3(2.9f, 0.36f, 28.6f), 0.01f, 2.0f, mats.DirtVerge).AddComponent<SurfaceTag>().Configure(SurfaceType.Gravel);

            // Doble portón ornamentado de hierro forjado abierto (Z=+1.8, estilo Ref. 1)
            BuildOrnateIronGateWing(z0, "CryptGate_Left", new Vector3(-2.15f, 0f, 1.8f), 64f, true, mats.WroughtIron);
            BuildOrnateIronGateWing(z0, "CryptGate_Right", new Vector3(2.15f, 0f, 1.8f), -64f, false, mats.WroughtIron);
            CryptsMeshAndMaterialKit.SpawnBox(z0, "Gate_StonePier_L", "MESH_Cr_GPier", new Vector3(-3.3f, 1.8f, 1.8f), Vector3.zero, new Vector3(2.0f, 3.6f, 0.7f), 0.03f, 1.6f, mats.CarvedPillarStone);
            CryptsMeshAndMaterialKit.SpawnBox(z0, "Gate_StonePier_R", "MESH_Cr_GPier", new Vector3(3.3f, 1.8f, 1.8f), Vector3.zero, new Vector3(2.0f, 3.6f, 0.7f), 0.03f, 1.6f, mats.CarvedPillarStone);

            // Bóvedas de ladrillo, raíces colgantes y filas dobles de veladoras encendidas (Ref. 1)
            for (float z = 5f; z <= 23f; z += 6f)
            {
                AddVaultArchRib(z0, $"Z0_Arch_{z:F0}", z, 8.4f, 3.85f, mats.BrickVault);
                CryptsMeshAndMaterialKit.SpawnBox(z0, $"Z0_Root_{z:F0}", "MESH_Cr_Root", new Vector3((z % 12f == 5f) ? -0.9f : 1.1f, 3.35f, z + 1.2f),
                    new Vector3(12f, 0f, 18f), new Vector3(0.10f, 0.9f, 0.08f), 0.015f, 1f, mats.RootVineDark, true, false);
            }
            for (float cz = 3.5f; cz <= 22.5f; cz += 3.1f)
            {
                SpawnCandleCluster(z0, $"Candles_W_{cz:F0}", new Vector3(-1.85f, 0f, cz), mats, (Mathf.RoundToInt(cz) % 2 == 0) ? guides : null);
                SpawnCandleCluster(z0, $"Candles_E_{cz:F0}", new Vector3(1.85f, 0f, cz), mats, (Mathf.RoundToInt(cz) % 2 == 1) ? guides : null);
            }
        }

        private static void BuildZone1AncientNaveAndMaderos(
            Transform root, CryptsMeshAndMaterialKit.CryptsMatSet mats, ScriptableObjectFactory.SoLibrary so, MaterialFactory.MaterialLibrary baseMats,
            List<Light> guides, List<Light> torches, out GameObject maderosDesk)
        {
            var z1 = new GameObject("Zone1_AncientNave").transform; z1.SetParent(root, false);
            CryptsMeshAndMaterialKit.SpawnBox(z1, "Z1_South_W", "MESH_Cr_Z1S", new Vector3(-5.05f, 2.3f, 24.2f), Vector3.zero, new Vector3(2.3f, 4.6f, 0.6f), 0.03f, 1.8f, mats.CarvedPillarStone);
            CryptsMeshAndMaterialKit.SpawnBox(z1, "Z1_South_E", "MESH_Cr_Z1S", new Vector3(5.05f, 2.3f, 24.2f), Vector3.zero, new Vector3(2.3f, 4.6f, 0.6f), 0.03f, 1.8f, mats.CarvedPillarStone);
            CryptsMeshAndMaterialKit.SpawnBox(z1, "Z1_Wall_W", "MESH_Cr_Z1W", new Vector3(-6.2f, 2.3f, 37.1f), Vector3.zero, new Vector3(0.6f, 4.6f, 26.2f), 0.03f, 2.0f, mats.CarvedPillarStone);
            CryptsMeshAndMaterialKit.SpawnBox(z1, "Z1_Wall_E", "MESH_Cr_Z1E", new Vector3(6.2f, 2.3f, 37.1f), Vector3.zero, new Vector3(0.6f, 4.6f, 26.2f), 0.03f, 2.0f, mats.CarvedPillarStone);
            CryptsMeshAndMaterialKit.SpawnBox(z1, "Z1_Ceil", "MESH_Cr_Z1C", new Vector3(0f, 4.8f, 37.1f), Vector3.zero, new Vector3(13.0f, 0.5f, 26.4f), 0.02f, 2.2f, mats.CarvedPillarStone);
            CryptsMeshAndMaterialKit.SpawnBox(z1, "Z1_Floor", "MESH_Cr_Z1F", new Vector3(0f, -0.20f, 37.1f), Vector3.zero, new Vector3(13.0f, 0.40f, 26.4f), 0.01f, 2.4f, mats.CrackedFlagstone).AddComponent<SurfaceTag>().Configure(SurfaceType.Concrete);

            // 3 pares de columnas talladas, nichos funerarios laterales, antorchas y vasijas (Ref. 2)
            foreach (float pz in new[] { 28f, 36f, 44f })
            {
                AddVaultArchRib(z1, $"Z1_Arch_{pz:F0}", pz, 11.8f, 4.5f, mats.CarvedPillarStone);
                SpawnCarvedColumn(z1, $"Z1_Col_W_{pz:F0}", new Vector3(-3.6f, 0f, pz), mats.CarvedPillarStone);
                SpawnCarvedColumn(z1, $"Z1_Col_E_{pz:F0}", new Vector3(3.6f, 0f, pz), mats.CarvedPillarStone);
                SpawnWallTorch(z1, $"Torch_W_{pz:F0}", new Vector3(-3.24f, 2.15f, pz), 90f, mats, torches);
                SpawnWallTorch(z1, $"Torch_E_{pz:F0}", new Vector3(3.24f, 2.15f, pz), -90f, mats, torches);
                CryptsMeshAndMaterialKit.SpawnBox(z1, $"Niche_W_{pz:F0}", "MESH_Cr_Niche", new Vector3(-5.55f, 1.35f, pz), Vector3.zero, new Vector3(0.7f, 2.7f, 2.2f), 0.03f, 1.4f, mats.BrickVault);
                CryptsMeshAndMaterialKit.SpawnBox(z1, $"Niche_E_{pz:F0}", "MESH_Cr_Niche", new Vector3(5.55f, 1.35f, pz), Vector3.zero, new Vector3(0.7f, 2.7f, 2.2f), 0.03f, 1.4f, mats.BrickVault);
            }

            // Incensario/candelabro colgante central estilo Ref. 2 + ánforas + restos de herramientas
            CryptsMeshAndMaterialKit.SpawnBox(z1, "HangingCenser_Chain", "MESH_Cr_Chain", new Vector3(0f, 4.05f, 36f), Vector3.zero, new Vector3(0.05f, 1.3f, 0.05f), 0.005f, 1f, mats.WroughtIron, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(z1, "HangingCenser_Bowl", "MESH_Cr_Censer", new Vector3(0f, 3.35f, 36f), Vector3.zero, new Vector3(0.55f, 0.28f, 0.55f), 0.04f, 1f, mats.WroughtIron, true, false);
            SpawnAmphoraCluster(z1, new Vector3(-4.5f, 0f, 31.5f), mats.ClayAmphora);
            SpawnAmphoraCluster(z1, new Vector3(4.5f, 0f, 40.5f), mats.ClayAmphora);
            SpawnAbandonedTools(z1, new Vector3(-4.3f, 0f, 41.5f), mats);

            // Dos baterías de respaldo conservadas
            AddBattery(z1, "BatteryPickup_Crypts_A", new Vector3(-4.6f, 0.65f, 29.0f), so, baseMats);
            AddBattery(z1, "BatteryPickup_Crypts_B", new Vector3(4.6f, 0.65f, 41.5f), so, baseMats);

            // Mesa de documentos deteriorados y fotografías de Miguel Maderos (lado derecho, iluminada con veladora)
            var desk = new GameObject("Maderos_EvidenceDesk");
            desk.transform.SetParent(z1, false); desk.transform.position = new Vector3(2.15f, 0f, 35.0f);
            CryptsMeshAndMaterialKit.SpawnBox(desk.transform, "Desk_Top", "MESH_Cr_Desk", new Vector3(0f, 0.80f, 0f), new Vector3(0f, -14f, 0f), new Vector3(1.25f, 0.10f, 0.78f), 0.015f, 1.2f, mats.ToolWood);
            CryptsMeshAndMaterialKit.SpawnBox(desk.transform, "Desk_LegL", "MESH_Cr_Leg", new Vector3(-0.50f, 0.40f, 0f), Vector3.zero, new Vector3(0.10f, 0.80f, 0.64f), 0.01f, 1f, mats.ToolWood, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(desk.transform, "Desk_LegR", "MESH_Cr_Leg", new Vector3(0.50f, 0.40f, 0f), Vector3.zero, new Vector3(0.10f, 0.80f, 0.64f), 0.01f, 1f, mats.ToolWood, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(desk.transform, "Maderos_Blueprints", "MESH_Cr_Docs", new Vector3(-0.18f, 0.86f, 0.02f), new Vector3(0f, 12f, 0f), new Vector3(0.42f, 0.015f, 0.32f), 0.002f, 1f, mats.MaderosPapers, false, false);
            CryptsMeshAndMaterialKit.SpawnBox(desk.transform, "Maderos_Photos", "MESH_Cr_Photos", new Vector3(0.26f, 0.865f, -0.08f), new Vector3(0f, -28f, 0f), new Vector3(0.24f, 0.012f, 0.18f), 0.002f, 1f, mats.MaderosPapers, false, false);
            SpawnCandleCluster(desk.transform, "Desk_Candle", new Vector3(0.38f, 0.85f, 0.18f), mats, guides);
            maderosDesk = desk;
        }

        private static void BuildZone2MarkedSandstoneGallery(Transform root, CryptsMeshAndMaterialKit.CryptsMatSet mats, List<Light> guides, List<Light> torches)
        {
            var z2 = new GameObject("Zone2_MarkedSandstoneCorridor").transform; z2.SetParent(root, false);
            CryptsMeshAndMaterialKit.SpawnBox(z2, "Z2_NorthWall_W", "MESH_Cr_Z2NW", new Vector3(-4.0f, 2.3f, 50f), Vector3.zero, new Vector3(4.8f, 4.6f, 0.6f), 0.03f, 1.8f, mats.CarvedPillarStone);
            CryptsMeshAndMaterialKit.SpawnBox(z2, "Z2_NorthWall_E", "MESH_Cr_Z2NE", new Vector3(4.0f, 2.3f, 50f), Vector3.zero, new Vector3(4.8f, 4.6f, 0.6f), 0.03f, 1.8f, mats.CarvedPillarStone);
            CryptsMeshAndMaterialKit.SpawnBox(z2, "Z2_NorthWall_Header", "MESH_Cr_Z2NH", new Vector3(0f, 3.95f, 50f), Vector3.zero, new Vector3(3.6f, 1.3f, 0.6f), 0.03f, 1.6f, mats.CarvedPillarStone);

            // Corredor estrecho 3.2 m con paredes de arenisca con marcas extrañas geométricas (Ref. 3)
            CryptsMeshAndMaterialKit.SpawnBox(z2, "Z2_Wall_W", "MESH_Cr_Z2W", new Vector3(-1.85f, 1.65f, 60f), Vector3.zero, new Vector3(0.5f, 3.3f, 20.4f), 0.02f, 2.2f, mats.SandstoneMarked);
            CryptsMeshAndMaterialKit.SpawnBox(z2, "Z2_Wall_E", "MESH_Cr_Z2E", new Vector3(1.85f, 1.65f, 60f), Vector3.zero, new Vector3(0.5f, 3.3f, 20.4f), 0.02f, 2.2f, mats.SandstoneMarked);
            CryptsMeshAndMaterialKit.SpawnBox(z2, "Z2_Ceil", "MESH_Cr_Z2C", new Vector3(0f, 3.5f, 60f), Vector3.zero, new Vector3(4.2f, 0.4f, 20.6f), 0.02f, 2.0f, mats.CarvedPillarStone);
            CryptsMeshAndMaterialKit.SpawnBox(z2, "Z2_Floor", "MESH_Cr_Z2F", new Vector3(0f, -0.20f, 60f), Vector3.zero, new Vector3(4.2f, 0.4f, 20.6f), 0.01f, 2.2f, mats.CrackedFlagstone).AddComponent<SurfaceTag>().Configure(SurfaceType.Concrete);

            // Reja circular / lateral con antorcha proyectando sombras dramáticas + arco ojival al fondo (Ref. 3)
            AddVaultArchRib(z2, "Z2_Arch_56", 56f, 3.4f, 3.2f, mats.SandstoneMarked);
            AddVaultArchRib(z2, "Z2_PointedPortal_69", 69.2f, 3.4f, 3.2f, mats.CarvedPillarStone);
            BuildIronShadowScreen(z2, new Vector3(-1.05f, 0f, 56.5f), mats.WroughtIron);
            SpawnWallTorch(z2, "Z2_ShadowTorch", new Vector3(-1.58f, 2.0f, 55.2f), 90f, mats, torches, castShadows: true);
            SpawnWallTorch(z2, "Z2_PortalTorch", new Vector3(1.58f, 2.0f, 66.5f), -90f, mats, torches, castShadows: false);
            guides.Add(AddGuideFill(z2, "Z2_SubtleGuide", new Vector3(0f, 2.8f, 61.5f), new Color(0.55f, 0.62f, 0.60f), 1.4f, 10f));
        }

        private static void BuildZone3AbyssShaftRoom(Transform root, CryptsMeshAndMaterialKit.CryptsMatSet mats, List<Light> guides, out Transform pitLookTarget)
        {
            var z3 = new GameObject("Zone3_AbyssShaftRoom").transform; z3.SetParent(root, false);
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Z3_South_W", "MESH_Cr_Z3S", new Vector3(-3.0f, 2.1f, 70f), Vector3.zero, new Vector3(2.8f, 4.2f, 0.5f), 0.02f, 1.6f, mats.CarvedPillarStone);
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Z3_South_E", "MESH_Cr_Z3S", new Vector3(3.0f, 2.1f, 70f), Vector3.zero, new Vector3(2.8f, 4.2f, 0.5f), 0.02f, 1.6f, mats.CarvedPillarStone);
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Z3_Wall_W", "MESH_Cr_Z3W", new Vector3(-4.2f, 2.1f, 77f), Vector3.zero, new Vector3(0.5f, 4.2f, 14.4f), 0.03f, 2.0f, mats.CarvedPillarStone);
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Z3_Wall_E", "MESH_Cr_Z3E", new Vector3(4.2f, 2.1f, 77f), Vector3.zero, new Vector3(0.5f, 4.2f, 14.4f), 0.03f, 2.0f, mats.CarvedPillarStone);
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Z3_Wall_N", "MESH_Cr_Z3N", new Vector3(0f, 2.1f, 84f), Vector3.zero, new Vector3(8.8f, 4.2f, 0.5f), 0.03f, 2.0f, mats.CarvedPillarStone);
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Z3_Ceil", "MESH_Cr_Z3C", new Vector3(0f, 4.35f, 77f), Vector3.zero, new Vector3(8.8f, 0.5f, 14.6f), 0.02f, 2.2f, mats.CarvedPillarStone);

            // Suelo perimetral alrededor de la abertura cuadrada en el suelo (pozo 2.8 x 2.8 m en Z=76.2..79.0)
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Z3_Deck_Front", "MESH_Cr_DF", new Vector3(0f, -0.20f, 73.1f), Vector3.zero, new Vector3(8.6f, 0.40f, 6.2f), 0.01f, 2.0f, mats.CrackedFlagstone);
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Z3_Deck_Back", "MESH_Cr_DB", new Vector3(0f, -0.20f, 81.5f), Vector3.zero, new Vector3(8.6f, 0.40f, 5.0f), 0.01f, 2.0f, mats.CrackedFlagstone);
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Z3_Deck_W", "MESH_Cr_DS", new Vector3(-2.8f, -0.20f, 77.6f), Vector3.zero, new Vector3(2.8f, 0.40f, 2.8f), 0.01f, 1.8f, mats.CrackedFlagstone);
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Z3_Deck_E", "MESH_Cr_DS", new Vector3(2.8f, -0.20f, 77.6f), Vector3.zero, new Vector3(2.8f, 0.40f, 2.8f), 0.01f, 1.8f, mats.CrackedFlagstone);

            // Brocal del pozo + collarín invisible de seguridad para evitar caída física al vacío
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Pit_Rim_S", "MESH_Cr_Rim", new Vector3(0f, 0.16f, 76.08f), Vector3.zero, new Vector3(3.1f, 0.32f, 0.24f), 0.02f, 1.2f, mats.CarvedPillarStone);
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Pit_Rim_N", "MESH_Cr_Rim", new Vector3(0f, 0.16f, 79.12f), Vector3.zero, new Vector3(3.1f, 0.32f, 0.24f), 0.02f, 1.2f, mats.CarvedPillarStone);
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Pit_Rim_W", "MESH_Cr_RimS", new Vector3(-1.52f, 0.16f, 77.6f), Vector3.zero, new Vector3(0.24f, 0.32f, 2.8f), 0.02f, 1.2f, mats.CarvedPillarStone);
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Pit_Rim_E", "MESH_Cr_RimS", new Vector3(1.52f, 0.16f, 77.6f), Vector3.zero, new Vector3(0.24f, 0.32f, 2.8f), 0.02f, 1.2f, mats.CarvedPillarStone);
            var pitGuard = new GameObject("Pit_SafetyCollar");
            pitGuard.transform.SetParent(z3, false); pitGuard.transform.localPosition = new Vector3(0f, 1.1f, 77.6f);
            pitGuard.AddComponent<BoxCollider>().size = new Vector3(2.9f, 2.2f, 2.9f);

            // Pozo profundo de 14 m + oscuridad absoluta + escalera metálica descendente
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Shaft_Wall_S", "MESH_Cr_ShW", new Vector3(0f, -7.0f, 76.0f), Vector3.zero, new Vector3(3.2f, 14f, 0.4f), 0.02f, 2f, mats.BrickVault, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Shaft_Wall_N", "MESH_Cr_ShW", new Vector3(0f, -7.0f, 79.2f), Vector3.zero, new Vector3(3.2f, 14f, 0.4f), 0.02f, 2f, mats.BrickVault, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Shaft_Wall_W", "MESH_Cr_ShS", new Vector3(-1.6f, -7.0f, 77.6f), Vector3.zero, new Vector3(0.4f, 14f, 3.2f), 0.02f, 2f, mats.BrickVault, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Shaft_Wall_E", "MESH_Cr_ShS", new Vector3(1.6f, -7.0f, 77.6f), Vector3.zero, new Vector3(0.4f, 14f, 3.2f), 0.02f, 2f, mats.BrickVault, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Shaft_AbyssVoid", "MESH_Cr_Void", new Vector3(0f, -13.6f, 77.6f), Vector3.zero, new Vector3(3.0f, 0.4f, 3.0f), 0.01f, 1f, mats.AbyssBlack, true, false);

            BuildDescendingLadder(z3, new Vector3(0f, 0.3f, 78.75f), mats.ToolRust);
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Z3_NorthPilaster_L", "MESH_Cr_NPil", new Vector3(-2.1f, 2.1f, 83.6f), Vector3.zero, new Vector3(0.55f, 4.2f, 0.55f), 0.03f, 1.4f, mats.CarvedPillarStone);
            CryptsMeshAndMaterialKit.SpawnBox(z3, "Z3_NorthPilaster_R", "MESH_Cr_NPil", new Vector3(2.1f, 2.1f, 83.6f), Vector3.zero, new Vector3(0.55f, 4.2f, 0.55f), 0.03f, 1.4f, mats.CarvedPillarStone);

            var lookGo = new GameObject("Crypt_PitFocusTarget");
            lookGo.transform.SetParent(z3, false); lookGo.transform.position = new Vector3(0f, -3.2f, 77.6f);
            pitLookTarget = lookGo.transform;

            guides.Add(AddGuideFill(z3, "Z3_ShaftRimLight", new Vector3(0f, 3.2f, 75.0f), new Color(0.68f, 0.74f, 0.68f), 2.4f, 12f));
        }

        private static void BuildOrnateIronGateWing(Transform parent, string name, Vector3 pivotPos, float openYaw, bool leftWing, Material iron)
        {
            var p = new GameObject(name).transform; p.SetParent(parent, false);
            p.localPosition = pivotPos; p.localEulerAngles = new Vector3(0f, openYaw, 0f);
            float dir = leftWing ? 1f : -1f;
            CryptsMeshAndMaterialKit.SpawnBox(p, "FramePost", "MESH_Cr_GPost", new Vector3(0f, 1.55f, 0f), Vector3.zero, new Vector3(0.08f, 3.1f, 0.08f), 0.01f, 1f, iron, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(p, "Rail_Bot", "MESH_Cr_GRail", new Vector3(dir * 0.9f, 0.16f, 0f), Vector3.zero, new Vector3(1.85f, 0.07f, 0.06f), 0.008f, 1f, iron, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(p, "Rail_Mid", "MESH_Cr_GRail", new Vector3(dir * 0.9f, 1.50f, 0f), Vector3.zero, new Vector3(1.85f, 0.07f, 0.06f), 0.008f, 1f, iron, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(p, "Rail_Top", "MESH_Cr_GRail", new Vector3(dir * 0.9f, 2.85f, 0f), Vector3.zero, new Vector3(1.85f, 0.07f, 0.06f), 0.008f, 1f, iron, true, false);
            for (int i = 1; i <= 6; i++)
            {
                float bx = dir * i * 0.27f;
                CryptsMeshAndMaterialKit.SpawnBox(p, $"Spear_{i}", "MESH_Cr_Spear", new Vector3(bx, 1.55f, 0f), Vector3.zero, new Vector3(0.04f, 3.0f, 0.04f), 0.006f, 1f, iron, true, false);
                CryptsMeshAndMaterialKit.SpawnBox(p, $"Finial_{i}", "MESH_Cr_Finial", new Vector3(bx, 3.12f, 0f), new Vector3(0f, 0f, 45f), new Vector3(0.09f, 0.09f, 0.04f), 0.006f, 1f, iron, true, false);
            }
            // Fligranas simétricas estilizadas tipo Ref. 1
            CryptsMeshAndMaterialKit.SpawnBox(p, "Scroll_A", "MESH_Cr_Scroll", new Vector3(dir * 0.95f, 1.95f, 0f), new Vector3(0f, 0f, 32f), new Vector3(0.65f, 0.06f, 0.04f), 0.008f, 1f, iron, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(p, "Scroll_B", "MESH_Cr_Scroll", new Vector3(dir * 0.95f, 1.95f, 0f), new Vector3(0f, 0f, -32f), new Vector3(0.65f, 0.06f, 0.04f), 0.008f, 1f, iron, true, false);
            var col = p.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(dir * 0.9f, 1.55f, 0f); col.size = new Vector3(1.85f, 3.1f, 0.12f);
        }

        private static void AddVaultArchRib(Transform p, string n, float z, float spanW, float h, Material m)
        {
            float half = spanW * 0.5f;
            CryptsMeshAndMaterialKit.SpawnBox(p, n + "_L", "MESH_Cr_ArchP", new Vector3(-half + 0.25f, h * 0.45f, z), Vector3.zero, new Vector3(0.45f, h * 0.9f, 0.50f), 0.025f, 1.4f, m, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(p, n + "_R", "MESH_Cr_ArchP", new Vector3(half - 0.25f, h * 0.45f, z), Vector3.zero, new Vector3(0.45f, h * 0.9f, 0.50f), 0.025f, 1.4f, m, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(p, n + "_Top", "MESH_Cr_ArchT", new Vector3(0f, h - 0.15f, z), Vector3.zero, new Vector3(spanW, 0.38f, 0.52f), 0.03f, 1.5f, m, true, false);
        }

        private static void SpawnCandleCluster(Transform p, string n, Vector3 pos, CryptsMeshAndMaterialKit.CryptsMatSet mats, List<Light> lights)
        {
            var c = new GameObject(n).transform; c.SetParent(p, false); c.localPosition = pos;
            for (int i = 0; i < 3; i++)
            {
                float h = 0.18f + (i % 3) * 0.08f;
                Vector3 off = new Vector3((i - 1) * 0.12f, h * 0.5f, ((i % 2) * 0.10f));
                CryptsMeshAndMaterialKit.SpawnBox(c, $"Wax_{i}", "MESH_Cr_Wax", off, Vector3.zero, new Vector3(0.07f, h, 0.07f), 0.015f, 1f, mats.CandleWax, true, false);
                CryptsMeshAndMaterialKit.SpawnBox(c, $"Flame_{i}", "MESH_Cr_Flame", off + Vector3.up * (h * 0.5f + 0.03f), Vector3.zero, new Vector3(0.025f, 0.055f, 0.025f), 0.008f, 1f, mats.CandleFlameEmissive, false, false);
            }
            if (lights != null) lights.Add(AddGuideFill(c, "CandleLight", new Vector3(0f, 0.45f, 0f), new Color(1.0f, 0.68f, 0.30f), 2.1f, 6.5f));
        }

        private static void SpawnCarvedColumn(Transform p, string n, Vector3 pos, Material stone)
        {
            var col = new GameObject(n).transform; col.SetParent(p, false); col.localPosition = pos;
            CryptsMeshAndMaterialKit.SpawnBox(col, "Plinth", "MESH_Cr_Plinth", new Vector3(0f, 0.30f, 0f), Vector3.zero, new Vector3(0.95f, 0.60f, 0.95f), 0.03f, 1.2f, stone);
            CryptsMeshAndMaterialKit.SpawnBox(col, "Shaft", "MESH_Cr_Shaft", new Vector3(0f, 2.25f, 0f), Vector3.zero, new Vector3(0.68f, 3.30f, 0.68f), 0.04f, 1.4f, stone);
            CryptsMeshAndMaterialKit.SpawnBox(col, "Capital", "MESH_Cr_Cap", new Vector3(0f, 4.10f, 0f), Vector3.zero, new Vector3(1.05f, 0.45f, 1.05f), 0.03f, 1.2f, stone, true, false);
        }

        private static void SpawnWallTorch(Transform p, string n, Vector3 pos, float yaw, CryptsMeshAndMaterialKit.CryptsMatSet mats, List<Light> torches, bool castShadows = false)
        {
            var t = new GameObject(n).transform; t.SetParent(p, false); t.localPosition = pos; t.localEulerAngles = new Vector3(0f, yaw, 0f);
            CryptsMeshAndMaterialKit.SpawnBox(t, "Stick", "MESH_Cr_TorchS", new Vector3(0f, 0f, 0.16f), new Vector3(-28f, 0f, 0f), new Vector3(0.06f, 0.62f, 0.06f), 0.01f, 1f, mats.ToolWood, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(t, "Flame", "MESH_Cr_TorchF", new Vector3(0f, 0.32f, 0.28f), Vector3.zero, new Vector3(0.11f, 0.22f, 0.11f), 0.025f, 1f, mats.TorchFlameEmissive, false, false);
            var lGo = new GameObject("TorchLight"); lGo.transform.SetParent(t, false); lGo.transform.localPosition = new Vector3(0f, 0.42f, 0.42f);
            var l = lGo.AddComponent<Light>(); l.type = LightType.Point; l.color = new Color(1.0f, 0.64f, 0.24f);
            l.intensity = castShadows ? 3.8f : 2.8f; l.range = 10.5f; l.shadows = castShadows ? LightShadows.Soft : LightShadows.None;
            torches.Add(l);
        }

        private static void SpawnAmphoraCluster(Transform p, Vector3 pos, Material clay)
        {
            var a = new GameObject("AmphoraCluster").transform; a.SetParent(p, false); a.localPosition = pos;
            foreach (Vector3 o in new[] { Vector3.zero, new Vector3(0.5f, 0f, 0.35f), new Vector3(-0.4f, 0f, 0.45f) })
            {
                var jar = GameObject.CreatePrimitive(PrimitiveType.Cylinder); jar.name = "Amphora";
                jar.transform.SetParent(a, false); jar.transform.localPosition = o + Vector3.up * 0.42f;
                jar.transform.localScale = new Vector3(0.36f, 0.42f, 0.36f); jar.GetComponent<Renderer>().sharedMaterial = clay;
            }
        }

        private static void SpawnAbandonedTools(Transform p, Vector3 pos, CryptsMeshAndMaterialKit.CryptsMatSet mats)
        {
            var t = new GameObject("Crypt_AbandonedTools").transform; t.SetParent(p, false); t.localPosition = pos;
            CryptsMeshAndMaterialKit.SpawnBox(t, "Pickaxe_Handle", "MESH_Cr_ToolH", new Vector3(0f, 0.45f, 0f), new Vector3(12f, 10f, 18f), new Vector3(0.05f, 0.92f, 0.05f), 0.008f, 1f, mats.ToolWood, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(t, "Pickaxe_Head", "MESH_Cr_Pick", new Vector3(-0.14f, 0.85f, 0.08f), new Vector3(12f, 10f, 18f), new Vector3(0.48f, 0.06f, 0.06f), 0.008f, 1f, mats.ToolRust, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(t, "Shovel_Handle", "MESH_Cr_ToolH", new Vector3(0.55f, 0.06f, 0.35f), new Vector3(82f, -30f, 0f), new Vector3(0.05f, 1.05f, 0.05f), 0.008f, 1f, mats.ToolWood, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(t, "Shovel_Blade", "MESH_Cr_Shov", new Vector3(0.82f, 0.04f, -0.10f), new Vector3(0f, -30f, 0f), new Vector3(0.24f, 0.03f, 0.28f), 0.005f, 1f, mats.ToolRust, true, false);
            var bucket = GameObject.CreatePrimitive(PrimitiveType.Cylinder); bucket.name = "RustBucket";
            bucket.transform.SetParent(t, false); bucket.transform.localPosition = new Vector3(-0.52f, 0.18f, 0.25f);
            bucket.transform.localScale = new Vector3(0.32f, 0.18f, 0.32f); bucket.GetComponent<Renderer>().sharedMaterial = mats.ToolRust;
        }

        private static void BuildIronShadowScreen(Transform p, Vector3 pos, Material iron)
        {
            var s = new GameObject("Z2_ShadowWheelScreen").transform; s.SetParent(p, false); s.localPosition = pos;
            for (int r = 0; r < 5; r++)
                CryptsMeshAndMaterialKit.SpawnBox(s, $"WheelBar_{r}", "MESH_Cr_WBar", new Vector3(0f, 1.55f, 0f), new Vector3(0f, 0f, r * 36f),
                    new Vector3(0.05f, 2.2f, 0.04f), 0.005f, 1f, iron, true, false);
        }

        private static void BuildDescendingLadder(Transform p, Vector3 topPos, Material iron)
        {
            var l = new GameObject("Crypts_AbyssLadder").transform; l.SetParent(p, false); l.localPosition = topPos;
            CryptsMeshAndMaterialKit.SpawnBox(l, "Rail_L", "MESH_Cr_LadR", new Vector3(-0.24f, -6.5f, 0f), Vector3.zero, new Vector3(0.045f, 13.4f, 0.045f), 0.006f, 1f, iron, true, false);
            CryptsMeshAndMaterialKit.SpawnBox(l, "Rail_R", "MESH_Cr_LadR", new Vector3(0.24f, -6.5f, 0f), Vector3.zero, new Vector3(0.045f, 13.4f, 0.045f), 0.006f, 1f, iron, true, false);
            for (int i = 0; i < 20; i++)
                CryptsMeshAndMaterialKit.SpawnBox(l, $"Rung_{i}", "MESH_Cr_Rung", new Vector3(0f, -i * 0.45f, 0f), Vector3.zero, new Vector3(0.46f, 0.032f, 0.032f), 0.004f, 1f, iron, true, false);
        }

        private static void AddBattery(Transform root, string n, Vector3 pos, ScriptableObjectFactory.SoLibrary so, MaterialFactory.MaterialLibrary baseMats)
        {
            GameObject pickup = CH01OutdoorSceneBuilder.Spawn(root, n, pos, new Vector3(0.24f, 0.44f, 0.20f), baseMats.CamcorderBody);
            pickup.AddComponent<BatteryPickupInteractable>().Configure(so.TextTableMaster as TextTableSO, null, 1);
        }

        private static Light AddGuideFill(Transform p, string n, Vector3 pos, Color col, float intensity, float range)
        {
            var go = new GameObject(n); go.transform.SetParent(p, false); go.transform.localPosition = pos;
            var l = go.AddComponent<Light>(); l.type = LightType.Point; l.color = col; l.intensity = intensity; l.range = range; l.shadows = LightShadows.None;
            return l;
        }

        private static GameObject MakeTrigger(Transform p, string n, Vector3 pos, Vector3 sz)
        {
            var go = new GameObject(n); go.transform.SetParent(p, false); go.transform.position = pos;
            var col = go.AddComponent<BoxCollider>(); col.isTrigger = true; col.size = sz;
            var rb = go.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.useGravity = false;
            return go;
        }
    }
}
#endif
