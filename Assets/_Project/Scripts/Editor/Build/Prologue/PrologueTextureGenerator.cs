#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Generador procedural de texturas PBR 512x512 para el Prólogo (Sub-fase 5B).
    /// Produce sets tileables (Albedo, Normal, MaskMap RGBA, DecayMask RGB), mapa triplanar anti-repetición,
    /// vidrio roto con telaraña radial y manchas secas de aceite/combustible sin sangre ni dependencias externas.
    /// </summary>
    public static class PrologueTextureGenerator
    {
        public const string TexDir = "Assets/_Project/Art/Textures/Prologue";
        public const int Resolution = 512;

        public sealed class PrologueTextureLibrary
        {
            public Texture2D TriplanarGrunge;
            public TextureFactory.PbrTextureSet BrickAdobePlaster, TileFloor, WoodDarkWorn, PaintedMetalRust;
            public TextureFactory.PbrTextureSet BusVinylSeat, BusRubberFloor, AsphaltRoad, SonoraDirtStone;
            public TextureFactory.PbrTextureSet GasStationSheet, PedestalConcrete, YaquiStatueStone;
            public TextureFactory.PbrTextureSet FabricCanvas, YaquiCeremonialCloth;
            public TextureFactory.PbrTextureSet GlassDirty, GlassShattered;
            public Texture2D DryOilStain;
        }

        private enum Pattern
        {
            BrickAdobe, Tile, Wood, PaintedMetal, VinylSeat, RubberFloor,
            Asphalt, SonoraDirt, CorrugatedSheet, Concrete, YaquiStone,
            Canvas, CeremonialCloth, DirtyGlass, ShatteredGlass
        }

        private readonly struct PendingImport
        {
            public readonly string Path;
            public readonly bool IsNormal, IsSRgb, Clamp;
            public PendingImport(string p, bool nrm, bool srgb, bool clamp)
            { Path = p; IsNormal = nrm; IsSRgb = srgb; Clamp = clamp; }
        }

        public static PrologueTextureLibrary GenerateAll(bool forceRegenerate = false)
        {
            BuildReflect.EnsureDir(TexDir);
            var imports = new List<PendingImport>(64);
            var lib = new PrologueTextureLibrary();

            AssetDatabase.StartAssetEditing();
            try
            {
                string grungePath = $"{TexDir}/TEX_PR_TriplanarGrunge.png";
                BuildTriplanarGrungePng(grungePath, forceRegenerate);
                imports.Add(new PendingImport(grungePath, false, false, false));

                string oilPath = $"{TexDir}/TEX_PR_DryOilStain.png";
                BuildDryOilStainPng(oilPath, forceRegenerate);
                imports.Add(new PendingImport(oilPath, false, true, true));

                lib.BrickAdobePlaster = BuildSet("BrickAdobe", Pattern.BrickAdobe, new Color(0.68f, 0.56f, 0.44f), 0f, 0.20f, 211, forceRegenerate, imports);
                lib.TileFloor = BuildSet("TileFloor", Pattern.Tile, new Color(0.64f, 0.58f, 0.50f), 0f, 0.48f, 223, forceRegenerate, imports);
                lib.WoodDarkWorn = BuildSet("WoodDarkWorn", Pattern.Wood, new Color(0.38f, 0.25f, 0.15f), 0f, 0.36f, 229, forceRegenerate, imports);
                lib.PaintedMetalRust = BuildSet("PaintedMetalRust", Pattern.PaintedMetal, new Color(0.72f, 0.52f, 0.18f), 0.52f, 0.44f, 241, forceRegenerate, imports);
                lib.BusVinylSeat = BuildSet("BusVinylSeat", Pattern.VinylSeat, new Color(0.28f, 0.27f, 0.22f), 0f, 0.40f, 257, forceRegenerate, imports);
                lib.BusRubberFloor = BuildSet("BusRubberFloor", Pattern.RubberFloor, new Color(0.18f, 0.17f, 0.16f), 0f, 0.24f, 271, forceRegenerate, imports);
                lib.AsphaltRoad = BuildSet("AsphaltRoad", Pattern.Asphalt, new Color(0.21f, 0.20f, 0.20f), 0f, 0.16f, 283, forceRegenerate, imports);
                lib.SonoraDirtStone = BuildSet("SonoraDirtStone", Pattern.SonoraDirt, new Color(0.46f, 0.35f, 0.23f), 0f, 0.12f, 307, forceRegenerate, imports);
                lib.GasStationSheet = BuildSet("GasStationSheet", Pattern.CorrugatedSheet, new Color(0.58f, 0.55f, 0.50f), 0.58f, 0.34f, 317, forceRegenerate, imports);
                lib.PedestalConcrete = BuildSet("PedestalConcrete", Pattern.Concrete, new Color(0.46f, 0.43f, 0.39f), 0f, 0.20f, 331, forceRegenerate, imports);
                lib.YaquiStatueStone = BuildSet("YaquiStatueStone", Pattern.YaquiStone, new Color(0.44f, 0.39f, 0.34f), 0f, 0.22f, 349, forceRegenerate, imports);
                lib.FabricCanvas = BuildSet("FabricCanvas", Pattern.Canvas, new Color(0.54f, 0.49f, 0.40f), 0f, 0.14f, 367, forceRegenerate, imports);
                lib.YaquiCeremonialCloth = BuildSet("YaquiCloth", Pattern.CeremonialCloth, new Color(0.82f, 0.78f, 0.70f), 0f, 0.12f, 383, forceRegenerate, imports);
                lib.GlassDirty = BuildSet("GlassDirty", Pattern.DirtyGlass, new Color(0.80f, 0.84f, 0.82f), 0f, 0.84f, 397, forceRegenerate, imports);
                lib.GlassShattered = BuildSet("GlassShattered", Pattern.ShatteredGlass, new Color(0.86f, 0.90f, 0.89f), 0f, 0.90f, 409, forceRegenerate, imports);
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.StartAssetEditing();
            try
            {
                for (int i = 0; i < imports.Count; i++) ConfigureImporter(imports[i]);
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }

            lib.TriplanarGrunge = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexDir}/TEX_PR_TriplanarGrunge.png");
            lib.DryOilStain = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexDir}/TEX_PR_DryOilStain.png");
            lib.BrickAdobePlaster = LoadSet("BrickAdobe");
            lib.TileFloor = LoadSet("TileFloor");
            lib.WoodDarkWorn = LoadSet("WoodDarkWorn");
            lib.PaintedMetalRust = LoadSet("PaintedMetalRust");
            lib.BusVinylSeat = LoadSet("BusVinylSeat");
            lib.BusRubberFloor = LoadSet("BusRubberFloor");
            lib.AsphaltRoad = LoadSet("AsphaltRoad");
            lib.SonoraDirtStone = LoadSet("SonoraDirtStone");
            lib.GasStationSheet = LoadSet("GasStationSheet");
            lib.PedestalConcrete = LoadSet("PedestalConcrete");
            lib.YaquiStatueStone = LoadSet("YaquiStatueStone");
            lib.FabricCanvas = LoadSet("FabricCanvas");
            lib.YaquiCeremonialCloth = LoadSet("YaquiCloth");
            lib.GlassDirty = LoadSet("GlassDirty");
            lib.GlassShattered = LoadSet("GlassShattered");
            return lib;
        }

        private static TextureFactory.PbrTextureSet BuildSet(
            string name, Pattern pattern, Color tint, float metalBase, float smoothBase,
            int seed, bool forceRegen, List<PendingImport> imports)
        {
            string pAlb = $"{TexDir}/TEX_PR_{name}_Albedo.png";
            string pNrm = $"{TexDir}/TEX_PR_{name}_Normal.png";
            string pMsk = $"{TexDir}/TEX_PR_{name}_MaskMap.png";
            string pDec = $"{TexDir}/TEX_PR_{name}_DecayMask.png";
            bool clamp = pattern == Pattern.ShatteredGlass;
            imports.Add(new PendingImport(pAlb, false, true, clamp));
            imports.Add(new PendingImport(pNrm, true, false, clamp));
            imports.Add(new PendingImport(pMsk, false, false, clamp));
            imports.Add(new PendingImport(pDec, false, false, clamp));

            if (!forceRegen && File.Exists(pAlb) && File.Exists(pNrm) && File.Exists(pMsk) && File.Exists(pDec))
                return default;

            int s = Resolution;
            float inv = 1f / s;
            float[,] height = new float[s, s];
            var albPx = new Color32[s * s];
            var mskPx = new Color32[s * s];
            var decPx = new Color32[s * s];

            for (int y = 0; y < s; y++)
            {
                float v = y * inv;
                for (int x = 0; x < s; x++)
                {
                    float u = x * inv;
                    float n1 = Fbm(u, v, 4f, seed);
                    float n2 = Fbm(u, v, 14f, seed + 19);
                    EvaluatePixel(pattern, u, v, n1, n2, seed, tint, out Color col, out float h, out float metal, out float smooth, out float groove);
                    height[x, y] = h;
                    int idx = y * s + x;
                    albPx[idx] = col;

                    float ao = Mathf.Clamp01(Mathf.Lerp(0.58f, 1.0f, h) - groove * 0.25f);
                    float effMetal = metal >= 0f ? metal : metalBase;
                    float effSmooth = smooth >= 0f ? smooth : Mathf.Clamp01(smoothBase * Mathf.Lerp(0.76f, 1.14f, n2) - groove * 0.35f);
                    mskPx[idx] = new Color(effMetal, ao, h, effSmooth);

                    float rustBias = pattern == Pattern.PaintedMetal || pattern == Pattern.CorrugatedSheet ? 0.22f : 0f;
                    decPx[idx] = new Color(
                        Mathf.Clamp01(n1 * 0.65f + groove + n2 * 0.25f),
                        Mathf.Clamp01(Fbm(u, v, 8f, seed + 59) + groove * 0.6f + rustBias),
                        Mathf.Clamp01(Fbm(u, v, 6f, seed + 83) + (1f - v) * 0.22f),
                        1f);
                }
            }

            WritePngFile(pAlb, s, s, albPx);
            WriteNormalFile(pNrm, height, pattern == Pattern.ShatteredGlass ? 4.2f : 2.8f, clamp);
            WritePngFile(pMsk, s, s, mskPx);
            WritePngFile(pDec, s, s, decPx);
            return default;
        }

        private static void EvaluatePixel(
            Pattern p, float u, float v, float n1, float n2, int seed, Color tint,
            out Color col, out float h, out float metal, out float smooth, out float groove)
        {
            col = tint * Mathf.Lerp(0.84f, 1.14f, n1);
            h = 0.5f + (n1 - 0.5f) * 0.28f + (n2 - 0.5f) * 0.16f;
            metal = -1f; smooth = -1f; groove = 0f;

            switch (p)
            {
                case Pattern.BrickAdobe:
                {
                    float row = (v * 8f) % 1f;
                    float colU = (u * 4f + Mathf.Floor(v * 8f) * 0.5f) % 1f;
                    bool mortar = row < 0.10f || colU < 0.06f;
                    float exposeBrick = SmoothStep(0.52f, 0.72f, Fbm(u, v, 3f, seed + 7));
                    float crack = Mathf.Clamp01(1f - Mathf.Abs(n2 - 0.5f) * 18f);
                    float salitre = SmoothStep(0.28f, 0.0f, v) * Fbm(u, v, 6f, seed + 11);
                    Color brickCol = new Color(0.52f, 0.30f, 0.21f) * Mathf.Lerp(0.82f, 1.12f, n2);
                    col = Color.Lerp(col, mortar ? tint * 0.76f : brickCol, exposeBrick * 0.85f);
                    col = Color.Lerp(col, tint * 1.18f, salitre * 0.45f) * (1f - crack * 0.28f);
                    groove = (mortar ? 0.38f * exposeBrick : 0f) + crack * 0.28f;
                    h = Mathf.Clamp01(h - groove - exposeBrick * 0.10f);
                    break;
                }
                case Pattern.Tile:
                {
                    bool grout = ((u * 4f) % 1f) < 0.045f || ((v * 4f) % 1f) < 0.045f;
                    float tileVar = TileSample(Mathf.Floor(u * 4f) * 0.25f, Mathf.Floor(v * 4f) * 0.25f, 4f, seed + 5);
                    groove = grout ? 0.46f : 0f;
                    col = grout ? tint * 0.52f : tint * Mathf.Lerp(0.88f, 1.08f, tileVar) * Mathf.Lerp(0.90f, 1.06f, n2);
                    h = Mathf.Clamp01(0.68f - groove + (n2 - 0.5f) * 0.08f);
                    break;
                }
                case Pattern.Wood:
                {
                    float plank = ((u * 4f) % 1f) < 0.025f ? 0.36f : 0f;
                    float grain = Fbm(u * 5f, v * 0.45f + n1 * 0.08f, 6f, seed + 9);
                    groove = plank;
                    h = Mathf.Clamp01(0.45f + grain * 0.38f - plank);
                    col = tint * Mathf.Lerp(0.68f, 1.18f, grain) * (plank > 0f ? 0.62f : 1f);
                    break;
                }
                case Pattern.PaintedMetal:
                {
                    float chip = Fbm(u, v, 6f, seed + 31);
                    float rust = SmoothStep(0.56f, 0.76f, chip);
                    float scratch = SmoothStep(0.78f, 0.88f, Fbm(u * 4f, v * 0.35f, 8f, seed + 43));
                    Color rustCol = new Color(0.32f, 0.16f, 0.09f) * Mathf.Lerp(0.8f, 1.15f, n2);
                    col = Color.Lerp(col, rustCol, rust * 0.88f);
                    col = Color.Lerp(col, new Color(0.54f, 0.52f, 0.48f), scratch * 0.55f);
                    metal = Mathf.Lerp(0.48f, 0.12f, rust);
                    smooth = Mathf.Lerp(0.46f, 0.16f, rust);
                    h = Mathf.Clamp01(0.60f - rust * 0.22f - scratch * 0.14f);
                    groove = rust * 0.25f;
                    break;
                }
                case Pattern.VinylSeat:
                {
                    float seam = Mathf.Abs(((u * 3f) % 1f) - 0.5f) < 0.025f ? 0.35f : 0f;
                    float tear = SmoothStep(0.68f, 0.82f, Fbm(u, v, 5f, seed + 29));
                    groove = seam + tear * 0.42f;
                    col = Color.Lerp(col * Mathf.Lerp(0.85f, 1.08f, n2), new Color(0.42f, 0.34f, 0.20f), tear * 0.75f) * (seam > 0f ? 0.7f : 1f);
                    smooth = Mathf.Lerp(0.42f, 0.12f, tear);
                    h = Mathf.Clamp01(0.58f - groove);
                    break;
                }
                case Pattern.RubberFloor:
                {
                    float rib = Mathf.Sin(u * Mathf.PI * 32f) * 0.5f + 0.5f;
                    groove = (1f - rib) * 0.35f;
                    h = Mathf.Clamp01(0.32f + rib * 0.44f + (n2 - 0.5f) * 0.10f);
                    col = Color.Lerp(tint * Mathf.Lerp(0.84f, 1.12f, rib), new Color(0.40f, 0.31f, 0.21f), (1f - rib) * n1 * 0.55f);
                    break;
                }
                case Pattern.Asphalt:
                {
                    float grain = TileSample(u, v, 40f, seed + 17);
                    float crack = Mathf.Clamp01(1f - Mathf.Abs(n1 - 0.48f) * 26f);
                    groove = crack * 0.42f;
                    h = Mathf.Clamp01(0.42f + grain * 0.26f - groove);
                    col = tint * Mathf.Lerp(0.75f, 1.24f, grain) * (1f - crack * 0.48f);
                    break;
                }
                case Pattern.SonoraDirt:
                {
                    float windWave = Mathf.Sin(v * Mathf.PI * 10f + n1 * 3.5f) * 0.5f + 0.5f;
                    float pebble = TileSample(u, v, 24f, seed + 37);
                    float stones = SmoothStep(0.68f, 0.85f, pebble);
                    h = Mathf.Clamp01(0.35f + windWave * 0.16f + stones * 0.36f + n2 * 0.12f);
                    col = Color.Lerp(tint * Mathf.Lerp(0.80f, 1.14f, windWave * 0.5f + n1 * 0.5f), new Color(0.52f, 0.45f, 0.36f), stones * 0.65f);
                    break;
                }
                case Pattern.CorrugatedSheet:
                {
                    float rib = Mathf.Sin(u * Mathf.PI * 20f) * 0.5f + 0.5f;
                    float rust = SmoothStep(0.58f, 0.78f, Fbm(u * 2f, v * 0.5f, 6f, seed + 61));
                    h = Mathf.Clamp01(0.28f + rib * 0.55f - rust * 0.12f);
                    groove = (1f - rib) * 0.22f + rust * 0.20f;
                    col = Color.Lerp(tint * Mathf.Lerp(0.80f, 1.12f, rib), new Color(0.30f, 0.15f, 0.08f), rust * 0.82f);
                    metal = Mathf.Lerp(0.62f, 0.12f, rust);
                    smooth = Mathf.Lerp(0.38f, 0.15f, rust);
                    break;
                }
                case Pattern.Concrete:
                {
                    float seam = (v % 0.5f) < 0.02f ? 0.28f : 0f;
                    float pit = n2 < 0.26f ? 0.25f : 0f;
                    groove = seam + pit;
                    h = Mathf.Clamp01(0.55f + (n1 - 0.5f) * 0.22f - groove);
                    col = tint * Mathf.Lerp(0.84f, 1.10f, n1) * (1f - groove * 0.45f);
                    break;
                }
                case Pattern.YaquiStone:
                {
                    float chisel = Fbm(u * 2f, v * 0.8f, 10f, seed + 71);
                    float pit = n2 < 0.24f ? 0.22f : 0f;
                    float pigmentTrace = SmoothStep(0.64f, 0.84f, n1) * 0.18f;
                    groove = pit;
                    h = Mathf.Clamp01(0.50f + (chisel - 0.5f) * 0.30f - pit);
                    col = Color.Lerp(tint * Mathf.Lerp(0.78f, 1.12f, chisel), new Color(0.55f, 0.42f, 0.28f), pigmentTrace);
                    break;
                }
                case Pattern.Canvas:
                case Pattern.CeremonialCloth:
                {
                    float weave = (Mathf.Sin(u * Mathf.PI * 96f) * Mathf.Sin(v * Mathf.PI * 96f)) * 0.5f + 0.5f;
                    float fold = Mathf.Sin(v * Mathf.PI * 4f + n1 * 2f) * 0.5f + 0.5f;
                    h = Mathf.Clamp01(0.45f + weave * 0.25f + fold * 0.20f);
                    col = tint * Mathf.Lerp(0.86f, 1.08f, weave * 0.4f + n1 * 0.6f) * Mathf.Lerp(0.88f, 1.04f, fold);
                    break;
                }
                case Pattern.DirtyGlass:
                {
                    float streak = Fbm(u * 2f, v * 0.35f, 6f, seed + 23);
                    float dust = SmoothStep(0.32f, 0.84f, streak * 0.65f + n2 * 0.35f);
                    h = dust * 0.35f;
                    col = new Color(tint.r, tint.g, tint.b, Mathf.Lerp(0.14f, 0.46f, dust));
                    smooth = Mathf.Lerp(0.92f, 0.55f, dust);
                    break;
                }
                case Pattern.ShatteredGlass:
                {
                    float dx = u - 0.44f, dy = v - 0.52f;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx) + 3.14159f;
                    float radial = Mathf.Abs(Mathf.Sin(ang * 11f + Fbm(u, v, 6f, seed) * 1.4f));
                    float ring = Mathf.Abs(Mathf.Sin(dist * 46f + n2 * 2.2f));
                    float crackMask = Mathf.Max(
                        (1f - SmoothStep(0.0f, 0.045f, radial)) * SmoothStep(0.75f, 0.04f, dist),
                        (1f - SmoothStep(0.0f, 0.055f, ring)) * SmoothStep(0.55f, 0.03f, dist));
                    crackMask = Mathf.Clamp01(crackMask + (dist < 0.04f ? 0.85f : 0f));
                    h = Mathf.Clamp01(0.55f - crackMask * 0.50f);
                    groove = crackMask * 0.45f;
                    col = new Color(Mathf.Lerp(tint.r, 0.96f, crackMask), Mathf.Lerp(tint.g, 0.96f, crackMask), Mathf.Lerp(tint.b, 0.94f, crackMask), Mathf.Lerp(0.18f, 0.88f, crackMask));
                    smooth = Mathf.Lerp(0.92f, 0.35f, crackMask);
                    break;
                }
            }

            if (p != Pattern.DirtyGlass && p != Pattern.ShatteredGlass) col.a = 1f;
        }

        private static TextureFactory.PbrTextureSet LoadSet(string name) => new TextureFactory.PbrTextureSet(
            AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexDir}/TEX_PR_{name}_Albedo.png"),
            AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexDir}/TEX_PR_{name}_Normal.png"),
            AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexDir}/TEX_PR_{name}_MaskMap.png"),
            AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexDir}/TEX_PR_{name}_DecayMask.png"));

        private static void BuildTriplanarGrungePng(string path, bool forceRegen)
        {
            if (!forceRegen && File.Exists(path)) return;
            int s = Resolution;
            float inv = 1f / s;
            var px = new Color32[s * s];
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float g = Mathf.Clamp01(Fbm(x * inv, y * inv, 4f, 601) * 0.65f + Fbm(x * inv, y * inv, 14f, 709) * 0.35f);
                px[y * s + x] = new Color(g, g, g, 1f);
            }
            WritePngFile(path, s, s, px);
        }

        private static void BuildDryOilStainPng(string path, bool forceRegen)
        {
            if (!forceRegen && File.Exists(path)) return;
            int s = Resolution;
            float inv = 1f / s;
            var px = new Color32[s * s];
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float u = x * inv, v = y * inv;
                float d = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f));
                float n = Fbm(u, v, 5f, 919);
                float alpha = Mathf.Clamp01((1f - SmoothStep(0.14f, 0.47f, d + (n - 0.5f) * 0.18f)) * 0.86f);
                px[y * s + x] = new Color(0.055f, 0.050f, 0.042f, alpha);
            }
            WritePngFile(path, s, s, px);
        }

        private static float SmoothStep(float edge0, float edge1, float x)
        {
            float denom = Mathf.Abs(edge1 - edge0) < 0.0001f ? 0.0001f : (edge1 - edge0);
            float t = Mathf.Clamp01((x - edge0) / denom);
            return t * t * (3f - 2f * t);
        }

        private static float Fbm(float u, float v, float freq, int seed)
        {
            float n1 = TileSample(u, v, freq, seed);
            float n2 = TileSample(u, v, freq * 2f, seed + 17) * 0.5f;
            return Mathf.Clamp01((n1 + n2) / 1.5f);
        }

        private static float TileSample(float u, float v, float period, int seed)
        {
            float x0 = u * period, y0 = v * period;
            float u1 = x0 - Mathf.Floor(x0), v1 = y0 - Mathf.Floor(y0);
            float sx = u1 * u1 * (3f - 2f * u1), sy = v1 * v1 * (3f - 2f * v1);
            float n00 = Mathf.PerlinNoise(x0 + seed, y0 + seed);
            float n10 = Mathf.PerlinNoise(x0 - period + seed, y0 + seed);
            float n01 = Mathf.PerlinNoise(x0 + seed, y0 - period + seed);
            float n11 = Mathf.PerlinNoise(x0 - period + seed, y0 - period + seed);
            return Mathf.Lerp(Mathf.Lerp(n00, n10, sx), Mathf.Lerp(n01, n11, sx), sy);
        }

        private static void WriteNormalFile(string path, float[,] height, float strength, bool clamp)
        {
            int w = height.GetLength(0), h = height.GetLength(1);
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                int ym = clamp ? Mathf.Max(0, y - 1) : (y - 1 + h) % h;
                int yp = clamp ? Mathf.Min(h - 1, y + 1) : (y + 1) % h;
                for (int x = 0; x < w; x++)
                {
                    int xm = clamp ? Mathf.Max(0, x - 1) : (x - 1 + w) % w;
                    int xp = clamp ? Mathf.Min(w - 1, x + 1) : (x + 1) % w;
                    Vector3 n = new Vector3((height[xm, y] - height[xp, y]) * strength, (height[x, ym] - height[x, yp]) * strength, 1f).normalized;
                    px[y * w + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
                }
            }
            WritePngFile(path, w, h, px);
        }

        private static void WritePngFile(string path, int w, int h, Color32[] px)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            tex.SetPixels32(px);
            tex.Apply(true);
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        private static void ConfigureImporter(PendingImport info)
        {
            if (!(AssetImporter.GetAtPath(info.Path) is TextureImporter imp)) return;
            TextureImporterType type = info.IsNormal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            TextureWrapMode wrap = info.Clamp ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
            bool dirty = false;
            if (imp.textureType != type) { imp.textureType = type; dirty = true; }
            if (imp.sRGBTexture != info.IsSRgb) { imp.sRGBTexture = info.IsSRgb; dirty = true; }
            if (imp.wrapMode != wrap) { imp.wrapMode = wrap; dirty = true; }
            if (imp.maxTextureSize != Resolution) { imp.maxTextureSize = Resolution; dirty = true; }
            if (imp.anisoLevel != 4) { imp.anisoLevel = 4; dirty = true; }
            if (dirty) imp.SaveAndReimport();
        }
    }
}
#endif
