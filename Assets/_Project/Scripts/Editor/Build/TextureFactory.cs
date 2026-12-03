#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Genera texturas PBR procedurales tileables (Albedo, Normal, MaskMap RGBA, DecayMask RGB),
    /// mapa de vidrio sucio, máscara grunge, suciedad de lente, sprite redondeado UI 9-slice y VFX de polvo.
    /// </summary>
    public static class TextureFactory
    {
        public const string TexArchDir = "Assets/_Project/Art/Textures/Architecture";
        public const string TexPropsDir = "Assets/_Project/Art/Textures/Props";
        public const string TexCharDir = "Assets/_Project/Art/Textures/Characters";
        public const string TexUIDir = "Assets/_Project/Art/Textures/UI";
        public const string TexVfxDir = "Assets/_Project/Art/Textures/VFX";

        public readonly struct PbrTextureSet
        {
            public readonly Texture2D Albedo;
            public readonly Texture2D Normal;
            public readonly Texture2D MaskMap;
            public readonly Texture2D DecayMask;

            public PbrTextureSet(Texture2D a, Texture2D n, Texture2D m, Texture2D d)
            {
                Albedo = a;
                Normal = n;
                MaskMap = m;
                DecayMask = d;
            }
        }

        public sealed class TextureLibrary
        {
            public PbrTextureSet PlasterOchre;
            public PbrTextureSet PlasterHallway;
            public PbrTextureSet ConcreteBlock;
            public PbrTextureSet TileFloor;
            public PbrTextureSet ConcretePatio;
            public PbrTextureSet DirtSonora;
            public PbrTextureSet WoodWorn;
            public PbrTextureSet WoodDoor;
            public PbrTextureSet FabricDomestic;
            public PbrTextureSet MetalBrushed;
            public PbrTextureSet MetalRust;
            public PbrTextureSet SkinNatural;
            public PbrTextureSet PaperPrinted;
            public PbrTextureSet GlassDirty;

            public Texture2D GrungeMaskTex;
            public Texture2D LensDirtTex;
            public Texture2D SunRayTex;
            public Texture2D DustMoteTex;
            public Sprite RoundedFrameSprite;
        }

        private enum SurfacePattern { Plaster, Block, Tile, Wood, Fabric, Metal, Dirt, Skin, Paper, DirtyGlass }

        public static TextureLibrary BuildAllTextures(bool forceRegenerate = false)
        {
            BuildReflect.EnsureDir(TexArchDir);
            BuildReflect.EnsureDir(TexPropsDir);
            BuildReflect.EnsureDir(TexCharDir);
            BuildReflect.EnsureDir(TexUIDir);
            BuildReflect.EnsureDir(TexVfxDir);

            var lib = new TextureLibrary
            {
                PlasterOchre = BuildPbrSet(TexArchDir, "Plaster_Ochre", SurfacePattern.Plaster, new Color(0.75f, 0.70f, 0.60f), 0.0f, 0.20f, 11, 256, forceRegenerate),
                PlasterHallway = BuildPbrSet(TexArchDir, "Plaster_Hallway", SurfacePattern.Plaster, new Color(0.62f, 0.59f, 0.53f), 0.0f, 0.16f, 17, 256, forceRegenerate),
                ConcreteBlock = BuildPbrSet(TexArchDir, "ConcreteBlock", SurfacePattern.Block, new Color(0.56f, 0.52f, 0.46f), 0.0f, 0.16f, 23, 256, forceRegenerate),
                TileFloor = BuildPbrSet(TexArchDir, "Tile_Domestic", SurfacePattern.Tile, new Color(0.64f, 0.59f, 0.51f), 0.0f, 0.44f, 37, 256, forceRegenerate),
                ConcretePatio = BuildPbrSet(TexArchDir, "Concrete_Patio", SurfacePattern.Plaster, new Color(0.46f, 0.43f, 0.39f), 0.0f, 0.22f, 41, 256, forceRegenerate),
                DirtSonora = BuildPbrSet(TexArchDir, "Dirt_Sonora", SurfacePattern.Dirt, new Color(0.44f, 0.34f, 0.23f), 0.0f, 0.10f, 53, 256, forceRegenerate),
                WoodWorn = BuildPbrSet(TexPropsDir, "Wood_Worn", SurfacePattern.Wood, new Color(0.39f, 0.25f, 0.15f), 0.0f, 0.36f, 67, 256, forceRegenerate),
                WoodDoor = BuildPbrSet(TexArchDir, "Wood_Door", SurfacePattern.Wood, new Color(0.48f, 0.33f, 0.20f), 0.0f, 0.40f, 73, 256, forceRegenerate),
                FabricDomestic = BuildPbrSet(TexPropsDir, "Fabric_Domestic", SurfacePattern.Fabric, new Color(0.52f, 0.46f, 0.39f), 0.0f, 0.12f, 79, 256, forceRegenerate),
                MetalBrushed = BuildPbrSet(TexPropsDir, "Metal_Brushed", SurfacePattern.Metal, new Color(0.65f, 0.66f, 0.65f), 0.78f, 0.58f, 97, 256, forceRegenerate),
                MetalRust = BuildPbrSet(TexArchDir, "Metal_RustCorrugated", SurfacePattern.Metal, new Color(0.44f, 0.35f, 0.30f), 0.62f, 0.32f, 109, 256, forceRegenerate),
                SkinNatural = BuildPbrSet(TexCharDir, "Skin_Natural", SurfacePattern.Skin, new Color(0.75f, 0.59f, 0.48f), 0.0f, 0.28f, 127, 256, forceRegenerate),
                PaperPrinted = BuildPbrSet(TexPropsDir, "Paper_Printed", SurfacePattern.Paper, new Color(0.86f, 0.81f, 0.70f), 0.0f, 0.16f, 149, 256, forceRegenerate),
                GlassDirty = BuildPbrSet(TexArchDir, "Glass_Dirty", SurfacePattern.DirtyGlass, new Color(0.78f, 0.82f, 0.80f), 0.0f, 0.82f, 163, 256, forceRegenerate),

                GrungeMaskTex = EnsureUtilityTexture(TexUIDir + "/TEX_UI_GrungeMask.png", 256, TextureWrapMode.Repeat, SpriteImportMode.None, forceRegenerate, BuildGrungePixel),
                LensDirtTex = EnsureUtilityTexture(TexUIDir + "/TEX_Camcorder_LensDirt.png", 256, TextureWrapMode.Clamp, SpriteImportMode.None, forceRegenerate, BuildLensDirtPixel),
                SunRayTex = EnsureUtilityTexture(TexVfxDir + "/TEX_VFX_SunRay.png", 128, TextureWrapMode.Repeat, SpriteImportMode.None, forceRegenerate, BuildSunNoisePixel),
                DustMoteTex = EnsureUtilityTexture(TexVfxDir + "/TEX_VFX_DustMote.png", 64, TextureWrapMode.Clamp, SpriteImportMode.None, forceRegenerate, BuildDustMotePixel)
            };

            string roundedPath = TexUIDir + "/TEX_UI_RoundedFrame.png";
            EnsureUtilityTexture(roundedPath, 256, TextureWrapMode.Clamp, SpriteImportMode.Single, forceRegenerate, BuildRoundedFramePixel, new Vector4(36f, 36f, 36f, 36f));
            lib.RoundedFrameSprite = AssetDatabase.LoadAssetAtPath<Sprite>(roundedPath);
            return lib;
        }

        private static PbrTextureSet BuildPbrSet(
            string dir,
            string baseName,
            SurfacePattern pattern,
            Color baseTint,
            float metalBase,
            float smoothBase,
            int seed,
            int size,
            bool forceRegen)
        {
            string pAlb = $"{dir}/TEX_{baseName}_Albedo.png";
            string pNrm = $"{dir}/TEX_{baseName}_Normal.png";
            string pMsk = $"{dir}/TEX_{baseName}_MaskMap.png";
            string pDec = $"{dir}/TEX_{baseName}_DecayMask.png";

            if (forceRegen || !File.Exists(pAlb) || !File.Exists(pNrm) || !File.Exists(pMsk) || !File.Exists(pDec))
            {
                float[,] height = new float[size, size];
                var albPx = new Color32[size * size];
                var mskPx = new Color32[size * size];
                var decPx = new Color32[size * size];

                for (int y = 0; y < size; y++)
                {
                    float v = y / (float)size;
                    for (int x = 0; x < size; x++)
                    {
                        float u = x / (float)size;
                        float n1 = PeriodicFbm(u, v, 4f, seed);
                        float n2 = PeriodicFbm(u, v, 12f, seed + 13);
                        float h = 0.5f + (n1 - 0.5f) * 0.30f + (n2 - 0.5f) * 0.18f;
                        float groove = 0f;
                        Color c = baseTint * Mathf.Lerp(0.84f, 1.12f, n1);

                        switch (pattern)
                        {
                            case SurfacePattern.Block:
                                float row = (v * 6f) % 1f;
                                float col = (u * 3f + Mathf.Floor(v * 6f) * 0.5f) % 1f;
                                bool mortar = row < 0.07f || col < 0.04f;
                                groove = mortar ? 0.36f : 0f;
                                c = mortar ? baseTint * 0.70f : c;
                                break;
                            case SurfacePattern.Tile:
                                bool grout = ((u * 4f) % 1f) < 0.045f || ((v * 4f) % 1f) < 0.045f;
                                groove = grout ? 0.44f : 0f;
                                c = grout ? baseTint * 0.56f : c;
                                break;
                            case SurfacePattern.Wood:
                                float grain = PeriodicFbm(u * 4f, v * 0.5f, 6f, seed + 5);
                                h = 0.5f + (grain - 0.5f) * 0.42f;
                                c = baseTint * Mathf.Lerp(0.74f, 1.14f, grain);
                                break;
                            case SurfacePattern.Fabric:
                                float weave = Mathf.Sin(u * Mathf.PI * 64f) * Mathf.Sin(v * Mathf.PI * 64f) * 0.5f + 0.5f;
                                h = Mathf.Lerp(h, weave, 0.45f);
                                c *= Mathf.Lerp(0.90f, 1.07f, weave);
                                break;
                            case SurfacePattern.Metal:
                                float brush = PeriodicFbm(u * 0.5f, v * 5f, 4f, seed + 19);
                                h = 0.5f + (brush - 0.5f) * 0.25f;
                                c *= Mathf.Lerp(0.86f, 1.08f, brush);
                                break;
                            case SurfacePattern.Dirt:
                                float pebble = PeriodicFbm(u, v, 20f, seed + 31);
                                h = n1 * 0.55f + n2 * 0.25f + pebble * 0.20f;
                                c = baseTint * Mathf.Lerp(0.72f, 1.20f, h);
                                break;
                            case SurfacePattern.Paper:
                                float ruled = (Mathf.Abs(((v * 14f) % 1f) - 0.5f) < 0.03f && u > 0.08f && u < 0.92f) ? 0.14f : 0f;
                                float ink = n2 > 0.68f && ruled > 0f ? 0.12f : 0f;
                                c = baseTint * Mathf.Lerp(0.88f, 1.05f, n1) * (1f - ruled - ink);
                                break;
                            case SurfacePattern.DirtyGlass:
                                float streak = PeriodicFbm(u * 2f, v * 0.4f, 5f, seed + 23);
                                float dust = Mathf.SmoothStep(0.35f, 0.85f, streak * 0.7f + n2 * 0.3f);
                                h = dust * 0.5f;
                                c = new Color(baseTint.r, baseTint.g, baseTint.b, Mathf.Lerp(0.18f, 0.58f, dust));
                                break;
                        }

                        h = Mathf.Clamp01(h - groove);
                        height[x, y] = h;
                        int idx = y * size + x;
                        albPx[idx] = pattern == SurfacePattern.DirtyGlass
                            ? (Color32)c
                            : (Color32)new Color(c.r, c.g, c.b, 1f);

                        float ao = Mathf.Lerp(0.64f, 1.0f, h);
                        float smooth = Mathf.Clamp01(smoothBase * Mathf.Lerp(0.78f, 1.12f, n2) - groove * 0.4f);
                        mskPx[idx] = new Color(metalBase, ao, h, smooth);

                        float dNoise = PeriodicFbm(u, v, 5f, seed + 41);
                        decPx[idx] = new Color(
                            Mathf.Clamp01(dNoise + groove),
                            PeriodicFbm(u, v, 7f, seed + 71),
                            PeriodicFbm(u, v, 6f, seed + 99),
                            1f);
                    }
                }

                WritePng(pAlb, size, size, albPx);
                WriteNormalPng(pNrm, height, 2.2f);
                WritePng(pMsk, size, size, mskPx);
                WritePng(pDec, size, size, decPx);
            }

            ConfigureImporter(pAlb, false, true, TextureWrapMode.Repeat, SpriteImportMode.None, Vector4.zero);
            ConfigureImporter(pNrm, true, false, TextureWrapMode.Repeat, SpriteImportMode.None, Vector4.zero);
            ConfigureImporter(pMsk, false, false, TextureWrapMode.Repeat, SpriteImportMode.None, Vector4.zero);
            ConfigureImporter(pDec, false, false, TextureWrapMode.Repeat, SpriteImportMode.None, Vector4.zero);

            return new PbrTextureSet(
                AssetDatabase.LoadAssetAtPath<Texture2D>(pAlb),
                AssetDatabase.LoadAssetAtPath<Texture2D>(pNrm),
                AssetDatabase.LoadAssetAtPath<Texture2D>(pMsk),
                AssetDatabase.LoadAssetAtPath<Texture2D>(pDec));
        }

        private static Texture2D EnsureUtilityTexture(
            string path,
            int size,
            TextureWrapMode wrapMode,
            SpriteImportMode spriteMode,
            bool forceRegen,
            Func<float, float, Color> eval,
            Vector4? spriteBorder = null)
        {
            if (forceRegen || !File.Exists(path))
            {
                var px = new Color32[size * size];
                for (int y = 0; y < size; y++)
                {
                    float v = (y + 0.5f) / size;
                    for (int x = 0; x < size; x++)
                    {
                        float u = (x + 0.5f) / size;
                        px[y * size + x] = eval(u, v);
                    }
                }
                WritePng(path, size, size, px);
            }

            ConfigureImporter(path, false, true, wrapMode, spriteMode, spriteBorder ?? Vector4.zero);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Color BuildGrungePixel(float u, float v)
        {
            float val = Mathf.Clamp01(PeriodicFbm(u, v, 5f, 303) * 0.68f + PeriodicFbm(u, v, 14f, 509) * 0.32f);
            return new Color(val, val, val, 1f);
        }

        private static Color BuildLensDirtPixel(float u, float v)
        {
            float d = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f));
            float edge = Mathf.SmoothStep(0.18f, 0.65f, d);
            float dust = Mathf.Pow(PeriodicFbm(u, v, 7f, 701), 2.1f);
            return new Color(0.88f, 0.85f, 0.78f, Mathf.Clamp01(edge * dust * 0.42f));
        }

        private static Color BuildSunNoisePixel(float u, float v)
        {
            float n = PeriodicFbm(u, v, 4f, 811);
            return new Color(n, n, n, 1f);
        }

        private static Color BuildDustMotePixel(float u, float v)
        {
            float d = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f));
            return new Color(1f, 0.96f, 0.86f, Mathf.Clamp01(1f - Mathf.SmoothStep(0.08f, 0.48f, d)));
        }

        private static Color BuildRoundedFramePixel(float u, float v)
        {
            Vector2 p = new Vector2(Mathf.Abs(u - 0.5f), Mathf.Abs(v - 0.5f)) * 2f;
            float rx = Mathf.Max(0f, p.x - 0.80f);
            float ry = Mathf.Max(0f, p.y - 0.68f);
            float dist = Mathf.Sqrt(rx * rx + ry * ry);
            float aa = 0.015f;
            float outer = 1f - Mathf.SmoothStep(0.18f - aa, 0.18f + aa, dist);
            float inner = Mathf.SmoothStep(0.135f - aa, 0.135f + aa, dist);
            float alpha = outer * inner;
            if (p.x > 0.985f || p.y > 0.985f) alpha = 0f;
            return new Color(1f, 1f, 1f, alpha);
        }

        private static float PeriodicFbm(float u, float v, float freq, int seed)
        {
            float n1 = TileSample(u, v, freq, seed);
            float n2 = TileSample(u, v, freq * 2f, seed + 17) * 0.5f;
            return Mathf.Clamp01((n1 + n2) / 1.5f);
        }

        private static float TileSample(float u, float v, float period, int seed)
        {
            float x0 = u * period;
            float y0 = v * period;
            float u1 = x0 - Mathf.Floor(x0);
            float v1 = y0 - Mathf.Floor(y0);
            float n00 = Mathf.PerlinNoise(x0 + seed, y0 + seed);
            float n10 = Mathf.PerlinNoise(x0 - period + seed, y0 + seed);
            float n01 = Mathf.PerlinNoise(x0 + seed, y0 - period + seed);
            float n11 = Mathf.PerlinNoise(x0 - period + seed, y0 - period + seed);
            float a = Mathf.Lerp(n00, n10, Mathf.SmoothStep(0f, 1f, u1));
            float b = Mathf.Lerp(n01, n11, Mathf.SmoothStep(0f, 1f, u1));
            return Mathf.Lerp(a, b, Mathf.SmoothStep(0f, 1f, v1));
        }

        private static void WriteNormalPng(string path, float[,] height, float strength)
        {
            int w = height.GetLength(0);
            int h = height.GetLength(1);
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                int ym = (y - 1 + h) % h;
                int yp = (y + 1) % h;
                for (int x = 0; x < w; x++)
                {
                    int xm = (x - 1 + w) % w;
                    int xp = (x + 1) % w;
                    float dx = (height[xp, y] - height[xm, y]) * strength;
                    float dy = (height[x, yp] - height[x, ym]) * strength;
                    Vector3 n = new Vector3(-dx, -dy, 1f).normalized;
                    px[y * w + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
                }
            }
            WritePng(path, w, h, px);
        }

        private static void WritePng(string path, int w, int h, Color32[] pixels)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            tex.SetPixels32(pixels);
            tex.Apply(true);
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }

        private static void ConfigureImporter(
            string path,
            bool isNormal,
            bool sRGB,
            TextureWrapMode wrapMode,
            SpriteImportMode spriteMode,
            Vector4 spriteBorder)
        {
            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) return;

            TextureImporterType targetType = isNormal
                ? TextureImporterType.NormalMap
                : (spriteMode != SpriteImportMode.None ? TextureImporterType.Sprite : TextureImporterType.Default);

            bool dirty = false;
            if (imp.textureType != targetType) { imp.textureType = targetType; dirty = true; }
            if (imp.sRGBTexture != sRGB) { imp.sRGBTexture = sRGB; dirty = true; }
            if (imp.wrapMode != wrapMode) { imp.wrapMode = wrapMode; dirty = true; }
            if (spriteMode != SpriteImportMode.None)
            {
                if (imp.spriteImportMode != spriteMode) { imp.spriteImportMode = spriteMode; dirty = true; }
                if (spriteBorder.sqrMagnitude > 0f && imp.spriteBorder != spriteBorder)
                {
                    imp.spriteBorder = spriteBorder;
                    dirty = true;
                }
            }

            if (dirty) imp.SaveAndReimport();
        }
    }
}
#endif
