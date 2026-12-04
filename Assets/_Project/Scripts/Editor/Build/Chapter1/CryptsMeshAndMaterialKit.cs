#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Texturas y materiales PBR antiguos para CH01_07_Crypts (fiel a las 3 referencias):
    /// bóveda de ladrillo/arcilla (Ref. 1), piedra tallada y barro de vasijas (Ref. 2),
    /// arenisca con marcas extrañas geométricas (Ref. 3), hierro forjado, cera/flama, papeles de Miguel Maderos y abismo negro.
    /// </summary>
    public static class CryptsMeshAndMaterialKit
    {
        public const string SceneRoot = "Assets/_Project/Scenes/Chapter1/CH01_07_Crypts";
        public const string TexDir = SceneRoot + "/Textures";
        public const string MatDir = SceneRoot + "/Materials";
        public const string MeshDir = SceneRoot + "/Meshes";

        public sealed class CryptsMatSet
        {
            public Material BrickVault;
            public Material CrackedFlagstone;
            public Material DirtVerge;
            public Material CarvedPillarStone;
            public Material SandstoneMarked;
            public Material WroughtIron;
            public Material CandleWax;
            public Material CandleFlameEmissive;
            public Material TorchFlameEmissive;
            public Material ClayAmphora;
            public Material ToolWood;
            public Material ToolRust;
            public Material MaderosPapers;
            public Material RootVineDark;
            public Material AbyssBlack;
        }

        public static CryptsMatSet BuildMaterials()
        {
            BuildReflect.EnsureDir(TexDir); BuildReflect.EnsureDir(MatDir); BuildReflect.EnsureDir(MeshDir);

            Texture2D brickTex = MakeBrickVaultTex(TexDir + "/TEX_Crypts_BrickVault.png");
            Texture2D flagTex = MakeFlagstoneTex(TexDir + "/TEX_Crypts_Flagstone.png");
            Texture2D stoneTex = MakeCarvedStoneTex(TexDir + "/TEX_Crypts_CarvedStone.png");
            Texture2D markedTex = MakeStrangeMarkingsTex(TexDir + "/TEX_Crypts_StrangeMarks.png");
            Texture2D dirtTex = MakeDirtVergeTex(TexDir + "/TEX_Crypts_DirtVerge.png");
            Texture2D docsTex = MakeMaderosDocsTex(TexDir + "/TEX_Crypts_MaderosDocs.png");
            Texture2D ironTex = MakeRoughTex(TexDir + "/TEX_Crypts_WroughtIron.png", 0.34f, 0.14f);
            Texture2D normMap = ObregonMeshAndMaterialKit.MakeSoftNormal(TexDir + "/TEX_Crypts_Normal.png");
            Texture2D decayMap = ObregonMeshAndMaterialKit.MakeSoftDecay(TexDir + "/TEX_Crypts_Decay.png");

            Shader decay = Shader.Find("MUUKIA/Art/DecaySurface") ?? Shader.Find("Universal Render Pipeline/Lit");
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");

            var s = new CryptsMatSet
            {
                BrickVault = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Crypts_BrickVault.mat", decay, brickTex, normMap, decayMap,
                    new Color(0.64f, 0.48f, 0.36f), 0f, 0.20f, 0.30f, 0.18f),
                CrackedFlagstone = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Crypts_Flagstone.mat", decay, flagTex, normMap, decayMap,
                    new Color(0.58f, 0.44f, 0.35f), 0f, 0.32f, 0.28f, 0.18f),
                DirtVerge = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Crypts_DirtVerge.mat", decay, dirtTex, normMap, decayMap,
                    new Color(0.56f, 0.46f, 0.34f), 0f, 0.12f, 0.24f, 0.14f),
                CarvedPillarStone = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Crypts_CarvedStone.mat", decay, stoneTex, normMap, decayMap,
                    new Color(0.54f, 0.47f, 0.38f), 0f, 0.24f, 0.32f, 0.18f),
                SandstoneMarked = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Crypts_SandstoneMarked.mat", decay, markedTex, normMap, decayMap,
                    new Color(0.68f, 0.56f, 0.42f), 0f, 0.22f, 0.28f, 0.16f),
                WroughtIron = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Crypts_WroughtIron.mat", decay, ironTex, normMap, decayMap,
                    new Color(0.16f, 0.15f, 0.15f), 0.78f, 0.36f, 0.26f, 0.14f),
                CandleWax = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Crypts_CandleWax.mat", decay, dirtTex, normMap, decayMap,
                    new Color(0.92f, 0.82f, 0.66f), 0f, 0.42f, 0.08f, 0.06f),
                CandleFlameEmissive = Emissive(MatDir + "/M_Crypts_CandleFlame.mat", urpLit,
                    new Color(1.0f, 0.72f, 0.28f), new Color(1.0f, 0.66f, 0.20f) * 4.2f),
                TorchFlameEmissive = Emissive(MatDir + "/M_Crypts_TorchFlame.mat", urpLit,
                    new Color(1.0f, 0.64f, 0.22f), new Color(1.0f, 0.58f, 0.16f) * 4.8f),
                ClayAmphora = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Crypts_ClayAmphora.mat", decay, brickTex, normMap, decayMap,
                    new Color(0.46f, 0.30f, 0.21f), 0f, 0.28f, 0.26f, 0.14f),
                ToolWood = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Crypts_ToolWood.mat", decay, dirtTex, normMap, decayMap,
                    new Color(0.40f, 0.28f, 0.18f), 0f, 0.20f, 0.22f, 0.12f),
                ToolRust = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Crypts_ToolRust.mat", decay, ironTex, normMap, decayMap,
                    new Color(0.32f, 0.22f, 0.17f), 0.62f, 0.26f, 0.34f, 0.18f),
                MaderosPapers = ObregonMeshAndMaterialKit.UnlitOrLit(MatDir + "/M_Crypts_MaderosDocs.mat", urpLit, docsTex, Color.white, 0.18f),
                RootVineDark = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Crypts_RootVine.mat", decay, dirtTex, normMap, decayMap,
                    new Color(0.16f, 0.13f, 0.10f), 0f, 0.10f, 0.20f, 0.12f),
                AbyssBlack = Emissive(MatDir + "/M_Crypts_AbyssBlack.mat", urpLit, new Color(0.005f, 0.005f, 0.006f), Color.black)
            };

            AssetDatabase.SaveAssets();
            return s;
        }

        public static GameObject SpawnBox(Transform parent, string goName, string meshName, Vector3 pos, Vector3 rot,
            Vector3 size, float bevel, float uvScale, Material mat, bool isStatic = true, bool withCollider = true, float aoDark = 0.64f)
            => ObregonMeshAndMaterialKit.SpawnBoxInPath($"{MeshDir}/{meshName}.asset", parent, goName, meshName,
                pos, rot, size, bevel, uvScale, mat, isStatic, withCollider, aoDark);

        private static Material Emissive(string path, Shader sh, Color baseCol, Color em)
        {
            Material m = ObregonMeshAndMaterialKit.LoadMat(path, sh);
            m.SetColor("_BaseColor", baseCol);
            m.SetColor("_EmissionColor", em);
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            m.enableInstancing = true;
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Texture2D MakeBrickVaultTex(string path)
        {
            var t = new Texture2D(256, 256, TextureFormat.RGBA32, true);
            var px = new Color[256 * 256];
            for (int y = 0; y < 256; y++) for (int x = 0; x < 256; x++)
            {
                int row = y / 24; int shift = (row % 2) * 28;
                bool mortar = (y % 24 < 3) || ((x + shift) % 56 < 3);
                float tone = Mathf.PerlinNoise((x + shift) / 56f, row * 1.9f) * 0.18f;
                float g = (mortar ? 0.42f : 0.72f + tone) + (Mathf.PerlinNoise(x * 0.12f, y * 0.12f) - 0.5f) * 0.12f;
                px[y * 256 + x] = new Color(g, g * 0.90f, g * 0.78f, 1f);
            }
            t.SetPixels(px); t.Apply();
            return ObregonMeshAndMaterialKit.SavePng(path, t, false);
        }

        private static Texture2D MakeFlagstoneTex(string path)
        {
            var t = new Texture2D(256, 256, TextureFormat.RGBA32, true);
            var px = new Color[256 * 256];
            for (int y = 0; y < 256; y++) for (int x = 0; x < 256; x++)
            {
                bool gap = (x % 64 < 3) || (y % 64 < 3);
                bool centerDiag = Mathf.Abs((x % 128) - 64) + Mathf.Abs((y % 128) - 64) == 32;
                float n = (Mathf.PerlinNoise(x * 0.09f, y * 0.09f) - 0.5f) * 0.16f;
                float g = (gap || centerDiag ? 0.36f : 0.76f) + n;
                px[y * 256 + x] = new Color(g, g * 0.92f, g * 0.82f, 1f);
            }
            t.SetPixels(px); t.Apply();
            return ObregonMeshAndMaterialKit.SavePng(path, t, false);
        }

        private static Texture2D MakeCarvedStoneTex(string path)
        {
            var t = new Texture2D(256, 256, TextureFormat.RGBA32, true);
            var px = new Color[256 * 256];
            for (int y = 0; y < 256; y++) for (int x = 0; x < 256; x++)
            {
                bool course = (y % 48 < 3) || ((x + (y / 48) * 32) % 96 < 3);
                float wear = Mathf.PerlinNoise(x * 0.05f, y * 0.05f) * 0.22f;
                float g = (course ? 0.44f : 0.70f + wear);
                px[y * 256 + x] = new Color(g, g * 0.94f, g * 0.84f, 1f);
            }
            t.SetPixels(px); t.Apply();
            return ObregonMeshAndMaterialKit.SavePng(path, t, false);
        }

        private static Texture2D MakeStrangeMarkingsTex(string path)
        {
            // Grabados geométricos antiguos abstractos (sin símbolos indígenas reales) estilo Ref. 3
            var t = new Texture2D(256, 256, TextureFormat.RGBA32, true);
            var px = new Color[256 * 256];
            for (int y = 0; y < 256; y++) for (int x = 0; x < 256; x++)
            {
                bool blockEdge = (y % 64 < 3) || ((x + (y / 64) * 40) % 80 < 3);
                int lx = x % 80; int ly = y % 64;
                bool tally = (ly > 14 && ly < 48) && (lx == 20 || lx == 28 || lx == 36 || (lx > 44 && lx < 62 && Mathf.Abs(lx - 53) == Mathf.Abs(ly - 31) / 2));
                bool notch = (ly == 31 && lx > 16 && lx < 42);
                float chisel = (tally || notch) ? 0.34f : 0.78f;
                float n = (Mathf.PerlinNoise(x * 0.1f, y * 0.1f) - 0.5f) * 0.14f;
                float g = (blockEdge ? 0.42f : chisel) + n;
                px[y * 256 + x] = new Color(g, g * 0.92f, g * 0.80f, 1f);
            }
            t.SetPixels(px); t.Apply();
            return ObregonMeshAndMaterialKit.SavePng(path, t, false);
        }

        private static Texture2D MakeDirtVergeTex(string path) => MakeRoughTex(path, 0.72f, 0.18f);

        private static Texture2D MakeRoughTex(string path, float baseVal, float amp)
        {
            var t = new Texture2D(128, 128, TextureFormat.RGBA32, true);
            var px = new Color[128 * 128];
            for (int y = 0; y < 128; y++) for (int x = 0; x < 128; x++)
            {
                float g = baseVal + (Mathf.PerlinNoise(x * 0.12f, y * 0.12f) - 0.5f) * amp;
                px[y * 128 + x] = new Color(g, g * 0.95f, g * 0.89f, 1f);
            }
            t.SetPixels(px); t.Apply();
            return ObregonMeshAndMaterialKit.SavePng(path, t, false);
        }

        private static Texture2D MakeMaderosDocsTex(string path)
        {
            var t = new Texture2D(256, 256, TextureFormat.RGBA32, true);
            var px = new Color[256 * 256];
            for (int y = 0; y < 256; y++) for (int x = 0; x < 256; x++)
            {
                bool margin = x < 16 || x > 240 || y < 16 || y > 240;
                bool textLine = !margin && y % 18 < 4 && (x > 28 && x < 210);
                bool blueprintGrid = !margin && (x > 130 && y > 130) && (x % 20 == 0 || y % 20 == 0);
                Color col = margin ? new Color(0.55f, 0.46f, 0.34f, 1f)
                    : (textLine || blueprintGrid) ? new Color(0.26f, 0.22f, 0.18f, 1f)
                    : new Color(0.84f, 0.76f, 0.60f, 1f);
                float age = (Mathf.PerlinNoise(x * 0.06f, y * 0.06f) - 0.5f) * 0.12f;
                px[y * 256 + x] = new Color(col.r + age, col.g + age, col.b + age, 1f);
            }
            t.SetPixels(px); t.Apply();
            return ObregonMeshAndMaterialKit.SavePng(path, t, false);
        }
    }
}
#endif
