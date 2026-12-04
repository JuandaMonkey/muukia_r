#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Texturas y materiales PBR subterráneos para CH01_06_Pursuit inspirados en las 3 referencias:
    /// cimbra de concreto (Ref. 2), losa húmeda/pilares/rejas (Ref. 3) y umbral de piedra ámbar (Ref. 1).
    /// </summary>
    public static class PursuitMeshAndMaterialKit
    {
        public const string SceneRoot = "Assets/_Project/Scenes/Chapter1/CH01_06_Pursuit";
        public const string TexDir = SceneRoot + "/Textures";
        public const string MatDir = SceneRoot + "/Materials";
        public const string MeshDir = SceneRoot + "/Meshes";

        public sealed class PursuitMatSet
        {
            public Material FormworkConcrete;
            public Material PillarConcrete;
            public Material FloorDamp;
            public Material CeilingSlab;
            public Material RebarSteel;
            public Material MetalDoor;
            public Material CryptStone;
            public Material FluorescentEmissive;
            public Material AmberBrazierEmissive;
            public Material DancerSilhouette;
            public Material DancerRedEye;
            public Material FlashlightBody;
            public Material HandWrap;
        }

        public static PursuitMatSet BuildMaterials()
        {
            BuildReflect.EnsureDir(TexDir); BuildReflect.EnsureDir(MatDir); BuildReflect.EnsureDir(MeshDir);

            Texture2D formworkTex = MakeFormworkTex(TexDir + "/TEX_Pursuit_FormworkConcrete.png");
            Texture2D floorTex = MakeDampFloorTex(TexDir + "/TEX_Pursuit_FloorConcrete.png");
            Texture2D cryptTex = MakeCryptStoneTex(TexDir + "/TEX_Pursuit_CryptStone.png");
            Texture2D steelTex = MakeRoughSteelTex(TexDir + "/TEX_Pursuit_RustSteel.png");
            Texture2D normMap = ObregonMeshAndMaterialKit.MakeSoftNormal(TexDir + "/TEX_Pursuit_Normal.png");
            Texture2D decayMap = ObregonMeshAndMaterialKit.MakeSoftDecay(TexDir + "/TEX_Pursuit_Decay.png");

            Shader decay = Shader.Find("MUUKIA/Art/DecaySurface") ?? Shader.Find("Universal Render Pipeline/Lit");
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");

            var s = new PursuitMatSet
            {
                FormworkConcrete = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Pursuit_FormworkConcrete.mat", decay, formworkTex, normMap, decayMap,
                    new Color(0.60f, 0.56f, 0.51f), 0f, 0.22f, 0.28f, 0.16f),
                PillarConcrete = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Pursuit_PillarConcrete.mat", decay, formworkTex, normMap, decayMap,
                    new Color(0.46f, 0.47f, 0.46f), 0f, 0.26f, 0.26f, 0.15f),
                FloorDamp = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Pursuit_FloorDamp.mat", decay, floorTex, normMap, decayMap,
                    new Color(0.39f, 0.40f, 0.39f), 0.04f, 0.44f, 0.32f, 0.18f),
                CeilingSlab = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Pursuit_CeilingSlab.mat", decay, formworkTex, normMap, decayMap,
                    new Color(0.28f, 0.29f, 0.30f), 0f, 0.14f, 0.26f, 0.14f),
                RebarSteel = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Pursuit_RebarSteel.mat", decay, steelTex, normMap, decayMap,
                    new Color(0.22f, 0.21f, 0.21f), 0.78f, 0.38f, 0.28f, 0.14f),
                MetalDoor = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Pursuit_MetalDoor.mat", decay, steelTex, normMap, decayMap,
                    new Color(0.28f, 0.30f, 0.30f), 0.70f, 0.34f, 0.30f, 0.16f),
                CryptStone = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Pursuit_CryptStone.mat", decay, cryptTex, normMap, decayMap,
                    new Color(0.66f, 0.56f, 0.44f), 0f, 0.22f, 0.22f, 0.14f),
                FluorescentEmissive = Emissive(MatDir + "/M_Pursuit_FluorescentEmissive.mat", urpLit,
                    new Color(0.76f, 0.93f, 0.98f), new Color(0.68f, 0.94f, 1.00f) * 3.1f),
                AmberBrazierEmissive = Emissive(MatDir + "/M_Pursuit_AmberEmissive.mat", urpLit,
                    new Color(0.95f, 0.62f, 0.24f), new Color(1.00f, 0.64f, 0.22f) * 2.9f),
                DancerSilhouette = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Pursuit_DancerSilhouette.mat", decay, steelTex, normMap, decayMap,
                    new Color(0.08f, 0.08f, 0.09f), 0f, 0.12f, 0.10f, 0.08f),
                DancerRedEye = Emissive(MatDir + "/M_Pursuit_DancerRedEye.mat", urpLit,
                    new Color(0.95f, 0.12f, 0.08f), new Color(1.00f, 0.08f, 0.05f) * 4.6f),
                FlashlightBody = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Pursuit_FlashlightBody.mat", decay, steelTex, normMap, decayMap,
                    new Color(0.11f, 0.12f, 0.14f), 0.65f, 0.48f, 0.08f, 0.04f),
                HandWrap = ObregonMeshAndMaterialKit.Decay(MatDir + "/M_Pursuit_HandWrap.mat", decay, floorTex, normMap, decayMap,
                    new Color(0.24f, 0.27f, 0.30f), 0f, 0.18f, 0.12f, 0.08f)
            };

            AssetDatabase.SaveAssets();
            return s;
        }

        public static GameObject SpawnBox(Transform parent, string goName, string meshName, Vector3 pos, Vector3 rot,
            Vector3 size, float bevel, float uvScale, Material mat, bool isStatic = true, bool withCollider = true, float aoDark = 0.70f)
            => ObregonMeshAndMaterialKit.SpawnBoxInPath($"{MeshDir}/{meshName}.asset", parent, goName, meshName,
                pos, rot, size, bevel, uvScale, mat, isStatic, withCollider, aoDark);

        private static Material Emissive(string path, Shader sh, Color baseCol, Color emissionCol)
        {
            Material m = ObregonMeshAndMaterialKit.LoadMat(path, sh);
            m.SetColor("_BaseColor", baseCol);
            m.SetColor("_EmissionColor", emissionCol);
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            m.enableInstancing = true;
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Texture2D MakeFormworkTex(string path)
        {
            var t = new Texture2D(256, 256, TextureFormat.RGBA32, true);
            var px = new Color[256 * 256];
            for (int y = 0; y < 256; y++)
            {
                bool plankSeam = (y % 42) < 2;
                for (int x = 0; x < 256; x++)
                {
                    bool vertJoint = (x % 128) < 2 && ((y / 42) % 2 == 0);
                    float grain = (Mathf.PerlinNoise(x * 0.06f, y * 0.14f) - 0.5f) * 0.16f;
                    float pit = Mathf.PerlinNoise(x * 0.24f, y * 0.24f) > 0.78f ? -0.10f : 0f;
                    bool tieHole = ((x % 128 == 64 || x % 128 == 65) && (y % 84 == 21 || y % 84 == 22));
                    float g = 0.78f + grain + pit;
                    if (plankSeam || vertJoint) g *= 0.76f;
                    if (tieHole) g *= 0.50f;
                    px[y * 256 + x] = new Color(g, g * 0.99f, g * 0.96f, 1f);
                }
            }
            t.SetPixels(px); t.Apply();
            return ObregonMeshAndMaterialKit.SavePng(path, t, false);
        }

        private static Texture2D MakeDampFloorTex(string path)
        {
            var t = new Texture2D(256, 256, TextureFormat.RGBA32, true);
            var px = new Color[256 * 256];
            for (int y = 0; y < 256; y++) for (int x = 0; x < 256; x++)
            {
                float stain = Mathf.PerlinNoise(x * 0.03f, y * 0.03f);
                float grit = (Mathf.PerlinNoise(x * 0.18f, y * 0.18f) - 0.5f) * 0.14f;
                float g = Mathf.Lerp(0.56f, 0.88f, Mathf.SmoothStep(0.35f, 0.72f, stain)) + grit;
                px[y * 256 + x] = new Color(g, g, g * 0.98f, 1f);
            }
            t.SetPixels(px); t.Apply();
            return ObregonMeshAndMaterialKit.SavePng(path, t, false);
        }

        private static Texture2D MakeCryptStoneTex(string path)
        {
            var t = new Texture2D(256, 256, TextureFormat.RGBA32, true);
            var px = new Color[256 * 256];
            for (int y = 0; y < 256; y++) for (int x = 0; x < 256; x++)
            {
                int row = y / 28;
                int shift = (row % 2) * 32;
                bool mortar = (y % 28 < 3) || ((x + shift) % 64 < 3);
                float stoneVar = Mathf.PerlinNoise((x + shift) / 64f, row * 1.7f) * 0.16f;
                float g = (mortar ? 0.56f : 0.80f + stoneVar) + (Mathf.PerlinNoise(x * 0.1f, y * 0.1f) - 0.5f) * 0.08f;
                px[y * 256 + x] = new Color(g, g * 0.96f, g * 0.89f, 1f);
            }
            t.SetPixels(px); t.Apply();
            return ObregonMeshAndMaterialKit.SavePng(path, t, false);
        }

        private static Texture2D MakeRoughSteelTex(string path)
        {
            var t = new Texture2D(128, 128, TextureFormat.RGBA32, true);
            var px = new Color[128 * 128];
            for (int y = 0; y < 128; y++) for (int x = 0; x < 128; x++)
            {
                float r = Mathf.PerlinNoise(x * 0.12f, y * 0.12f);
                float streak = Mathf.PerlinNoise(x * 0.04f, y * 0.25f) * 0.14f;
                float g = 0.68f + (r - 0.5f) * 0.20f - streak;
                px[y * 128 + x] = new Color(g, g * 0.96f, g * 0.94f, 1f);
            }
            t.SetPixels(px); t.Apply();
            return ObregonMeshAndMaterialKit.SavePng(path, t, false);
        }
    }
}
#endif
