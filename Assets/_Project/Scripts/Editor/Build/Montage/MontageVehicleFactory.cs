#if UNITY_EDITOR
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Modela vehículos genéricos sin marcas reales para MONTAGE_01:
    /// Ambulancia (6.0 x 2.1 x 2.9 m) con biseles, puertas traseras, barra de luces segura y nube de polvo,
    /// y Patrullas genéricas (5.3 x 2.0 x 1.8 m) con llantas torneadas.
    /// </summary>
    public static class MontageVehicleFactory
    {
        public static GameObject BuildAmbulance(
            Transform parent, Vector3 localPos, MaterialLibraryBundle mats,
            out Transform[] beacons, out Light[] beaconLights, out ParticleSystem dustTrail)
        {
            var root = new GameObject("Ambulance_Sonora_Generic").transform;
            root.SetParent(parent, false);
            root.localPosition = localPos;

            // Caja médica trasera (2.10 x 1.98 x 3.85 m) + cabina delantera = total ~6.0 x 2.1 x 2.9 m
            Mesh boxMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Amb_MedBox", new Vector3(2.10f, 1.98f, 3.85f), 0.06f, 2.0f);
            Mesh cabMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Amb_Cab", new Vector3(1.96f, 1.48f, 1.45f), 0.06f, 1.6f);
            Mesh hoodMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Amb_Hood", new Vector3(1.92f, 0.86f, 0.90f), 0.05f, 1.2f);
            Mesh bumperMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Amb_Bumper", new Vector3(2.12f, 0.24f, 0.24f), 0.02f, 1.0f);
            Mesh stripeMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Amb_Stripe", new Vector3(2.13f, 0.24f, 3.72f), 0.01f, 1.5f, false);
            Mesh doorPanelMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Amb_RearDoor", new Vector3(0.92f, 1.56f, 0.06f), 0.015f, 1.2f);
            Mesh glassMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Amb_Glass", new Vector3(1.74f, 0.54f, 0.05f), 0.01f, 1.0f, false);
            Mesh rearWinMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Amb_RearWin", new Vector3(0.54f, 0.42f, 0.07f), 0.01f, 1.0f, false);
            Mesh barMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Amb_Lightbar", new Vector3(1.56f, 0.16f, 0.28f), 0.02f, 1.0f, false);
            Mesh tireMesh = BuildTireMesh("MESH_Veh_TireWide");
            Mesh rimMesh = BuildRimMesh("MESH_Veh_RimWide");

            MontageMeshUtil.SpawnMesh(root, "MedBox", boxMesh, mats.PlasterCream, new Vector3(0f, 1.56f, -0.82f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "CabBody", cabMesh, mats.PlasterCream, new Vector3(0f, 1.28f, 1.75f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "CabHood", hoodMesh, mats.PlasterCream, new Vector3(0f, 0.92f, 2.52f), new Vector3(8f, 0f, 0f), Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "FrontBumper", bumperMesh, mats.DarkMetal, new Vector3(0f, 0.46f, 2.94f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "RearBumperStep", bumperMesh, mats.DarkMetal, new Vector3(0f, 0.42f, -2.76f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "SideStripe_Generic", stripeMesh, mats.AccentRed, new Vector3(0f, 1.26f, -0.82f), Vector3.zero, Vector3.one);

            // Puertas traseras gemelas con bisagras y ventanillas
            MontageMeshUtil.SpawnMesh(root, "RearDoor_L", doorPanelMesh, mats.PlasterDamaged, new Vector3(-0.48f, 1.38f, -2.74f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "RearDoor_R", doorPanelMesh, mats.PlasterDamaged, new Vector3(0.48f, 1.38f, -2.74f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "RearWin_L", rearWinMesh, mats.GlassDark, new Vector3(-0.48f, 1.74f, -2.75f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "RearWin_R", rearWinMesh, mats.GlassDark, new Vector3(0.48f, 1.74f, -2.75f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Windshield", glassMesh, mats.GlassDark, new Vector3(0f, 1.66f, 2.42f), new Vector3(-18f, 0f, 0f), Vector3.one);

            // Parrilla delantera, faros, calaveras, espejos, manijas y ventanas laterales de cabina
            Mesh grilleMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Amb_Grille", new Vector3(1.06f, 0.32f, 0.06f), 0.015f, 1.0f, false);
            Mesh lampMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Amb_Lamp", new Vector3(0.24f, 0.14f, 0.05f), 0.01f, 1.0f, false);
            Mesh cabSideGlass = MontageMeshUtil.BuildBeveledWorldBox("MESH_Amb_SideGlass", new Vector3(0.05f, 0.46f, 0.88f), 0.01f, 1.0f, false);
            Mesh mirrorMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Amb_Mirror", new Vector3(0.08f, 0.24f, 0.12f), 0.015f, 1.0f, false);
            Mesh handleMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Amb_Handle", new Vector3(0.04f, 0.04f, 0.16f), 0.008f, 1.0f, false);
            Mesh archMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Amb_WheelArch", new Vector3(0.08f, 0.12f, 0.96f), 0.02f, 1.0f, false);

            MontageMeshUtil.SpawnMesh(root, "FrontGrille", grilleMesh, mats.DarkMetal, new Vector3(0f, 0.84f, 2.95f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Headlight_L", lampMesh, mats.EmissiveAmber, new Vector3(-0.72f, 0.84f, 2.95f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Headlight_R", lampMesh, mats.EmissiveAmber, new Vector3(0.72f, 0.84f, 2.95f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Taillight_L", lampMesh, mats.EmissiveRed, new Vector3(-0.92f, 0.92f, -2.75f), Vector3.zero, new Vector3(0.55f, 1.8f, 1f));
            MontageMeshUtil.SpawnMesh(root, "Taillight_R", lampMesh, mats.EmissiveRed, new Vector3(0.92f, 0.92f, -2.75f), Vector3.zero, new Vector3(0.55f, 1.8f, 1f));
            MontageMeshUtil.SpawnMesh(root, "CabWin_L", cabSideGlass, mats.GlassDark, new Vector3(-0.99f, 1.56f, 1.72f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "CabWin_R", cabSideGlass, mats.GlassDark, new Vector3(0.99f, 1.56f, 1.72f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Mirror_L", mirrorMesh, mats.DarkMetal, new Vector3(-1.08f, 1.50f, 2.08f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Mirror_R", mirrorMesh, mats.DarkMetal, new Vector3(1.08f, 1.50f, 2.08f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "DoorHandle_L", handleMesh, mats.MetalBrushed, new Vector3(-1.00f, 1.12f, 1.42f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "DoorHandle_R", handleMesh, mats.MetalBrushed, new Vector3(1.00f, 1.12f, 1.42f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "WheelArch_RL", archMesh, mats.Rubber, new Vector3(-1.06f, 0.90f, -1.65f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "WheelArch_RR", archMesh, mats.Rubber, new Vector3(1.06f, 0.90f, -1.65f), Vector3.zero, Vector3.one);

            // Barra de luces trasera/superior sin emblemas (visibles al alejarse en P1)
            MontageMeshUtil.SpawnMesh(root, "RoofLightbar", barMesh, mats.DarkMetal, new Vector3(0f, 2.64f, 1.68f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "RearBeaconBar", barMesh, mats.DarkMetal, new Vector3(0f, 2.62f, -2.62f), Vector3.zero, new Vector3(0.95f, 0.85f, 0.8f));

            Mesh podMesh = MontageMeshUtil.BuildLatheMesh("MESH_BeaconPod", new[]
            {
                new Vector2(0.08f, -0.05f), new Vector2(0.09f, 0.02f), new Vector2(0.06f, 0.08f), new Vector2(0.01f, 0.10f)
            }, 10);
            GameObject podRed = MontageMeshUtil.SpawnMesh(root, "Beacon_RearRed", podMesh, mats.EmissiveRed, new Vector3(-0.46f, 2.66f, -2.64f), Vector3.zero, Vector3.one);
            GameObject podAmber = MontageMeshUtil.SpawnMesh(root, "Beacon_RearAmber", podMesh, mats.EmissiveAmber, new Vector3(0.46f, 2.66f, -2.64f), Vector3.zero, Vector3.one);

            var lRed = new GameObject("Light_AmbRed").AddComponent<Light>();
            lRed.transform.SetParent(podRed.transform, false);
            lRed.type = LightType.Point; lRed.range = 8f; lRed.intensity = 1.6f; lRed.color = new Color(1f, 0.22f, 0.16f); lRed.shadows = LightShadows.None;

            var lAmber = new GameObject("Light_AmbAmber").AddComponent<Light>();
            lAmber.transform.SetParent(podAmber.transform, false);
            lAmber.type = LightType.Point; lAmber.range = 8f; lAmber.intensity = 1.6f; lAmber.color = new Color(1f, 0.68f, 0.22f); lAmber.shadows = LightShadows.None;

            beacons = new[] { podRed.transform, podAmber.transform };
            beaconLights = new[] { lRed, lAmber };

            // 4 llantas con rin y perfil
            foreach (float wx in new[] { -0.96f, 0.96f })
            foreach (float wz in new[] { -1.65f, 1.92f })
            {
                MontageMeshUtil.SpawnMesh(root, $"Tire_{wx:F1}_{wz:F1}", tireMesh, mats.Rubber, new Vector3(wx, 0.42f, wz), new Vector3(0f, 0f, 90f), Vector3.one);
                MontageMeshUtil.SpawnMesh(root, $"Rim_{wx:F1}_{wz:F1}", rimMesh, mats.MetalBrushed, new Vector3(wx * 1.03f, 0.42f, wz), new Vector3(0f, 0f, 90f), Vector3.one);
            }

            // Nube de polvo detrás de llantas traseras
            dustTrail = CreateDustPlume(root, new Vector3(0f, 0.25f, -2.85f), mats.DustParticleMat);
            return root.gameObject;
        }

        public static GameObject BuildCrashedBus(
            Transform parent, Vector3 localPos, float yaw, MaterialLibraryBundle mats, Material shatteredGlass, Material busRustMat)
        {
            var root = new GameObject("PR03_CrashedBus_Reused").transform;
            root.SetParent(parent, false);
            root.localPosition = localPos;
            root.localEulerAngles = new Vector3(0f, yaw, -4.5f); // ligera inclinación tras impacto

            Mesh hull = MontageMeshUtil.BuildBeveledWorldBox("MESH_Bus_Hull", new Vector3(2.58f, 2.05f, 8.80f), 0.08f, 2.0f);
            Mesh roof = MontageMeshUtil.BuildBeveledWorldBox("MESH_Bus_Roof", new Vector3(2.44f, 0.28f, 8.50f), 0.07f, 2.0f);
            Mesh dent = MontageMeshUtil.BuildBeveledWorldBox("MESH_Bus_RightDent", new Vector3(0.45f, 1.35f, 1.55f), 0.05f, 1.0f);
            Mesh wind = MontageMeshUtil.BuildBeveledWorldBox("MESH_Bus_WindShatter", new Vector3(1.12f, 0.72f, 0.06f), 0.01f, 1.0f, false);
            Mesh sideWin = MontageMeshUtil.BuildBeveledWorldBox("MESH_Bus_SideWin", new Vector3(0.06f, 0.62f, 6.20f), 0.01f, 1.5f, false);
            Mesh tire = BuildTireMesh("MESH_Veh_TireBus", 0.48f, 0.16f);
            Mesh rim = BuildRimMesh("MESH_Veh_RimBus", 0.28f, 0.17f);

            Material bodyMat = busRustMat != null ? busRustMat : mats.AccentRed;
            Material glass = shatteredGlass != null ? shatteredGlass : mats.GlassDark;
            MontageMeshUtil.SpawnMesh(root, "BusHull", hull, bodyMat, new Vector3(0f, 1.52f, 0f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "BusRoof", roof, mats.PlasterDamaged, new Vector3(0f, 2.62f, 0f), Vector3.zero, Vector3.one);
            // Abolladura derecha y parabrisas roto
            MontageMeshUtil.SpawnMesh(root, "RightFront_Dent", dent, mats.DarkMetal, new Vector3(1.12f, 1.38f, 3.45f), new Vector3(0f, -14f, 9f), Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Windshield_L_Shatter", wind, glass, new Vector3(-0.58f, 1.88f, 4.42f), new Vector3(-10f, 0f, 0f), Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Windshield_R_Shatter", wind, glass, new Vector3(0.58f, 1.84f, 4.38f), new Vector3(-16f, -8f, -4f), Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "SideWindows_L", sideWin, glass, new Vector3(-1.30f, 1.92f, -0.3f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "SideWindows_R", sideWin, glass, new Vector3(1.30f, 1.92f, -0.3f), Vector3.zero, Vector3.one);

            foreach (float wx in new[] { -1.16f, 1.16f })
            foreach (float wz in new[] { -2.75f, 2.65f })
            {
                MontageMeshUtil.SpawnMesh(root, $"Tire_{wx:F1}_{wz:F1}", tire, mats.Rubber, new Vector3(wx, 0.48f, wz), new Vector3(0f, 0f, 90f), Vector3.one);
                MontageMeshUtil.SpawnMesh(root, $"Rim_{wx:F1}_{wz:F1}", rim, mats.MetalBrushed, new Vector3(wx * 1.03f, 0.48f, wz), new Vector3(0f, 0f, 90f), Vector3.one);
            }
            return root.gameObject;
        }

        public static GameObject BuildPoliceCruiser(
            Transform parent, string name, Vector3 localPos, float yaw, MaterialLibraryBundle mats, out Light[] lights)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            root.localPosition = localPos;
            root.localEulerAngles = new Vector3(0f, yaw, 0f);

            // 5.3 x 2.0 x 1.8 m genérica (sin insignias) con cofre inclinado, cristales, parrilla y defensas
            Mesh hull = MontageMeshUtil.BuildBeveledWorldBox("MESH_Cruiser_Hull", new Vector3(1.94f, 0.68f, 5.18f), 0.06f, 1.8f);
            Mesh hoodSlope = MontageMeshUtil.BuildBeveledWorldBox("MESH_Cruiser_Hood", new Vector3(1.78f, 0.24f, 1.48f), 0.04f, 1.2f);
            Mesh trunkDeck = MontageMeshUtil.BuildBeveledWorldBox("MESH_Cruiser_Trunk", new Vector3(1.78f, 0.24f, 1.05f), 0.04f, 1.2f);
            Mesh cabin = MontageMeshUtil.BuildBeveledWorldBox("MESH_Cruiser_Cabin", new Vector3(1.66f, 0.64f, 2.32f), 0.07f, 1.4f);
            Mesh stripe = MontageMeshUtil.BuildBeveledWorldBox("MESH_Cruiser_Stripe", new Vector3(1.97f, 0.20f, 2.24f), 0.01f, 1.2f, false);
            Mesh wind = MontageMeshUtil.BuildBeveledWorldBox("MESH_Cruiser_Wind", new Vector3(1.52f, 0.46f, 0.04f), 0.01f, 1f, false);
            Mesh sideGlass = MontageMeshUtil.BuildBeveledWorldBox("MESH_Cruiser_SideGlass", new Vector3(0.05f, 0.40f, 1.88f), 0.01f, 1f, false);
            Mesh bumperMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Cruiser_Bumper", new Vector3(1.98f, 0.18f, 0.20f), 0.02f, 1f, false);
            Mesh grilleMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Cruiser_Grille", new Vector3(0.88f, 0.24f, 0.05f), 0.01f, 1f, false);
            Mesh pushBar = MontageMeshUtil.BuildBeveledWorldBox("MESH_Cruiser_PushBar", new Vector3(0.92f, 0.42f, 0.14f), 0.02f, 1f, false);
            Mesh lampMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Cruiser_Lamp", new Vector3(0.24f, 0.12f, 0.05f), 0.01f, 1f, false);
            Mesh mirrorMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Cruiser_Mirror", new Vector3(0.14f, 0.10f, 0.09f), 0.015f, 1f, false);
            Mesh handleMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Cruiser_Handle", new Vector3(0.04f, 0.035f, 0.16f), 0.008f, 1f, false);
            Mesh tire = BuildTireMesh("MESH_Veh_TireCruiser", 0.36f, 0.22f);
            Mesh rim = BuildRimMesh("MESH_Veh_RimCruiser", 0.22f, 0.23f);

            MontageMeshUtil.SpawnMesh(root, "Hull", hull, mats.DarkMetal, new Vector3(0f, 0.62f, 0f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "HoodSlope", hoodSlope, mats.DarkMetal, new Vector3(0f, 0.96f, 1.72f), new Vector3(5f, 0f, 0f), Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "TrunkDeck", trunkDeck, mats.DarkMetal, new Vector3(0f, 0.96f, -1.96f), new Vector3(-3f, 0f, 0f), Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Cabin", cabin, mats.PlasterCream, new Vector3(0f, 1.32f, -0.15f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "SideDoors", stripe, mats.PlasterCream, new Vector3(0f, 0.68f, -0.15f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Windshield", wind, mats.GlassDark, new Vector3(0f, 1.30f, 1.00f), new Vector3(-28f, 0f, 0f), Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "RearWindow", wind, mats.GlassDark, new Vector3(0f, 1.30f, -1.28f), new Vector3(26f, 0f, 0f), Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "SideGlass_L", sideGlass, mats.GlassDark, new Vector3(-0.84f, 1.32f, -0.15f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "SideGlass_R", sideGlass, mats.GlassDark, new Vector3(0.84f, 1.32f, -0.15f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Bumper_F", bumperMesh, mats.Rubber, new Vector3(0f, 0.42f, 2.58f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Bumper_R", bumperMesh, mats.Rubber, new Vector3(0f, 0.44f, -2.58f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Grille", grilleMesh, mats.MetalBrushed, new Vector3(0f, 0.72f, 2.59f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "PushBumper", pushBar, mats.Rubber, new Vector3(0f, 0.68f, 2.70f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Headlight_L", lampMesh, mats.EmissiveAmber, new Vector3(-0.68f, 0.72f, 2.59f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Headlight_R", lampMesh, mats.EmissiveAmber, new Vector3(0.68f, 0.72f, 2.59f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Taillight_L", lampMesh, mats.EmissiveRed, new Vector3(-0.72f, 0.76f, -2.59f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Taillight_R", lampMesh, mats.EmissiveRed, new Vector3(0.72f, 0.76f, -2.59f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Mirror_L", mirrorMesh, mats.DarkMetal, new Vector3(-0.96f, 1.12f, 0.66f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Mirror_R", mirrorMesh, mats.DarkMetal, new Vector3(0.96f, 1.12f, 0.66f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "DoorHandle_LF", handleMesh, mats.MetalBrushed, new Vector3(-0.98f, 0.86f, 0.14f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "DoorHandle_RF", handleMesh, mats.MetalBrushed, new Vector3(0.98f, 0.86f, 0.14f), Vector3.zero, Vector3.one);

            Mesh barMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Cruiser_Bar", new Vector3(1.36f, 0.14f, 0.24f), 0.02f, 1f, false);
            Mesh podRedBlue = MontageMeshUtil.BuildBeveledWorldBox("MESH_Cruiser_BarPod", new Vector3(0.56f, 0.11f, 0.22f), 0.02f, 1f, false);
            MontageMeshUtil.SpawnMesh(root, "Lightbar", barMesh, mats.DarkMetal, new Vector3(0f, 1.72f, -0.10f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Lightbar_RedLens", podRedBlue, mats.EmissiveRed, new Vector3(-0.38f, 1.73f, -0.10f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Lightbar_BlueLens", podRedBlue, mats.GlassDark, new Vector3(0.38f, 1.73f, -0.10f), Vector3.zero, Vector3.one);

            var lRed = new GameObject("Cruiser_Red").AddComponent<Light>();
            lRed.transform.SetParent(root, false); lRed.transform.localPosition = new Vector3(-0.42f, 1.88f, -0.10f);
            lRed.type = LightType.Point; lRed.range = 10f; lRed.intensity = 1.6f; lRed.color = new Color(1f, 0.22f, 0.18f); lRed.shadows = LightShadows.None;

            var lBlue = new GameObject("Cruiser_Blue").AddComponent<Light>();
            lBlue.transform.SetParent(root, false); lBlue.transform.localPosition = new Vector3(0.42f, 1.88f, -0.10f);
            lBlue.type = LightType.Point; lBlue.range = 10f; lBlue.intensity = 1.6f; lBlue.color = new Color(0.28f, 0.56f, 1f); lBlue.shadows = LightShadows.None;
            lights = new[] { lRed, lBlue };

            foreach (float wx in new[] { -0.92f, 0.92f })
            foreach (float wz in new[] { -1.55f, 1.65f })
            {
                MontageMeshUtil.SpawnMesh(root, $"Tire_{wx:F1}_{wz:F1}", tire, mats.Rubber, new Vector3(wx, 0.36f, wz), new Vector3(0f, 0f, 90f), Vector3.one);
                MontageMeshUtil.SpawnMesh(root, $"Rim_{wx:F1}_{wz:F1}", rim, mats.MetalBrushed, new Vector3(wx * 1.03f, 0.36f, wz), new Vector3(0f, 0f, 90f), Vector3.one);
            }

            return root.gameObject;
        }

        private static Mesh BuildTireMesh(string name, float r = 0.42f, float halfW = 0.14f)
        {
            return MontageMeshUtil.BuildLatheMesh(name, new[]
            {
                new Vector2(r * 0.58f, -halfW),
                new Vector2(r, -halfW * 0.82f),
                new Vector2(r, halfW * 0.82f),
                new Vector2(r * 0.58f, halfW)
            }, 14);
        }

        private static Mesh BuildRimMesh(string name, float r = 0.25f, float halfW = 0.15f)
        {
            return MontageMeshUtil.BuildLatheMesh(name, new[]
            {
                new Vector2(0.04f, -halfW),
                new Vector2(r, -halfW),
                new Vector2(r, halfW),
                new Vector2(0.04f, halfW)
            }, 12);
        }

        private static ParticleSystem CreateDustPlume(Transform parent, Vector3 localPos, Material dustMat)
        {
            var go = new GameObject("FX_Ambulance_DustTrail");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 2.6f;
            main.startSpeed = 1.4f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.45f, 1.35f);
            main.startColor = new Color(0.66f, 0.56f, 0.44f, 0.26f);
            main.maxParticles = 45;
            var em = ps.emission;
            em.rateOverTime = 14f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(1.8f, 0.35f, 0.6f);
            var pr = go.GetComponent<ParticleSystemRenderer>();
            if (dustMat != null) pr.sharedMaterial = dustMat;
            return ps;
        }

        public struct MaterialLibraryBundle
        {
            public Material PlasterCream;
            public Material PlasterDamaged;
            public Material DarkMetal;
            public Material MetalBrushed;
            public Material Rubber;
            public Material GlassDark;
            public Material AccentRed;
            public Material EmissiveRed;
            public Material EmissiveAmber;
            public Material DustParticleMat;
        }
    }
}
#endif
