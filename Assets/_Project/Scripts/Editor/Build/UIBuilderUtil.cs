#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Utilidades compartidas de construcción UI para MainMenu y CH01_Casa (Menú de Opciones unificado,
    /// fuentes TMP, botones con contorno redondeado animado y EventSystem del New Input System).
    /// </summary>
    public static class UIBuilderUtil
    {
        public const string TitleFontPath = "Assets/_Project/Art/Materials/Fonts/CrimsonText-Regular SDF.asset";
        public const string BodyFontPath = "Assets/_Project/Art/Materials/Fonts/RobotoMono-Regular SDF.asset";
        public const string TitleTtfPath = "Assets/ThirdParty/Fonts/CrimsonText/CrimsonText-Regular.ttf";
        public const string BodyTtfPath = "Assets/Fonts/RobotoMono-Regular.ttf";

        public static TMP_FontAsset LoadTitleFont() => EnsureFont(TitleTtfPath, TitleFontPath);

        public static TMP_FontAsset LoadBodyFont() => EnsureFont(BodyTtfPath, BodyFontPath);

        private static TMP_FontAsset EnsureFont(string ttfPath, string sdfPath)
        {
            TMP_FontAsset sdf = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(sdfPath);
            if (sdf != null) return sdf;

            Font ttf = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (ttf != null)
            {
                BuildReflect.EnsureDir(System.IO.Path.GetDirectoryName(sdfPath));
                sdf = TMP_FontAsset.CreateFontAsset(ttf);
                if (sdf != null)
                {
                    AssetDatabase.CreateAsset(sdf, sdfPath);
                    if (sdf.material != null) AssetDatabase.AddObjectToAsset(sdf.material, sdf);
                    if (sdf.atlasTexture != null) AssetDatabase.AddObjectToAsset(sdf.atlasTexture, sdf);
                    EditorUtility.SetDirty(sdf);
                    AssetDatabase.SaveAssets();
                    return sdf;
                }
            }
            return TMP_Settings.defaultFontAsset;
        }

        public static EventSystem EnsureInputSystemEventSystem(InputActionAsset inputActions)
        {
            var esGo = new GameObject("EventSystem");
            var es = esGo.AddComponent<EventSystem>();
            var uiMod = esGo.AddComponent<InputSystemUIInputModule>();
            if (inputActions != null) uiMod.actionsAsset = inputActions;
            return es;
        }

        public static Canvas CreateOverlayCanvas(string name, int sortingOrder)
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var c = go.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = sortingOrder;
            var sc = go.GetComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1280f, 720f);
            sc.matchWidthOrHeight = 0.5f;
            return c;
        }

        public static Button CreateMenuButton(
            Transform parent, string name, string label, TMP_FontAsset font, Sprite outlineSprite,
            float size = 24f, Vector2 sizeDelta = default, TextAlignmentOptions align = TextAlignmentOptions.Left)
        {
            if (sizeDelta == default) sizeDelta = new Vector2(300f, 44f);
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = sizeDelta;

            var hitImg = go.GetComponent<Image>();
            hitImg.color = new Color(0f, 0f, 0f, 0.01f);

            if (outlineSprite != null)
            {
                var outGo = new GameObject("SelectionOutline", typeof(RectTransform), typeof(Image));
                outGo.transform.SetParent(go.transform, false);
                var ort = outGo.GetComponent<RectTransform>();
                ort.anchorMin = Vector2.zero; ort.anchorMax = Vector2.one;
                ort.offsetMin = new Vector2(-10f, -2f); ort.offsetMax = new Vector2(10f, 2f);
                var oImg = outGo.GetComponent<Image>();
                oImg.sprite = outlineSprite;
                oImg.type = Image.Type.Sliced;
                oImg.color = new Color(0.95f, 0.74f, 0.36f, 0f);
                oImg.raycastTarget = false;
            }

            var txtGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            txtGo.transform.SetParent(go.transform, false);
            var trt = txtGo.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(12f, 0f); trt.offsetMax = new Vector2(-12f, 0f);

            var tmp = txtGo.GetComponent<TextMeshProUGUI>();
            tmp.text = label;
            if (font != null) tmp.font = font;
            tmp.fontSize = size;
            tmp.color = new Color(0.84f, 0.80f, 0.74f, 0.92f);
            tmp.alignment = align;
            tmp.raycastTarget = false;

            BuildReflect.AddComp(go, "MUUKIA.MainMenuButtonVisuals");
            return go.GetComponent<Button>();
        }

        public static GameObject BuildOptionsPanel(
            Transform canvasRoot,
            TMP_FontAsset font,
            Sprite roundedSprite,
            AudioClip clickClip,
            GameObject previousPanel,
            out Component optionsCtrl)
        {
            var panel = new GameObject("Panel_Options", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvasRoot, false);
            var rt = panel.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f); rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(660f, 600f);
            panel.GetComponent<Image>().color = new Color(0.05f, 0.05f, 0.05f, 0.92f);

            optionsCtrl = BuildReflect.AddComp(panel, "MUUKIA.OptionsMenuController");
            BuildReflect.SetObj(optionsCtrl, "optionsPanel", panel);
            BuildReflect.SetObj(optionsCtrl, "previousPanel", previousPanel);
            BuildReflect.SetObj(optionsCtrl, "clickClip", clickClip);

            var src = panel.AddComponent<AudioSource>();
            src.playOnAwake = false;
            var ch = BuildReflect.AddComp(panel, "MUUKIA.AudioChannel");
            BuildReflect.SetEnum(ch, "channel", 4); // UI
            BuildReflect.SetObj(optionsCtrl, "uiAudioSource", src);

            AddHeader(panel.transform, "OPCIONES", font, new Vector2(0f, 265f), 26f);

            AddSliderRow(panel.transform, "Volumen Maestro", "Master", font, 218f, 0f, 1f, out Slider sM, out TMP_Text tM);
            AddSliderRow(panel.transform, "Volumen Música", "Music", font, 180f, 0f, 1f, out Slider sMu, out TMP_Text tMu);
            AddSliderRow(panel.transform, "Volumen SFX", "SFX", font, 142f, 0f, 1f, out Slider sSfx, out TMP_Text tSfx);
            AddSliderRow(panel.transform, "Volumen Ambiente", "Ambience", font, 104f, 0f, 1f, out Slider sAmb, out TMP_Text tAmb);
            AddSliderRow(panel.transform, "Volumen Voz", "Voice", font, 66f, 0f, 1f, out Slider sVoi, out TMP_Text tVoi);
            AddSliderRow(panel.transform, "Volumen UI", "UI", font, 28f, 0f, 1f, out Slider sUi, out TMP_Text tUi);
            AddSliderRow(panel.transform, "Brillo", "Brightness", font, -10f, 0f, 1f, out Slider sBr, out TMP_Text tBr);
            AddSliderRow(panel.transform, "Sensibilidad", "Sensitivity", font, -48f, 0.1f, 5.0f, out Slider sSens, out TMP_Text tSens);
            AddSliderRow(panel.transform, "FOV", "FOV", font, -86f, 50f, 90f, out Slider sFov, out TMP_Text tFov);

            Toggle invY = AddToggleRow(panel.transform, "Invertir Eje Y", font, new Vector2(-140f, -124f));
            Toggle subs = AddToggleRow(panel.transform, "Subtítulos", font, new Vector2(130f, -124f));
            Toggle autoFocus = AddToggleRow(panel.transform, "Enfoque en diálogos", font, new Vector2(-140f, -152f));
            Toggle redMotion = AddToggleRow(panel.transform, "Movimiento reducido", font, new Vector2(130f, -152f));
            Toggle redCamFx = AddToggleRow(panel.transform, "Reducir efectos cámara", font, new Vector2(-140f, -180f));

            Button langBtn = CreateMenuButton(panel.transform, "Btn_Language", "Idioma: ESPAÑOL", font, roundedSprite, 17f, new Vector2(230f, 34f), TextAlignmentOptions.Center);
            langBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(130f, -180f);

            Button defBtn = CreateMenuButton(panel.transform, "Btn_Defaults", "Restablecer", font, roundedSprite, 18f, new Vector2(170f, 38f), TextAlignmentOptions.Center);
            defBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(-190f, -258f);
            Button appBtn = CreateMenuButton(panel.transform, "Btn_Apply", "Aplicar", font, roundedSprite, 18f, new Vector2(160f, 38f), TextAlignmentOptions.Center);
            appBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -258f);
            Button backBtn = CreateMenuButton(panel.transform, "Btn_Back", "Volver", font, roundedSprite, 18f, new Vector2(160f, 38f), TextAlignmentOptions.Center);
            backBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(190f, -258f);

            BuildReflect.SetObj(optionsCtrl, "masterVolumeSlider", sM); BuildReflect.SetObj(optionsCtrl, "masterVolumeTMP", tM);
            BuildReflect.SetObj(optionsCtrl, "musicVolumeSlider", sMu); BuildReflect.SetObj(optionsCtrl, "musicVolumeTMP", tMu);
            BuildReflect.SetObj(optionsCtrl, "sfxVolumeSlider", sSfx); BuildReflect.SetObj(optionsCtrl, "sfxVolumeTMP", tSfx);
            BuildReflect.SetObj(optionsCtrl, "ambienceVolumeSlider", sAmb); BuildReflect.SetObj(optionsCtrl, "ambienceVolumeTMP", tAmb);
            BuildReflect.SetObj(optionsCtrl, "voiceVolumeSlider", sVoi); BuildReflect.SetObj(optionsCtrl, "voiceVolumeTMP", tVoi);
            BuildReflect.SetObj(optionsCtrl, "uiVolumeSlider", sUi); BuildReflect.SetObj(optionsCtrl, "uiVolumeTMP", tUi);
            BuildReflect.SetObj(optionsCtrl, "brightnessSlider", sBr); BuildReflect.SetObj(optionsCtrl, "brightnessTMP", tBr);
            BuildReflect.SetObj(optionsCtrl, "mouseSensitivitySlider", sSens); BuildReflect.SetObj(optionsCtrl, "mouseSensitivityTMP", tSens);
            BuildReflect.SetObj(optionsCtrl, "fovSlider", sFov); BuildReflect.SetObj(optionsCtrl, "fovTMP", tFov);
            BuildReflect.SetObj(optionsCtrl, "invertYToggle", invY);
            BuildReflect.SetObj(optionsCtrl, "subtitlesToggle", subs);
            BuildReflect.SetObj(optionsCtrl, "autoFocusDialogueToggle", autoFocus);
            BuildReflect.SetObj(optionsCtrl, "reducedMotionToggle", redMotion);
            BuildReflect.SetObj(optionsCtrl, "reduceCameraEffectsToggle", redCamFx);
            BuildReflect.SetObj(optionsCtrl, "languageButton", langBtn);
            BuildReflect.SetObj(optionsCtrl, "languageValueTMP", langBtn.GetComponentInChildren<TMP_Text>());
            BuildReflect.SetObj(optionsCtrl, "restoreDefaultsButton", defBtn);
            BuildReflect.SetObj(optionsCtrl, "applyButton", appBtn);
            BuildReflect.SetObj(optionsCtrl, "backButton", backBtn);

            panel.SetActive(false);
            return panel;
        }

        private static void AddHeader(Transform p, string txt, TMP_FontAsset font, Vector2 pos, float size)
        {
            var g = new GameObject("Header", typeof(RectTransform), typeof(TextMeshProUGUI));
            g.transform.SetParent(p, false);
            g.GetComponent<RectTransform>().anchoredPosition = pos;
            g.GetComponent<RectTransform>().sizeDelta = new Vector2(560f, 36f);
            var t = g.GetComponent<TextMeshProUGUI>();
            if (font != null) t.font = font;
            t.text = txt; t.fontSize = size; t.color = new Color(0.90f, 0.86f, 0.80f);
            t.alignment = TextAlignmentOptions.Center; t.raycastTarget = false;
        }

        private static void AddSliderRow(Transform p, string label, string id, TMP_FontAsset font, float y, float min, float max, out Slider slider, out TMP_Text valText)
        {
            var row = new GameObject("Row_" + id, typeof(RectTransform));
            row.transform.SetParent(p, false);
            var rrt = row.GetComponent<RectTransform>();
            rrt.anchoredPosition = new Vector2(0f, y); rrt.sizeDelta = new Vector2(580f, 30f);

            var lGo = new GameObject("Lbl", typeof(RectTransform), typeof(TextMeshProUGUI));
            lGo.transform.SetParent(row.transform, false);
            var lrt = lGo.GetComponent<RectTransform>(); lrt.anchoredPosition = new Vector2(-175f, 0f); lrt.sizeDelta = new Vector2(210f, 28f);
            var lt = lGo.GetComponent<TextMeshProUGUI>(); if (font != null) lt.font = font;
            lt.text = label; lt.fontSize = 16f; lt.color = new Color(0.82f, 0.79f, 0.73f); lt.alignment = TextAlignmentOptions.Left; lt.raycastTarget = false;

            var sGo = DefaultControls.CreateSlider(new DefaultControls.Resources());
            sGo.name = "Slider_" + id;
            sGo.transform.SetParent(row.transform, false);
            var srt = sGo.GetComponent<RectTransform>(); srt.anchoredPosition = new Vector2(55f, 0f); srt.sizeDelta = new Vector2(210f, 20f);
            slider = sGo.GetComponent<Slider>(); slider.minValue = min; slider.maxValue = max;

            var vGo = new GameObject("Val", typeof(RectTransform), typeof(TextMeshProUGUI));
            vGo.transform.SetParent(row.transform, false);
            var vrt = vGo.GetComponent<RectTransform>(); vrt.anchoredPosition = new Vector2(230f, 0f); vrt.sizeDelta = new Vector2(80f, 28f);
            valText = vGo.GetComponent<TextMeshProUGUI>(); if (font != null) valText.font = font;
            valText.text = "100%"; valText.fontSize = 15f; valText.color = new Color(0.92f, 0.74f, 0.38f); valText.alignment = TextAlignmentOptions.Right; valText.raycastTarget = false;
        }

        private static Toggle AddToggleRow(Transform p, string label, TMP_FontAsset font, Vector2 pos)
        {
            var go = DefaultControls.CreateToggle(new DefaultControls.Resources());
            go.name = "Toggle_" + label;
            go.transform.SetParent(p, false);
            var rt = go.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(220f, 28f);
            var oldTxt = go.GetComponentInChildren<Text>();
            if (oldTxt != null) Object.DestroyImmediate(oldTxt.gameObject);
            var tGo = new GameObject("TMP", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(go.transform, false);
            var trt = tGo.GetComponent<RectTransform>(); trt.anchoredPosition = new Vector2(18f, 0f); trt.sizeDelta = new Vector2(180f, 26f);
            var tmp = tGo.GetComponent<TextMeshProUGUI>(); if (font != null) tmp.font = font;
            tmp.text = label; tmp.fontSize = 16f; tmp.color = new Color(0.84f, 0.80f, 0.74f); tmp.alignment = TextAlignmentOptions.Left; tmp.raycastTarget = false;
            return go.GetComponent<Toggle>();
        }
    }
}
#endif
