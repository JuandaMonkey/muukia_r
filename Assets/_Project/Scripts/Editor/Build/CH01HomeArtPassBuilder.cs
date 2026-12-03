#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Pase artístico de calidad referencia (PR01/MainMenu) para CH01_01_Home:
    /// reemplaza materiales manchados por PrologueMaterialLibrarySO, agrega desgaste en esquinas,
    /// vigas, hule del comedor, pastillero semanal, café frío, foto del padre con veladora,
    /// FamilyPhoto sobre soporte, equipo de reportero, llavero, recámara de Mamá y detalle cada 2–3 m.
    /// </summary>
    public static class CH01HomeArtPassBuilder
    {
        public static void Apply(
            Transform houseEnv,
            Transform furnishings,
            GameObject houseKeysObj,
            GameObject familyPhotoObj,
            MaterialFactory.MaterialLibrary oldMats,
            PrefabFactory_Props.PropsPrefabLibrary props)
        {
            if (!PrologueArtPassUtil.LoadStyleAndMaterials(out MUUKIA_StyleProfile style, out PrologueMaterialLibrarySO mats))
                return;

            DressShellAndWear(houseEnv, mats);
            DressStoryProps(furnishings, houseKeysObj, familyPhotoObj, style, mats);
            CH01NeighborhoodBuilder.BuildNeighborhood(style, mats, oldMats, props);
        }

        public static void WireKeysAndHoldBar(
            GameObject keysObj, ScriptableObject table, AudioClip clip, Material outlineMat, Transform hudRoot)
        {
            if (keysObj != null)
            {
                var col = keysObj.AddComponent<BoxCollider>(); col.center = new Vector3(0f, 0.04f, 0f); col.size = new Vector3(0.24f, 0.12f, 0.24f);
                var src = keysObj.AddComponent<AudioSource>(); src.playOnAwake = false; src.spatialBlend = 1f; src.clip = clip;
                var outl = BuildReflect.AddComp(keysObj, "InteractableOutline"); BuildReflect.SetObj(outl, "outlineMaterial", outlineMat);
                var keys = BuildReflect.AddComp(keysObj, "MUUKIA.KeysInteractable");
                BuildReflect.SetObj(keys, "textTable", table); BuildReflect.SetObj(keys, "audioSource", src); BuildReflect.SetObj(keys, "pickupClip", clip);
            }
            if (hudRoot == null) return;
            var holdGo = new GameObject("Panel_HoldBar", typeof(RectTransform), typeof(CanvasGroup), typeof(UnityEngine.UI.Image));
            holdGo.transform.SetParent(hudRoot, false);
            var hrt = holdGo.GetComponent<RectTransform>();
            hrt.anchorMin = new Vector2(0.5f, 0f); hrt.anchorMax = new Vector2(0.5f, 0f);
            hrt.anchoredPosition = new Vector2(0f, 165f); hrt.sizeDelta = new Vector2(210f, 10f);
            holdGo.GetComponent<UnityEngine.UI.Image>().color = new Color(0.05f, 0.05f, 0.05f, 0.72f);
            var fillGo = new GameObject("Fill", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            fillGo.transform.SetParent(holdGo.transform, false);
            var frt = fillGo.GetComponent<RectTransform>(); frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one; frt.sizeDelta = Vector2.zero;
            var fillImg = fillGo.GetComponent<UnityEngine.UI.Image>();
            fillImg.color = new Color(0.92f, 0.84f, 0.66f, 0.95f); fillImg.type = UnityEngine.UI.Image.Type.Filled; fillImg.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
            var holdUi = BuildReflect.AddComp(holdGo, "MUUKIA.HoldPromptUI");
            BuildReflect.SetObj(holdUi, "canvasGroup", holdGo.GetComponent<CanvasGroup>());
            BuildReflect.SetObj(holdUi, "fillBarImage", fillImg);
            holdGo.GetComponent<CanvasGroup>().alpha = 0f;
        }

        public static void BuildRoomVisitTriggers(Component progMon)
        {
            var root = new GameObject("Room_Visit_Triggers").transform;
            (string id, Vector3 pos, Vector3 sz)[] rooms =
            {
                ("Room_Gustavo", new Vector3(1.9f, 1.2f, 7.0f), new Vector3(3.4f, 2.4f, 3.0f)),
                ("Room_Bano", new Vector3(4.9f, 1.2f, 7.0f), new Vector3(2.0f, 2.4f, 3.0f)),
                ("Room_Mama", new Vector3(7.8f, 1.2f, 7.0f), new Vector3(3.4f, 2.4f, 3.0f)),
                ("Room_Pasillo", new Vector3(5.5f, 1.2f, 4.8f), new Vector3(10.6f, 2.4f, 1.1f)),
                ("Room_Sala", new Vector3(2.2f, 1.2f, 2.1f), new Vector3(4.2f, 2.4f, 4.0f)),
                ("Room_Comedor", new Vector3(6.0f, 1.2f, 2.1f), new Vector3(2.8f, 2.4f, 4.0f)),
                ("Room_Cocina", new Vector3(9.2f, 1.2f, 2.1f), new Vector3(3.2f, 2.4f, 4.0f)),
                ("Room_Patio", new Vector3(15.2f, 1.2f, 4.3f), new Vector3(8.0f, 2.6f, 8.0f))
            };
            foreach (var r in rooms)
            {
                var go = new GameObject("Trigger_" + r.id); go.transform.SetParent(root, false); go.transform.position = r.pos;
                var col = go.AddComponent<BoxCollider>(); col.isTrigger = true; col.size = r.sz;
                var rt = BuildReflect.AddComp(go, "MUUKIA.RoomVisitTrigger");
                BuildReflect.SetStr(rt, "roomId", r.id); BuildReflect.SetObj(rt, "monitor", progMon);
            }
        }

        private static void DressShellAndWear(Transform env, PrologueMaterialLibrarySO mats)
        {
            if (env == null) return;
            Transform prev = env.Find("Visual_HomeArtDetails");
            if (prev != null) Object.DestroyImmediate(prev.gameObject);
            var det = new GameObject("Visual_HomeArtDetails").transform;
            det.SetParent(env, false);

            ApplySurfaceMaterials(env.Find("Floors_And_Ceilings"), mats.TileFloor, mats.BrickAdobePlaster, mats.SonoraDirtStone, mats.PedestalConcrete);
            ApplyWallMaterials(env.Find("Perimeter_Walls"), mats.BrickAdobePlaster, mats.WoodDarkWorn, mats.PaintedMetalRust);
            ApplyWallMaterials(env.Find("Interior_Partitions"), mats.BrickAdobePlaster, mats.WoodDarkWorn, mats.PaintedMetalRust);
            ApplyWallMaterials(env.Find("Patio_Perimeter"), mats.BrickAdobePlasterDamaged, mats.WoodDarkWorn, mats.PaintedMetalRust);

            // Vigas en salas y recámaras (Y=2.62m > puertas 2.10m y jugador 1.80m)
            float[] beamXs = { 1.4f, 3.3f, 5.5f, 7.9f, 9.8f };
            for (int i = 0; i < beamXs.Length; i++)
            {
                PrologueArtPassUtil.AddVisualPrim(det, "CeilingBeam_" + i, PrimitiveType.Cube,
                    new Vector3(beamXs[i], 2.63f, 4.30f), Vector3.zero, new Vector3(0.14f, 0.12f, 8.30f), mats.WoodDarkWorn, true);
            }

            // Zoclos perimetrales interiores y desgaste sutil en esquinas (M_PR_DryOilStain / zoclo)
            AddBaseboard(det, "Base_S_Sala", new Vector3(5.50f, 0.045f, 0.125f), new Vector3(10.70f, 0.09f, 0.02f), mats.WoodDarkWorn);
            AddBaseboard(det, "Base_W_Casa", new Vector3(0.125f, 0.045f, 4.30f), new Vector3(0.02f, 0.09f, 8.35f), mats.WoodDarkWorn);
            AddBaseboard(det, "Base_N_Casa", new Vector3(5.50f, 0.045f, 8.475f), new Vector3(10.70f, 0.09f, 0.02f), mats.WoodDarkWorn);
            AddBaseboard(det, "Base_E_Casa", new Vector3(10.875f, 0.045f, 4.30f), new Vector3(0.02f, 0.09f, 8.35f), mats.WoodDarkWorn);

            Vector3[] wearSpots =
            {
                new Vector3(0.28f, 0.008f, 0.28f),
                new Vector3(10.55f, 0.008f, 0.72f),
                new Vector3(8.42f, 0.008f, 0.92f),
                new Vector3(6.00f, 0.008f, 1.35f),
                new Vector3(4.25f, 0.008f, 7.90f),
                new Vector3(9.35f, 0.008f, 5.65f)
            };
            for (int i = 0; i < wearSpots.Length; i++)
            {
                PrologueArtPassUtil.AddVisualPrim(det, "CornerWear_" + i, PrimitiveType.Quad,
                    wearSpots[i], new Vector3(90f, i * 47f, 0f), new Vector3(0.68f, 0.68f, 1f), mats.DryOilStain, true, false);
            }

            // Cortineros y cortinas laterales en las 4 ventanas principales
            AddWindowCurtains(det, new Vector3(5.9f, 1.32f, 0.18f), 0f, mats.WoodDarkWorn, mats.FabricCanvas);
            AddWindowCurtains(det, new Vector3(1.9f, 1.32f, 8.42f), 180f, mats.WoodDarkWorn, mats.FabricCanvas);
            AddWindowCurtains(det, new Vector3(7.9f, 1.32f, 8.42f), 180f, mats.WoodDarkWorn, mats.FabricCanvas);
            AddWindowCurtains(det, new Vector3(10.82f, 1.32f, 2.10f), -90f, mats.WoodDarkWorn, mats.FabricCanvas);

            // Apagadores junto a vanos de puertas
            Vector3[] switches =
            {
                new Vector3(2.68f, 1.18f, 0.12f),
                new Vector3(2.60f, 1.18f, 5.32f),
                new Vector3(7.05f, 1.18f, 5.32f),
                new Vector3(10.87f, 1.18f, 4.05f)
            };
            for (int i = 0; i < switches.Length; i++)
            {
                PrologueArtPassUtil.AddVisualPrim(det, "WallSwitch_" + i, PrimitiveType.Cube,
                    switches[i], Vector3.zero, new Vector3(0.08f, 0.12f, 0.025f), mats.BrickAdobePlaster, true, false);
            }
        }

        private static void DressStoryProps(
            Transform furnishings, GameObject houseKeysObj, GameObject familyPhotoObj,
            MUUKIA_StyleProfile style, PrologueMaterialLibrarySO mats)
        {
            if (furnishings == null) return;
            Transform old = furnishings.Find("Visual_CH01_StoryDressing");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var root = new GameObject("Visual_CH01_StoryDressing").transform;
            root.SetParent(furnishings, false);

            Material bulbMat = style != null && style.EmissiveBulb != null ? style.EmissiveBulb : mats.YaquiCeremonialCloth;
            Material woodDark = mats.WoodDarkWorn;

            // 1. COMEDOR: Hule estampado, pastillero semanal, café frío, vasos, calendario marcado
            var oilcloth = new GameObject("Visual_Dining_Oilcloth").transform;
            oilcloth.SetParent(root, false);
            oilcloth.localPosition = new Vector3(6.00f, 0.752f, 2.15f);
            PrologueArtPassUtil.AddVisualPrim(oilcloth, "ClothTop", PrimitiveType.Cube, Vector3.zero, Vector3.zero, new Vector3(1.50f, 0.012f, 0.94f), mats.YaquiCeremonialCloth, true);
            PrologueArtPassUtil.AddVisualPrim(oilcloth, "ClothLipN", PrimitiveType.Cube, new Vector3(0f, -0.022f, 0.47f), new Vector3(12f, 0f, 0f), new Vector3(1.50f, 0.048f, 0.012f), mats.YaquiCeremonialCloth, true, false);
            PrologueArtPassUtil.AddVisualPrim(oilcloth, "ClothLipS", PrimitiveType.Cube, new Vector3(0f, -0.022f, -0.47f), new Vector3(-12f, 0f, 0f), new Vector3(1.50f, 0.048f, 0.012f), mats.YaquiCeremonialCloth, true, false);

            // Pastillero semanal (7 compartimentos) y café frío sobre el hule
            var pillbox = new GameObject("Visual_Weekly_Pillbox").transform;
            pillbox.SetParent(root, false);
            pillbox.localPosition = new Vector3(5.68f, 0.768f, 2.12f);
            pillbox.localEulerAngles = new Vector3(0f, 14f, 0f);
            PrologueArtPassUtil.AddVisualPrim(pillbox, "Tray", PrimitiveType.Cube, Vector3.zero, Vector3.zero, new Vector3(0.19f, 0.022f, 0.055f), mats.BrickAdobePlaster, true);
            for (int d = 0; d < 7; d++)
            {
                PrologueArtPassUtil.AddVisualPrim(pillbox, "Slot_" + d, PrimitiveType.Cube,
                    new Vector3(-0.075f + d * 0.025f, 0.013f, 0f), Vector3.zero, new Vector3(0.021f, 0.008f, 0.045f),
                    d % 2 == 0 ? mats.FabricCanvas : mats.PaintedMetalRust, true, false);
            }
            AddColdCoffeeAndDishes(root, new Vector3(6.38f, 0.762f, 1.88f), woodDark, mats);

            // Marco calendario marcado en cocina/comedor
            PrologueArtPassUtil.AddVisualPrim(root, "Calendar_Backing", PrimitiveType.Cube,
                new Vector3(7.57f, 1.65f, 2.85f), new Vector3(0f, -90f, 0f), new Vector3(0.32f, 0.42f, 0.016f), mats.YaquiCeremonialCloth, true, false);

            // 2. FOTO DEL PADRE CON VELADORA + FAMILYPHOTO OBLIGATORIA (Recámara de Mamá y burós)
            if (familyPhotoObj != null)
            {
                Transform fvis = familyPhotoObj.transform.Find("Visual");
                if (fvis != null) Object.DestroyImmediate(fvis.gameObject);
                BuildFamilyPhotoDressing(familyPhotoObj.transform, woodDark, mats);
            }
            BuildFatherPortraitAndCandle(root, new Vector3(6.52f, 0.56f, 8.22f), woodDark, bulbMat, mats);

            // Recámara Mamá extra props (colcha, chal, caja de pañuelos, espejo tocador, botellero)
            PrologueArtPassUtil.AddVisualPrim(root, "Mama_Quilt", PrimitiveType.Cube, new Vector3(7.80f, 0.45f, 7.65f), Vector3.zero, new Vector3(1.52f, 0.06f, 1.30f), mats.FabricCanvas, true);
            PrologueArtPassUtil.AddVisualPrim(root, "Mama_TissueBox", PrimitiveType.Cube, new Vector3(6.74f, 0.60f, 6.12f), new Vector3(0f, 18f, 0f), new Vector3(0.20f, 0.08f, 0.11f), mats.BrickAdobePlaster, true);
            PrologueArtPassUtil.AddVisualPrim(root, "Mama_VanityMirror", PrimitiveType.Cube, new Vector3(9.18f, 1.48f, 6.15f), new Vector3(0f, -90f, 0f), new Vector3(0.56f, 0.72f, 0.03f), woodDark, true);
            PrologueArtPassUtil.AddVisualPrim(root, "Mama_MirrorGlass", PrimitiveType.Cube, new Vector3(9.16f, 1.48f, 6.15f), new Vector3(0f, -90f, 0f), new Vector3(0.48f, 0.64f, 0.015f), mats.MirrorReflective, true, false);

            // 3. PUERTA CERRADA DE SOFI (lazo conmemorativo y repisa en pasillo)
            PrologueArtPassUtil.AddVisualPrim(root, "SofiDoor_MemorialRibbon", PrimitiveType.Cube, new Vector3(9.35f, 1.48f, 5.33f), Vector3.zero, new Vector3(0.06f, 0.24f, 0.02f), mats.YaquiCeremonialCloth, true, false);
            PrologueArtPassUtil.AddVisualPrim(root, "Hallway_RunnerRug", PrimitiveType.Cube, new Vector3(5.40f, 0.008f, 4.80f), Vector3.zero, new Vector3(5.80f, 0.012f, 0.78f), mats.FabricCanvas, true, false);

            // 4. RECÁMARA GUSTAVO: Equipo de reportero (laptop, grabadora, credencial sin marca, cables)
            BuildReporterDeskProps(root, new Vector3(2.90f, 0.74f, 8.12f), woodDark, mats);

            // 5. SALA + LLAVES CON LLAVERO + COCINA + BAÑO (densidad cada 2-3m)
            if (houseKeysObj != null) BuildKeysDressing(houseKeysObj.transform, mats);
            BuildSalaKitchenBathDetails(root, woodDark, bulbMat, mats);
        }

        private static void BuildFamilyPhotoDressing(Transform photoRoot, Material woodDark, PrologueMaterialLibrarySO mats)
        {
            Transform old = photoRoot.Find("Visual_FamilyPortrait");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var p = new GameObject("Visual_FamilyPortrait").transform;
            p.SetParent(photoRoot, false);
            p.localPosition = new Vector3(0f, 0.095f, 0f);
            p.localEulerAngles = new Vector3(-8f, 0f, 0f);

            PrologueArtPassUtil.AddVisualPrim(p, "Frame", PrimitiveType.Cube, Vector3.zero, Vector3.zero, new Vector3(0.24f, 0.19f, 0.02f), woodDark, true);
            PrologueArtPassUtil.AddVisualPrim(p, "Matte", PrimitiveType.Cube, new Vector3(0f, 0f, -0.009f), Vector3.zero, new Vector3(0.19f, 0.14f, 0.008f), mats.BrickAdobePlaster, true, false);
            // 3 siluetas: Mamá, Sofi y Gustavo joven antes del accidente
            PrologueArtPassUtil.AddVisualPrim(p, "Silhouette_Mama", PrimitiveType.Capsule, new Vector3(-0.048f, -0.01f, -0.014f), Vector3.zero, new Vector3(0.036f, 0.045f, 0.008f), woodDark, true, false);
            PrologueArtPassUtil.AddVisualPrim(p, "Silhouette_Sofi", PrimitiveType.Capsule, new Vector3(0.002f, -0.022f, -0.014f), Vector3.zero, new Vector3(0.028f, 0.032f, 0.008f), mats.PaintedMetalRust, true, false);
            PrologueArtPassUtil.AddVisualPrim(p, "Silhouette_Gustavo", PrimitiveType.Capsule, new Vector3(0.050f, -0.014f, -0.014f), Vector3.zero, new Vector3(0.033f, 0.040f, 0.008f), mats.BrickAdobePlasterDamaged, true, false);
        }

        private static void BuildFatherPortraitAndCandle(Transform root, Vector3 pos, Material woodDark, Material bulbMat, PrologueMaterialLibrarySO mats)
        {
            var g = new GameObject("Father_Memorial_FrameAndVeladora").transform;
            g.SetParent(root, false);
            g.localPosition = pos;
            PrologueArtPassUtil.AddVisualPrim(g, "Frame", PrimitiveType.Cube, new Vector3(0f, 0.105f, 0f), new Vector3(-10f, 165f, 0f), new Vector3(0.16f, 0.21f, 0.02f), woodDark, true);
            PrologueArtPassUtil.AddVisualPrim(g, "Portrait", PrimitiveType.Cube, new Vector3(0f, 0.105f, -0.01f), new Vector3(-10f, 165f, 0f), new Vector3(0.12f, 0.16f, 0.01f), mats.BrickAdobePlasterDamaged, true, false);
            PrologueArtPassUtil.AddVisualPrim(g, "Veladora_Glass", PrimitiveType.Cylinder, new Vector3(0.14f, 0.045f, -0.05f), Vector3.zero, new Vector3(0.055f, 0.045f, 0.055f), mats.GlassDirty, true, false);
            PrologueArtPassUtil.AddVisualPrim(g, "Veladora_Flame", PrimitiveType.Sphere, new Vector3(0.14f, 0.095f, -0.05f), Vector3.zero, new Vector3(0.016f, 0.024f, 0.016f), bulbMat, false, false);
            var lgo = new GameObject("Veladora_WarmGlow");
            lgo.transform.SetParent(g, false);
            lgo.transform.localPosition = new Vector3(0.14f, 0.14f, -0.05f);
            var pl = lgo.AddComponent<Light>();
            pl.type = LightType.Point; pl.range = 1.6f; pl.intensity = 0.42f; pl.color = new Color(1.0f, 0.74f, 0.36f); pl.shadows = LightShadows.None;
        }

        private static void BuildReporterDeskProps(Transform root, Vector3 deskPos, Material woodDark, PrologueMaterialLibrarySO mats)
        {
            var d = new GameObject("Visual_Reporter_Gear").transform;
            d.SetParent(root, false);
            d.localPosition = deskPos;

            // Laptop cerrada/semiabierta sin marca
            PrologueArtPassUtil.AddVisualPrim(d, "Laptop_Base", PrimitiveType.Cube, new Vector3(-0.22f, 0.010f, -0.10f), new Vector3(0f, -8f, 0f), new Vector3(0.34f, 0.016f, 0.24f), mats.PaintedMetalRust, true);
            PrologueArtPassUtil.AddVisualPrim(d, "Laptop_Screen", PrimitiveType.Cube, new Vector3(-0.20f, 0.11f, 0.02f), new Vector3(-18f, -8f, 0f), new Vector3(0.34f, 0.21f, 0.012f), mats.AsphaltRoad, true);
            // Grabadora de voz y credencial de prensa ficticia
            PrologueArtPassUtil.AddVisualPrim(d, "VoiceRecorder", PrimitiveType.Cube, new Vector3(0.24f, 0.012f, -0.18f), new Vector3(0f, 24f, 0f), new Vector3(0.055f, 0.018f, 0.11f), mats.AsphaltRoad, true);
            PrologueArtPassUtil.AddVisualPrim(d, "PressBadge_Card", PrimitiveType.Cube, new Vector3(0.36f, 0.006f, -0.06f), new Vector3(0f, -32f, 0f), new Vector3(0.085f, 0.005f, 0.055f), mats.YaquiCeremonialCloth, true, false);
            PrologueArtPassUtil.AddVisualPrim(d, "DeskLamp_WarmPool", PrimitiveType.Sphere, new Vector3(-0.52f, 0.32f, 0.08f), Vector3.zero, Vector3.one * 0.04f, mats.BrickAdobePlaster, true, false);
        }

        private static void BuildKeysDressing(Transform keysRoot, PrologueMaterialLibrarySO mats)
        {
            Transform old = keysRoot.Find("Visual_Keychain_Detail");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var k = new GameObject("Visual_Keychain_Detail").transform;
            k.SetParent(keysRoot, false);
            PrologueArtPassUtil.AddVisualPrim(k, "Keyring", PrimitiveType.Cylinder, new Vector3(-0.02f, 0.006f, 0f), Vector3.zero, new Vector3(0.036f, 0.004f, 0.036f), mats.PaintedMetalRust, false);
            PrologueArtPassUtil.AddVisualPrim(k, "KeychainTag", PrimitiveType.Cube, new Vector3(-0.065f, 0.006f, 0.015f), new Vector3(0f, 24f, 0f), new Vector3(0.065f, 0.008f, 0.028f), mats.WoodDarkWorn, false);
            PrologueArtPassUtil.AddVisualPrim(k, "KeyBlade_Car", PrimitiveType.Cube, new Vector3(0.035f, 0.005f, -0.012f), new Vector3(0f, -15f, 0f), new Vector3(0.055f, 0.004f, 0.014f), mats.PaintedMetalRust, false);
        }

        private static void AddColdCoffeeAndDishes(Transform root, Vector3 pos, Material woodDark, PrologueMaterialLibrarySO mats)
        {
            PrologueArtPassUtil.AddVisualPrim(root, "ColdCoffee_Saucer", PrimitiveType.Cylinder, pos, Vector3.zero, new Vector3(0.14f, 0.008f, 0.14f), mats.BrickAdobePlaster, true);
            PrologueArtPassUtil.AddVisualPrim(root, "ColdCoffee_Cup", PrimitiveType.Cylinder, pos + Vector3.up * 0.045f, Vector3.zero, new Vector3(0.085f, 0.042f, 0.085f), mats.FabricCanvas, true);
            PrologueArtPassUtil.AddVisualPrim(root, "ColdCoffee_Liquid", PrimitiveType.Cylinder, pos + Vector3.up * 0.078f, Vector3.zero, new Vector3(0.072f, 0.004f, 0.072f), woodDark, true, false);
            PrologueArtPassUtil.AddVisualPrim(root, "NapkinHolder", PrimitiveType.Cube, new Vector3(6.24f, 0.79f, 2.34f), new Vector3(0f, -14f, 0f), new Vector3(0.14f, 0.06f, 0.08f), mats.WoodDarkWorn, true);
        }

        private static void BuildSalaKitchenBathDetails(Transform root, Material woodDark, Material bulbMat, PrologueMaterialLibrarySO mats)
        {
            // Sala: cuadro en muro oeste, lámpara de pie con luz cálida suave y apilado de revistas
            PrologueArtPassUtil.AddVisualPrim(root, "Sala_WallFrame_A", PrimitiveType.Cube, new Vector3(0.135f, 1.58f, 2.10f), Vector3.zero, new Vector3(0.03f, 0.54f, 0.72f), woodDark, true);
            PrologueArtPassUtil.AddVisualPrim(root, "Sala_WallArt_A", PrimitiveType.Cube, new Vector3(0.148f, 1.58f, 2.10f), Vector3.zero, new Vector3(0.01f, 0.44f, 0.62f), mats.FabricCanvas, true, false);
            PrologueArtPassUtil.AddVisualPrim(root, "Sala_StandLampPost", PrimitiveType.Cylinder, new Vector3(0.55f, 0.78f, 3.65f), Vector3.zero, new Vector3(0.04f, 0.78f, 0.04f), woodDark, true);
            PrologueArtPassUtil.AddVisualPrim(root, "Sala_StandLampShade", PrimitiveType.Cylinder, new Vector3(0.55f, 1.56f, 3.65f), Vector3.zero, new Vector3(0.34f, 0.16f, 0.34f), mats.FabricCanvas, true);

            // Cocina: garrafón de agua, olla en la estufa, escurridor de trastes
            PrologueArtPassUtil.AddVisualPrim(root, "Kitchen_Garrafon", PrimitiveType.Cylinder, new Vector3(10.35f, 0.28f, 1.68f), Vector3.zero, new Vector3(0.28f, 0.28f, 0.28f), mats.GlassDirty, true);
            PrologueArtPassUtil.AddVisualPrim(root, "Kitchen_StovePot", PrimitiveType.Cylinder, new Vector3(9.35f, 0.94f, 0.48f), Vector3.zero, new Vector3(0.22f, 0.08f, 0.22f), mats.PaintedMetalRust, true);
            PrologueArtPassUtil.AddVisualPrim(root, "Kitchen_DishRack", PrimitiveType.Cube, new Vector3(8.05f, 0.91f, 0.45f), Vector3.zero, new Vector3(0.36f, 0.08f, 0.28f), mats.BrickAdobePlaster, true);

            // Baño: espejo sobre lavabo, toallero y tapete
            PrologueArtPassUtil.AddVisualPrim(root, "Bath_MirrorFrame", PrimitiveType.Cube, new Vector3(5.55f, 1.48f, 8.46f), Vector3.zero, new Vector3(0.58f, 0.74f, 0.03f), woodDark, true);
            PrologueArtPassUtil.AddVisualPrim(root, "Bath_MirrorGlass", PrimitiveType.Cube, new Vector3(5.55f, 1.48f, 8.44f), Vector3.zero, new Vector3(0.50f, 0.66f, 0.015f), mats.MirrorReflective, true, false);
            PrologueArtPassUtil.AddVisualPrim(root, "Bath_Towel", PrimitiveType.Cube, new Vector3(5.88f, 0.92f, 7.20f), Vector3.zero, new Vector3(0.04f, 0.52f, 0.36f), mats.YaquiCeremonialCloth, true);
            PrologueArtPassUtil.AddVisualPrim(root, "Bath_Mat", PrimitiveType.Cube, new Vector3(4.90f, 0.008f, 7.10f), Vector3.zero, new Vector3(0.68f, 0.012f, 0.46f), mats.FabricCanvas, true, false);
        }

        private static void AddBaseboard(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
            => PrologueArtPassUtil.AddVisualPrim(parent, name, PrimitiveType.Cube, pos, Vector3.zero, scale, mat, true, false);

        private static void AddWindowCurtains(Transform parent, Vector3 center, float yaw, Material rodMat, Material fabricMat)
        {
            var g = new GameObject($"WindowCurtain_{center.x:F0}_{center.z:F0}").transform;
            g.SetParent(parent, false);
            g.localPosition = center;
            g.localEulerAngles = new Vector3(0f, yaw, 0f);
            PrologueArtPassUtil.AddVisualPrim(g, "Rod", PrimitiveType.Cylinder, new Vector3(0f, 0.76f, 0f), new Vector3(0f, 0f, 90f), new Vector3(0.025f, 0.74f, 0.025f), rodMat, true, false);
            PrologueArtPassUtil.AddVisualPrim(g, "PanelL", PrimitiveType.Cube, new Vector3(-0.62f, 0.04f, 0.02f), Vector3.zero, new Vector3(0.24f, 1.38f, 0.04f), fabricMat, true, false);
            PrologueArtPassUtil.AddVisualPrim(g, "PanelR", PrimitiveType.Cube, new Vector3(0.62f, 0.04f, 0.02f), Vector3.zero, new Vector3(0.24f, 1.38f, 0.04f), fabricMat, true, false);
        }

        private static void ApplySurfaceMaterials(Transform root, Material tile, Material ceiling, Material dirt, Material concrete)
        {
            if (root == null) return;
            foreach (Transform t in root)
            {
                if (t.name.Contains("Floor")) PrologueArtPassUtil.ApplyMat(t.gameObject, tile);
                else if (t.name.Contains("Ceiling")) PrologueArtPassUtil.ApplyMat(t.gameObject, ceiling);
                else if (t.name.Contains("Dirt")) PrologueArtPassUtil.ApplyMat(t.gameObject, dirt);
                else if (t.name.Contains("Pad")) PrologueArtPassUtil.ApplyMat(t.gameObject, concrete);
            }
        }

        private static void ApplyWallMaterials(Transform root, Material wallMat, Material woodMat, Material metalMat)
        {
            if (root == null) return;
            foreach (Transform t in root)
            {
                if (t.name.Contains("Door")) continue;
                if (t.name.Contains("Gate")) PrologueArtPassUtil.ApplyMatByPrefix(t, "", metalMat, true);
                else if (t.name.Contains("Roof")) PrologueArtPassUtil.ApplyMatByPrefix(t, "", metalMat, true);
                else if (t.name.Contains("Wall") || t.name.Contains("Patio"))
                {
                    foreach (Renderer r in t.GetComponentsInChildren<Renderer>(true))
                    {
                        if (r.sharedMaterial != null && r.sharedMaterial.name.Contains("Glass")) continue;
                        r.sharedMaterial = r.name.Contains("Frame") ? woodMat : wallMat;
                    }
                }
            }
        }
    }
}
#endif
