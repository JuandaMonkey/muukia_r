#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace MUUKIA.Editor
{
    /// <summary>
    /// Constructor profesional de la escena 3D MainMenu de MUUKIA.
    /// Utiliza modelos 3D detallados (.obj), texturas con UVs correctas,
    /// materiales con rugosidad/metalicidad y una atmosfera cinematografica de terror PS2.
    /// </summary>
    public static class MUUKIAMainMenuSceneBuilder
    {
        public const string PathMainMenu = "Assets/Scenes/MainMenu/MainMenu.unity";

        [InitializeOnLoadMethod]
        private static void AutoBuildCheck()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
                    return;

                if (!File.Exists(PathMainMenu) || !File.ReadAllText(PathMainMenu).Contains("Btn_OPCIONES"))
                {
                    Debug.Log("[MUUKIA MainMenu] Reconstrucción automática con título MUUKIA y opciones profesionales...");
                    BuildMainMenuScene();
                }
            };
        }

        [MenuItem("MUUKIA/Construir Escena MainMenu (Referencia PS2)")]
        public static void BuildMainMenuScene()
        {
            Debug.Log("[MUUKIA MainMenu] === CONSTRUYENDO MENÚ PRINCIPAL PROFESIONAL PS2 ===");

            // 1. Generar todos los modelos 3D y texturas especializadas si no existen
            MUUKIAAssetCrafting.GenerateAllAssets();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 2. Cargar Materiales Especializados
            Material matSunset = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_MenuSunset.mat");
            Material matWall = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_HospitalWall.mat");
            Material matFloor = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_WoodFloorPlanks.mat");
            Material matBedMetal = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_HospitalBedFrame.mat");
            Material matBlanket = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_HospitalBlanket.mat");
            Material matBandage = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_PatientBandages.mat");
            Material matCurtain = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_CurtainFabric.mat");
            Material matProps = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Props.mat");
            Material matVhs = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_VHSTapePS2.mat");
            Material matDust = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_DustParticle.mat");

            Font serifFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/CrimsonText-Regular.ttf");
            if (serifFont == null) serifFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

            AudioClip clipWind = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/desert_wind.wav");
            AudioClip clipBlip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/dialogue_blip.wav");
            AudioClip clipCrash = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/crash_impact.wav");

            // 3. Render Settings (Niebla atmosferica y ambiente calido-oscuro)
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.022f;
            RenderSettings.fogColor = new Color(0.22f, 0.09f, 0.05f, 1f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.14f, 0.07f, 0.05f, 1f);

            // 4. Raiz del Escenario 3D
            GameObject envRoot = new GameObject("--- 3D ENVIRONMENT ---");

            // Arquitectura de la Habitación
            GameObject roomObj = LoadModel("Assets/Models/Environments/Room_HospitalClinic.obj", envRoot.transform, matWall);
            roomObj.name = "Hospital_Room_Architecture";
            roomObj.transform.position = Vector3.zero;

            // Asignar material de suelo a las mallas de suelo y zócalos
            ApplySubmeshMaterial(roomObj, matFloor, matWall);

            // Fondo del Atardecer Exterior (Ventana)
            GameObject sunsetQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            sunsetQuad.name = "Sunset_Backdrop_Window";
            sunsetQuad.transform.SetParent(envRoot.transform);
            sunsetQuad.transform.position = new Vector3(1.6f, 1.82f, 5.2f);
            sunsetQuad.transform.rotation = Quaternion.Euler(0, 180f, 0);
            sunsetQuad.transform.localScale = new Vector3(4.8f, 2.6f, 1f);
            if (matSunset != null) sunsetQuad.GetComponent<Renderer>().sharedMaterial = matSunset;

            // Cama Hospitalaria Retro
            GameObject bedObj = LoadModel("Assets/Models/Props/Bed_HospitalRetro.obj", envRoot.transform, matBlanket);
            bedObj.name = "Hospital_Bed_Gustavo";
            bedObj.transform.position = new Vector3(1.15f, 0f, 2.3f);
            bedObj.transform.rotation = Quaternion.Euler(0, -18f, 0);

            // Paciente Vendado (Gustavo) recostado
            GameObject patientObj = LoadModel("Assets/Models/Props/Patient_GustavoBandaged.obj", bedObj.transform, matBandage);
            patientObj.name = "Patient_Gustavo_Bandaged";
            patientObj.transform.localPosition = Vector3.zero;
            patientObj.transform.localRotation = Quaternion.identity;

            // Soporte de Suero (IV Drip Stand)
            GameObject ivObj = LoadModel("Assets/Models/Props/IV_DripStand.obj", envRoot.transform, matBedMetal);
            ivObj.name = "IV_Drip_Stand";
            ivObj.transform.position = new Vector3(-0.08f, 0f, 1.85f);
            ivObj.transform.rotation = Quaternion.Euler(0, 15f, 0);

            // Cortina Divisoria de Hospital (Izquierda)
            GameObject curtainObj = LoadModel("Assets/Models/Props/Curtain_HospitalDraped.obj", envRoot.transform, matCurtain);
            curtainObj.name = "Room_Divider_Curtain";
            curtainObj.transform.position = new Vector3(-1.4f, 0f, 0.95f);
            curtainObj.transform.rotation = Quaternion.Euler(0, 0f, 0);

            // Mesita de Noche (Bedside Table)
            GameObject tableObj = LoadModel("Assets/Models/Props/Bedside_Table.obj", envRoot.transform, matFloor);
            tableObj.name = "Hospital_Bedside_Table";
            tableObj.transform.position = new Vector3(2.15f, 0f, 3.2f);
            tableObj.transform.rotation = Quaternion.Euler(0, -25f, 0);

            // Frasco de Medicamentos sobre la mesa
            GameObject pillsObj = LoadModel("Assets/Models/Props/PillsMedicine.obj", tableObj.transform, matProps);
            if (pillsObj != null)
            {
                pillsObj.name = "Prop_Pills_Medicine";
                pillsObj.transform.localPosition = new Vector3(0f, 0.70f, 0f);
                pillsObj.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
            }

            // Particulas de Polvo Flotando en el haz de luz (Con material URP, sin cubos magenta)
            GameObject dustGO = new GameObject("Sunbeam_Dust_Particles");
            dustGO.transform.SetParent(envRoot.transform);
            dustGO.transform.position = new Vector3(1.2f, 1.6f, 2.8f);
            ParticleSystem ps = dustGO.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 6.0f;
            main.startSpeed = 0.08f;
            main.startSize = 0.045f;
            main.startColor = new Color(1f, 0.85f, 0.60f, 0.55f);
            main.maxParticles = 80;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(2.5f, 1.8f, 2.5f);
            var emission = ps.emission;
            emission.rateOverTime = 14f;

            ParticleSystemRenderer psr = dustGO.GetComponent<ParticleSystemRenderer>();
            if (matDust != null) psr.sharedMaterial = matDust;
            psr.renderMode = ParticleSystemRenderMode.Billboard;

            // 5. Iluminación Cinematográfica
            // Luz Solar Direccional del Atardecer
            GameObject sunLightGO = new GameObject("Sunset_Directional_SunLight");
            Light sunLight = sunLightGO.AddComponent<Light>();
            sunLight.type = LightType.Directional;
            sunLight.color = new Color(1.0f, 0.42f, 0.12f, 1f); // Naranja rojizo ardiente
            sunLight.intensity = 2.5f;
            sunLight.shadows = LightShadows.Soft;
            sunLightGO.transform.rotation = Quaternion.Euler(18f, -42f, 0f);

            // Luz cálida de rebote en la ventana
            GameObject windowGlowGO = new GameObject("Window_Warm_Glow");
            windowGlowGO.transform.position = new Vector3(1.6f, 1.9f, 4.0f);
            Light windowGlow = windowGlowGO.AddComponent<Light>();
            windowGlow.type = LightType.Point;
            windowGlow.color = new Color(1.0f, 0.52f, 0.18f);
            windowGlow.range = 8.5f;
            windowGlow.intensity = 1.8f;
            windowGlow.shadows = LightShadows.None;

            // Luz tenue interior para rincones oscuros
            GameObject ambientFillGO = new GameObject("Room_Dark_Fill");
            ambientFillGO.transform.position = new Vector3(-1.5f, 1.8f, 0f);
            Light fillLight = ambientFillGO.AddComponent<Light>();
            fillLight.type = LightType.Point;
            fillLight.color = new Color(0.24f, 0.10f, 0.08f);
            fillLight.range = 5.0f;
            fillLight.intensity = 0.45f;
            fillLight.shadows = LightShadows.None;

            // 6. Cámara Cinematográfica
            GameObject camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            camGO.transform.position = new Vector3(-0.95f, 1.44f, -1.05f);
            camGO.transform.rotation = Quaternion.Euler(4.2f, 25.5f, 0f);
            Camera cam = camGO.AddComponent<Camera>();
            cam.fieldOfView = 50f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.04f, 0.03f, 1f);
            camGO.AddComponent<AudioListener>();

            // Script de balanceo cinematográfico
            MainMenuCinematicCamera camSway = camGO.AddComponent<MainMenuCinematicCamera>();
            SerializedObject camSO = new SerializedObject(camSway);
            camSO.FindProperty("sunLight").objectReferenceValue = sunLight;
            camSO.ApplyModifiedProperties();

            // Audio ambiental del menú
            AudioSource menuAudio = camGO.AddComponent<AudioSource>();
            menuAudio.clip = clipWind;
            menuAudio.loop = true;
            menuAudio.volume = 0.55f;
            menuAudio.playOnAwake = true;
            menuAudio.Play();

            AudioSource uiAudio = camGO.AddComponent<AudioSource>();
            uiAudio.playOnAwake = false;

            // 7. Canvas de Interfaz de Usuario
            GameObject canvasGO = new GameObject("MainMenu_Canvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(640, 480);
            canvasGO.AddComponent<GraphicRaycaster>();

            // EventSystem
            GameObject esGO = new GameObject("EventSystem");
            esGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

            // Filtro PS2 Scanlines / CRT
            GameObject vhsPanel = CreateUIPanel("VHS_PS2_Overlay", canvasGO.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image vhsImg = vhsPanel.AddComponent<Image>();
            if (matVhs != null) vhsImg.material = matVhs;
            vhsImg.color = new Color(1, 1, 1, 0.30f);
            vhsPanel.AddComponent<CanvasGroup>().blocksRaycasts = false;

            // Título "MUUKIA" (Arriba Izquierda) - Identidad de Terror Psicológico PS2
            GameObject titleGO = CreateUIText("Title_MUUKIA", canvasGO.transform, new Vector2(0.06f, 0.76f), new Vector2(0.55f, 0.94f), "MUUKIA", 54, TextAnchor.MiddleLeft, serifFont);
            Text titleTxt = titleGO.GetComponent<Text>();
            titleTxt.color = new Color(0.92f, 0.22f, 0.16f, 0.98f);

            // Efectos de contorno y sombra profunda para máxima legibilidad y presencia
            Outline titleOutline = titleGO.AddComponent<Outline>();
            titleOutline.effectColor = new Color(0.12f, 0.02f, 0.02f, 0.95f);
            titleOutline.effectDistance = new Vector2(2.5f, -2.5f);

            Shadow titleShadow = titleGO.AddComponent<Shadow>();
            titleShadow.effectColor = new Color(0.04f, 0.01f, 0.01f, 0.85f);
            titleShadow.effectDistance = new Vector2(3.5f, -3.5f);

            // Contenedor de Botones Principales (Izquierda: CONTINUAR, PARTIDA NUEVA, OPCIONES, SALIR)
            GameObject buttonsContainer = CreateUIPanel("MainButtonsContainer", canvasGO.transform, new Vector2(0.06f, 0.22f), new Vector2(0.38f, 0.70f), Vector2.zero, Vector2.zero);

            Button btnContinue = CreateHorrorMenuButton("Btn_CONTINUAR", buttonsContainer.transform, new Vector2(0f, 0.75f), new Vector2(1f, 0.98f), "CONTINUAR", serifFont);
            Button btnPlay = CreateHorrorMenuButton("Btn_PARTIDA_NUEVA", buttonsContainer.transform, new Vector2(0f, 0.50f), new Vector2(1f, 0.73f), "PARTIDA NUEVA", serifFont);
            Button btnOptions = CreateHorrorMenuButton("Btn_OPCIONES", buttonsContainer.transform, new Vector2(0f, 0.25f), new Vector2(1f, 0.48f), "OPCIONES", serifFont);
            Button btnQuit = CreateHorrorMenuButton("Btn_SALIR", buttonsContainer.transform, new Vector2(0f, 0.00f), new Vector2(1f, 0.23f), "SALIR", serifFont);

            // Modales de Confirmación
            GameObject newGameModal = CreateConfirmationModal("NewGameConfirmModal", canvasGO.transform, "¿Deseas iniciar una partida nueva?\nSe sobrescribirá el progreso anterior.", out Button confirmNewGame, out Button cancelNewGame, serifFont);
            GameObject quitModal = CreateConfirmationModal("QuitConfirmModal", canvasGO.transform, "¿Deseas salir del juego?", out Button confirmQuit, out Button cancelQuit, serifFont);

            // Panel de Opciones (OptionsMenuPanel)
            GameObject optionsPanel = CreateOptionsPanel(canvasGO.transform, serifFont, out OptionsMenuController optCtrl, uiAudio, clipBlip);

            // Texto de Estado / Carga
            GameObject statusGO = CreateUIText("StatusMessage", canvasGO.transform, new Vector2(0.06f, 0.12f), new Vector2(0.50f, 0.18f), "", 13, TextAnchor.MiddleLeft, serifFont);
            Text statusTxt = statusGO.GetComponent<Text>();
            statusTxt.color = new Color(0.95f, 0.65f, 0.25f, 0.9f);
            statusGO.SetActive(false);

            // Controlador del Menú Principal
            MainMenuController menuCtrl = canvasGO.AddComponent<MainMenuController>();
            SerializedObject menuSO = new SerializedObject(menuCtrl);
            menuSO.FindProperty("firstPlayableSceneName").stringValue = SceneTransitionManager.SCENE_CH01_CASA;
            menuSO.FindProperty("continueButton").objectReferenceValue = btnContinue;
            menuSO.FindProperty("playButton").objectReferenceValue = btnPlay;
            menuSO.FindProperty("optionsButton").objectReferenceValue = btnOptions;
            menuSO.FindProperty("quitButton").objectReferenceValue = btnQuit;
            menuSO.FindProperty("mainButtonsContainer").objectReferenceValue = buttonsContainer;
            menuSO.FindProperty("optionsMenu").objectReferenceValue = optCtrl;
            menuSO.FindProperty("newGameConfirmModal").objectReferenceValue = newGameModal;
            menuSO.FindProperty("confirmNewGameBtn").objectReferenceValue = confirmNewGame;
            menuSO.FindProperty("cancelNewGameBtn").objectReferenceValue = cancelNewGame;
            menuSO.FindProperty("quitConfirmModal").objectReferenceValue = quitModal;
            menuSO.FindProperty("confirmQuitBtn").objectReferenceValue = confirmQuit;
            menuSO.FindProperty("cancelQuitBtn").objectReferenceValue = cancelQuit;
            menuSO.FindProperty("statusMessageLegacy").objectReferenceValue = statusTxt;
            menuSO.FindProperty("ambientAudioSource").objectReferenceValue = menuAudio;
            menuSO.FindProperty("uiAudioSource").objectReferenceValue = uiAudio;
            menuSO.FindProperty("buttonHoverClip").objectReferenceValue = clipBlip;
            menuSO.FindProperty("buttonClickClip").objectReferenceValue = clipBlip;
            menuSO.FindProperty("confirmActionClip").objectReferenceValue = clipCrash;
            menuSO.ApplyModifiedProperties();

            // Transition Manager
            GameObject transMgrGO = new GameObject("SceneTransitionManager");
            transMgrGO.AddComponent<SceneTransitionManager>();

            // Guardar Escena y Abrirla en el Editor
            EditorSceneManager.SaveScene(scene, PathMainMenu);
            EditorSceneManager.OpenScene(PathMainMenu, OpenSceneMode.Single);

            Debug.Log($"[MUUKIA MainMenu] ¡Escena MainMenu profesional guardada exitosamente en {PathMainMenu}!");
        }

        private static GameObject LoadModel(string assetPath, Transform parent, Material defaultMat)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (prefab == null)
            {
                Debug.LogWarning($"[MUUKIA MainMenu] No se pudo cargar el modelo en: {assetPath}");
                return new GameObject(Path.GetFileNameWithoutExtension(assetPath));
            }

            GameObject instance = UnityEngine.Object.Instantiate(prefab, parent);
            instance.name = Path.GetFileNameWithoutExtension(assetPath);

            if (defaultMat != null)
            {
                foreach (Renderer r in instance.GetComponentsInChildren<Renderer>())
                {
                    r.sharedMaterial = defaultMat;
                }
            }

            return instance;
        }

        private static void ApplySubmeshMaterial(GameObject root, Material floorMat, Material wallMat)
        {
            foreach (Renderer r in root.GetComponentsInChildren<Renderer>())
            {
                if (r.name.IndexOf("floor", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    r.name.IndexOf("wood", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    r.sharedMaterial = floorMat;
                }
                else
                {
                    r.sharedMaterial = wallMat;
                }
            }
        }

        private static Button CreateHorrorMenuButton(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, string buttonText, Font font)
        {
            GameObject btnGO = new GameObject(name);
            btnGO.transform.SetParent(parent, false);
            RectTransform rt = btnGO.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Image img = btnGO.AddComponent<Image>();
            img.color = Color.clear;
            img.raycastTarget = true;

            Button btn = btnGO.AddComponent<Button>();
            btn.targetGraphic = img;

            ColorBlock cb = btn.colors;
            cb.normalColor = Color.clear;
            cb.highlightedColor = Color.clear;
            cb.pressedColor = Color.clear;
            cb.selectedColor = Color.clear;
            cb.disabledColor = Color.clear;
            btn.colors = cb;

            GameObject textGO = CreateUIText("Text", btnGO.transform, Vector2.zero, Vector2.one, buttonText, 21, TextAnchor.MiddleLeft, font);
            Text txt = textGO.GetComponent<Text>();
            txt.color = new Color(0.88f, 0.85f, 0.82f, 0.95f);
            txt.raycastTarget = false;

            btnGO.AddComponent<MainMenuButtonVisuals>();
            return btn;
        }

        private static GameObject CreateConfirmationModal(string name, Transform parent, string questionText, out Button confirmBtn, out Button cancelBtn, Font font)
        {
            GameObject modalGO = CreateUIPanel(name, parent, new Vector2(0.18f, 0.32f), new Vector2(0.82f, 0.68f), Vector2.zero, Vector2.zero);
            Image bg = modalGO.AddComponent<Image>();
            bg.color = new Color(0.06f, 0.04f, 0.04f, 0.94f);

            Outline outline = modalGO.AddComponent<Outline>();
            outline.effectColor = new Color(0.65f, 0.25f, 0.15f, 0.6f);
            outline.effectDistance = new Vector2(2, -2);

            CreateUIText("QuestionText", modalGO.transform, new Vector2(0.08f, 0.45f), new Vector2(0.92f, 0.90f), questionText, 17, TextAnchor.MiddleCenter, font);

            confirmBtn = CreateHorrorMenuButton("Btn_Confirm", modalGO.transform, new Vector2(0.15f, 0.12f), new Vector2(0.45f, 0.36f), "SÍ", font);
            confirmBtn.GetComponentInChildren<Text>().alignment = TextAnchor.MiddleCenter;

            cancelBtn = CreateHorrorMenuButton("Btn_Cancel", modalGO.transform, new Vector2(0.55f, 0.12f), new Vector2(0.85f, 0.36f), "CANCELAR", font);
            cancelBtn.GetComponentInChildren<Text>().alignment = TextAnchor.MiddleCenter;

            modalGO.SetActive(false);
            return modalGO;
        }

        private static GameObject CreateOptionsPanel(Transform parent, Font font, out OptionsMenuController optCtrl, AudioSource uiAudio = null, AudioClip clickClip = null)
        {
            GameObject optionsPanel = CreateUIPanel("OptionsMenuPanel", parent, new Vector2(0.10f, 0.08f), new Vector2(0.90f, 0.92f), Vector2.zero, Vector2.zero);
            Image bg = optionsPanel.AddComponent<Image>();
            bg.color = new Color(0.05f, 0.04f, 0.04f, 0.96f);

            Outline outline = optionsPanel.AddComponent<Outline>();
            outline.effectColor = new Color(0.6f, 0.22f, 0.12f, 0.7f);
            outline.effectDistance = new Vector2(2, -2);

            optCtrl = optionsPanel.AddComponent<OptionsMenuController>();

            // Título
            CreateUIText("Title", optionsPanel.transform, new Vector2(0.1f, 0.86f), new Vector2(0.9f, 0.96f), "OPCIONES", 26, TextAnchor.MiddleCenter, font);

            // Sliders
            Slider sldMaster = CreateConfigSlider(optionsPanel.transform, "Slider_Master", new Vector2(0.12f, 0.70f), "VOLUMEN GENERAL", font, out Text txtMasterVal);
            Slider sldMusic = CreateConfigSlider(optionsPanel.transform, "Slider_Music", new Vector2(0.12f, 0.56f), "VOLUMEN MÚSICA", font, out Text txtMusicVal);
            Slider sldSfx = CreateConfigSlider(optionsPanel.transform, "Slider_SFX", new Vector2(0.12f, 0.42f), "EFECTOS (SFX)", font, out Text txtSfxVal);
            Slider sldSens = CreateConfigSlider(optionsPanel.transform, "Slider_Sens", new Vector2(0.12f, 0.28f), "SENSIBILIDAD MOUSE", font, out Text txtSensVal, 0.1f, 5.0f);

            // Botones inferiores
            Button btnApply = CreateHorrorMenuButton("Btn_Apply", optionsPanel.transform, new Vector2(0.10f, 0.06f), new Vector2(0.32f, 0.18f), "APLICAR", font);
            btnApply.GetComponentInChildren<Text>().alignment = TextAnchor.MiddleCenter;

            Button btnDefaults = CreateHorrorMenuButton("Btn_Defaults", optionsPanel.transform, new Vector2(0.36f, 0.06f), new Vector2(0.64f, 0.18f), "PREDETERMINADOS", font);
            btnDefaults.GetComponentInChildren<Text>().alignment = TextAnchor.MiddleCenter;

            Button btnBack = CreateHorrorMenuButton("Btn_Back", optionsPanel.transform, new Vector2(0.68f, 0.06f), new Vector2(0.90f, 0.18f), "REGRESAR", font);
            btnBack.GetComponentInChildren<Text>().alignment = TextAnchor.MiddleCenter;

            SerializedObject optSO = new SerializedObject(optCtrl);
            optSO.FindProperty("masterVolumeSlider").objectReferenceValue = sldMaster;
            optSO.FindProperty("musicVolumeSlider").objectReferenceValue = sldMusic;
            optSO.FindProperty("sfxVolumeSlider").objectReferenceValue = sldSfx;
            optSO.FindProperty("mouseSensitivitySlider").objectReferenceValue = sldSens;

            optSO.FindProperty("masterVolumeText").objectReferenceValue = txtMasterVal;
            optSO.FindProperty("musicVolumeText").objectReferenceValue = txtMusicVal;
            optSO.FindProperty("sfxVolumeText").objectReferenceValue = txtSfxVal;
            optSO.FindProperty("mouseSensitivityText").objectReferenceValue = txtSensVal;

            optSO.FindProperty("applyButton").objectReferenceValue = btnApply;
            optSO.FindProperty("restoreDefaultsButton").objectReferenceValue = btnDefaults;
            optSO.FindProperty("backButton").objectReferenceValue = btnBack;
            optSO.FindProperty("optionsPanel").objectReferenceValue = optionsPanel;
            optSO.FindProperty("uiAudioSource").objectReferenceValue = uiAudio;
            optSO.FindProperty("clickClip").objectReferenceValue = clickClip;
            optSO.ApplyModifiedProperties();

            optionsPanel.SetActive(false);
            return optionsPanel;
        }

        private static Slider CreateConfigSlider(Transform parent, string name, Vector2 posMin, string labelText, Font font, out Text valueText, float min = 0f, float max = 1f)
        {
            GameObject rowGO = CreateUIPanel(name, parent, posMin, posMin + new Vector2(0.76f, 0.11f), Vector2.zero, Vector2.zero);

            CreateUIText("Label", rowGO.transform, new Vector2(0, 0), new Vector2(0.42f, 1f), labelText, 14, TextAnchor.MiddleLeft, font);

            GameObject sliderGO = new GameObject("Slider");
            sliderGO.transform.SetParent(rowGO.transform, false);
            RectTransform srt = sliderGO.AddComponent<RectTransform>();
            srt.anchorMin = new Vector2(0.44f, 0.25f);
            srt.anchorMax = new Vector2(0.85f, 0.75f);
            srt.offsetMin = Vector2.zero;
            srt.offsetMax = Vector2.zero;

            Slider slider = sliderGO.AddComponent<Slider>();
            slider.minValue = min;
            slider.maxValue = max;

            GameObject bgGO = new GameObject("Background");
            bgGO.transform.SetParent(sliderGO.transform, false);
            RectTransform bgRT = bgGO.AddComponent<RectTransform>();
            bgRT.anchorMin = new Vector2(0, 0.25f);
            bgRT.anchorMax = new Vector2(1, 0.75f);
            bgRT.offsetMin = Vector2.zero;
            bgRT.offsetMax = Vector2.zero;
            Image bgImg = bgGO.AddComponent<Image>();
            bgImg.color = new Color(0.2f, 0.16f, 0.15f, 0.9f);

            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(sliderGO.transform, false);
            RectTransform faRT = fillArea.AddComponent<RectTransform>();
            faRT.anchorMin = new Vector2(0, 0.25f);
            faRT.anchorMax = new Vector2(1, 0.75f);
            faRT.offsetMin = Vector2.zero;
            faRT.offsetMax = Vector2.zero;

            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            RectTransform fRT = fill.AddComponent<RectTransform>();
            fRT.anchorMin = Vector2.zero;
            fRT.anchorMax = Vector2.one;
            fRT.offsetMin = Vector2.zero;
            fRT.offsetMax = Vector2.zero;
            Image fillImg = fill.AddComponent<Image>();
            fillImg.color = new Color(0.95f, 0.45f, 0.18f, 0.95f);

            GameObject handleArea = new GameObject("Handle Slide Area");
            handleArea.transform.SetParent(sliderGO.transform, false);
            RectTransform haRT = handleArea.AddComponent<RectTransform>();
            haRT.anchorMin = Vector2.zero;
            haRT.anchorMax = Vector2.one;
            haRT.offsetMin = Vector2.zero;
            haRT.offsetMax = Vector2.zero;

            GameObject handle = new GameObject("Handle");
            handle.transform.SetParent(handleArea.transform, false);
            RectTransform hRT = handle.AddComponent<RectTransform>();
            hRT.sizeDelta = new Vector2(12, 18);
            Image handleImg = handle.AddComponent<Image>();
            handleImg.color = new Color(1f, 0.85f, 0.7f, 1f);

            slider.targetGraphic = handleImg;
            slider.fillRect = fRT;
            slider.handleRect = hRT;
            slider.direction = Slider.Direction.LeftToRight;

            GameObject valGO = CreateUIText("ValueText", rowGO.transform, new Vector2(0.87f, 0), new Vector2(1f, 1f), "100%", 14, TextAnchor.MiddleRight, font);
            valueText = valGO.GetComponent<Text>();
            valueText.color = new Color(0.95f, 0.85f, 0.70f);

            return slider;
        }

        private static GameObject CreateUIPanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            return go;
        }

        private static GameObject CreateUIText(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, string initialText, int fontSize, TextAnchor alignment, Font font)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Text txt = go.AddComponent<Text>();
            txt.text = initialText;
            txt.font = font;
            txt.fontSize = fontSize;
            txt.alignment = alignment;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            txt.color = Color.white;
            txt.raycastTarget = false;
            return go;
        }
    }
}
#endif
