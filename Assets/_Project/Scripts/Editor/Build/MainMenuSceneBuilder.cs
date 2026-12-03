#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye Assets/_Project/Scenes/MainMenu/MainMenu.unity:
    /// habitación rural oscura 5×4×2.7 m con ventanuco, persianas, haces de sol matutinos, polvo, mesa, silla,
    /// calendario y foco parpadeante; cámara lenta con DoF y grano; título grunge MUUKIA arriba a la izquierda;
    /// opciones tipográficas centradas/verticales con contorno redondeado animado y navegación teclado/mando/ratón.
    /// </summary>
    public static class MainMenuSceneBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/MainMenu/MainMenu.unity";

        public static void BuildMainMenuScene(
            TextureFactory.TextureLibrary tex,
            MaterialFactory.MaterialLibrary mats,
            AudioFactory.AudioLibrary audio,
            PrefabFactory_House.HousePrefabLibrary house,
            PrefabFactory_Props.PropsPrefabLibrary props,
            ScriptableObjectFactory.SoLibrary so)
        {
            BuildReflect.EnsureDir("Assets/_Project/Scenes/MainMenu");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            so = ScriptableObjectFactory.LoadExistingLibrary();

            BuildMenuEnvironment(mats, audio, house, props, so, out Light sun, out Light bulbLight, out Renderer bulbRend);
            LightingSetup.ApplyMenuLighting(sun, bulbLight, bulbRend, so.FlickerHallway, audio.FridgeHumLoop);

            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Project/Settings/Input/InputSystem_Actions.inputactions");
            UIBuilderUtil.EnsureInputSystemEventSystem(actions);

            BuildMenuCamera(sun, audio);
            BuildMenuCanvas(tex, mats, audio, so);

            BuildReflect.AssignSceneAudioMixerGroups();
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
        }

        private static void BuildMenuEnvironment(
            MaterialFactory.MaterialLibrary mats,
            AudioFactory.AudioLibrary audio,
            PrefabFactory_House.HousePrefabLibrary house,
            PrefabFactory_Props.PropsPrefabLibrary props,
            ScriptableObjectFactory.SoLibrary so,
            out Light sunLight,
            out Light bulbLight,
            out Renderer bulbRenderer)
        {
            var env = new GameObject("Menu_Room_5x4");

            // Decay global ambiental suave del cuarto oscuro
            var decayGo = new GameObject("[MUUKIA] GlobalDecayController");
            var gdc = BuildReflect.AddComp(decayGo, "MUUKIA.GlobalDecayController");
            BuildReflect.SetObj(gdc, "activeProfile", so.DecayMenuRoom);

            // Suelo y techo 5x4 (tiles de 2x2)
            for (int x = 1; x <= 5; x += 2)
            for (int z = 1; z <= 3; z += 2)
            {
                Spawn(house.Floor2x2, new Vector3(x, 0f, z), Quaternion.identity, env.transform);
                Spawn(house.Ceiling2x2, new Vector3(x, 2.78f, z), Quaternion.identity, env.transform);
            }

            // Paredes (Oeste X=0, Sur Z=0, Oeste ventana en Norte Z=4.0, Este X=5.0)
            Spawn(house.Wall4m, new Vector3(0f, 0f, 2f), Quaternion.Euler(0f, 90f, 0f), env.transform);
            Spawn(house.Wall1m, new Vector3(0f, 0f, 4.5f), Quaternion.Euler(0f, 90f, 0f), env.transform); // cierre esquina
            Spawn(house.Wall4m, new Vector3(2f, 0f, 0f), Quaternion.identity, env.transform);
            Spawn(house.Wall1m, new Vector3(4.5f, 0f, 0f), Quaternion.identity, env.transform);
            Spawn(house.Wall4m, new Vector3(5f, 0f, 2f), Quaternion.Euler(0f, 90f, 0f), env.transform);

            // Muro Norte (Z=4): Ventanuco con persianas dejando entrar haces de sol en diagonal
            Spawn(house.WallExt2m, new Vector3(1f, 0f, 4f), Quaternion.identity, env.transform);
            Spawn(house.WallWinExt, new Vector3(3.1f, 0f, 4f), Quaternion.identity, env.transform);
            Spawn(house.WindowBlindsSet, new Vector3(3.1f, 0.95f, 4.02f), Quaternion.identity, env.transform);
            Spawn(house.WallExt2m, new Vector3(4.65f, 0f, 4f), Quaternion.identity, env.transform).transform.localScale = new Vector3(0.45f, 1f, 1f);

            // Ambiente exterior sonorense visible al otro lado de la ventana
            BuildMenuExterior(mats, props);

            // Puerta cerrada en esquina izquierda (vano en Z=1.40, bisagra en Z=1.84 hacia -Z con rot Y=90)
            Spawn(house.DoorFrameInt, new Vector3(0.08f, 0f, 1.4f), Quaternion.Euler(0f, 90f, 0f), env.transform);
            Spawn(house.DoorLeafInt, new Vector3(0.08f, 0f, 1.84f), Quaternion.Euler(0f, 90f, 0f), env.transform);

            // Mobiliario rústico encuadrado en cámara
            Spawn(house.DiningTable, new Vector3(2.8f, 0f, 2.6f), Quaternion.Euler(0f, 12f, 0f), env.transform);
            Spawn(house.DiningChair, new Vector3(2.3f, 0f, 1.95f), Quaternion.Euler(0f, 34f, 0f), env.transform);
            Spawn(props.ClueCalendar, new Vector3(1.25f, 1.55f, 3.88f), Quaternion.identity, env.transform);
            Spawn(props.Mug, new Vector3(2.95f, 0.755f, 2.55f), Quaternion.identity, env.transform);
            Spawn(props.Book, new Vector3(2.55f, 0.755f, 2.75f), Quaternion.Euler(0f, 24f, 0f), env.transform);

            // Haz solar diagonal desde ventana Norte (3.1, 1.65, 3.85) hacia la mesa
            Spawn(props.SunShaftMorning, new Vector3(3.1f, 1.65f, 3.85f), Quaternion.Euler(25f, 194f, 0f), env.transform);
            Spawn(props.DustMotes, new Vector3(2.8f, 1.35f, 2.6f), Quaternion.identity, env.transform);

            // Foco de techo apagado/titilando en penumbra
            var bulb = Spawn(house.CeilingBulb, new Vector3(2.5f, 2.70f, 2.0f), Quaternion.identity, env.transform);
            var bLightGo = new GameObject("Menu_Bulb_Light");
            bLightGo.transform.SetParent(env.transform, false);
            bLightGo.transform.position = new Vector3(2.5f, 2.38f, 2.0f);
            bulbLight = bLightGo.AddComponent<Light>();
            Transform bulbMeshT = bulb.transform.Find("Visual/Bulb");
            bulbRenderer = bulbMeshT != null ? bulbMeshT.GetComponent<Renderer>() : null;

            // Sol bajo de mañana sonorense entrando por ventanuco
            var sunGo = new GameObject("Sun_Sonora_Morning");
            sunGo.transform.SetParent(env.transform, false);
            sunGo.transform.rotation = Quaternion.Euler(24f, 192f, 0f);
            sunLight = sunGo.AddComponent<Light>();
        }

        private static void BuildMenuCamera(Light sunLight, AudioFactory.AudioLibrary audio)
        {
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(1.15f, 1.38f, 0.75f);
            camGo.transform.LookAt(new Vector3(2.75f, 1.05f, 2.75f));

            var cam = camGo.GetComponent<Camera>();
            cam.fieldOfView = 44f;
            cam.nearClipPlane = 0.1f;

            var ud = camGo.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            ud.renderPostProcessing = true;

            var cin = BuildReflect.AddComp(camGo, "MUUKIA.MainMenuCinematicCamera");
            BuildReflect.SetObj(cin, "sunLight", sunLight);

            var amb = camGo.AddComponent<AudioSource>();
            amb.clip = audio.MenuWindDrone;
            amb.loop = true; amb.playOnAwake = true; amb.volume = 0.48f;
            var ch = BuildReflect.AddComp(camGo, "MUUKIA.AudioChannel");
            BuildReflect.SetEnum(ch, "channel", 2); // Ambience
        }

        private static void BuildMenuCanvas(
            TextureFactory.TextureLibrary tex,
            MaterialFactory.MaterialLibrary mats,
            AudioFactory.AudioLibrary audio,
            ScriptableObjectFactory.SoLibrary so)
        {
            TMP_FontAsset titleFont = UIBuilderUtil.LoadTitleFont();
            TMP_FontAsset bodyFont = UIBuilderUtil.LoadBodyFont();

            Canvas canvas = UIBuilderUtil.CreateOverlayCanvas("Canvas_MainMenu", 10);
            var ctrlGo = new GameObject("MainMenuController");
            ctrlGo.transform.SetParent(canvas.transform, false);
            var ctrl = BuildReflect.AddComp(ctrlGo, "MUUKIA.MainMenuController");

            var uiSrc = ctrlGo.AddComponent<AudioSource>();
            uiSrc.playOnAwake = false;
            var ch = BuildReflect.AddComp(ctrlGo, "MUUKIA.AudioChannel");
            BuildReflect.SetEnum(ch, "channel", 4); // UI

            // Título "MUUKIA" arriba a la izquierda, grunge contrastado sobre zona oscura
            var titleGo = new GameObject("Txt_Title_MUUKIA", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleGo.transform.SetParent(canvas.transform, false);
            var trt = titleGo.GetComponent<RectTransform>();
            trt.anchorMin = new Vector2(0f, 1f); trt.anchorMax = new Vector2(0f, 1f);
            trt.pivot = new Vector2(0f, 1f); trt.anchoredPosition = new Vector2(56f, -44f);
            trt.sizeDelta = new Vector2(520f, 92f);
            var titleTmp = titleGo.GetComponent<TextMeshProUGUI>();
            if (titleFont != null) titleTmp.font = titleFont;
            titleTmp.text = "MUUKIA";
            titleTmp.fontSize = 72f;
            titleTmp.characterSpacing = 14f;
            titleTmp.color = new Color(0.88f, 0.84f, 0.78f, 0.96f);
            titleTmp.alignment = TextAlignmentOptions.Left;
            titleTmp.raycastTarget = false;

            // Sub-etiqueta tenue
            var subGo = new GameObject("Txt_Subtitle", typeof(RectTransform), typeof(TextMeshProUGUI));
            subGo.transform.SetParent(canvas.transform, false);
            var srt = subGo.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0f, 1f); srt.anchorMax = new Vector2(0f, 1f);
            srt.pivot = new Vector2(0f, 1f); srt.anchoredPosition = new Vector2(60f, -124f);
            srt.sizeDelta = new Vector2(460f, 28f);
            var subTmp = subGo.GetComponent<TextMeshProUGUI>();
            if (bodyFont != null) subTmp.font = bodyFont;
            subTmp.text = "CAPÍTULO 1 — EL REGRESO";
            subTmp.fontSize = 15f;
            subTmp.characterSpacing = 6f;
            subTmp.color = new Color(0.68f, 0.62f, 0.54f, 0.75f);
            subTmp.alignment = TextAlignmentOptions.Left;
            subTmp.raycastTarget = false;

            // Contenedor vertical limpio de opciones principales
            var btnContainer = new GameObject("MainButtons", typeof(RectTransform));
            btnContainer.transform.SetParent(canvas.transform, false);
            var bcrt = btnContainer.GetComponent<RectTransform>();
            bcrt.anchorMin = new Vector2(0f, 0.5f); bcrt.anchorMax = new Vector2(0f, 0.5f);
            bcrt.pivot = new Vector2(0f, 0.5f); bcrt.anchoredPosition = new Vector2(56f, -60f);
            bcrt.sizeDelta = new Vector2(320f, 280f);

            Button btnContinue = UIBuilderUtil.CreateMenuButton(btnContainer.transform, "Btn_Continue", "Continuar", bodyFont, tex.RoundedFrameSprite);
            btnContinue.GetComponent<RectTransform>().anchoredPosition = new Vector2(150f, 108f);
            Button btnNewGame = UIBuilderUtil.CreateMenuButton(btnContainer.transform, "Btn_NewGame", "Nueva partida", bodyFont, tex.RoundedFrameSprite);
            btnNewGame.GetComponent<RectTransform>().anchoredPosition = new Vector2(150f, 54f);
            Button btnOptions = UIBuilderUtil.CreateMenuButton(btnContainer.transform, "Btn_Options", "Opciones", bodyFont, tex.RoundedFrameSprite);
            btnOptions.GetComponent<RectTransform>().anchoredPosition = new Vector2(150f, 0f);
            Button btnCredits = UIBuilderUtil.CreateMenuButton(btnContainer.transform, "Btn_Credits", "Créditos", bodyFont, tex.RoundedFrameSprite);
            btnCredits.GetComponent<RectTransform>().anchoredPosition = new Vector2(150f, -54f);
            Button btnQuit = UIBuilderUtil.CreateMenuButton(btnContainer.transform, "Btn_Quit", "Salir", bodyFont, tex.RoundedFrameSprite);
            btnQuit.GetComponent<RectTransform>().anchoredPosition = new Vector2(150f, -108f);

            // Texto de estado abajo
            var statusGo = new GameObject("Txt_Status", typeof(RectTransform), typeof(TextMeshProUGUI));
            statusGo.transform.SetParent(canvas.transform, false);
            var stRt = statusGo.GetComponent<RectTransform>();
            stRt.anchorMin = new Vector2(0f, 0f); stRt.anchorMax = new Vector2(1f, 0f);
            stRt.anchoredPosition = new Vector2(0f, 28f); stRt.sizeDelta = new Vector2(-112f, 28f);
            var statusTmp = statusGo.GetComponent<TextMeshProUGUI>();
            if (bodyFont != null) statusTmp.font = bodyFont;
            statusTmp.text = ""; statusTmp.fontSize = 15f; statusTmp.color = new Color(0.90f, 0.85f, 0.78f, 0.85f);
            statusTmp.alignment = TextAlignmentOptions.BottomRight; statusTmp.raycastTarget = false;

            // Paneles modales e internos
            GameObject optPanel = UIBuilderUtil.BuildOptionsPanel(canvas.transform, bodyFont, tex.RoundedFrameSprite, audio.UiSelect, btnContainer, out Component optCtrl);
            GameObject credPanel = BuildModalPanel(canvas.transform, "Panel_Credits", "CRÉDITOS",
                "MUUKIA — Capítulo 1: El regreso\nHorror psicológico en primera persona\nDesarrollado en Sonora",
                bodyFont, tex.RoundedFrameSprite, out Button closeCredBtn, out _);
            GameObject newGameModal = BuildModalPanel(canvas.transform, "Modal_NewGameConfirm", "NUEVA PARTIDA",
                "¿Iniciar nueva partida y sobrescribir el progreso guardado?",
                bodyFont, tex.RoundedFrameSprite, out Button confirmNgBtn, out Button cancelNgBtn, "Confirmar", "Cancelar");
            GameObject quitModal = BuildModalPanel(canvas.transform, "Modal_QuitConfirm", "SALIR",
                "¿Deseas salir del juego?",
                bodyFont, tex.RoundedFrameSprite, out Button confirmQBtn, out Button cancelQBtn, "Salir", "Volver");

            // Wire MainMenuController
            BuildReflect.SetStr(ctrl, "firstPlayableSceneName", "PR01_Casa");
            BuildReflect.SetObj(ctrl, "continueButton", btnContinue);
            BuildReflect.SetObj(ctrl, "playButton", btnNewGame);
            BuildReflect.SetObj(ctrl, "optionsButton", btnOptions);
            BuildReflect.SetObj(ctrl, "creditsButton", btnCredits);
            BuildReflect.SetObj(ctrl, "quitButton", btnQuit);
            BuildReflect.SetObj(ctrl, "mainButtonsContainer", btnContainer);
            BuildReflect.SetObj(ctrl, "optionsMenu", optCtrl);
            BuildReflect.SetObj(ctrl, "creditsPanel", credPanel);
            BuildReflect.SetObj(ctrl, "closeCreditsBtn", closeCredBtn);
            BuildReflect.SetObj(ctrl, "textTable", so.TextTableMaster);
            BuildReflect.SetObj(ctrl, "newGameConfirmModal", newGameModal);
            BuildReflect.SetObj(ctrl, "confirmNewGameBtn", confirmNgBtn);
            BuildReflect.SetObj(ctrl, "cancelNewGameBtn", cancelNgBtn);
            BuildReflect.SetObj(ctrl, "quitConfirmModal", quitModal);
            BuildReflect.SetObj(ctrl, "confirmQuitBtn", confirmQBtn);
            BuildReflect.SetObj(ctrl, "cancelQuitBtn", cancelQBtn);
            BuildReflect.SetObj(ctrl, "statusMessageTMP", statusTmp);
            BuildReflect.SetObj(ctrl, "uiAudioSource", uiSrc);
            BuildReflect.SetObj(ctrl, "buttonHoverClip", audio.UiHover);
            BuildReflect.SetObj(ctrl, "buttonClickClip", audio.UiSelect);
            BuildReflect.SetObj(ctrl, "confirmActionClip", audio.CamcorderRecBeep);
        }

        private static GameObject BuildModalPanel(
            Transform root, string name, string title, string body,
            TMP_FontAsset font, Sprite sprite,
            out Button primaryBtn, out Button secondaryBtn,
            string primaryLabel = "Cerrar", string secondaryLabel = null)
        {
            var p = new GameObject(name, typeof(RectTransform), typeof(Image));
            p.transform.SetParent(root, false);
            var rt = p.GetComponent<RectTransform>(); rt.sizeDelta = new Vector2(500f, 250f);
            p.GetComponent<Image>().color = new Color(0.04f, 0.04f, 0.04f, 0.94f);

            var tGo = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(p.transform, false);
            tGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 80f);
            tGo.GetComponent<RectTransform>().sizeDelta = new Vector2(440f, 36f);
            var t = tGo.GetComponent<TextMeshProUGUI>(); if (font != null) t.font = font;
            t.text = title; t.fontSize = 22f; t.color = new Color(0.92f, 0.88f, 0.82f); t.alignment = TextAlignmentOptions.Center;

            var bGo = new GameObject("Body", typeof(RectTransform), typeof(TextMeshProUGUI));
            bGo.transform.SetParent(p.transform, false);
            bGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 8f);
            bGo.GetComponent<RectTransform>().sizeDelta = new Vector2(440f, 96f);
            var b = bGo.GetComponent<TextMeshProUGUI>(); if (font != null) b.font = font;
            b.text = body; b.fontSize = 16f; b.color = new Color(0.76f, 0.73f, 0.68f); b.alignment = TextAlignmentOptions.Center;

            if (string.IsNullOrEmpty(secondaryLabel))
            {
                primaryBtn = UIBuilderUtil.CreateMenuButton(p.transform, "Btn_Close", primaryLabel, font, sprite, 19f, new Vector2(180f, 38f), TextAlignmentOptions.Center);
                primaryBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -82f);
                secondaryBtn = null;
            }
            else
            {
                primaryBtn = UIBuilderUtil.CreateMenuButton(p.transform, "Btn_Yes", primaryLabel, font, sprite, 19f, new Vector2(170f, 38f), TextAlignmentOptions.Center);
                primaryBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(-105f, -82f);
                secondaryBtn = UIBuilderUtil.CreateMenuButton(p.transform, "Btn_No", secondaryLabel, font, sprite, 19f, new Vector2(170f, 38f), TextAlignmentOptions.Center);
                secondaryBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(105f, -82f);
            }

            p.SetActive(false);
            return p;
        }

        private static GameObject Spawn(GameObject prefab, Vector3 pos, Quaternion rot, Transform parent)
        {
            if (prefab == null) return new GameObject("MissingPrefab");
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.transform.SetParent(parent, false);
            inst.transform.SetPositionAndRotation(pos, rot);
            return inst;
        }

        private static void BuildMenuExterior(MaterialFactory.MaterialLibrary mats, PrefabFactory_Props.PropsPrefabLibrary props)
        {
            Transform ext = new GameObject("Menu_Exterior_Sonora").transform;

            // Suelo desértico continuo, plancha de patio y alero exterior de ventana
            SpawnBox("Exterior_DesertGround", new Vector3(45f, -0.05f, 74.2f), new Vector3(180f, 0.10f, 140f), mats.PatioDirt, ext, castShadows: false);
            SpawnBox("Exterior_PatioApron", new Vector3(3.1f, 0.01f, 5.38f), new Vector3(6.4f, 0.02f, 2.45f), mats.ConcretePatio, ext, castShadows: false);
            SpawnBox("Exterior_RoofEave", new Vector3(3.1f, 2.66f, 4.22f), new Vector3(5.6f, 0.10f, 0.22f), mats.WoodDark, ext, castShadows: false);

            // Lomerío y cerros de Sonora al fondo
            Spawn(props.SonoraHorizon, new Vector3(48f, 0f, 16f), Quaternion.identity, ext);

            // Barda baja de block a la izquierda + cerca rural de madera/alambre a la derecha (Z = 12.0)
            SpawnBox("PatioWall_LowBlock", new Vector3(5.3f, 0.58f, 12.0f), new Vector3(4.4f, 1.16f, 0.24f), mats.ConcreteBlock, ext);
            SpawnBox("PatioWall_Coping", new Vector3(5.3f, 1.18f, 12.0f), new Vector3(4.48f, 0.06f, 0.28f), mats.ConcretePatio, ext);
            SpawnBox("PatioWall_PillarL", new Vector3(3.2f, 0.69f, 12.0f), new Vector3(0.30f, 1.38f, 0.30f), mats.ConcreteBlock, ext);
            SpawnBox("PatioWall_PillarR", new Vector3(7.5f, 0.69f, 12.0f), new Vector3(0.30f, 1.38f, 0.30f), mats.ConcreteBlock, ext);

            float[] postXs = { 8.9f, 10.4f, 11.9f, 13.4f };
            for (int i = 0; i < postXs.Length; i++)
                SpawnBox("FencePost_" + i, new Vector3(postXs[i], 0.66f, 12.0f), new Vector3(0.11f, 1.32f, 0.11f), mats.WoodDark, ext);
            float[] railYs = { 0.38f, 0.76f, 1.14f };
            for (int i = 0; i < railYs.Length; i++)
                SpawnBox("FenceRail_" + i, new Vector3(10.5f, railYs[i], 12.0f), new Vector3(6.1f, 0.032f, 0.032f), mats.MetalRustCorrugated, ext);

            // Vegetación sonorense (patio y desierto en capas de profundidad)
            Spawn(props.Agave, new Vector3(6.3f, 0f, 10.6f), Quaternion.identity, ext);
            Spawn(props.Mesquite, new Vector3(8.95f, 0f, 10.8f), Quaternion.Euler(0f, -35f, 0f), ext);
            Spawn(props.Mesquite, new Vector3(26.0f, 0f, 36.0f), Quaternion.Euler(0f, 42f, 0f), ext);
            Spawn(props.Saguaro, new Vector3(10.1f, 0f, 17.5f), Quaternion.Euler(0f, 25f, 0f), ext);
            Spawn(props.Saguaro, new Vector3(20.2f, 0f, 28.5f), Quaternion.Euler(0f, -60f, 0f), ext).transform.localScale = Vector3.one * 0.92f;
            Spawn(props.Saguaro, new Vector3(6.5f, 0f, 22.0f), Quaternion.Euler(0f, 110f, 0f), ext).transform.localScale = Vector3.one * 0.85f;

            Vector3[] bushPts = {
                new Vector3(7.9f, 0f, 11.7f), new Vector3(12.8f, 0f, 15.2f),
                new Vector3(16.5f, 0f, 21.0f), new Vector3(9.2f, 0f, 24.5f), new Vector3(18.0f, 0f, 27.0f)
            };
            for (int i = 0; i < bushPts.Length; i++)
                Spawn(props.DesertBush, bushPts[i], Quaternion.Euler(0f, i * 52f, 0f), ext);

            // Postes de luz con cables tensados en catenaria cruzando el horizonte superior
            Vector3 pole0 = new Vector3(2.0f, 0f, 23.2f);
            Vector3 pole1 = new Vector3(12.1f, 0f, 24.5f);
            Vector3 pole2 = new Vector3(23.0f, 0f, 26.0f);
            Quaternion poleRot = Quaternion.Euler(0f, 90f, 0f);
            Spawn(props.UtilityPole, pole0, poleRot, ext);
            Spawn(props.UtilityPole, pole1, poleRot, ext);
            Spawn(props.UtilityPole, pole2, poleRot, ext);
            float[] wireZs = { -0.58f, 0f, 0.58f };
            for (int i = 0; i < wireZs.Length; i++)
            {
                Vector3 off = new Vector3(0f, 5.84f, wireZs[i]);
                AddPowerWire(ext, pole0 + off, pole1 + off, 0.48f, mats.CarRubber);
                AddPowerWire(ext, pole1 + off, pole2 + off, 0.48f, mats.CarRubber);
            }

            // Casa vecina rural lejana con tinaco, antena y foco tenue de porche
            BuildDistantNeighborHouse(ext, new Vector3(24.5f, 0f, 34.5f), mats);
        }

        private static void BuildDistantNeighborHouse(Transform parent, Vector3 pos, MaterialFactory.MaterialLibrary mats)
        {
            var houseRoot = new GameObject("Neighbor_House_Distant").transform;
            houseRoot.SetParent(parent, false);
            houseRoot.SetPositionAndRotation(pos, Quaternion.Euler(0f, -14f, 0f));

            SpawnBox("Body", new Vector3(0f, 1.35f, 0f), new Vector3(5.2f, 2.70f, 4.2f), mats.ConcreteBlock, houseRoot);
            SpawnBox("Parapet", new Vector3(0f, 2.82f, 0f), new Vector3(5.36f, 0.24f, 4.36f), mats.ConcretePatio, houseRoot);
            SpawnBox("PorchAwning", new Vector3(0f, 2.28f, -2.55f), new Vector3(3.4f, 0.08f, 1.0f), mats.MetalRustCorrugated, houseRoot);
            SpawnBox("WindowPane", new Vector3(-0.9f, 1.48f, -2.11f), new Vector3(0.85f, 0.65f, 0.04f), mats.EmissiveBulb, houseRoot, castShadows: false);
            SpawnBox("AntennaMast", new Vector3(1.6f, 3.65f, 0.8f), new Vector3(0.05f, 1.6f, 0.05f), mats.MetalBrushed, houseRoot, castShadows: false);

            var tank = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.DestroyImmediate(tank.GetComponent<Collider>());
            tank.name = "Tinaco";
            tank.transform.SetParent(houseRoot, false);
            tank.transform.localPosition = new Vector3(-1.4f, 3.35f, 0.6f);
            tank.transform.localScale = new Vector3(0.82f, 0.46f, 0.82f);
            tank.GetComponent<Renderer>().sharedMaterial = mats.CarRubber;

            var porchLightGo = new GameObject("Neighbor_PorchLight");
            porchLightGo.transform.SetParent(houseRoot, false);
            porchLightGo.transform.localPosition = new Vector3(0.4f, 2.12f, -2.35f);
            var pl = porchLightGo.AddComponent<Light>();
            pl.type = LightType.Point; pl.range = 3.6f; pl.intensity = 1.2f;
            pl.color = new Color(1.0f, 0.72f, 0.40f);
            pl.shadows = LightShadows.None;
        }

        private static void AddPowerWire(Transform parent, Vector3 a, Vector3 b, float sag, Material mat)
        {
            const int segs = 10;
            for (int i = 0; i < segs; i++)
            {
                float t0 = i / (float)segs;
                float t1 = (i + 1) / (float)segs;
                Vector3 p0 = Vector3.Lerp(a, b, t0) - Vector3.up * (4f * t0 * (1f - t0) * sag);
                Vector3 p1 = Vector3.Lerp(a, b, t1) - Vector3.up * (4f * t1 * (1f - t1) * sag);
                var seg = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Object.DestroyImmediate(seg.GetComponent<Collider>());
                seg.name = "WireSeg_" + i;
                seg.transform.SetParent(parent, false);
                seg.transform.position = (p0 + p1) * 0.5f;
                seg.transform.up = (p1 - p0).normalized;
                seg.transform.localScale = new Vector3(0.015f, Vector3.Distance(p0, p1) * 0.5f + 0.002f, 0.015f);
                var r = seg.GetComponent<Renderer>();
                r.sharedMaterial = mat;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }

        private static void SpawnBox(string name, Vector3 localPos, Vector3 size, Material mat, Transform parent, bool castShadows = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = size;
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            if (!castShadows) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }
}
#endif
