#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Texturas suaves de baja frecuencia, materiales PBR (MUUKIA/Art/DecaySurface con instancing),
    /// letreros ficticios sin marca y constructor de mallas biseladas con UV métrico + vertex color AO
    /// dentro de Assets/_Project/Scenes/Chapter1/CH01_02_Clinic/.
    /// </summary>
    public static class ClinicMeshAndMaterialKit
    {
        public const string SceneRoot = "Assets/_Project/Scenes/Chapter1/CH01_02_Clinic";
        public const string TexDir = SceneRoot + "/Textures";
        public const string MatDir = SceneRoot + "/Materials";
        public const string MeshDir = SceneRoot + "/Meshes";
        public const string PrefabDir = SceneRoot + "/Prefabs";

        public sealed class ClinicMaterialSet
        {
            public Material StuccoOchre;
            public Material StuccoWarmWhite;
            public Material PlinthDark;
            public Material Asphalt;
            public Material AsphaltStripe;
            public Material ConcreteSidewalk;
            public Material ConcreteTactile;
            public Material ConcreteCurb;
            public Material LobbyTile;
            public Material GardenTile;
            public Material RiverGravel;
            public Material CanopyMetal;
            public Material DoorFrameMetal;
            public Material GlassDoor;
            public Material GlassLobbyWindow;
            public Material WoodBench;
            public Material HandrailSteel;
            public Material PlanterSoil;
            public Material Bougainvillea;
            public Material OrangeFoliage;
            public Material CactusGreen;
            public Material SignClinic;
            public Material SignSchedule;
            public Material SignDoorPlaque;
            public Material StainDecal;
            public Material HeatHaze;
            public Material DashCluster;
            public Material RedAccent;
            public Material AmberAccent;
            public Material SecurityShirt;
            public Material StaffScrubs;
        }

        public static ClinicMaterialSet BuildMaterials()
        {
            BuildReflect.EnsureDir(TexDir);
            BuildReflect.EnsureDir(MatDir);
            BuildReflect.EnsureDir(MeshDir);
            BuildReflect.EnsureDir(PrefabDir);

            Texture2D smoothPlasterTex = BuildSmoothPlasterTex(TexDir + "/TEX_Clinic_StuccoSmooth.png", false);
            Texture2D cleanNormal = BuildSoftNormalTex(TexDir + "/TEX_Clinic_SoftNormal.png");
            Texture2D softDecay = BuildSoftDecayTex(TexDir + "/TEX_Clinic_SoftDecay.png");
            Texture2D tileTex = BuildTileGridTex(TexDir + "/TEX_Clinic_TileGrid.png");
            Texture2D asphaltTex = BuildAsphaltTex(TexDir + "/TEX_Clinic_Asphalt.png");
            Texture2D signClinicTex = BuildSignTexture(TexDir + "/TEX_Clinic_MainSign.png", "CLÍNICA DE SALUD MENTAL", "", new Color(0.24f, 0.21f, 0.18f), new Color(0.90f, 0.87f, 0.81f), 512, 128);
            Texture2D signSchedTex = BuildSignTexture(TexDir + "/TEX_Clinic_ScheduleSign.png", "HORARIO DE CITAS", "Lun–Sáb 08:00–17:00  |  Tel. 000-000-0000", new Color(0.89f, 0.86f, 0.79f), new Color(0.20f, 0.18f, 0.16f), 512, 256);
            Texture2D signDoorTex = BuildSignTexture(TexDir + "/TEX_Clinic_DoorPlaque.png", "ACCESO CON CITA", "Timbre en recepción", new Color(0.22f, 0.24f, 0.25f), new Color(0.92f, 0.90f, 0.85f), 256, 128);
            Texture2D stainTex = BuildDecalStainTex(TexDir + "/TEX_Clinic_DryStain.png");

            Shader decay = Shader.Find("MUUKIA/Art/DecaySurface") ?? Shader.Find("Universal Render Pipeline/Lit");
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            Shader sunShaft = Shader.Find("MUUKIA/VFX/SunShaftAdditive") ?? Shader.Find("Universal Render Pipeline/Unlit");

            var set = new ClinicMaterialSet
            {
                StuccoOchre = MakeDecay(MatDir + "/M_Clinic_StuccoOchre.mat", decay, smoothPlasterTex, cleanNormal, softDecay, new Color(0.87f, 0.81f, 0.69f), 0f, 0.20f, 0.08f, 0.12f),
                StuccoWarmWhite = MakeDecay(MatDir + "/M_Clinic_StuccoWarmWhite.mat", decay, smoothPlasterTex, cleanNormal, softDecay, new Color(0.93f, 0.90f, 0.84f), 0f, 0.22f, 0.05f, 0.08f),
                PlinthDark = MakeDecay(MatDir + "/M_Clinic_PlinthDark.mat", decay, smoothPlasterTex, cleanNormal, softDecay, new Color(0.42f, 0.37f, 0.32f), 0f, 0.26f, 0.22f, 0.15f),
                Asphalt = MakeDecay(MatDir + "/M_Clinic_Asphalt.mat", decay, asphaltTex, cleanNormal, softDecay, new Color(0.32f, 0.31f, 0.30f), 0f, 0.18f, 0.25f, 0.16f),
                AsphaltStripe = MakeDecay(MatDir + "/M_Clinic_AsphaltStripe.mat", decay, smoothPlasterTex, cleanNormal, softDecay, new Color(0.82f, 0.78f, 0.68f), 0f, 0.14f, 0.32f, 0.20f),
                ConcreteSidewalk = MakeDecay(MatDir + "/M_Clinic_ConcreteSidewalk.mat", decay, smoothPlasterTex, cleanNormal, softDecay, new Color(0.76f, 0.73f, 0.68f), 0f, 0.24f, 0.15f, 0.12f),
                ConcreteTactile = MakeDecay(MatDir + "/M_Clinic_ConcreteTactile.mat", decay, tileTex, cleanNormal, softDecay, new Color(0.80f, 0.68f, 0.38f), 0f, 0.28f, 0.18f, 0.10f),
                ConcreteCurb = MakeDecay(MatDir + "/M_Clinic_ConcreteCurb.mat", decay, smoothPlasterTex, cleanNormal, softDecay, new Color(0.68f, 0.64f, 0.58f), 0f, 0.22f, 0.24f, 0.18f),
                LobbyTile = MakeDecay(MatDir + "/M_Clinic_LobbyTile.mat", decay, tileTex, cleanNormal, softDecay, new Color(0.88f, 0.87f, 0.83f), 0f, 0.52f, 0.04f, 0.05f),
                GardenTile = MakeDecay(MatDir + "/M_Clinic_GardenTile.mat", decay, tileTex, cleanNormal, softDecay, new Color(0.74f, 0.66f, 0.56f), 0f, 0.32f, 0.16f, 0.14f),
                RiverGravel = MakeDecay(MatDir + "/M_Clinic_RiverGravel.mat", decay, asphaltTex, cleanNormal, softDecay, new Color(0.58f, 0.54f, 0.48f), 0f, 0.16f, 0.22f, 0.12f),
                CanopyMetal = MakeDecay(MatDir + "/M_Clinic_CanopyMetal.mat", decay, smoothPlasterTex, cleanNormal, softDecay, new Color(0.28f, 0.31f, 0.33f), 0.55f, 0.48f, 0.08f, 0.08f),
                DoorFrameMetal = MakeDecay(MatDir + "/M_Clinic_DoorFrameMetal.mat", decay, smoothPlasterTex, cleanNormal, softDecay, new Color(0.46f, 0.48f, 0.50f), 0.78f, 0.66f, 0.05f, 0.06f),
                GlassDoor = MakeGlass(MatDir + "/M_Clinic_GlassDoor.mat", urpLit, new Color(0.76f, 0.86f, 0.88f, 0.28f), 0.92f),
                GlassLobbyWindow = MakeGlass(MatDir + "/M_Clinic_GlassWindow.mat", urpLit, new Color(0.62f, 0.72f, 0.75f, 0.38f), 0.88f),
                WoodBench = MakeDecay(MatDir + "/M_Clinic_WoodBench.mat", decay, smoothPlasterTex, cleanNormal, softDecay, new Color(0.52f, 0.38f, 0.26f), 0f, 0.32f, 0.14f, 0.10f),
                HandrailSteel = MakeDecay(MatDir + "/M_Clinic_HandrailSteel.mat", decay, smoothPlasterTex, cleanNormal, softDecay, new Color(0.72f, 0.74f, 0.75f), 0.85f, 0.68f, 0.04f, 0.05f),
                PlanterSoil = MakeDecay(MatDir + "/M_Clinic_PlanterSoil.mat", decay, asphaltTex, cleanNormal, softDecay, new Color(0.38f, 0.29f, 0.21f), 0f, 0.08f, 0.20f, 0.10f),
                Bougainvillea = MakeDecay(MatDir + "/M_Clinic_Bougainvillea.mat", decay, smoothPlasterTex, cleanNormal, softDecay, new Color(0.72f, 0.20f, 0.44f), 0f, 0.18f, 0.05f, 0.05f),
                OrangeFoliage = MakeDecay(MatDir + "/M_Clinic_OrangeFoliage.mat", decay, smoothPlasterTex, cleanNormal, softDecay, new Color(0.24f, 0.39f, 0.19f), 0f, 0.22f, 0.05f, 0.05f),
                CactusGreen = MakeDecay(MatDir + "/M_Clinic_CactusGreen.mat", decay, smoothPlasterTex, cleanNormal, softDecay, new Color(0.30f, 0.43f, 0.24f), 0f, 0.24f, 0.06f, 0.06f),
                SignClinic = MakeSignMat(MatDir + "/M_Clinic_SignMain.mat", urpLit, signClinicTex, 0.35f),
                SignSchedule = MakeSignMat(MatDir + "/M_Clinic_SignSchedule.mat", urpLit, signSchedTex, 0.25f),
                SignDoorPlaque = MakeSignMat(MatDir + "/M_Clinic_SignDoorPlaque.mat", urpLit, signDoorTex, 0.45f),
                StainDecal = MakeTransparentTexMat(MatDir + "/M_Clinic_StainDecal.mat", urpLit, stainTex, new Color(0.26f, 0.23f, 0.19f, 0.36f), 0.15f),
                HeatHaze = MakeTransparentTexMat(MatDir + "/M_Clinic_HeatHaze.mat", sunShaft, stainTex, new Color(1.00f, 0.92f, 0.78f, 0.045f), 0.1f),
                DashCluster = MakeEmissiveDash(MatDir + "/M_Clinic_DashCluster.mat", urpLit),
                RedAccent = MakeDecay(MatDir + "/M_Clinic_RedAccent.mat", decay, smoothPlasterTex, cleanNormal, softDecay, new Color(0.68f, 0.19f, 0.16f), 0.1f, 0.40f, 0.10f, 0.08f),
                AmberAccent = MakeDecay(MatDir + "/M_Clinic_AmberAccent.mat", decay, smoothPlasterTex, cleanNormal, softDecay, new Color(0.84f, 0.56f, 0.18f), 0f, 0.32f, 0.08f, 0.08f),
                SecurityShirt = MakeDecay(MatDir + "/M_Clinic_SecurityShirt.mat", decay, smoothPlasterTex, cleanNormal, softDecay, new Color(0.22f, 0.30f, 0.42f), 0f, 0.18f, 0.06f, 0.05f),
                StaffScrubs = MakeDecay(MatDir + "/M_Clinic_StaffScrubs.mat", decay, smoothPlasterTex, cleanNormal, softDecay, new Color(0.44f, 0.62f, 0.64f), 0f, 0.20f, 0.04f, 0.04f)
            };

            AssetDatabase.SaveAssets();
            return set;
        }

        public static Mesh GetOrBuildWorldBoxMesh(string meshName, Vector3 size, float bevel, float uvMetersPerTile, Color aoBottom, Color aoTop)
        {
            string path = $"{MeshDir}/{meshName}.asset";
            var b = new MeshBuilderUtil();
            b.AddBevelBox(Vector3.zero, size, bevel, uvMetersPerTile, 0f, 2);
            Mesh m = b.ToMesh(false);
            Vector3[] verts = m.vertices;
            if (verts != null && verts.Length > 0)
            {
                var cols = new Color[verts.Length];
                float halfY = Mathf.Max(0.01f, size.y * 0.5f);
                for (int i = 0; i < verts.Length; i++)
                {
                    float t = Mathf.Clamp01((verts[i].y + halfY) / (2f * halfY));
                    float s = t * t * (3f - 2f * t);
                    cols[i] = Color.Lerp(aoBottom, aoTop, s);
                }
                m.colors = cols;
            }
            m.name = meshName;
            return MeshBuilderUtil.PersistMeshAsset(path, m);
        }

        public static GameObject SpawnWorldBox(Transform parent, string goName, string meshName, Vector3 pos, Vector3 rot, Vector3 size, float bevel, float uvScale, Material mat, bool isStatic = true, bool withCollider = true, float aoDarkness = 0.80f)
        {
            Mesh m = GetOrBuildWorldBoxMesh(meshName, size, bevel, uvScale, new Color(aoDarkness, aoDarkness, aoDarkness * 0.96f, 1f), Color.white);
            var go = new GameObject(goName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = rot;
            go.isStatic = isStatic;
            go.AddComponent<MeshFilter>().sharedMesh = m;
            var r = go.AddComponent<MeshRenderer>();
            if (mat != null) r.sharedMaterial = mat;
            if (withCollider)
            {
                var bc = go.AddComponent<BoxCollider>();
                bc.size = size;
            }
            return go;
        }

        private static Material MakeDecay(string path, Shader sh, Texture2D albedo, Texture2D norm, Texture2D decayMap, Color tint, float metal, float smooth, float dirt, float grunge)
        {
            Material m = LoadOrNew(path, sh);
            m.SetColor("_BaseColor", tint);
            m.SetTexture("_BaseMap", albedo);
            m.SetTexture("_BumpMap", norm);
            m.SetTexture("_DecayMaskMap", decayMap);
            m.SetFloat("_BumpScale", 0.35f);
            m.SetFloat("_Metallic", metal);
            m.SetFloat("_Smoothness", smooth);
            m.SetFloat("_UseMaskMap", 0f); m.DisableKeyword("_MASKMAP");
            m.SetFloat("_UseDecayMaskMap", 1f); m.EnableKeyword("_DECAYMASKMAP");
            m.SetFloat("_Dirt", dirt);
            m.SetFloat("_GrungeScale", grunge);
            m.SetFloat("_LocalDecayMix", 1f);
            m.SetFloat("_Decay", dirt);
            m.enableInstancing = true;
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material MakeGlass(string path, Shader urpLit, Color col, float smooth)
        {
            Material m = LoadOrNew(path, urpLit);
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = 3000;
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetColor("_BaseColor", col);
            m.SetFloat("_Smoothness", smooth);
            m.enableInstancing = true;
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material MakeSignMat(string path, Shader urpLit, Texture2D tex, float smooth)
        {
            Material m = LoadOrNew(path, urpLit);
            m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", Color.white);
            m.SetFloat("_Smoothness", smooth);
            m.enableInstancing = true;
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material MakeTransparentTexMat(string path, Shader sh, Texture2D tex, Color col, float smooth)
        {
            Material m = LoadOrNew(path, sh);
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = 3000;
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", col);
            m.SetFloat("_Smoothness", smooth);
            m.enableInstancing = true;
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material MakeEmissiveDash(string path, Shader urpLit)
        {
            Material m = LoadOrNew(path, urpLit);
            m.SetColor("_BaseColor", new Color(0.08f, 0.11f, 0.10f));
            m.SetFloat("_Smoothness", 0.72f);
            m.DisableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", Color.black);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material LoadOrNew(string path, Shader sh)
        {
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, path); }
            else if (m.shader != sh) m.shader = sh;
            m.name = Path.GetFileNameWithoutExtension(path);
            return m;
        }

        private static Texture2D BuildSmoothPlasterTex(string path, bool _)
        {
            var tex = new Texture2D(256, 256, TextureFormat.RGBA32, true);
            var px = new Color[256 * 256];
            for (int y = 0; y < 256; y++)
            for (int x = 0; x < 256; x++)
            {
                float u = x / 256f; float v = y / 256f;
                float n = Mathf.PerlinNoise(u * 4.5f + 1.3f, v * 4.5f + 2.7f) * 0.06f
                        + Mathf.PerlinNoise(u * 14f, v * 14f) * 0.025f;
                float g = 0.94f + n - 0.04f;
                px[y * 256 + x] = new Color(g, g, g * 0.985f, 1f);
            }
            tex.SetPixels(px); tex.Apply();
            return WriteTex(path, tex, false);
        }

        private static Texture2D BuildSoftNormalTex(string path)
        {
            var tex = new Texture2D(128, 128, TextureFormat.RGBA32, true, true);
            var px = new Color[128 * 128];
            for (int y = 0; y < 128; y++)
            for (int x = 0; x < 128; x++)
            {
                float nx = (Mathf.PerlinNoise(x * 0.08f, y * 0.08f) - 0.5f) * 0.14f;
                float ny = (Mathf.PerlinNoise(x * 0.08f + 9f, y * 0.08f + 4f) - 0.5f) * 0.14f;
                px[y * 128 + x] = new Color(0.5f + nx, 0.5f + ny, 1f, 1f);
            }
            tex.SetPixels(px); tex.Apply();
            return WriteTex(path, tex, true);
        }

        private static Texture2D BuildSoftDecayTex(string path)
        {
            var tex = new Texture2D(128, 128, TextureFormat.RGBA32, true, true);
            var px = new Color[128 * 128];
            for (int y = 0; y < 128; y++)
            for (int x = 0; x < 128; x++)
            {
                float dirt = Mathf.PerlinNoise(x * 0.05f, y * 0.05f) * 0.35f;
                px[y * 128 + x] = new Color(dirt, 0.05f, 0.03f, 1f);
            }
            tex.SetPixels(px); tex.Apply();
            return WriteTex(path, tex, false, isLinear: true);
        }

        private static Texture2D BuildTileGridTex(string path)
        {
            var tex = new Texture2D(256, 256, TextureFormat.RGBA32, true);
            var px = new Color[256 * 256];
            for (int y = 0; y < 256; y++)
            for (int x = 0; x < 256; x++)
            {
                bool grout = (x % 64 < 2) || (y % 64 < 2);
                float tone = grout ? 0.74f : (0.93f + (Mathf.PerlinNoise(x * 0.07f, y * 0.07f) - 0.5f) * 0.05f);
                px[y * 256 + x] = new Color(tone, tone * 0.99f, tone * 0.97f, 1f);
            }
            tex.SetPixels(px); tex.Apply();
            return WriteTex(path, tex, false);
        }

        private static Texture2D BuildAsphaltTex(string path)
        {
            var tex = new Texture2D(256, 256, TextureFormat.RGBA32, true);
            var px = new Color[256 * 256];
            for (int y = 0; y < 256; y++)
            for (int x = 0; x < 256; x++)
            {
                float g = 0.84f + (Mathf.PerlinNoise(x * 0.25f, y * 0.25f) - 0.5f) * 0.14f;
                px[y * 256 + x] = new Color(g, g, g, 1f);
            }
            tex.SetPixels(px); tex.Apply();
            return WriteTex(path, tex, false);
        }

        private static Texture2D BuildDecalStainTex(string path)
        {
            var tex = new Texture2D(128, 128, TextureFormat.RGBA32, true);
            var px = new Color[128 * 128];
            for (int y = 0; y < 128; y++)
            for (int x = 0; x < 128; x++)
            {
                Vector2 d = new Vector2((x - 64f) / 64f, (y - 64f) / 64f);
                float r = d.magnitude + (Mathf.PerlinNoise(x * 0.08f, y * 0.08f) - 0.5f) * 0.28f;
                float a = Mathf.Clamp01(1f - Mathf.SmoothStep(0.35f, 0.95f, r));
                px[y * 128 + x] = new Color(1f, 1f, 1f, a);
            }
            tex.SetPixels(px); tex.Apply();
            return WriteTex(path, tex, false);
        }

        private static Texture2D BuildSignTexture(string path, string title, string sub, Color bg, Color fg, int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool border = x < 6 || x >= w - 6 || y < 6 || y >= h - 6;
                px[y * w + x] = border ? Color.Lerp(bg, fg, 0.45f) : bg;
            }
            tex.SetPixels(px);
            tex.Apply();
            return WriteTex(path, tex, false);
        }

        private static Texture2D WriteTex(string path, Texture2D tex, bool isNormal, bool isLinear = false)
        {
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = isNormal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                imp.sRGBTexture = !isNormal && !isLinear;
                imp.wrapMode = TextureWrapMode.Repeat;
                imp.SaveAndReimport();
            }
            var loaded = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (loaded != null) loaded.name = Path.GetFileNameWithoutExtension(path);
            return loaded;
        }
    }
}
#endif
