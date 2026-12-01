#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.Chapter1.Editor
{
    /// <summary>
    /// Generador de texturas retro PS2 (.png), materiales URP (.mat) y audios (.wav)
    /// exclusivos del Prólogo «El Accidente» dentro de Assets/Scenes/Chapter1/.
    /// </summary>
    public static class PrologueMediaCraft
    {
        public const string TexDir = "Assets/Scenes/Chapter1/Textures";
        public const string MatDir = "Assets/Scenes/Chapter1/Materials";
        public const string AudioDir = "Assets/Scenes/Chapter1/Audio";

        public static void GenerateAllMedia()
        {
            if (!Directory.Exists(TexDir)) Directory.CreateDirectory(TexDir);
            if (!Directory.Exists(MatDir)) Directory.CreateDirectory(MatDir);
            if (!Directory.Exists(AudioDir)) Directory.CreateDirectory(AudioDir);

            GenerateTextures();
            GenerateAudioClips();
            AssetDatabase.Refresh();
            ConfigureTextureImporters();
            GenerateMaterials();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[MUUKIA Prologue] Texturas, materiales y audio del Prólogo generados correctamente.");
        }

        private static void GenerateTextures()
        {
            // 1. Adobe cálido de casa mexicana
            SaveTex("tex_house_adobe.png", 128, 128, (u, v, rng) =>
            {
                float n = (float)(rng.NextDouble() * 0.08 - 0.04);
                float grime = Mathf.PerlinNoise(u * 4f, v * 4f) * 0.08f;
                return new Color(0.86f - grime + n, 0.77f - grime + n, 0.63f - grime + n, 1f);
            });

            // 2. Azulejo Talavera de cocina
            SaveTex("tex_talavera_tile.png", 128, 128, (u, v, rng) =>
            {
                float gx = (u * 4f) % 1f;
                float gy = (v * 4f) % 1f;
                if (gx < 0.06f || gy < 0.06f) return new Color(0.75f, 0.72f, 0.68f, 1f);
                float d = Vector2.Distance(new Vector2(gx, gy), new Vector2(0.5f, 0.5f));
                if (d < 0.16f) return new Color(0.14f, 0.28f, 0.55f, 1f);
                if (d < 0.25f) return new Color(0.84f, 0.62f, 0.18f, 1f);
                return new Color(0.92f, 0.90f, 0.84f, 1f);
            });

            // 3. Madera rústica mexicana
            SaveTex("tex_rustic_wood.png", 128, 128, (u, v, rng) =>
            {
                float grain = Mathf.Sin(v * 35f + Mathf.PerlinNoise(u * 3f, v * 12f) * 6f) * 0.06f;
                float n = (float)(rng.NextDouble() * 0.05 - 0.025);
                return new Color(0.36f + grain + n, 0.22f + grain * 0.7f + n, 0.12f + grain * 0.4f + n, 1f);
            });

            // 4. Retrato familiar sepia (Mamá, Gustavo niño y Sofi)
            SaveTex("tex_family_photo.png", 128, 128, (u, v, rng) =>
            {
                if (u < 0.08f || u > 0.92f || v < 0.08f || v > 0.92f)
                    return new Color(0.28f, 0.18f, 0.10f, 1f);
                // Fondo cálido sepia
                Color bg = new Color(0.74f, 0.62f, 0.45f, 1f);
                // Siluetas simples de familia
                if (Vector2.Distance(new Vector2(u, v), new Vector2(0.50f, 0.64f)) < 0.09f ||
                    (Mathf.Abs(u - 0.50f) < 0.12f && v > 0.20f && v < 0.55f))
                    bg = new Color(0.42f, 0.31f, 0.22f, 1f);
                if (Vector2.Distance(new Vector2(u, v), new Vector2(0.32f, 0.50f)) < 0.06f ||
                    (Mathf.Abs(u - 0.32f) < 0.08f && v > 0.16f && v < 0.44f))
                    bg = new Color(0.50f, 0.37f, 0.26f, 1f);
                if (Vector2.Distance(new Vector2(u, v), new Vector2(0.68f, 0.44f)) < 0.055f ||
                    (Mathf.Abs(u - 0.68f) < 0.07f && v > 0.15f && v < 0.39f))
                    bg = new Color(0.58f, 0.42f, 0.29f, 1f);
                float grain = (float)(rng.NextDouble() * 0.08 - 0.04);
                return new Color(bg.r + grain, bg.g + grain, bg.b + grain, 1f);
            });

            // 5. Autobús escolar amarillo desgastado
            SaveTex("tex_bus_yellow.png", 128, 128, (u, v, rng) =>
            {
                float dust = Mathf.PerlinNoise(u * 5f, v * 5f) * 0.12f;
                if (v > 0.44f && v < 0.50f) return new Color(0.14f, 0.14f, 0.14f, 1f);
                return new Color(0.86f - dust, 0.64f - dust, 0.14f, 1f);
            });

            // 6. Interior de autobús (asientos vinil verde / metal)
            SaveTex("tex_bus_interior.png", 128, 128, (u, v, rng) =>
            {
                float n = (float)(rng.NextDouble() * 0.06 - 0.03);
                return new Color(0.22f + n, 0.32f + n, 0.25f + n, 1f);
            });

            // 7. Carretera rural de Sonora (asfalto agrietado con línea amarilla discontinua)
            SaveTex("tex_sonora_road.png", 128, 256, (u, v, rng) =>
            {
                float n = (float)(rng.NextDouble() * 0.08 - 0.04);
                // Orillas de tierra
                if (u < 0.10f || u > 0.90f)
                    return new Color(0.55f + n, 0.43f + n, 0.28f + n, 1f);
                // Línea central amarilla discontinua
                if (Mathf.Abs(u - 0.5f) < 0.022f && (v * 4f) % 1f < 0.52f)
                    return new Color(0.82f + n, 0.66f + n, 0.18f, 1f);
                // Líneas laterales blancas desgastadas
                if ((Mathf.Abs(u - 0.14f) < 0.015f || Mathf.Abs(u - 0.86f) < 0.015f))
                    return new Color(0.68f + n, 0.67f + n, 0.64f + n, 1f);
                float crack = Mathf.PerlinNoise(u * 12f, v * 12f) * 0.07f;
                return new Color(0.20f - crack + n, 0.20f - crack + n, 0.21f - crack + n, 1f);
            });

            // 8. Tierra y arena de Sonora
            SaveTex("tex_sonora_sand.png", 128, 128, (u, v, rng) =>
            {
                float p = Mathf.PerlinNoise(u * 6f, v * 6f) * 0.12f;
                float n = (float)(rng.NextDouble() * 0.07 - 0.035);
                return new Color(0.62f - p + n, 0.47f - p + n, 0.31f - p + n, 1f);
            });

            // 9. Gasolinera rural (estuco viejo y franja rojo óxido)
            SaveTex("tex_gas_station.png", 128, 128, (u, v, rng) =>
            {
                float grime = Mathf.PerlinNoise(u * 5f, v * 5f) * 0.14f;
                if (v > 0.72f && v < 0.86f) return new Color(0.58f - grime, 0.16f, 0.13f, 1f);
                return new Color(0.78f - grime, 0.76f - grime, 0.71f - grime, 1f);
            });

            // 10. Piedra labrada y pátina de la Estatua del Danzante Yaqui
            SaveTex("tex_danzante_stone.png", 128, 128, (u, v, rng) =>
            {
                float p = Mathf.PerlinNoise(u * 8f, v * 8f) * 0.15f;
                float n = (float)(rng.NextDouble() * 0.06 - 0.03);
                // Sutil pigmento ocre/hueso antiguo
                return new Color(0.45f - p + n, 0.41f - p + n, 0.36f - p + n, 1f);
            });

            // 11. Sahuaro y mezquite de Sonora
            SaveTex("tex_cactus_flora.png", 128, 128, (u, v, rng) =>
            {
                float rib = Mathf.Sin(u * 40f) * 0.06f;
                float n = (float)(rng.NextDouble() * 0.05 - 0.025);
                return new Color(0.24f + rib + n, 0.38f + rib + n, 0.18f + n, 1f);
            });

            // 12. Ropa/textura de personajes infantiles y mochila
            SaveTex("tex_kids_props.png", 128, 128, (u, v, rng) =>
            {
                float n = (float)(rng.NextDouble() * 0.06 - 0.03);
                return new Color(0.68f + n, 0.58f + n, 0.50f + n, 1f);
            });

            // 13. Piso de loseta de barro / saltillo sonorense
            SaveTex("tex_floor_tile.png", 128, 128, (u, v, rng) =>
            {
                float gx = (u * 4f) % 1f;
                float gy = (v * 4f) % 1f;
                if (gx < 0.05f || gy < 0.05f) return new Color(0.24f, 0.19f, 0.16f, 1f);
                float cellVar = (((int)(u * 4f) + (int)(v * 4f) * 3) % 3) * 0.03f;
                float n = (float)(rng.NextDouble() * 0.05 - 0.025);
                return new Color(0.56f - cellVar + n, 0.34f - cellVar * 0.7f + n, 0.22f - cellVar * 0.5f + n, 1f);
            });

            // 14. Tela tejida rústica para sala, cortinas y detalles
            SaveTex("tex_fabric_sofa.png", 128, 128, (u, v, rng) =>
            {
                float weave = (Mathf.Sin(u * 48f) * Mathf.Cos(v * 48f)) * 0.04f;
                float stripe = ((int)(v * 12f) % 4 == 0) ? -0.06f : 0f;
                float n = (float)(rng.NextDouble() * 0.04 - 0.02);
                return new Color(0.54f + weave + stripe + n, 0.31f + weave + stripe * 0.5f + n, 0.22f + weave + n, 1f);
            });

            // 15. Partícula circular suave para humo gris del autobús
            SaveTex("tex_smoke_puff.png", 64, 64, (u, v, rng) =>
            {
                float dist = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f)) * 2f;
                float radial = Mathf.Clamp01(1f - dist);
                float soft = radial * radial * (3f - 2f * radial);
                float wisp = Mathf.PerlinNoise(u * 5f + 1.2f, v * 5f + 2.7f);
                float alpha = Mathf.Clamp01(soft * (0.65f + 0.35f * wisp));
                return new Color(0.92f, 0.93f, 0.94f, alpha);
            });
        }

        private static void SaveTex(string fileName, int w, int h, Func<float, float, System.Random, Color> pixelFunc)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            System.Random rng = new System.Random(fileName.GetHashCode());
            Color[] cols = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    cols[y * w + x] = pixelFunc((float)x / w, (float)y / h, rng);
                }
            }
            tex.SetPixels(cols);
            tex.Apply();
            File.WriteAllBytes(Path.Combine(TexDir, fileName), tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void ConfigureTextureImporters()
        {
            foreach (string file in Directory.GetFiles(TexDir, "*.png"))
            {
                string assetPath = file.Replace("\\", "/");
                TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (imp != null)
                {
                    bool isSmoke = assetPath.EndsWith("tex_smoke_puff.png", StringComparison.OrdinalIgnoreCase);
                    imp.filterMode = isSmoke ? FilterMode.Bilinear : FilterMode.Point;
                    imp.alphaIsTransparency = isSmoke;
                    imp.textureCompression = TextureImporterCompression.Uncompressed;
                    imp.SaveAndReimport();
                }
            }
        }

        private static void GenerateMaterials()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null) urpLit = Shader.Find("Standard");

            CreatePS2Mat("M_HouseAdobe.mat", "tex_house_adobe.png", Color.white, urpLit);
            CreatePS2Mat("M_TalaveraTile.mat", "tex_talavera_tile.png", Color.white, urpLit);
            CreatePS2Mat("M_RusticWood.mat", "tex_rustic_wood.png", Color.white, urpLit);
            CreatePS2Mat("M_FamilyPhoto.mat", "tex_family_photo.png", Color.white, urpLit);
            CreatePS2Mat("M_BusBody.mat", "tex_bus_yellow.png", Color.white, urpLit);
            CreatePS2Mat("M_BusInterior.mat", "tex_bus_interior.png", Color.white, urpLit);
            CreatePS2Mat("M_SonoraRoad.mat", "tex_sonora_road.png", Color.white, urpLit);
            CreatePS2Mat("M_SonoraRoad_Long.mat", "tex_sonora_road.png", Color.white, urpLit, new Vector2(1f, 18f));
            CreatePS2Mat("M_SonoraSand.mat", "tex_sonora_sand.png", Color.white, urpLit, new Vector2(8f, 24f));
            CreatePS2Mat("M_GasStation.mat", "tex_gas_station.png", Color.white, urpLit);
            CreatePS2Mat("M_DanzanteStatue.mat", "tex_danzante_stone.png", Color.white, urpLit);
            CreatePS2Mat("M_CactusFlora.mat", "tex_cactus_flora.png", Color.white, urpLit);

            // Colores diferenciados para niños y props
            CreatePS2Mat("M_Sofi.mat", "tex_kids_props.png", new Color(0.92f, 0.72f, 0.76f), urpLit);
            CreatePS2Mat("M_Kike.mat", "tex_kids_props.png", new Color(0.55f, 0.72f, 0.88f), urpLit);
            CreatePS2Mat("M_Carlitos.mat", "tex_kids_props.png", new Color(0.64f, 0.82f, 0.62f), urpLit);
            CreatePS2Mat("M_Alexito.mat", "tex_kids_props.png", new Color(0.88f, 0.62f, 0.44f), urpLit);
            CreatePS2Mat("M_Juanda.mat", "tex_kids_props.png", new Color(0.75f, 0.65f, 0.85f), urpLit);
            CreatePS2Mat("M_BusDriver.mat", "tex_kids_props.png", new Color(0.45f, 0.48f, 0.54f), urpLit);
            CreatePS2Mat("M_BackpackGustavo.mat", "tex_kids_props.png", new Color(0.28f, 0.44f, 0.66f), urpLit);
            CreatePS2Mat("M_MirrorMetal.mat", "tex_kids_props.png", new Color(0.82f, 0.84f, 0.88f), urpLit);
            CreatePS2Mat("M_MesaHill.mat", "tex_sonora_sand.png", new Color(0.76f, 0.56f, 0.42f), urpLit, new Vector2(4f, 4f));
            CreatePS2Mat("M_DistantMountain.mat", "tex_sonora_sand.png", new Color(0.54f, 0.49f, 0.50f), urpLit, new Vector2(6f, 4f));
            CreatePS2Mat("M_FridgeWhite.mat", "tex_house_adobe.png", new Color(0.88f, 0.90f, 0.88f), urpLit);
            CreatePS2Mat("M_RugHome.mat", "tex_talavera_tile.png", new Color(0.78f, 0.48f, 0.34f), urpLit, new Vector2(2f, 2f));
            CreatePS2Mat("M_FloorTile.mat", "tex_floor_tile.png", Color.white, urpLit, new Vector2(4f, 4f));
            CreatePS2Mat("M_FabricSofa.mat", "tex_fabric_sofa.png", Color.white, urpLit, new Vector2(2f, 2f));
            CreatePS2Mat("M_CottonCream.mat", "tex_kids_props.png", new Color(0.92f, 0.88f, 0.80f), urpLit);
            CreatePS2Mat("M_CurtainCloth.mat", "tex_fabric_sofa.png", new Color(0.92f, 0.86f, 0.74f), urpLit);

            // Materiales anatómicos y de vestimenta para personajes articulados
            CreatePS2Mat("M_SkinWarm.mat", "tex_kids_props.png", new Color(0.88f, 0.69f, 0.54f), urpLit);
            CreatePS2Mat("M_HairDark.mat", "tex_kids_props.png", new Color(0.14f, 0.11f, 0.10f), urpLit);
            CreatePS2Mat("M_HairBrown.mat", "tex_kids_props.png", new Color(0.28f, 0.17f, 0.10f), urpLit);
            CreatePS2Mat("M_DenimBlue.mat", "tex_kids_props.png", new Color(0.20f, 0.31f, 0.48f), urpLit);
            CreatePS2Mat("M_SkirtPlum.mat", "tex_kids_props.png", new Color(0.46f, 0.21f, 0.32f), urpLit);
            CreatePS2Mat("M_DarkRubber.mat", "tex_kids_props.png", new Color(0.12f, 0.12f, 0.13f), urpLit);
            CreatePS2Mat("M_EyeDark.mat", "tex_kids_props.png", new Color(0.06f, 0.05f, 0.05f), urpLit);
            CreatePS2Mat("M_CapRed.mat", "tex_kids_props.png", new Color(0.72f, 0.18f, 0.16f), urpLit);
            CreatePS2Mat("M_MamaDress.mat", "tex_kids_props.png", new Color(0.42f, 0.56f, 0.48f), urpLit);
            CreatePS2Mat("M_DeerSkullBone.mat", "tex_danzante_stone.png", new Color(0.86f, 0.82f, 0.72f), urpLit);

            // Materiales metálicos y emisivos sutiles
            CreateSpecMat("M_MetalDark.mat", new Color(0.18f, 0.19f, 0.21f), 0.45f, 0.32f, Color.black, urpLit);
            CreateSpecMat("M_ChromeTrim.mat", new Color(0.78f, 0.80f, 0.82f), 0.78f, 0.58f, Color.black, urpLit);
            CreateSpecMat("M_BrassGold.mat", new Color(0.76f, 0.60f, 0.24f), 0.72f, 0.50f, Color.black, urpLit);
            CreateSpecMat("M_ScreenCRT.mat", new Color(0.08f, 0.13f, 0.14f), 0.10f, 0.68f, new Color(0.06f, 0.10f, 0.11f), urpLit);
            CreateSpecMat("M_HeadlightGlow.mat", new Color(1.0f, 0.94f, 0.76f), 0.05f, 0.40f, new Color(1.0f, 0.90f, 0.62f) * 1.3f, urpLit);
            CreateSpecMat("M_TaillightRed.mat", new Color(0.72f, 0.10f, 0.08f), 0.05f, 0.35f, new Color(0.70f, 0.08f, 0.06f) * 0.9f, urpLit);

            // Cristal semitransparente para ventanas de casa y autobús
            string glassPath = Path.Combine(MatDir, "M_BusGlass.mat");
            if (File.Exists(glassPath)) AssetDatabase.DeleteAsset(glassPath);
            Material glassMat = new Material(urpLit);
            glassMat.SetColor("_BaseColor", new Color(0.74f, 0.86f, 0.94f, 0.20f));
            glassMat.SetFloat("_Surface", 1f);
            glassMat.SetFloat("_Blend", 0f);
            glassMat.SetFloat("_AlphaClip", 0f);
            glassMat.SetFloat("_Smoothness", 0.65f);
            glassMat.SetOverrideTag("RenderType", "Transparent");
            glassMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            glassMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            glassMat.SetInt("_ZWrite", 0);
            glassMat.DisableKeyword("_ALPHATEST_ON");
            glassMat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            glassMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            glassMat.renderQueue = 3000;
            AssetDatabase.CreateAsset(glassMat, glassPath);

            // Ojos del Danzante Yaqui (emisión controlada por script)
            string eyesPath = Path.Combine(MatDir, "M_DanzanteEyes.mat");
            if (File.Exists(eyesPath)) AssetDatabase.DeleteAsset(eyesPath);
            Material eyesMat = new Material(urpLit);
            eyesMat.SetColor("_BaseColor", new Color(0.06f, 0.02f, 0.02f, 1f));
            eyesMat.EnableKeyword("_EMISSION");
            eyesMat.SetColor("_EmissionColor", Color.black);
            AssetDatabase.CreateAsset(eyesMat, eyesPath);

            // Acotamiento de grava grisácea para acceso a la gasolinera
            CreatePS2Mat("M_GravelShoulder.mat", "tex_sonora_sand.png", new Color(0.46f, 0.43f, 0.39f), urpLit, new Vector2(3f, 3f));

            // Material URP transparente válido para humo gris (cero magenta)
            string smokePath = Path.Combine(MatDir, "M_SmokeParticle.mat");
            if (File.Exists(smokePath)) AssetDatabase.DeleteAsset(smokePath);
            Shader smokeShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (smokeShader == null) smokeShader = Shader.Find("Particles/Standard Unlit");
            if (smokeShader == null) smokeShader = Shader.Find("Sprites/Default");

            Material smokeMat = new Material(smokeShader);
            Texture2D smokeTex = AssetDatabase.LoadAssetAtPath<Texture2D>(Path.Combine(TexDir, "tex_smoke_puff.png"));
            if (smokeTex != null)
            {
                smokeMat.SetTexture("_BaseMap", smokeTex);
                smokeMat.SetTexture("_MainTex", smokeTex);
            }
            smokeMat.SetColor("_BaseColor", new Color(0.55f, 0.56f, 0.58f, 0.78f));
            smokeMat.SetColor("_Color", new Color(0.55f, 0.56f, 0.58f, 0.78f));
            smokeMat.SetFloat("_Surface", 1f);
            smokeMat.SetFloat("_Blend", 0f);
            smokeMat.SetFloat("_ColorMode", 0f);
            smokeMat.SetOverrideTag("RenderType", "Transparent");
            smokeMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            smokeMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            smokeMat.SetInt("_ZWrite", 0);
            smokeMat.DisableKeyword("_ALPHATEST_ON");
            smokeMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            smokeMat.renderQueue = 3000;
            AssetDatabase.CreateAsset(smokeMat, smokePath);
        }

        private static void CreateSpecMat(string matName, Color col, float metallic, float smoothness, Color emission, Shader shader)
        {
            string matPath = Path.Combine(MatDir, matName);
            Material mat = new Material(shader);
            mat.SetColor("_BaseColor", col);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            if (emission.maxColorComponent > 0.001f)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission);
            }
            if (File.Exists(matPath)) AssetDatabase.DeleteAsset(matPath);
            AssetDatabase.CreateAsset(mat, matPath);
        }

        private static void CreatePS2Mat(string matName, string texName, Color tint, Shader shader, Vector2? tiling = null)
        {
            string matPath = Path.Combine(MatDir, matName);
            Material mat = new Material(shader);
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Path.Combine(TexDir, texName));
            if (tex != null)
            {
                mat.SetTexture("_BaseMap", tex);
                mat.SetTexture("_MainTex", tex);
                if (tiling.HasValue)
                {
                    mat.SetTextureScale("_BaseMap", tiling.Value);
                    mat.SetTextureScale("_MainTex", tiling.Value);
                }
            }
            mat.SetColor("_BaseColor", tint);
            mat.SetFloat("_Smoothness", 0.08f);
            mat.SetFloat("_SpecularHighlights", 0f);
            mat.SetFloat("_EnvironmentReflections", 0f);
            mat.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            mat.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");

            if (File.Exists(matPath)) AssetDatabase.DeleteAsset(matPath);
            AssetDatabase.CreateAsset(mat, matPath);
        }

        private static void GenerateAudioClips()
        {
            const int sr = 22050;

            // 1. Pájaros y brisa de mañana tranquila
            WriteWav("amb_morning_birds.wav", sr, 4.0f, (t, i, rng) =>
            {
                float breeze = Mathf.Sin(t * 2.1f) * 0.04f * ((float)rng.NextDouble() * 2f - 1f);
                // Trinos de aves suaves en momentos periódicos
                float cycle = t % 1.8f;
                float chirp = 0f;
                if (cycle < 0.22f)
                {
                    float freq = 2400f + Mathf.Sin(cycle * 55f) * 650f;
                    chirp = Mathf.Sin(t * freq * Mathf.PI * 2f) * Mathf.Sin(cycle / 0.22f * Mathf.PI) * 0.14f;
                }
                else if (cycle > 0.35f && cycle < 0.52f)
                {
                    float freq = 2900f - (cycle - 0.35f) * 2800f;
                    chirp = Mathf.Sin(t * freq * Mathf.PI * 2f) * Mathf.Sin((cycle - 0.35f) / 0.17f * Mathf.PI) * 0.11f;
                }
                return breeze + chirp;
            });

            // 2. Motor diésel de autobús en carretera
            WriteWav("sfx_bus_engine_loop.wav", sr, 2.0f, (t, i, rng) =>
            {
                float baseHum = Mathf.Sin(t * 58f * Mathf.PI * 2f) * 0.22f + Mathf.Sin(t * 116f * Mathf.PI * 2f) * 0.10f;
                float rattle = ((float)rng.NextDouble() * 2f - 1f) * 0.08f * (0.6f + 0.4f * Mathf.Sin(t * 18f * Mathf.PI * 2f));
                return baseHum + rattle;
            });

            // 3. Voces/risas infantiles estilizadas lejanas
            WriteWav("sfx_kids_laughter_chatter.wav", sr, 3.0f, (t, i, rng) =>
            {
                float env = Mathf.Max(0f, Mathf.Sin(t * 4.2f)) * 0.15f;
                float tone = Mathf.Sin(t * (420f + Mathf.Sin(t * 11f) * 90f) * Mathf.PI * 2f);
                return env * tone * 0.5f;
            });

            // 4. Accidente: golpe metálico y cristales rotos
            WriteWav("sfx_bus_crash_glass.wav", sr, 2.4f, (t, i, rng) =>
            {
                float decay = Mathf.Exp(-t * 2.2f);
                float thud = Mathf.Sin(t * Mathf.Lerp(110f, 38f, Mathf.Clamp01(t * 2f)) * Mathf.PI * 2f) * Mathf.Exp(-t * 4.5f) * 0.85f;
                float metalCrunch = ((float)rng.NextDouble() * 2f - 1f) * decay * 0.55f;
                float glassSparkle = t > 0.15f ? Mathf.Sin(t * (3800f + (float)rng.NextDouble() * 2400f) * Mathf.PI * 2f) * Mathf.Exp(-(t - 0.15f) * 3.5f) * 0.35f : 0f;
                return Mathf.Clamp(thud + metalCrunch + glassSparkle, -0.95f, 0.95f);
            });

            // 5. Pitido post-impacto en oídos
            WriteWav("sfx_ear_ringing_tinnitus.wav", sr, 4.0f, (t, i, rng) =>
            {
                float env = Mathf.Exp(-t * 0.75f);
                return Mathf.Sin(t * 3150f * Mathf.PI * 2f) * env * 0.24f;
            });

            // 6. Cierre de mochila
            WriteWav("sfx_backpack_zip.wav", sr, 0.35f, (t, i, rng) =>
            {
                float env = Mathf.Sin(t / 0.35f * Mathf.PI);
                float teeth = Mathf.Sin(t * 90f * Mathf.PI * 2f) * 0.5f + 0.5f;
                return ((float)rng.NextDouble() * 2f - 1f) * env * teeth * 0.45f;
            });

            // 7. Destello nostálgico del espejo portátil
            WriteWav("sfx_mirror_chime.wav", sr, 1.1f, (t, i, rng) =>
            {
                float env = Mathf.Exp(-t * 3.2f);
                return (Mathf.Sin(t * 1046.5f * Mathf.PI * 2f) * 0.4f + Mathf.Sin(t * 1567.98f * Mathf.PI * 2f) * 0.3f) * env;
            });

            // 8. Tenábaris yaquis inquietantes (cadencia rítmica de capullos secos)
            WriteWav("sfx_tenabaris_omen.wav", sr, 2.0f, (t, i, rng) =>
            {
                float beat = (t % 0.5f);
                float burst = beat < 0.18f ? Mathf.Sin(beat / 0.18f * Mathf.PI) : 0f;
                float subBeat = ((t + 0.25f) % 0.5f);
                float burst2 = subBeat < 0.12f ? Mathf.Sin(subBeat / 0.12f * Mathf.PI) * 0.55f : 0f;
                float drySeeds = ((float)rng.NextDouble() * 2f - 1f) * (burst + burst2) * 0.65f;
                float resonance = Mathf.Sin(t * 1900f * Mathf.PI * 2f) * (burst + burst2) * 0.08f;
                return drySeeds + resonance;
            });

            // 9. Latido tenso final
            WriteWav("sfx_heartbeat_dread.wav", sr, 1.4f, (t, i, rng) =>
            {
                float lub = t < 0.18f ? Mathf.Sin(t * 52f * Mathf.PI * 2f) * Mathf.Exp(-t * 18f) * 0.85f : 0f;
                float dub = (t > 0.26f && t < 0.45f) ? Mathf.Sin((t - 0.26f) * 44f * Mathf.PI * 2f) * Mathf.Exp(-(t - 0.26f) * 16f) * 0.65f : 0f;
                return lub + dub;
            });
        }

        private static void WriteWav(string fileName, int sampleRate, float duration, Func<float, int, System.Random, float> sampleFunc)
        {
            int samples = Mathf.RoundToInt(sampleRate * duration);
            string path = Path.Combine(AudioDir, fileName);
            System.Random rng = new System.Random(fileName.GetHashCode());

            using (FileStream fs = new FileStream(path, FileMode.Create))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                int byteRate = sampleRate * 2;
                bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                bw.Write(36 + samples * 2);
                bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
                bw.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
                bw.Write(16);
                bw.Write((short)1);
                bw.Write((short)1);
                bw.Write(sampleRate);
                bw.Write(byteRate);
                bw.Write((short)2);
                bw.Write((short)16);
                bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                bw.Write(samples * 2);

                for (int i = 0; i < samples; i++)
                {
                    float t = (float)i / sampleRate;
                    float v = Mathf.Clamp(sampleFunc(t, i, rng), -1f, 1f);
                    bw.Write((short)(v * 32767f));
                }
            }
        }
    }
}
#endif
