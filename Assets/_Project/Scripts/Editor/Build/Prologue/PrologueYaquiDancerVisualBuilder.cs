#if UNITY_EDITOR
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye la silueta respetuosa y culturalmente fiel del Danzante Yaqui del Venado:
    /// en PR02 como monumento/estatua ceremonial de piedra (isStatic=false para Pivot_StatueFall)
    /// y en PR03 como figura distante preservando exactamente Eye_L / Eye_R con emisión roja.
    /// </summary>
    public static class PrologueYaquiDancerVisualBuilder
    {
        private static readonly string[] BlockoutPartNames =
        {
            "Leg_L", "Leg_R", "Torso", "Arm_L", "Arm_R", "Head_Venado", "Antler_L", "Antler_R"
        };

        public static void BuildStatueVisual(Transform statueRoot, float totalHeight, PrologueMaterialLibrarySO mats)
        {
            if (statueRoot == null || mats == null) return;
            HideBlockoutBody(statueRoot, mats.YaquiStatueStone);

            Transform prev = statueRoot.Find("Visual_YaquiStatue");
            if (prev != null) Object.DestroyImmediate(prev.gameObject);

            var vis = new GameObject("Visual_YaquiStatue").transform;
            vis.SetParent(statueRoot, false);
            vis.gameObject.isStatic = false;

            float s = totalHeight / 2.20f;
            Material stone = mats.YaquiStatueStone;
            Material stoneTrim = mats.PedestalConcrete;

            PrologueArtPassUtil.AddVisualPrim(vis, "Plinth", PrimitiveType.Cube, new Vector3(0f, 0.08f * s, 0f), Vector3.zero, new Vector3(0.86f * s, 0.16f * s, 0.86f * s), stoneTrim, false);
            var bodyRoot = new GameObject("DancerBody").transform;
            bodyRoot.SetParent(vis, false);
            bodyRoot.localPosition = new Vector3(0f, 0.16f * s, 0f);
            BuildCommonDancerGeometry(bodyRoot, s, skinMat: stone, clothMat: stone, sashMat: stoneTrim, deerWoodMat: stone, antlerMat: stoneTrim);
            PrologueArtPassUtil.SetStaticRecursive(statueRoot.gameObject, false);
        }

        public static void BuildLivingDancerVisual(
            Transform dancerRoot, float totalHeight, MUUKIA_StyleProfile style, PrologueMaterialLibrarySO mats)
        {
            if (dancerRoot == null || mats == null) return;
            Material skin = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Characters/M_Char_Skin.mat", mats.WoodDarkWornDamaged);
            Material cloth = mats.YaquiCeremonialClothDamaged;
            Material sash = mats.FabricCanvasDamaged;
            Material wood = style != null && style.MesquiteBark != null ? style.MesquiteBark : mats.WoodDarkWornDamaged;
            Material antlerMat = mats.YaquiStatueStoneDamaged;

            HideBlockoutBody(dancerRoot, cloth);

            Transform prev = dancerRoot.Find("Visual_YaquiLiving");
            if (prev != null) Object.DestroyImmediate(prev.gameObject);

            float s = (totalHeight / 2.20f) * 1.08f;
            Transform eyeL = dancerRoot.Find("Eye_L");
            Transform eyeR = dancerRoot.Find("Eye_R");
            ConfigureEye(eyeL, new Vector3(-0.048f * s, 1.76f * s, 0.24f * s), s, mats.DancerRedEyesEmissive);
            ConfigureEye(eyeR, new Vector3(0.048f * s, 1.76f * s, 0.24f * s), s, mats.DancerRedEyesEmissive);

            var vis = new GameObject("Visual_YaquiLiving").transform;
            vis.SetParent(dancerRoot, false);
            vis.localRotation = Quaternion.Euler(7f, 0f, 0f);
            vis.gameObject.isStatic = false;

            BuildCommonDancerGeometry(vis, s, skin, cloth, sash, wood, antlerMat);

            var eyeRim = new GameObject("Dancer_EyeRimLight");
            eyeRim.transform.SetParent(vis, false);
            eyeRim.transform.localPosition = new Vector3(0f, 1.78f * s, 0.34f * s);
            var pl = eyeRim.AddComponent<Light>();
            pl.type = LightType.Point;
            pl.color = new Color(1f, 0.08f, 0.06f);
            pl.intensity = 2.4f;
            pl.range = 4.2f;
            pl.shadows = LightShadows.None;

            PrologueArtPassUtil.SetStaticRecursive(dancerRoot.gameObject, false);
        }

        private static void BuildCommonDancerGeometry(
            Transform vis, float s, Material skinMat, Material clothMat, Material sashMat,
            Material deerWoodMat, Material antlerMat)
        {
            // Postura ceremonial equilibrada con rodillas ligeramente flexionadas y tenábaris en pantorrillas (pies en Y=0)
            PrologueArtPassUtil.AddVisualPrim(vis, "Foot_L", PrimitiveType.Cube, new Vector3(-0.18f * s, 0.04f * s, 0.04f * s), new Vector3(0f, -8f, 0f), new Vector3(0.11f * s, 0.08f * s, 0.22f * s), deerWoodMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Foot_R", PrimitiveType.Cube, new Vector3(0.18f * s, 0.04f * s, 0.02f * s), new Vector3(0f, 8f, 0f), new Vector3(0.11f * s, 0.08f * s, 0.22f * s), deerWoodMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Calf_L", PrimitiveType.Cylinder, new Vector3(-0.17f * s, 0.34f * s, 0f), Vector3.zero, new Vector3(0.12f * s, 0.26f * s, 0.12f * s), skinMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Calf_R", PrimitiveType.Cylinder, new Vector3(0.17f * s, 0.34f * s, 0f), Vector3.zero, new Vector3(0.12f * s, 0.26f * s, 0.12f * s), skinMat, false);

            // Coyoleras / Tenábaris (hileras de capullos en ambas piernas)
            for (int r = 0; r < 3; r++)
            {
                float ry = (0.18f + r * 0.09f) * s;
                PrologueArtPassUtil.AddVisualPrim(vis, "Tenabaris_L_" + r, PrimitiveType.Cylinder, new Vector3(-0.17f * s, ry, 0f), Vector3.zero, new Vector3(0.16f * s, 0.028f * s, 0.16f * s), antlerMat, false);
                PrologueArtPassUtil.AddVisualPrim(vis, "Tenabaris_R_" + r, PrimitiveType.Cylinder, new Vector3(0.17f * s, ry, 0f), Vector3.zero, new Vector3(0.16f * s, 0.028f * s, 0.16f * s), antlerMat, false);
            }

            // Falda ceremonial plisada + faja de cintura con coyoles
            PrologueArtPassUtil.AddVisualPrim(vis, "Skirt_Core", PrimitiveType.Cylinder, new Vector3(0f, 0.72f * s, 0f), Vector3.zero, new Vector3(0.46f * s, 0.28f * s, 0.36f * s), clothMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Skirt_PleatL", PrimitiveType.Cube, new Vector3(-0.16f * s, 0.70f * s, 0.02f * s), new Vector3(0f, 0f, -8f), new Vector3(0.18f * s, 0.50f * s, 0.28f * s), clothMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Skirt_PleatR", PrimitiveType.Cube, new Vector3(0.16f * s, 0.70f * s, 0.02f * s), new Vector3(0f, 0f, 8f), new Vector3(0.18f * s, 0.50f * s, 0.28f * s), clothMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Faja_Sash", PrimitiveType.Cylinder, new Vector3(0f, 0.99f * s, 0f), Vector3.zero, new Vector3(0.42f * s, 0.06f * s, 0.30f * s), sashMat, false);

            // Torso y cinta cruzada ceremonial
            PrologueArtPassUtil.AddVisualPrim(vis, "Torso_Chest", PrimitiveType.Cylinder, new Vector3(0f, 1.28f * s, 0f), Vector3.zero, new Vector3(0.40f * s, 0.26f * s, 0.26f * s), skinMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "CrossRibbon_A", PrimitiveType.Cube, new Vector3(0f, 1.28f * s, 0.02f * s), new Vector3(0f, 0f, 44f), new Vector3(0.06f * s, 0.52f * s, 0.26f * s), clothMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "CrossRibbon_B", PrimitiveType.Cube, new Vector3(0f, 1.28f * s, 0.02f * s), new Vector3(0f, 0f, -44f), new Vector3(0.06f * s, 0.52f * s, 0.26f * s), clothMat, false);

            // Brazos en postura digna de danza con sonajas (sena/ayale)
            PrologueArtPassUtil.AddVisualPrim(vis, "Arm_UpperL", PrimitiveType.Cylinder, new Vector3(-0.29f * s, 1.38f * s, 0.05f * s), new Vector3(22f, 0f, 34f), new Vector3(0.10f * s, 0.19f * s, 0.10f * s), skinMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Arm_ForeL", PrimitiveType.Cylinder, new Vector3(-0.37f * s, 1.22f * s, 0.20f * s), new Vector3(58f, 14f, 8f), new Vector3(0.085f * s, 0.18f * s, 0.085f * s), skinMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Sena_RattleL", PrimitiveType.Sphere, new Vector3(-0.40f * s, 1.15f * s, 0.34f * s), Vector3.zero, new Vector3(0.12f * s, 0.13f * s, 0.12f * s), deerWoodMat, false);

            PrologueArtPassUtil.AddVisualPrim(vis, "Arm_UpperR", PrimitiveType.Cylinder, new Vector3(0.29f * s, 1.42f * s, 0.08f * s), new Vector3(28f, 0f, -38f), new Vector3(0.10f * s, 0.19f * s, 0.10f * s), skinMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Arm_ForeR", PrimitiveType.Cylinder, new Vector3(0.36f * s, 1.34f * s, 0.26f * s), new Vector3(72f, -12f, -6f), new Vector3(0.085f * s, 0.18f * s, 0.085f * s), skinMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Sena_RattleR", PrimitiveType.Sphere, new Vector3(0.38f * s, 1.38f * s, 0.42f * s), Vector3.zero, new Vector3(0.12f * s, 0.13f * s, 0.12f * s), deerWoodMat, false);

            // Cabeza con pañuelo ceremonial y cabeza de venado encima con astas ramificadas
            PrologueArtPassUtil.AddVisualPrim(vis, "Neck", PrimitiveType.Cylinder, new Vector3(0f, 1.59f * s, 0f), Vector3.zero, new Vector3(0.11f * s, 0.07f * s, 0.11f * s), skinMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Head_Human", PrimitiveType.Sphere, new Vector3(0f, 1.73f * s, 0.01f * s), Vector3.zero, new Vector3(0.21f * s, 0.24f * s, 0.22f * s), skinMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Head_PanueloMask", PrimitiveType.Sphere, new Vector3(0f, 1.67f * s, 0.025f * s), Vector3.zero, new Vector3(0.22f * s, 0.13f * s, 0.23f * s), clothMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Head_CrownCloth", PrimitiveType.Cylinder, new Vector3(0f, 1.84f * s, 0f), Vector3.zero, new Vector3(0.22f * s, 0.045f * s, 0.23f * s), clothMat, false);

            // Cabeza de venado montada con respeto y balance
            PrologueArtPassUtil.AddVisualPrim(vis, "Deer_Skull", PrimitiveType.Sphere, new Vector3(0f, 1.94f * s, 0.02f * s), new Vector3(8f, 0f, 0f), new Vector3(0.20f * s, 0.16f * s, 0.26f * s), deerWoodMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Deer_Snout", PrimitiveType.Cylinder, new Vector3(0f, 1.91f * s, 0.20f * s), new Vector3(78f, 0f, 0f), new Vector3(0.095f * s, 0.15f * s, 0.11f * s), deerWoodMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Deer_EarL", PrimitiveType.Sphere, new Vector3(-0.15f * s, 2.00f * s, -0.02f * s), new Vector3(-12f, 0f, 52f), new Vector3(0.055f * s, 0.16f * s, 0.03f * s), deerWoodMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, "Deer_EarR", PrimitiveType.Sphere, new Vector3(0.15f * s, 2.00f * s, -0.02f * s), new Vector3(-12f, 0f, -52f), new Vector3(0.055f * s, 0.16f * s, 0.03f * s), deerWoodMat, false);

            // Cornamenta ramificada (visibilidad fuerte a 300 m sin caricatura)
            BuildAntlerSide(vis, -1f, s, antlerMat);
            BuildAntlerSide(vis, 1f, s, antlerMat);
        }

        private static void BuildAntlerSide(Transform vis, float sign, float s, Material antlerMat)
        {
            string tag = sign < 0f ? "L" : "R";
            PrologueArtPassUtil.AddVisualPrim(vis, $"Antler_Main_{tag}", PrimitiveType.Cylinder,
                new Vector3(sign * 0.16f * s, 2.18f * s, -0.01f * s), new Vector3(-10f, 0f, -sign * 26f),
                new Vector3(0.042f * s, 0.22f * s, 0.042f * s), antlerMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, $"Antler_Upper_{tag}", PrimitiveType.Cylinder,
                new Vector3(sign * 0.30f * s, 2.40f * s, -0.03f * s), new Vector3(12f, 0f, -sign * 14f),
                new Vector3(0.032f * s, 0.16f * s, 0.032f * s), antlerMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, $"Antler_TineFront_{tag}", PrimitiveType.Cylinder,
                new Vector3(sign * 0.21f * s, 2.26f * s, 0.11f * s), new Vector3(36f, 0f, -sign * 18f),
                new Vector3(0.024f * s, 0.12f * s, 0.024f * s), antlerMat, false);
            PrologueArtPassUtil.AddVisualPrim(vis, $"Antler_TineMid_{tag}", PrimitiveType.Cylinder,
                new Vector3(sign * 0.36f * s, 2.34f * s, 0.05f * s), new Vector3(18f, 0f, -sign * 34f),
                new Vector3(0.022f * s, 0.11f * s, 0.022f * s), antlerMat, false);
        }

        private static void HideBlockoutBody(Transform root, Material safeFallbackMat)
        {
            for (int i = 0; i < BlockoutPartNames.Length; i++)
            {
                Transform t = root.Find(BlockoutPartNames[i]);
                if (t != null) PrologueArtPassUtil.HideRendererKeepCollider(t.gameObject, safeFallbackMat);
            }
        }

        private static void ConfigureEye(Transform eye, Vector3 localPos, float s, Material eyeMat)
        {
            if (eye == null) return;
            eye.localPosition = localPos;
            eye.localScale = new Vector3(0.045f * s, 0.035f * s, 0.04f * s);
            eye.gameObject.isStatic = false;
            PrologueArtPassUtil.ApplyMat(eye.gameObject, eyeMat);
        }
    }
}
#endif
