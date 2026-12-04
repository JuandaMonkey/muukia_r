using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MUUKIA
{
    /// <summary>
    /// Corre sobre un host persistente DontDestroyOnLoad para sobrevivir la descarga de PR03_Restos,
    /// muestra en negro puro las tarjetas puente opcionales y "CAPÍTULO 1 — EL REGRESO",
    /// carga CH01_01_Home, posiciona a Gustavo adulto y se autodestruye al revelar la escena.
    /// </summary>
    public sealed class ChapterBridgeSequence : MonoBehaviour
    {
        public static void RunBridgeAndLoadHome(
            MonoBehaviour unusedHost, FlowConfigSO config, TextTableSO table, TMP_FontAsset titleFont)
        {
            var hostGo = new GameObject("[MUUKIA] ChapterBridgeSequence");
            DontDestroyOnLoad(hostGo);
            var runner = hostGo.AddComponent<ChapterBridgeSequence>();
            runner.StartCoroutine(runner.PlayRoutine(config, table, titleFont));
        }

        private IEnumerator PlayRoutine(FlowConfigSO config, TextTableSO table, TMP_FontAsset titleFont)
        {
            CreateBlackBridgeUI(transform, titleFont, out CanvasGroup curtainGroup, out TMP_Text cardText, out CanvasGroup textGroup);

            if (config != null && config.BridgeCardsEnabled)
            {
                float bridgeHold = Mathf.Max(0.8f, config.BridgeCardDuration);
                string[] keys = { "montage.beat3.missing", "montage.beat3.mother", "montage.beat3.grows_guilt" };
                string[] fallbacks =
                {
                    "La desaparición de Sofía y de los demás niños nunca fue esclarecida.",
                    "Con el paso de los años, la madre de Gustavo comienza a presentar problemas psicológicos severos como consecuencia del trauma, el duelo y la incertidumbre que nunca pudo resolver. Su estado deteriora su vida cotidiana y necesita atención psiquiátrica.",
                    "Gustavo crece.\nY con él, la culpa."
                };

                for (int i = 0; i < keys.Length; i++)
                {
                    string resolved = TextLookup.Resolve(keys[i], table, fallbacks[i]);
                    yield return ShowCardRoutine(cardText, textGroup, resolved, 28f, bridgeHold, 0.45f);
                }
            }

            float chapterHold = config != null ? Mathf.Max(0.8f, config.ChapterCardDuration) : 3.0f;
            string chapterLabel = TextLookup.Resolve("montage.beat3.chapter", table, "CAPÍTULO 1 — EL REGRESO");
            yield return ShowCardRoutine(cardText, textGroup, chapterLabel, 40f, chapterHold, 0.50f);

            // Cargar CH01_01_Home directamente manteniendo la cortina negra hasta ubicar a Gustavo adulto
            Time.timeScale = 1f;
            string target = SceneTransitionManager.SCENE_CH01_HOME;
            if (Application.CanStreamedLevelBeLoaded(target))
            {
                AsyncOperation op = SceneManager.LoadSceneAsync(target, LoadSceneMode.Single);
                while (op != null && !op.isDone) yield return null;
            }
            else
            {
                SceneManager.LoadScene(target, LoadSceneMode.Single);
            }

            yield return null;
            Time.timeScale = 1f;

            SpawnPoint spawn = FindAnyObjectByType<SpawnPoint>();
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (spawn != null && player != null)
            {
                spawn.Spawn(player.transform);
            }
            foreach (PlayerLook look in FindObjectsByType<PlayerLook>(FindObjectsInactive.Include))
            {
                look.ReleaseAllLookLocks();
                look.ClearSoftFocusTarget();
            }
            if (GustavoController.Instance != null)
            {
                GustavoController.Instance.LockPlayerForCutscene(false, hideHUD: false);
            }
            SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_HOME, "SpawnPoint_Casa");

            // Revelar suavemente CH01_01_Home y destruir el runner
            yield return FadeGroupRealtime(curtainGroup, 1f, 0f, 0.55f);
            Destroy(gameObject);
        }

        private static IEnumerator ShowCardRoutine(
            TMP_Text tmp, CanvasGroup cg, string message, float fontSize, float totalDuration, float fadeSeconds)
        {
            if (tmp == null || cg == null) yield break;

            tmp.text = message;
            tmp.fontSize = fontSize;
            cg.alpha = 0f;

            float hold = Mathf.Max(0.2f, totalDuration - fadeSeconds * 2f);
            yield return FadeGroupRealtime(cg, 0f, 1f, fadeSeconds);
            yield return new WaitForSecondsRealtime(hold);
            yield return FadeGroupRealtime(cg, 1f, 0f, fadeSeconds);
        }

        private static IEnumerator FadeGroupRealtime(CanvasGroup cg, float from, float to, float duration)
        {
            float e = 0f;
            float dur = Mathf.Max(0.05f, duration);
            while (e < dur && cg != null)
            {
                e += Time.unscaledDeltaTime;
                cg.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(e / dur));
                yield return null;
            }
            if (cg != null) cg.alpha = to;
        }

        private static void CreateBlackBridgeUI(
            Transform parent, TMP_FontAsset titleFont,
            out CanvasGroup curtainGroup, out TMP_Text cardText, out CanvasGroup textGroup)
        {
            var canvasGo = new GameObject("Canvas_ChapterBridge_Black", typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
            canvasGo.transform.SetParent(parent, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1005;

            curtainGroup = canvasGo.GetComponent<CanvasGroup>();
            curtainGroup.alpha = 1f;
            curtainGroup.blocksRaycasts = false;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;

            var bgGo = new GameObject("BlackCurtain", typeof(RectTransform), typeof(Image));
            bgGo.transform.SetParent(canvasGo.transform, false);
            var bgRt = bgGo.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero; bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero; bgRt.offsetMax = Vector2.zero;
            var bgImg = bgGo.GetComponent<Image>();
            bgImg.color = Color.black;
            bgImg.raycastTarget = false;

            var txtGo = new GameObject("BridgeSerifCard", typeof(RectTransform), typeof(CanvasGroup), typeof(TextMeshProUGUI));
            txtGo.transform.SetParent(canvasGo.transform, false);
            var trt = txtGo.GetComponent<RectTransform>();
            trt.anchorMin = new Vector2(0.10f, 0.24f);
            trt.anchorMax = new Vector2(0.90f, 0.76f);
            trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;

            textGroup = txtGo.GetComponent<CanvasGroup>();
            textGroup.alpha = 0f;

            cardText = txtGo.GetComponent<TextMeshProUGUI>();
            cardText.font = titleFont != null ? titleFont : Resources.Load<TMP_FontAsset>("Fonts & Materials/CrimsonText-Regular SDF");
            if (cardText.font == null) cardText.font = TMP_Settings.defaultFontAsset;
            cardText.color = new Color(0.95f, 0.92f, 0.85f, 1f);
            cardText.alignment = TextAlignmentOptions.Center;
            cardText.textWrappingMode = TextWrappingModes.Normal;
            cardText.raycastTarget = false;
        }
    }
}
