#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace MUUKIA.Art.Editor
{
    /// <summary>
    /// Constructor de la escena de validación métrica ART_ScaleTest.unity (1 u = 1 m).
    /// Solo utiliza geometría de referencia y etiquetas de cota (sin modelado definitivo).
    /// </summary>
    public static class ScaleTestSceneBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Test/ART_ScaleTest.unity";
        private const string DevMatDir = "Assets/_Project/Art/Materials/Dev";
        private const string DevTexDir = "Assets/_Project/Art/Textures/Dev";
        private const string GridTexPath = "Assets/_Project/Art/Textures/Dev/TEX_Dev_MetricGrid_1m.png";
        private const string FontPath = "Assets/ThirdParty/Fonts/CrimsonText/CrimsonText-Regular.ttf";

        private struct DevPalette
        {
            public Material Floor;
            public Material WallInt;
            public Material WallExt;
            public Material Prop;
            public Material Player;
            public Material Accent;
            public Material Vehicle;
            public Font LabelFont;
        }

        public static void BuildScaleTestSceneMenu()
        {
            BuildScaleTestScene();
        }

        public static void BuildScaleTestScene()
        {
            EnsureDir("Assets/_Project/Scenes/Test");
            EnsureDir(DevMatDir);
            EnsureDir(DevTexDir);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            DevPalette palette = CreatePalette();

            SetupLightingAndEnvironment();
            BuildMetricFloor(palette);

            Transform stationsRoot = new GameObject("[ScaleTest] Reference Stations").transform;
            BuildPlayerStation(stationsRoot, new Vector3(-9.5f, 0f, 4.0f), palette);
            BuildStepOffsetStation(stationsRoot, new Vector3(-4.5f, 0f, 4.0f), palette);
            BuildArchitectureStation(stationsRoot, new Vector3(1.5f, 0f, 4.5f), palette);
            BuildCorridorsStation(stationsRoot, new Vector3(9.5f, 0f, 4.5f), palette);
            BuildFurnitureStation(stationsRoot, new Vector3(-5.0f, 0f, -5.0f), palette);
            BuildVehicleStation(stationsRoot, new Vector3(5.5f, 0f, -5.0f), palette);

            BuildRuntimeSystems(new Vector3(0f, 0f, -1.0f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[MUUKIA Build] Escena ART_ScaleTest construida y guardada en {ScenePath} (1 u = 1 m).");
        }

        private static void EnsureDir(string path)
        {
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
        }

        private static DevPalette CreatePalette()
        {
            Texture2D gridTex = CreateOrLoadMetricGridTexture();
            Font labelFont = AssetDatabase.LoadAssetAtPath<Font>(FontPath);

            return new DevPalette
            {
                Floor = CreateDecayMaterial(DevMatDir + "/M_Dev_Floor_Metric.mat", new Color(0.56f, 0.53f, 0.48f, 1f), gridTex, new Vector2(32f, 24f)),
                WallInt = CreateDecayMaterial(DevMatDir + "/M_Dev_Wall_Int.mat", new Color(0.68f, 0.64f, 0.56f, 1f)),
                WallExt = CreateDecayMaterial(DevMatDir + "/M_Dev_Wall_Ext.mat", new Color(0.50f, 0.45f, 0.39f, 1f)),
                Prop = CreateDecayMaterial(DevMatDir + "/M_Dev_Prop_Ref.mat", new Color(0.42f, 0.36f, 0.29f, 1f)),
                Player = CreateDecayMaterial(DevMatDir + "/M_Dev_Player_Gauge.mat", new Color(0.28f, 0.52f, 0.44f, 1f)),
                Accent = CreateDecayMaterial(DevMatDir + "/M_Dev_Accent_Alert.mat", new Color(0.76f, 0.50f, 0.22f, 1f)),
                Vehicle = CreateDecayMaterial(DevMatDir + "/M_Dev_Vehicle_Ref.mat", new Color(0.32f, 0.35f, 0.38f, 1f)),
                LabelFont = labelFont
            };
        }

        private static Texture2D CreateOrLoadMetricGridTexture()
        {
            if (!File.Exists(GridTexPath))
            {
                const int size = 256;
                Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, mipChain: true);
                Color baseCol = new Color(0.72f, 0.70f, 0.65f, 1f);
                Color majorLine = new Color(0.25f, 0.23f, 0.21f, 1f);
                Color halfLine = new Color(0.54f, 0.52f, 0.48f, 1f);

                for (int y = 0; y < size; y++)
                {
                    bool isBorder = y < 4 || y >= size - 4;
                    bool isMidY = Mathf.Abs(y - size / 2) <= 1;
                    for (int x = 0; x < size; x++)
                    {
                        bool isBorderX = x < 4 || x >= size - 4;
                        bool isMidX = Mathf.Abs(x - size / 2) <= 1;
                        Color c = (isBorder || isBorderX) ? majorLine : ((isMidX || isMidY) ? halfLine : baseCol);
                        tex.SetPixel(x, y, c);
                    }
                }

                tex.Apply(updateMipmaps: true);
                File.WriteAllBytes(GridTexPath, tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(GridTexPath, ImportAssetOptions.ForceUpdate);
            }

            TextureImporter importer = AssetImporter.GetAtPath(GridTexPath) as TextureImporter;
            if (importer != null)
            {
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.anisoLevel = 8;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(GridTexPath);
        }

        private static Material CreateDecayMaterial(string path, Color baseColor, Texture2D albedo = null, Vector2? tiling = null)
        {
            Shader shader = Shader.Find("MUUKIA/Art/DecaySurface");
            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/Lit");
            }

            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (mat.shader != shader)
            {
                mat.shader = shader;
            }

            mat.SetColor("_BaseColor", baseColor);
            if (albedo != null)
            {
                mat.SetTexture("_BaseMap", albedo);
                if (tiling.HasValue) mat.SetTextureScale("_BaseMap", tiling.Value);
            }

            // Configuración mate sin mapa de máscara para bloques de referencia
            mat.SetFloat("_UseMaskMap", 0f);
            mat.DisableKeyword("_MASKMAP");
            mat.SetFloat("_UseDecayMaskMap", 0f);
            mat.DisableKeyword("_DECAYMASKMAP");
            mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_Smoothness", 0.22f);
            mat.SetFloat("_OcclusionStrength", 1f);
            mat.SetFloat("_LocalDecayMix", 0f);
            mat.SetFloat("_Decay", 0f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void SetupLightingAndEnvironment()
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.16f, 0.14f, 0.12f, 1f);
            RenderSettings.fog = false;

            // Única luz direccional con sombra (sol duro matutino de Sonora)
            GameObject sunGO = new GameObject("Sun_Hermosillo_Morning");
            Light sun = sunGO.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.90f, 0.74f, 1f);
            sun.intensity = 2.0f;
            sun.shadows = LightShadows.Soft;
            sunGO.transform.rotation = Quaternion.Euler(34f, -40f, 0f);
        }

        private static void BuildMetricFloor(DevPalette palette)
        {
            GameObject floor = CreateBox(null, "MetricFloor_32x24m", new Vector3(0f, -0.05f, 0f), new Vector3(32f, 0.10f, 24f), palette.Floor, isStatic: true);
            floor.layer = 0;
        }

        private static void BuildPlayerStation(Transform root, Vector3 origin, DevPalette palette)
        {
            Transform st = CreateStationGroup(root, "01_Jugador_Escala", origin);
            CreateLabel(st, new Vector3(0f, 2.35f, 0f), "1. JUGADOR (1 u = 1 m)\nPie: 1.80m | Radio: 0.30m | Ojos: 1.65m\nAgachado: 1.10m | Ojos: 0.95m", palette.LabelFont);

            // Silueta de pie (cápsula height 1.80, radius 0.30 -> scale Y = 0.90, XZ = 0.60)
            CreateCylinder(st, "Gauge_Standing_1.80m", new Vector3(-1.4f, 0.90f, 0f), new Vector3(0.60f, 0.90f, 0.60f), palette.Player, addCollider: false);
            CreateBox(st, "EyeLevel_Standing_1.65m", new Vector3(-1.4f, 1.65f, 0.32f), new Vector3(0.55f, 0.03f, 0.14f), palette.Accent, isStatic: true, addCollider: false);

            // Silueta agachado (cápsula height 1.10, radius 0.30)
            CreateCylinder(st, "Gauge_Crouch_1.10m", new Vector3(-0.2f, 0.55f, 0f), new Vector3(0.60f, 0.55f, 0.60f), palette.Player, addCollider: false);
            CreateBox(st, "EyeLevel_Crouch_0.95m", new Vector3(-0.2f, 0.95f, 0.32f), new Vector3(0.55f, 0.03f, 0.14f), palette.Accent, isStatic: true, addCollider: false);

            // Túnel de prueba física para agacharse (vano libre 1.20 m de altura, 1.20 m de ancho)
            CreateBox(st, "CrouchGate_PillarL", new Vector3(1.10f, 1.35f, 0f), new Vector3(0.15f, 2.70f, 0.80f), palette.WallInt, isStatic: true);
            CreateBox(st, "CrouchGate_PillarR", new Vector3(2.45f, 1.35f, 0f), new Vector3(0.15f, 2.70f, 0.80f), palette.WallInt, isStatic: true);
            CreateBox(st, "CrouchGate_Header_Clear1.20m", new Vector3(1.775f, 1.95f, 0f), new Vector3(1.20f, 1.50f, 0.80f), palette.Accent, isStatic: true);
            CreateLabel(st, new Vector3(1.775f, 1.40f, -0.45f), "PASO AGACHADO\nClaro: 1.20 m (Ctrl)", palette.LabelFont, 0.08f);
        }

        private static void BuildStepOffsetStation(Transform root, Vector3 origin, DevPalette palette)
        {
            Transform st = CreateStationGroup(root, "02_StepOffset_0.30m", origin);
            CreateLabel(st, new Vector3(0f, 1.50f, 0f), "2. STEPOFFSET (0.30 m)\n0.15m OK | 0.30m Limite | 0.45m Bloquea", palette.LabelFont);

            CreateBox(st, "Step_0.15m_OK", new Vector3(-1.3f, 0.075f, 0f), new Vector3(1.0f, 0.15f, 1.4f), palette.Prop, isStatic: true);
            CreateBox(st, "Step_0.30m_Max", new Vector3(0.0f, 0.15f, 0f), new Vector3(1.0f, 0.30f, 1.4f), palette.Accent, isStatic: true);
            CreateBox(st, "Step_0.45m_Blocked", new Vector3(1.3f, 0.225f, 0f), new Vector3(1.0f, 0.45f, 1.4f), palette.WallExt, isStatic: true);
        }

        private static void BuildArchitectureStation(Transform root, Vector3 origin, DevPalette palette)
        {
            Transform st = CreateStationGroup(root, "03_Arquitectura_Casa", origin);
            CreateLabel(st, new Vector3(0f, 3.25f, 0f), "3. CASA (Techo 2.70 m)\nInt 0.15 / Pta 0.90x2.05 | Ext 0.25 / Pta 1.00x2.10\nVentana: antepecho 0.95m, alto 1.20m", palette.LabelFont);

            // Tramo A: Muro exterior 0.25m + Puerta exterior 1.00 x 2.10m
            BuildWallWithOpening(st, "ExtDoor_1.00x2.10", new Vector3(-2.4f, 0f, 0f), width: 2.20f, thickness: 0.25f, height: 2.70f, openWidth: 1.00f, sillHeight: 0f, openHeight: 2.10f, palette.WallExt);
            // Tramo B: Muro interior 0.15m + Puerta interior 0.90 x 2.05m
            BuildWallWithOpening(st, "IntDoor_0.90x2.05", new Vector3(0.0f, 0f, 0f), width: 2.10f, thickness: 0.15f, height: 2.70f, openWidth: 0.90f, sillHeight: 0f, openHeight: 2.05f, palette.WallInt);
            // Tramo C: Muro exterior 0.25m + Ventana antepecho 0.95m, alto 1.20m
            BuildWallWithOpening(st, "Window_Sill0.95_H1.20", new Vector3(2.4f, 0f, 0f), width: 2.40f, thickness: 0.25f, height: 2.70f, openWidth: 1.40f, sillHeight: 0.95f, openHeight: 1.20f, palette.WallExt);
            // Losa techo de referencia a 2.70m libre (espesor 0.15m)
            CreateBox(st, "Ceiling_Clear_2.70m", new Vector3(0f, 2.775f, 0.5f), new Vector3(7.2f, 0.15f, 1.6f), palette.WallExt, isStatic: true);
        }

        private static void BuildCorridorsStation(Transform root, Vector3 origin, DevPalette palette)
        {
            Transform st = CreateStationGroup(root, "04_Pasillos_1.10_1.20", origin);
            CreateLabel(st, new Vector3(0f, 3.25f, 0f), "4. PASILLOS (Techo 2.70 m)\nIzq: 1.10 m | Der: 1.20 m", palette.LabelFont);

            BuildCorridor(st, "Corridor_1.10m", new Vector3(-1.3f, 0f, 0f), clearWidth: 1.10f, length: 4.0f, height: 2.70f, wallThick: 0.15f, palette.WallInt);
            BuildCorridor(st, "Corridor_1.20m", new Vector3(1.3f, 0f, 0f), clearWidth: 1.20f, length: 4.0f, height: 2.70f, wallThick: 0.15f, palette.WallInt);
        }

        private static void BuildFurnitureStation(Transform root, Vector3 origin, DevPalette palette)
        {
            Transform st = CreateStationGroup(root, "05_Mobiliario_Real", origin);
            CreateLabel(st, new Vector3(0f, 2.45f, 0f), "5. MOBILIARIO\nMesa 0.75 | Silla 0.45 | Sofa 0.42 | Cama 0.50 | Refri 1.70x0.65x0.65", palette.LabelFont);

            // Mesa comedor 1.50 x 0.90 x 0.75
            CreateBox(st, "Ref_Table_h0.75m", new Vector3(-3.2f, 0.375f, 0f), new Vector3(1.50f, 0.75f, 0.90f), palette.Prop, isStatic: true);
            // Silla 0.45 x 0.45 asiento + respaldo 0.88
            CreateBox(st, "Ref_Chair_Seat0.45m", new Vector3(-3.2f, 0.225f, -0.80f), new Vector3(0.45f, 0.45f, 0.45f), palette.Accent, isStatic: true);
            CreateBox(st, "Ref_Chair_Back0.88m", new Vector3(-3.2f, 0.665f, -0.99f), new Vector3(0.45f, 0.43f, 0.07f), palette.Accent, isStatic: true);
            // Referencia Mamá 1.60m
            CreateCylinder(st, "Gauge_Mother_1.60m", new Vector3(-4.4f, 0.80f, 0f), new Vector3(0.48f, 0.80f, 0.48f), palette.Player, addCollider: false);

            // Sofá 2.05 x 0.90, asiento 0.42m, respaldo 0.82m
            CreateBox(st, "Ref_Sofa_Seat0.42m", new Vector3(-0.6f, 0.21f, 0f), new Vector3(2.05f, 0.42f, 0.90f), palette.Prop, isStatic: true);
            CreateBox(st, "Ref_Sofa_Back0.82m", new Vector3(-0.6f, 0.62f, 0.37f), new Vector3(2.05f, 0.40f, 0.16f), palette.Prop, isStatic: true);

            // Cama matrimonial 1.45 x 2.00 x 0.50m
            CreateBox(st, "Ref_Bed_h0.50m", new Vector3(1.8f, 0.25f, 0f), new Vector3(1.45f, 0.50f, 2.00f), palette.Prop, isStatic: true);

            // Refrigerador 0.65 x 1.70 x 0.65m
            CreateBox(st, "Ref_Fridge_1.70x0.65x0.65", new Vector3(3.6f, 0.85f, 0f), new Vector3(0.65f, 1.70f, 0.65f), palette.WallInt, isStatic: true);
        }

        private static void BuildVehicleStation(Transform root, Vector3 origin, DevPalette palette)
        {
            Transform st = CreateStationGroup(root, "06_Sedan_4.5x1.8x1.45", origin);
            CreateLabel(st, new Vector3(0f, 2.40f, 0f), "6. SEDAN REAL\n4.50 m (L) x 1.80 m (A) x 1.45 m (H)", palette.LabelFont);

            // Base de huella exacta 1.80 x 0.72 x 4.50 + volumen cabina dentro de 1.45m de alto total
            CreateBox(st, "Sedan_LowerBody_4.5x1.8", new Vector3(0f, 0.45f, 0f), new Vector3(1.80f, 0.68f, 4.50f), palette.Vehicle, isStatic: true);
            CreateBox(st, "Sedan_Cabin_Top1.45m", new Vector3(0f, 1.12f, -0.15f), new Vector3(1.56f, 0.66f, 2.15f), palette.Vehicle, isStatic: true);
            CreateBox(st, "Sedan_Clearance_Pad_3.0x5.5", new Vector3(0f, 0.01f, 0f), new Vector3(3.00f, 0.02f, 5.50f), palette.Accent, isStatic: true, addCollider: false);
            CreateCylinder(st, "Gauge_Driver_1.80m", new Vector3(-1.35f, 0.90f, 0.2f), new Vector3(0.60f, 0.90f, 0.60f), palette.Player, addCollider: false);
        }

        private static void BuildWallWithOpening(
            Transform parent,
            string name,
            Vector3 localPos,
            float width,
            float thickness,
            float height,
            float openWidth,
            float sillHeight,
            float openHeight,
            Material mat)
        {
            Transform g = CreateStationGroup(parent, name, localPos);
            float sideW = (width - openWidth) * 0.5f;
            float sideCenterX = (openWidth + sideW) * 0.5f;

            CreateBox(g, "LeftPillar", new Vector3(-sideCenterX, height * 0.5f, 0f), new Vector3(sideW, height, thickness), mat, isStatic: true);
            CreateBox(g, "RightPillar", new Vector3(sideCenterX, height * 0.5f, 0f), new Vector3(sideW, height, thickness), mat, isStatic: true);

            if (sillHeight > 0.01f)
            {
                CreateBox(g, "Sill", new Vector3(0f, sillHeight * 0.5f, 0f), new Vector3(openWidth, sillHeight, thickness), mat, isStatic: true);
            }

            float lintelBottom = sillHeight + openHeight;
            float lintelH = height - lintelBottom;
            if (lintelH > 0.01f)
            {
                CreateBox(g, "Lintel", new Vector3(0f, lintelBottom + lintelH * 0.5f, 0f), new Vector3(openWidth, lintelH, thickness), mat, isStatic: true);
            }
        }

        private static void BuildCorridor(Transform parent, string name, Vector3 localPos, float clearWidth, float length, float height, float wallThick, Material mat)
        {
            Transform g = CreateStationGroup(parent, name, localPos);
            float wallOffset = (clearWidth + wallThick) * 0.5f;
            CreateBox(g, "WallLeft", new Vector3(-wallOffset, height * 0.5f, 0f), new Vector3(wallThick, height, length), mat, isStatic: true);
            CreateBox(g, "WallRight", new Vector3(wallOffset, height * 0.5f, 0f), new Vector3(wallThick, height, length), mat, isStatic: true);
            CreateBox(g, "Ceiling", new Vector3(0f, height + 0.075f, 0f), new Vector3(clearWidth + wallThick * 2f, 0.15f, length), mat, isStatic: true);
        }

        private static void BuildRuntimeSystems(Vector3 spawnPos)
        {
            GameObject systems = new GameObject("[ScaleTest] Systems");

            GameObject decayGO = new GameObject("GlobalDecayController");
            decayGO.transform.SetParent(systems.transform, false);
            GlobalDecayController decay = decayGO.AddComponent<GlobalDecayController>();
            decay.SetTargetDecay(0f, immediate: true);

            GameObject spawnGO = new GameObject("SpawnPoint_ScaleTest");
            spawnGO.transform.SetParent(systems.transform, false);
            spawnGO.transform.position = spawnPos;
            AddRuntimeComponent(spawnGO, "MUUKIA.SpawnPoint");

            // Construye Player_Gustavo completo con medidas exactas de SCALE_SPEC.md
            GameObject playerGO = new GameObject("Player_Gustavo");
            playerGO.tag = "Player";
            playerGO.transform.position = spawnPos + Vector3.up * 0.05f;

            CharacterController cc = playerGO.AddComponent<CharacterController>();
            cc.height = 1.80f;
            cc.radius = 0.30f;
            cc.center = new Vector3(0f, 0.90f, 0f);
            cc.stepOffset = 0.30f;
            cc.slopeLimit = 45f;
            cc.skinWidth = 0.03f;

            GameObject camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            camGO.transform.SetParent(playerGO.transform, false);
            camGO.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            Camera cam = camGO.AddComponent<Camera>();
            cam.nearClipPlane = 0.08f;
            cam.farClipPlane = 250f;
            cam.fieldOfView = 60f;
            camGO.AddComponent<AudioListener>();

            AddRuntimeComponent(playerGO, "PlayerStamina");
            Component crouch = AddRuntimeComponent(playerGO, "PlayerCrouch");
            SetSerializedFloat(crouch, "standingHeight", 1.80f);
            SetSerializedFloat(crouch, "crouchingHeight", 1.10f);
            SetSerializedFloat(crouch, "standingCameraHeight", 1.65f);
            SetSerializedFloat(crouch, "crouchingCameraHeight", 0.95f);

            Component movement = AddRuntimeComponent(playerGO, "PlayerMovement");
            SetSerializedFloat(movement, "walkSpeed", 1.6f);
            SetSerializedFloat(movement, "runSpeed", 4.0f);
            SetSerializedBool(movement, "allowJump", false);

            AddRuntimeComponent(playerGO, "PlayerLook");
        }

        private static Component AddRuntimeComponent(GameObject go, string fullTypeName)
        {
            Type t = Type.GetType($"{fullTypeName}, MUUKIA.Game.Runtime");

            if (t == null)
            {
                Debug.LogWarning($"[ScaleTestSceneBuilder] Tipo no encontrado: {fullTypeName}");
                return null;
            }

            return go.AddComponent(t);
        }

        private static void SetSerializedFloat(Component comp, string propName, float value)
        {
            if (comp == null) return;
            SerializedObject so = new SerializedObject(comp);
            SerializedProperty prop = so.FindProperty(propName);
            if (prop != null)
            {
                prop.floatValue = value;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SetSerializedBool(Component comp, string propName, bool value)
        {
            if (comp == null) return;
            SerializedObject so = new SerializedObject(comp);
            SerializedProperty prop = so.FindProperty(propName);
            if (prop != null)
            {
                prop.boolValue = value;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static Transform CreateStationGroup(Transform parent, string name, Vector3 localPos)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            return go.transform;
        }

        private static GameObject CreateBox(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat, bool isStatic, bool addCollider = true)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.isStatic = isStatic;
            if (!addCollider) UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            Renderer r = go.GetComponent<Renderer>();
            if (r != null && mat != null) r.sharedMaterial = mat;
            return go;
        }

        private static GameObject CreateCylinder(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat, bool addCollider = true)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            if (!addCollider) UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            Renderer r = go.GetComponent<Renderer>();
            if (r != null && mat != null) r.sharedMaterial = mat;
            return go;
        }

        private static void CreateLabel(Transform parent, Vector3 localPos, string text, Font font, float characterSize = 0.11f)
        {
            GameObject go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;

            TextMesh tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.characterSize = characterSize;
            tm.fontSize = 36;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = new Color(0.96f, 0.94f, 0.88f, 1f);
            if (font != null)
            {
                tm.font = font;
                MeshRenderer mr = go.GetComponent<MeshRenderer>();
                if (mr != null && font.material != null)
                {
                    mr.sharedMaterial = font.material;
                }
            }
        }
    }
}
#endif
