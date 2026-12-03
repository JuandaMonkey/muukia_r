#if UNITY_EDITOR
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye el HUD (objetivos, subtítulos, menú pausa, fade), el Volume URP del Prólogo
    /// y enlaza PrologueEffectsController y AudioSources con AudioChannel.
    /// </summary>
    public static class PrologueHudBuilder
    {
        public const string VolumeProfilePath = "Assets/_Project/Settings/Rendering/VP_Prologue_Default.asset";

        public static CanvasGroup BuildHUD(PrologueAudioFactory.PrologueAudioLibrary audio)
        {
            TMP_FontAsset font = UIBuilderUtil.LoadBodyFont();
            Canvas hudCanvas = UIBuilderUtil.CreateOverlayCanvas("Canvas_HUD", 20);
            BuildReflect.AddComp(hudCanvas.gameObject, "PlayerHUD");

            // Panel Objetivo (superior izquierdo)
            var objGo = new GameObject("Panel_Objective", typeof(RectTransform), typeof(CanvasGroup));
            objGo.transform.SetParent(hudCanvas.transform, false);
            var ort = objGo.GetComponent<RectTransform>();
            ort.anchorMin = new Vector2(0f, 1f); ort.anchorMax = new Vector2(0f, 1f);
            ort.pivot = new Vector2(0f, 1f); ort.anchoredPosition = new Vector2(36f, -32f); ort.sizeDelta = new Vector2(400f, 76f);
            var objHud = BuildReflect.AddComp(objGo, "MUUKIA.ObjectiveHUD");
            var objHead = AddTmp(objGo.transform, "Header", font, "OBJETIVO", 12f, new Color(0.75f, 0.70f, 0.62f, 0.85f), new Vector2(0f, 20f), new Vector2(380f, 20f), TextAlignmentOptions.Left);
            var objDesc = AddTmp(objGo.transform, "Desc", font, "", 18f, new Color(0.92f, 0.89f, 0.84f), new Vector2(0f, -8f), new Vector2(380f, 38f), TextAlignmentOptions.Left);
            BuildReflect.SetObj(objHud, "canvasGroup", objGo.GetComponent<CanvasGroup>());
            BuildReflect.SetObj(objHud, "headerText", objHead);
            BuildReflect.SetObj(objHud, "descriptionText", objDesc);

            // Caja de Subtítulos + DialogueManager
            var dlgGo = new GameObject("Panel_Subtitles", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            dlgGo.transform.SetParent(hudCanvas.transform, false);
            var drt = dlgGo.GetComponent<RectTransform>();
            drt.anchorMin = new Vector2(0.15f, 0f); drt.anchorMax = new Vector2(0.85f, 0f);
            drt.pivot = new Vector2(0.5f, 0f); drt.anchoredPosition = new Vector2(0f, 22f); drt.sizeDelta = new Vector2(0f, 92f);
            dlgGo.GetComponent<Image>().color = new Color(0.02f, 0.02f, 0.02f, 0.68f);
            dlgGo.GetComponent<Image>().raycastTarget = false;

            var spkTmp = AddTmp(dlgGo.transform, "Txt_Speaker", font, "", 13f, new Color(0.76f, 0.72f, 0.64f), new Vector2(0f, 26f), new Vector2(720f, 24f), TextAlignmentOptions.Center);
            var txtTmp = AddTmp(dlgGo.transform, "Txt_Content", font, "", 20f, new Color(0.95f, 0.93f, 0.88f), new Vector2(0f, -10f), new Vector2(760f, 54f), TextAlignmentOptions.Center);

            var dmg = BuildReflect.AddComp(dlgGo, "MUUKIA.DialogueManager");
            var dlgSrc = AddAudioSource(dlgGo, 3, null, false, false, 0.85f, 0f);
            BuildReflect.SetObj(dmg, "dialogueCanvasGroup", dlgGo.GetComponent<CanvasGroup>());
            BuildReflect.SetObj(dmg, "speakerTextTMP", spkTmp);
            BuildReflect.SetObj(dmg, "contentTextTMP", txtTmp);
            BuildReflect.SetObj(dmg, "dialogueAudioSource", dlgSrc);
            if (audio != null && audio.TypewriterBlip != null) BuildReflect.SetObj(dmg, "defaultTypewriterBlip", audio.TypewriterBlip);

            // Fade Overlay
            var fadeGo = new GameObject("Panel_FadeOverlay", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            fadeGo.transform.SetParent(hudCanvas.transform, false);
            var frt = fadeGo.GetComponent<RectTransform>();
            frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one; frt.sizeDelta = Vector2.zero;
            fadeGo.GetComponent<Image>().color = Color.black;
            fadeGo.GetComponent<Image>().raycastTarget = false;
            var fadeGroup = fadeGo.GetComponent<CanvasGroup>();
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;

            // Menú de Pausa
            BuildPausePanel(hudCanvas.transform, font);
            BuildDocumentViewer(hudCanvas, font);
            return fadeGroup;
        }

        private static void BuildDocumentViewer(Canvas canvas, TMP_FontAsset font)
        {
            var root = new GameObject("Panel_DocumentViewer", typeof(RectTransform), typeof(Image));
            root.transform.SetParent(canvas.transform, false);
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.sizeDelta = Vector2.zero;
            root.GetComponent<Image>().color = new Color(0.015f, 0.014f, 0.013f, 0.94f);

            var paper = new GameObject("Paper", typeof(RectTransform), typeof(Image));
            paper.transform.SetParent(root.transform, false);
            RectTransform paperRect = paper.GetComponent<RectTransform>();
            paperRect.anchorMin = paperRect.anchorMax = new Vector2(0.5f, 0.5f);
            paperRect.sizeDelta = new Vector2(900f, 560f);
            paper.GetComponent<Image>().color = new Color(0.10f, 0.09f, 0.08f, 0.98f);

            TMP_Text title = AddTmp(paper.transform, "Title", font, "", 28f,
                new Color(0.91f, 0.86f, 0.74f), new Vector2(0f, 220f), new Vector2(780f, 54f), TextAlignmentOptions.Center);
            TMP_Text location = AddTmp(paper.transform, "Location", font, "", 15f,
                new Color(0.68f, 0.64f, 0.57f), new Vector2(0f, 176f), new Vector2(780f, 30f), TextAlignmentOptions.Center);
            TMP_Text content = AddTmp(paper.transform, "Content", font, "", 21f,
                new Color(0.88f, 0.85f, 0.79f), new Vector2(0f, -8f), new Vector2(760f, 300f), TextAlignmentOptions.TopLeft);
            content.textWrappingMode = TextWrappingModes.Normal;

            var close = UIBuilderUtil.CreateMenuButton(paper.transform, "Btn_CloseDocument", "Cerrar  [E / ESC]", font,
                null, 18f, new Vector2(260f, 44f), TextAlignmentOptions.Center);
            close.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -224f);

            Component viewer = BuildReflect.AddComp(canvas.gameObject, "MUUKIA.DocumentViewerUI");
            BuildReflect.SetObj(viewer, "viewerRootPanel", root);
            BuildReflect.SetObj(viewer, "titleTextTMP", title);
            BuildReflect.SetObj(viewer, "dateTextTMP", location);
            BuildReflect.SetObj(viewer, "contentTextTMP", content);
            BuildReflect.SetObj(viewer, "closeButton", close);
            root.SetActive(false);
        }

        public static PrologueEffectsController BuildEffects(Camera cam, CanvasGroup fadeOverlay)
        {
            BuildReflect.EnsureDir(Path.GetDirectoryName(VolumeProfilePath).Replace('\\', '/'));
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumeProfilePath);
            if (profile != null && profile.components.Exists(c => c == null))
            {
                AssetDatabase.DeleteAsset(VolumeProfilePath);
                profile = null;
            }
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, VolumeProfilePath);
            }

            var vig = EnsureVolumeOverride<Vignette>(profile, true);
            vig.active = true; vig.intensity.Override(0.22f); vig.smoothness.Override(0.40f);
            var dof = EnsureVolumeOverride<DepthOfField>(profile, false);
            dof.mode.Override(DepthOfFieldMode.Gaussian); dof.active = false;
            var grain = EnsureVolumeOverride<FilmGrain>(profile, true);
            grain.active = true; grain.type.Override(FilmGrainLookup.Medium1); grain.intensity.Override(0.18f);
            var chrom = EnsureVolumeOverride<ChromaticAberration>(profile, true);
            chrom.active = true; chrom.intensity.Override(0.04f);

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();

            var volGo = new GameObject("GlobalVolume_Prologue");
            var vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.priority = 10f;
            vol.sharedProfile = profile;

            var fx = volGo.AddComponent<PrologueEffectsController>();
            fx.Configure(vol, cam, fadeOverlay);
            return fx;
        }

        private static T EnsureVolumeOverride<T>(VolumeProfile profile, bool overrides) where T : VolumeComponent
        {
            if (!profile.TryGet(out T comp) || comp == null)
            {
                comp = profile.Add<T>(overrides);
            }
            if (!AssetDatabase.Contains(comp))
            {
                AssetDatabase.AddObjectToAsset(comp, profile);
            }
            return comp;
        }

        public static AudioSource AddAudioSource(GameObject go, int audioChannelIndex, AudioClip clip, bool loop, bool playOnAwake, float volume, float spatialBlend)
        {
            AudioSource src = go.AddComponent<AudioSource>();
            src.clip = clip;
            src.loop = loop;
            src.playOnAwake = playOnAwake && clip != null;
            src.volume = volume;
            src.spatialBlend = spatialBlend;
            src.maxDistance = 45f;
            var ch = BuildReflect.AddComp(go, "MUUKIA.AudioChannel");
            BuildReflect.SetEnum(ch, "channel", audioChannelIndex);
            return src;
        }

        private static void BuildPausePanel(Transform canvasRoot, TMP_FontAsset font)
        {
            var pauseRoot = new GameObject("Panel_Pause", typeof(RectTransform), typeof(Image));
            pauseRoot.transform.SetParent(canvasRoot, false);
            var prt = pauseRoot.GetComponent<RectTransform>();
            prt.anchorMin = Vector2.zero; prt.anchorMax = Vector2.one; prt.sizeDelta = Vector2.zero;
            pauseRoot.GetComponent<Image>().color = new Color(0.01f, 0.01f, 0.01f, 0.78f);

            var pauseBtns = new GameObject("PauseButtons", typeof(RectTransform));
            pauseBtns.transform.SetParent(pauseRoot.transform, false);
            pauseBtns.GetComponent<RectTransform>().sizeDelta = new Vector2(320f, 240f);

            var bRes = UIBuilderUtil.CreateMenuButton(pauseBtns.transform, "Btn_Resume", "Reanudar", font, null, 22f, new Vector2(280f, 42f), TextAlignmentOptions.Center);
            bRes.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 64f);
            var bOpt = UIBuilderUtil.CreateMenuButton(pauseBtns.transform, "Btn_PauseOptions", "Opciones", font, null, 22f, new Vector2(280f, 42f), TextAlignmentOptions.Center);
            bOpt.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 6f);
            var bMenu = UIBuilderUtil.CreateMenuButton(pauseBtns.transform, "Btn_MainMenu", "Menú principal", font, null, 22f, new Vector2(280f, 42f), TextAlignmentOptions.Center);
            bMenu.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -52f);

            UIBuilderUtil.BuildOptionsPanel(pauseRoot.transform, font, null, null, pauseBtns, out Component pauseOptCtrl);
            var pauseCtrl = BuildReflect.AddComp(canvasRoot.gameObject, "MUUKIA.PauseMenuController");
            BuildReflect.SetObj(pauseCtrl, "pauseRootPanel", pauseRoot);
            BuildReflect.SetObj(pauseCtrl, "pauseButtonsContainer", pauseBtns);
            BuildReflect.SetObj(pauseCtrl, "optionsMenu", pauseOptCtrl);
            BuildReflect.SetObj(pauseCtrl, "resumeButton", bRes);
            BuildReflect.SetObj(pauseCtrl, "optionsButton", bOpt);
            BuildReflect.SetObj(pauseCtrl, "mainMenuButton", bMenu);
            pauseRoot.SetActive(false);
        }

        public static void SetupPrologueLighting(float sunPitch, float sunYaw, float fogDensity, Color fogColor)
        {
            Material skyMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Materials/M_Sky_SonoraMorning.mat");
            if (skyMat != null) RenderSettings.skybox = skyMat;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.56f, 0.54f, 0.50f);
            RenderSettings.ambientEquatorColor = new Color(0.42f, 0.39f, 0.35f);
            RenderSettings.ambientGroundColor = new Color(0.28f, 0.25f, 0.22f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogDensity = fogDensity;

            var sunGo = new GameObject("Sun_Sonora_Prologue");
            sunGo.transform.rotation = Quaternion.Euler(sunPitch, sunYaw, 0f);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.89f, 0.72f);
            sun.intensity = 3.2f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.72f;
            RenderSettings.sun = sun;
        }

        private static TMP_Text AddTmp(Transform p, string name, TMP_FontAsset font, string txt, float sz, Color col, Vector2 pos, Vector2 size, TextAlignmentOptions align)
        {
            var g = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            g.transform.SetParent(p, false);
            g.GetComponent<RectTransform>().anchoredPosition = pos;
            g.GetComponent<RectTransform>().sizeDelta = size;
            var t = g.GetComponent<TextMeshProUGUI>();
            if (font != null) t.font = font;
            t.text = txt; t.fontSize = sz; t.color = col; t.alignment = align; t.raycastTarget = false;
            return t;
        }
    }
}
#endif
