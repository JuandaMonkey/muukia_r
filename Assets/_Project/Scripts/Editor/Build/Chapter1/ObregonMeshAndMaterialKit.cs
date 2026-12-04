#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Texturas suaves, materiales PBR (MUUKIA/Art/DecaySurface con instancing), señales ficticias
    /// y mallas biseladas con UV métrico + vertex color AO dentro de
    /// Assets/_Project/Scenes/Chapter1/CH01_04_Obregon/.
    /// </summary>
    public static class ObregonMeshAndMaterialKit
    {
        public const string SceneRoot = "Assets/_Project/Scenes/Chapter1/CH01_04_Obregon";
        public const string TexDir = SceneRoot + "/Textures";
        public const string MatDir = SceneRoot + "/Materials";
        public const string MeshDir = SceneRoot + "/Meshes";
        public const string PrefabDir = SceneRoot + "/Prefabs";

        public sealed class ObregonMatSet
        {
            public Material PlasterWarm;
            public Material PlasterCream;
            public Material BrickHouse;
            public Material ConcreteBlock;
            public Material AsphaltWorn;
            public Material SidewalkConcrete;
            public Material YardDirtGravel;
            public Material CastleBrick;
            public Material CastleCantera;
            public Material CastleDarkTrim;
            public Material WindowGlass;
            public Material ShadowAmbiguous;
            public Material TapeHazard;
            public Material MarkerYellow;
            public Material WoodWorn;
            public Material RustMetal;
            public Material FoliageNeem;
            public Material BarkMesquite;
            public Material CanalWater;
            public Material FarmFieldGreen;
            public Material FarmFieldOchre;
            public Material SignStreet;
            public Material SignStore;
            public Material StainDecal;
            public Material PressVanPaint;
            public Material ConeOrange;
        }

        public static ObregonMatSet BuildMaterials(ObregonNameTableSO names)
        {
            BuildReflect.EnsureDir(TexDir); BuildReflect.EnsureDir(MatDir);
            BuildReflect.EnsureDir(MeshDir); BuildReflect.EnsureDir(PrefabDir);

            Texture2D smoothPlaster = MakeNoiseTex(TexDir + "/TEX_Obr_PlasterSmooth.png", 0.93f, 0.05f, 4.5f);
            Texture2D brickTex = MakeBrickTex(TexDir + "/TEX_Obr_Brick.png");
            Texture2D canteraTex = MakeNoiseTex(TexDir + "/TEX_Obr_Cantera.png", 0.88f, 0.10f, 8.0f);
            Texture2D asphaltTex = MakeNoiseTex(TexDir + "/TEX_Obr_Asphalt.png", 0.82f, 0.14f, 18.0f);
            Texture2D tapeTex = MakeTapeTex(TexDir + "/TEX_Obr_CordonTape.png");
            Texture2D normSoft = MakeSoftNormal(TexDir + "/TEX_Obr_SoftNormal.png");
            Texture2D decaySoft = MakeSoftDecay(TexDir + "/TEX_Obr_SoftDecay.png");
            Texture2D stainTex = MakeStainTex(TexDir + "/TEX_Obr_DryStain.png");
            Texture2D plateBg = MakeSignBg(TexDir + "/TEX_Obr_SignPlate.png", new Color(0.18f, 0.25f, 0.20f));
            Texture2D storeBg = MakeSignBg(TexDir + "/TEX_Obr_StorePlate.png", new Color(0.84f, 0.78f, 0.66f));

            Shader decay = Shader.Find("MUUKIA/Art/DecaySurface") ?? Shader.Find("Universal Render Pipeline/Lit");
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");

            var s = new ObregonMatSet
            {
                PlasterWarm = Decay(MatDir + "/M_Obr_PlasterWarm.mat", decay, smoothPlaster, normSoft, decaySoft, new Color(0.84f, 0.74f, 0.60f), 0f, 0.18f, 0.12f, 0.12f),
                PlasterCream = Decay(MatDir + "/M_Obr_PlasterCream.mat", decay, smoothPlaster, normSoft, decaySoft, new Color(0.89f, 0.84f, 0.75f), 0f, 0.20f, 0.08f, 0.10f),
                BrickHouse = Decay(MatDir + "/M_Obr_BrickHouse.mat", decay, brickTex, normSoft, decaySoft, new Color(0.68f, 0.43f, 0.31f), 0f, 0.16f, 0.18f, 0.14f),
                ConcreteBlock = Decay(MatDir + "/M_Obr_ConcreteBlock.mat", decay, brickTex, normSoft, decaySoft, new Color(0.64f, 0.61f, 0.57f), 0f, 0.18f, 0.20f, 0.15f),
                AsphaltWorn = Decay(MatDir + "/M_Obr_AsphaltWorn.mat", decay, asphaltTex, normSoft, decaySoft, new Color(0.28f, 0.27f, 0.26f), 0f, 0.16f, 0.28f, 0.18f),
                SidewalkConcrete = Decay(MatDir + "/M_Obr_Sidewalk.mat", decay, smoothPlaster, normSoft, decaySoft, new Color(0.72f, 0.68f, 0.61f), 0f, 0.22f, 0.22f, 0.14f),
                YardDirtGravel = Decay(MatDir + "/M_Obr_DirtGravel.mat", decay, asphaltTex, normSoft, decaySoft, new Color(0.56f, 0.45f, 0.34f), 0f, 0.10f, 0.26f, 0.15f),
                CastleBrick = Decay(MatDir + "/M_Obr_CastleBrick.mat", decay, brickTex, normSoft, decaySoft, new Color(0.58f, 0.36f, 0.27f), 0f, 0.20f, 0.24f, 0.18f),
                CastleCantera = Decay(MatDir + "/M_Obr_CastleCantera.mat", decay, canteraTex, normSoft, decaySoft, new Color(0.74f, 0.65f, 0.54f), 0f, 0.26f, 0.22f, 0.16f),
                CastleDarkTrim = Decay(MatDir + "/M_Obr_CastleTrim.mat", decay, canteraTex, normSoft, decaySoft, new Color(0.24f, 0.21f, 0.19f), 0.35f, 0.32f, 0.20f, 0.14f),
                WindowGlass = Trans(MatDir + "/M_Obr_WindowGlass.mat", urpLit, null, new Color(0.26f, 0.31f, 0.32f, 0.68f), 0.88f),
                ShadowAmbiguous = Trans(MatDir + "/M_Obr_AmbiguousShadow.mat", urpLit, stainTex, new Color(0.05f, 0.04f, 0.05f, 0.55f), 0.05f),
                TapeHazard = UnlitOrLit(MatDir + "/M_Obr_CordonTape.mat", urpLit, tapeTex, Color.white, 0.32f),
                MarkerYellow = Decay(MatDir + "/M_Obr_MarkerYellow.mat", decay, smoothPlaster, normSoft, decaySoft, new Color(0.92f, 0.74f, 0.18f), 0f, 0.45f, 0.04f, 0.05f),
                WoodWorn = Decay(MatDir + "/M_Obr_WoodWorn.mat", decay, smoothPlaster, normSoft, decaySoft, new Color(0.46f, 0.33f, 0.22f), 0f, 0.24f, 0.22f, 0.14f),
                RustMetal = Decay(MatDir + "/M_Obr_RustMetal.mat", decay, canteraTex, normSoft, decaySoft, new Color(0.36f, 0.31f, 0.28f), 0.60f, 0.34f, 0.24f, 0.16f),
                FoliageNeem = Decay(MatDir + "/M_Obr_FoliageNeem.mat", decay, smoothPlaster, normSoft, decaySoft, new Color(0.28f, 0.40f, 0.21f), 0f, 0.20f, 0.08f, 0.06f),
                BarkMesquite = Decay(MatDir + "/M_Obr_BarkMesquite.mat", decay, brickTex, normSoft, decaySoft, new Color(0.35f, 0.27f, 0.20f), 0f, 0.14f, 0.18f, 0.12f),
                CanalWater = Decay(MatDir + "/M_Obr_CanalWater.mat", decay, smoothPlaster, normSoft, decaySoft, new Color(0.22f, 0.29f, 0.27f), 0f, 0.82f, 0.05f, 0.05f),
                FarmFieldGreen = Decay(MatDir + "/M_Obr_FarmGreen.mat", decay, canteraTex, normSoft, decaySoft, new Color(0.36f, 0.43f, 0.24f), 0f, 0.10f, 0.15f, 0.10f),
                FarmFieldOchre = Decay(MatDir + "/M_Obr_FarmOchre.mat", decay, canteraTex, normSoft, decaySoft, new Color(0.60f, 0.49f, 0.32f), 0f, 0.10f, 0.18f, 0.12f),
                SignStreet = UnlitOrLit(MatDir + "/M_Obr_SignStreet.mat", urpLit, plateBg, Color.white, 0.35f),
                SignStore = UnlitOrLit(MatDir + "/M_Obr_SignStore.mat", urpLit, storeBg, Color.white, 0.25f),
                StainDecal = Trans(MatDir + "/M_Obr_StainDecal.mat", urpLit, stainTex, new Color(0.24f, 0.21f, 0.18f, 0.34f), 0.12f),
                PressVanPaint = Decay(MatDir + "/M_Obr_PressVan.mat", decay, smoothPlaster, normSoft, decaySoft, new Color(0.76f, 0.77f, 0.76f), 0.25f, 0.46f, 0.08f, 0.08f),
                ConeOrange = Decay(MatDir + "/M_Obr_ConeOrange.mat", decay, smoothPlaster, normSoft, decaySoft, new Color(0.86f, 0.42f, 0.12f), 0f, 0.38f, 0.10f, 0.06f)
            };

            AssetDatabase.SaveAssets();
            return s;
        }

        public static GameObject SpawnBox(Transform parent, string goName, string meshName, Vector3 pos, Vector3 rot, Vector3 size, float bevel, float uvScale, Material mat, bool isStatic = true, bool withCollider = true, float aoDark = 0.78f)
            => SpawnBoxInPath($"{MeshDir}/{meshName}.asset", parent, goName, meshName, pos, rot, size, bevel, uvScale, mat, isStatic, withCollider, aoDark);

        public static GameObject SpawnBoxInPath(string meshAssetPath, Transform parent, string goName, string meshName, Vector3 pos, Vector3 rot, Vector3 size, float bevel, float uvScale, Material mat, bool isStatic = true, bool withCollider = true, float aoDark = 0.78f)
        {
            var b = new MeshBuilderUtil();
            b.AddBevelBox(Vector3.zero, size, bevel, uvScale, 0f, 2);
            Mesh m = b.ToMesh(false);
            Vector3[] verts = m.vertices;
            if (verts != null && verts.Length > 0)
            {
                var cols = new Color[verts.Length];
                float halfY = Mathf.Max(0.01f, size.y * 0.5f);
                Color aoBot = new Color(aoDark, aoDark, aoDark * 0.96f, 1f);
                for (int i = 0; i < verts.Length; i++)
                {
                    float t = Mathf.Clamp01((verts[i].y + halfY) / (2f * halfY));
                    cols[i] = Color.Lerp(aoBot, Color.white, t * t * (3f - 2f * t));
                }
                m.colors = cols;
            }
            m.name = meshName;
            m = MeshBuilderUtil.PersistMeshAsset(meshAssetPath, m);

            var go = new GameObject(goName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = rot;
            go.isStatic = isStatic;
            go.AddComponent<MeshFilter>().sharedMesh = m;
            var r = go.AddComponent<MeshRenderer>();
            if (mat != null) r.sharedMaterial = mat;
            if (withCollider) go.AddComponent<BoxCollider>().size = size;
            return go;
        }

        public static Material Decay(string path, Shader sh, Texture2D alb, Texture2D nrm, Texture2D dec, Color tint, float metal, float smooth, float dirt, float grunge)
        {
            Material m = LoadMat(path, sh);
            m.SetColor("_BaseColor", tint); m.SetTexture("_BaseMap", alb); m.SetTexture("_BumpMap", nrm); m.SetTexture("_DecayMaskMap", dec);
            m.SetFloat("_BumpScale", 0.35f); m.SetFloat("_Metallic", metal); m.SetFloat("_Smoothness", smooth);
            m.SetFloat("_UseMaskMap", 0f); m.DisableKeyword("_MASKMAP");
            m.SetFloat("_UseDecayMaskMap", 1f); m.EnableKeyword("_DECAYMASKMAP");
            m.SetFloat("_Dirt", dirt); m.SetFloat("_GrungeScale", grunge); m.SetFloat("_LocalDecayMix", 1f); m.SetFloat("_Decay", dirt);
            m.enableInstancing = true; EditorUtility.SetDirty(m); return m;
        }

        private static Material Trans(string path, Shader sh, Texture2D tex, Color col, float smooth)
        {
            Material m = LoadMat(path, sh);
            m.SetFloat("_Surface", 1f); m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0f);
            m.SetOverrideTag("RenderType", "Transparent"); m.renderQueue = 3000; m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            if (tex != null) m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", col); m.SetFloat("_Smoothness", smooth); m.enableInstancing = true;
            EditorUtility.SetDirty(m); return m;
        }

        private static Material UnlitOrLit(string path, Shader sh, Texture2D tex, Color col, float smooth)
        {
            Material m = LoadMat(path, sh); m.SetTexture("_BaseMap", tex); m.SetColor("_BaseColor", col); m.SetFloat("_Smoothness", smooth);
            m.enableInstancing = true; EditorUtility.SetDirty(m); return m;
        }

        public static Material LoadMat(string path, Shader sh)
        {
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, path); } else if (m.shader != sh) m.shader = sh;
            m.name = Path.GetFileNameWithoutExtension(path); return m;
        }

        private static Texture2D MakeNoiseTex(string path, float baseVal, float amp, float freq)
        {
            var t = new Texture2D(256, 256, TextureFormat.RGBA32, true); var px = new Color[256 * 256];
            for (int y = 0; y < 256; y++) for (int x = 0; x < 256; x++)
            {
                float g = baseVal + (Mathf.PerlinNoise(x / 256f * freq, y / 256f * freq) - 0.5f) * amp;
                px[y * 256 + x] = new Color(g, g, g * 0.98f, 1f);
            }
            t.SetPixels(px); t.Apply(); return SavePng(path, t, false);
        }

        private static Texture2D MakeBrickTex(string path)
        {
            var t = new Texture2D(256, 256, TextureFormat.RGBA32, true); var px = new Color[256 * 256];
            for (int y = 0; y < 256; y++) for (int x = 0; x < 256; x++)
            {
                int row = y / 32; int shift = (row % 2) * 32;
                bool mortar = (y % 32 < 3) || ((x + shift) % 64 < 3);
                float g = mortar ? 0.72f : (0.90f + (Mathf.PerlinNoise(x * 0.08f, y * 0.08f) - 0.5f) * 0.12f);
                px[y * 256 + x] = new Color(g, g * 0.98f, g * 0.96f, 1f);
            }
            t.SetPixels(px); t.Apply(); return SavePng(path, t, false);
        }

        private static Texture2D MakeTapeTex(string path)
        {
            var t = new Texture2D(128, 64, TextureFormat.RGBA32, true); var px = new Color[128 * 64];
            for (int y = 0; y < 64; y++) for (int x = 0; x < 128; x++)
            {
                bool dark = ((x + y) / 16) % 2 == 0;
                px[y * 128 + x] = dark ? new Color(0.14f, 0.12f, 0.09f, 1f) : new Color(0.92f, 0.72f, 0.14f, 1f);
            }
            t.SetPixels(px); t.Apply(); return SavePng(path, t, false);
        }

        public static Texture2D MakeSoftNormal(string path)
        {
            var t = new Texture2D(128, 128, TextureFormat.RGBA32, true, true); var px = new Color[128 * 128];
            for (int y = 0; y < 128; y++) for (int x = 0; x < 128; x++)
            {
                float nx = (Mathf.PerlinNoise(x * 0.08f, y * 0.08f) - 0.5f) * 0.14f;
                float ny = (Mathf.PerlinNoise(x * 0.08f + 5f, y * 0.08f + 3f) - 0.5f) * 0.14f;
                px[y * 128 + x] = new Color(0.5f + nx, 0.5f + ny, 1f, 1f);
            }
            t.SetPixels(px); t.Apply(); return SavePng(path, t, true);
        }

        public static Texture2D MakeSoftDecay(string path)
        {
            var t = new Texture2D(128, 128, TextureFormat.RGBA32, true, true); var px = new Color[128 * 128];
            for (int y = 0; y < 128; y++) for (int x = 0; x < 128; x++)
                px[y * 128 + x] = new Color(Mathf.PerlinNoise(x * 0.06f, y * 0.06f) * 0.35f, 0.04f, 0.03f, 1f);
            t.SetPixels(px); t.Apply(); return SavePng(path, t, false, true);
        }

        private static Texture2D MakeStainTex(string path)
        {
            var t = new Texture2D(128, 128, TextureFormat.RGBA32, true); var px = new Color[128 * 128];
            for (int y = 0; y < 128; y++) for (int x = 0; x < 128; x++)
            {
                float d = new Vector2((x - 64f) / 64f, (y - 64f) / 64f).magnitude + (Mathf.PerlinNoise(x * 0.08f, y * 0.08f) - 0.5f) * 0.28f;
                px[y * 128 + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(1f - Mathf.SmoothStep(0.32f, 0.96f, d)));
            }
            t.SetPixels(px); t.Apply(); return SavePng(path, t, false);
        }

        private static Texture2D MakeSignBg(string path, Color bg)
        {
            var t = new Texture2D(256, 128, TextureFormat.RGBA32, true); var px = new Color[256 * 128];
            for (int y = 0; y < 128; y++) for (int x = 0; x < 256; x++)
                px[y * 256 + x] = (x < 6 || x > 249 || y < 6 || y > 121) ? bg * 0.72f : bg;
            t.SetPixels(px); t.Apply(); return SavePng(path, t, false);
        }

        public static Texture2D SavePng(string path, Texture2D tex, bool isNormal, bool isLinear = false)
        {
            File.WriteAllBytes(path, tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null) { imp.textureType = isNormal ? TextureImporterType.NormalMap : TextureImporterType.Default; imp.sRGBTexture = !isNormal && !isLinear; imp.wrapMode = TextureWrapMode.Repeat; imp.SaveAndReimport(); }
            var loaded = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (loaded != null) loaded.name = Path.GetFileNameWithoutExtension(path);
            return loaded;
        }
    }
}
#endif
