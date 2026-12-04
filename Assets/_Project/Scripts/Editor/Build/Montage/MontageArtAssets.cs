#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Materiales y texturas pintadas persistentes exclusivas para los 9 sets de MONTAGE_01.
    /// Todos los assets cumplen nombre de archivo == asset.name y conservan GUID al regenerar.
    /// </summary>
    public static class MontageArtAssets
    {
        public const string TexDir = "Assets/_Project/Art/Textures/Montage";
        public const string MatDir = "Assets/_Project/Art/Materials/Montage";

        public sealed class Bundle
        {
            public Material RoadStripeYellow;
            public Material RoadShoulderGravel;
            public Material PoliceDarkNavy;
            public Material PoliceGoldTrim;
            public Material CordonTapeYellow;
            public Material VestOrange;
            public Material VestLime;
            public Material EmissiveRed;
            public Material EmissiveBlue;
            public Material EmissiveAmber;
            public Material PosterSofi;
            public Material PosterKike;
            public Material PosterCarlitos;
            public Material PosterAlexito;
            public Material PosterJuanda;
            public Material Newspaper1999;
            public Material Newspaper2003;
            public Material Newspaper2007;
            public Material Newspaper2011;
            public Material FramedSofiPhoto;
            public Material ChildDrawingBus;
            public Material ChildDrawingDeer;
            public Material SonoraMap;
            public Material DustCleanSpot;
            public Material DustyWoodTop;
            public Material QuiltPink;
            public Material MotherBlueSweater;
            public Material RainGlassPane;
            public Material CorridorSignage;
            public Material DarkBackdrop;
            public Material NeonClinicCold;
        }

        public static Bundle BuildOrLoad(MaterialFactory.MaterialLibrary baseMats)
        {
            BuildReflect.EnsureDir(TexDir);
            BuildReflect.EnsureDir(MatDir);
            Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? baseMats.PlasterOchre.shader;

            var b = new Bundle
            {
                RoadStripeYellow = CreateLitSolidMat("M_Montage_RoadStripe", lit, new Color(0.84f, 0.66f, 0.24f), 0.12f),
                RoadShoulderGravel = CreateLitSolidMat("M_Montage_ShoulderGravel", lit, new Color(0.42f, 0.36f, 0.30f), 0.05f),
                PoliceDarkNavy = CreateLitSolidMat("M_Montage_PoliceNavy", lit, new Color(0.11f, 0.14f, 0.20f), 0.32f),
                PoliceGoldTrim = CreateLitSolidMat("M_Montage_PoliceTrim", lit, new Color(0.76f, 0.68f, 0.44f), 0.25f),
                CordonTapeYellow = CreateLitSolidMat("M_Montage_CordonTape", lit, new Color(0.88f, 0.72f, 0.16f), 0.18f),
                VestOrange = CreateLitSolidMat("M_Montage_VestOrange", lit, new Color(0.84f, 0.38f, 0.14f), 0.2f),
                VestLime = CreateLitSolidMat("M_Montage_VestLime", lit, new Color(0.68f, 0.78f, 0.20f), 0.2f),
                EmissiveRed = CreateEmissiveMat("M_Montage_EmissiveRed", lit, new Color(0.75f, 0.12f, 0.10f), new Color(2.4f, 0.3f, 0.22f)),
                EmissiveBlue = CreateEmissiveMat("M_Montage_EmissiveBlue", lit, new Color(0.16f, 0.34f, 0.80f), new Color(0.35f, 0.9f, 2.5f)),
                EmissiveAmber = CreateEmissiveMat("M_Montage_EmissiveAmber", lit, new Color(0.85f, 0.56f, 0.14f), new Color(2.2f, 1.35f, 0.3f)),
                PosterSofi = CreateGraphicMat("M_Montage_PosterSofi", lit, GeneratePosterTex("TEX_Poster_Sofi", "SOFI", new Color(0.84f, 0.78f, 0.68f), new Color(0.72f, 0.28f, 0.24f), 11)),
                PosterKike = CreateGraphicMat("M_Montage_PosterKike", lit, GeneratePosterTex("TEX_Poster_Kike", "KIKE", new Color(0.82f, 0.77f, 0.69f), new Color(0.24f, 0.34f, 0.44f), 23)),
                PosterCarlitos = CreateGraphicMat("M_Montage_PosterCarlitos", lit, GeneratePosterTex("TEX_Poster_Carlitos", "CARLITOS", new Color(0.80f, 0.76f, 0.67f), new Color(0.46f, 0.34f, 0.22f), 37)),
                PosterAlexito = CreateGraphicMat("M_Montage_PosterAlexito", lit, GeneratePosterTex("TEX_Poster_Alexito", "ALEXITO", new Color(0.83f, 0.79f, 0.72f), new Color(0.32f, 0.40f, 0.28f), 49)),
                PosterJuanda = CreateGraphicMat("M_Montage_PosterJuanda", lit, GeneratePosterTex("TEX_Poster_Juanda", "JUANDA", new Color(0.79f, 0.74f, 0.65f), new Color(0.48f, 0.26f, 0.22f), 61)),
                Newspaper1999 = CreateGraphicMat("M_Montage_News1999", lit, GenerateNewspaperTex("TEX_News_1999", 1999, new Color(0.82f, 0.78f, 0.70f))),
                Newspaper2003 = CreateGraphicMat("M_Montage_News2003", lit, GenerateNewspaperTex("TEX_News_2003", 2003, new Color(0.77f, 0.73f, 0.63f))),
                Newspaper2007 = CreateGraphicMat("M_Montage_News2007", lit, GenerateNewspaperTex("TEX_News_2007", 2007, new Color(0.72f, 0.67f, 0.56f))),
                Newspaper2011 = CreateGraphicMat("M_Montage_News2011", lit, GenerateNewspaperTex("TEX_News_2011", 2011, new Color(0.68f, 0.62f, 0.50f))),
                FramedSofiPhoto = CreateGraphicMat("M_Montage_FramedSofi", lit, GeneratePortraitTex("TEX_Photo_Sofi", new Color(0.78f, 0.66f, 0.48f))),
                ChildDrawingBus = CreateGraphicMat("M_Montage_DrawBus", lit, GenerateDrawingTex("TEX_Draw_Bus", false)),
                ChildDrawingDeer = CreateGraphicMat("M_Montage_DrawDeer", lit, GenerateDrawingTex("TEX_Draw_Deer", true)),
                SonoraMap = CreateGraphicMat("M_Montage_SonoraMap", lit, GenerateMapTex("TEX_Sonora_Map")),
                DustCleanSpot = CreateLitSolidMat("M_Montage_CleanSpot", lit, new Color(0.46f, 0.34f, 0.23f), 0.38f),
                DustyWoodTop = CreateLitSolidMat("M_Montage_DustyWood", lit, new Color(0.56f, 0.50f, 0.43f), 0.06f),
                QuiltPink = CreateLitSolidMat("M_Montage_QuiltSofi", lit, new Color(0.62f, 0.44f, 0.40f), 0.08f),
                MotherBlueSweater = CreateLitSolidMat("M_Montage_MomSweater", lit, new Color(0.32f, 0.38f, 0.44f), 0.08f),
                RainGlassPane = CreateTransparentMat("M_Montage_RainGlass", lit, new Color(0.18f, 0.22f, 0.26f, 0.38f), 0.92f),
                CorridorSignage = CreateLitSolidMat("M_Montage_Signage", lit, new Color(0.72f, 0.78f, 0.80f), 0.25f),
                DarkBackdrop = CreateLitSolidMat("M_Montage_DarkBackdrop", lit, new Color(0.05f, 0.055f, 0.065f), 0.1f),
                NeonClinicCold = CreateEmissiveMat("M_Montage_NeonCold", lit, new Color(0.84f, 0.92f, 0.96f), new Color(1.55f, 1.75f, 1.90f))
            };
            AssetDatabase.SaveAssets();
            return b;
        }

        private static Material CreateLitSolidMat(string name, Shader s, Color col, float smoothness)
        {
            string path = $"{MatDir}/{name}.mat";
            Material m = LoadOrCreateMat(path, name, s);
            m.SetColor("_BaseColor", col);
            m.SetFloat("_Smoothness", smoothness);
            m.SetFloat("_Metallic", 0f);
            m.enableInstancing = true;
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material CreateGraphicMat(string name, Shader s, Texture2D tex)
        {
            string path = $"{MatDir}/{name}.mat";
            Material m = LoadOrCreateMat(path, name, s);
            m.SetColor("_BaseColor", Color.white);
            if (tex != null) m.SetTexture("_BaseMap", tex);
            m.SetFloat("_Smoothness", 0.10f);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material CreateEmissiveMat(string name, Shader s, Color col, Color emission)
        {
            string path = $"{MatDir}/{name}.mat";
            Material m = LoadOrCreateMat(path, name, s);
            m.SetColor("_BaseColor", col);
            m.SetFloat("_Smoothness", 0.6f);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emission);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material CreateTransparentMat(string name, Shader s, Color col, float smoothness)
        {
            string path = $"{MatDir}/{name}.mat";
            Material m = LoadOrCreateMat(path, name, s);
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = 3000;
            m.SetColor("_BaseColor", col);
            m.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material LoadOrCreateMat(string path, string name, Shader s)
        {
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(s); m.name = name; AssetDatabase.CreateAsset(m, path); }
            else if (m.shader != s) m.shader = s;
            m.name = name;
            return m;
        }

        private static Texture2D GeneratePosterTex(string name, string childTag, Color paperCol, Color bandCol, int seed)
        {
            const int W = 128, H = 176;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
            FillPaperNoise(tex, W, H, paperCol, seed);
            FillRect(tex, 6, H - 30, W - 12, 22, bandCol);
            // Marco foto central + silueta infantil stylized + líneas texto y "000-000-0000" simuladas
            FillRect(tex, 26, 62, W - 52, 74, new Color(0.90f, 0.87f, 0.81f));
            FillRect(tex, 32, 68, W - 64, 62, new Color(0.56f, 0.46f, 0.36f));
            FillCircle(tex, W / 2, 108, 12, new Color(0.24f, 0.18f, 0.14f));
            FillRect(tex, W / 2 - 14, 70, 28, 24, new Color(0.32f, 0.24f, 0.20f));
            FillRect(tex, 22, 42, W - 44, 8, new Color(0.18f, 0.16f, 0.15f));
            FillRect(tex, 30, 26, W - 60, 6, new Color(0.28f, 0.24f, 0.22f));
            FillRect(tex, 24, 12, W - 48, 8, bandCol);
            return PersistPngTexture(name, tex);
        }

        private static Texture2D GenerateNewspaperTex(string name, int year, Color paperCol)
        {
            const int W = 160, H = 128;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
            FillPaperNoise(tex, W, H, paperCol, year);
            FillRect(tex, 8, H - 22, W - 16, 14, new Color(0.14f, 0.13f, 0.12f));
            // Indicador visual progresivo de año (barras laterales que cambian entre ediciones)
            int bars = ((year - 1995) / 4) + 1;
            for (int i = 0; i < bars; i++) FillRect(tex, 12 + i * 14, H - 36, 10, 8, new Color(0.62f, 0.24f, 0.18f));
            FillRect(tex, 8, 16, 68, 62, new Color(0.38f, 0.34f, 0.30f));
            for (int row = 0; row < 5; row++) FillRect(tex, 84, 20 + row * 12, 66, 5, new Color(0.26f, 0.24f, 0.22f));
            return PersistPngTexture(name, tex);
        }

        private static Texture2D GeneratePortraitTex(string name, Color tint)
        {
            const int W = 128, H = 128;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
            FillPaperNoise(tex, W, H, tint, 91);
            FillRect(tex, 10, 10, W - 20, H - 20, new Color(0.82f, 0.72f, 0.56f));
            FillCircle(tex, W / 2, 74, 18, new Color(0.32f, 0.22f, 0.16f));
            FillCircle(tex, W / 2, 71, 13, new Color(0.76f, 0.58f, 0.44f));
            FillRect(tex, W / 2 - 20, 22, 40, 32, new Color(0.68f, 0.42f, 0.36f));
            return PersistPngTexture(name, tex);
        }

        private static Texture2D GenerateDrawingTex(string name, bool deer)
        {
            const int W = 128, H = 96;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
            FillPaperNoise(tex, W, H, new Color(0.91f, 0.87f, 0.78f), deer ? 7 : 5);
            Color crayon = deer ? new Color(0.56f, 0.30f, 0.18f) : new Color(0.24f, 0.42f, 0.64f);
            if (!deer)
            {
                FillRect(tex, 24, 30, 80, 34, crayon);
                FillCircle(tex, 40, 28, 8, Color.black);
                FillCircle(tex, 88, 28, 8, Color.black);
            }
            else
            {
                FillRect(tex, 42, 34, 42, 20, crayon);
                FillRect(tex, 74, 48, 12, 24, crayon);
                FillRect(tex, 44, 16, 6, 20, crayon);
                FillRect(tex, 74, 16, 6, 20, crayon);
            }
            return PersistPngTexture(name, tex);
        }

        private static Texture2D GenerateMapTex(string name)
        {
            const int W = 160, H = 128;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
            FillPaperNoise(tex, W, H, new Color(0.80f, 0.74f, 0.60f), 104);
            for (int i = 0; i < W; i++) FillRect(tex, i, 24 + (int)(Mathf.Sin(i * 0.04f) * 14f), 2, 3, new Color(0.44f, 0.28f, 0.20f));
            FillCircle(tex, 54, 72, 6, new Color(0.75f, 0.22f, 0.18f));
            FillCircle(tex, 108, 48, 6, new Color(0.75f, 0.22f, 0.18f));
            return PersistPngTexture(name, tex);
        }

        private static Texture2D PersistPngTexture(string name, Texture2D tex)
        {
            tex.Apply(false, false);
            string path = $"{TexDir}/{name}.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static void FillPaperNoise(Texture2D tex, int w, int h, Color c, int seed)
        {
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float n = (Mathf.PerlinNoise((x + seed) * 0.12f, (y + seed) * 0.12f) - 0.5f) * 0.08f;
                tex.SetPixel(x, y, new Color(Mathf.Clamp01(c.r + n), Mathf.Clamp01(c.g + n), Mathf.Clamp01(c.b + n)));
            }
        }

        private static void FillRect(Texture2D tex, int rx, int ry, int rw, int rh, Color col)
        {
            int x1 = Mathf.Clamp(rx + rw, 0, tex.width), y1 = Mathf.Clamp(ry + rh, 0, tex.height);
            for (int y = Mathf.Max(0, ry); y < y1; y++)
            for (int x = Mathf.Max(0, rx); x < x1; x++) tex.SetPixel(x, y, col);
        }

        private static void FillCircle(Texture2D tex, int cx, int cy, int r, Color col)
        {
            for (int y = cy - r; y <= cy + r; y++)
            for (int x = cx - r; x <= cx + r; x++)
            {
                if (x >= 0 && x < tex.width && y >= 0 && y < tex.height && (x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r)
                    tex.SetPixel(x, y, col);
            }
        }
    }
}
#endif
