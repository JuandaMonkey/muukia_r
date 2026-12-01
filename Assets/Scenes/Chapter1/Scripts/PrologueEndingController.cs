using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MUUKIA.Chapter1
{
    /// <summary>
    /// Pantalla controlada de finalización del Prólogo «El Accidente».
    /// Marca el prólogo como completado, libera el cursor y evita dejar al jugador
    /// bloqueado en una pantalla negra sin opciones para continuar o volver al menú.
    /// </summary>
    public class PrologueEndingController : MonoBehaviour
    {
        [Header("UI de Cierre")]
        [SerializeField] private CanvasGroup endScreenGroup;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Button replayPrologueButton;

        [Header("Escenas")]
        [SerializeField] private string mainMenuSceneName = "MainMenu";
        [SerializeField] private string prologueFirstSceneName = "CH01_Prologo_Casa";

        private bool shown = false;

        private void Awake()
        {
            if (endScreenGroup != null)
            {
                endScreenGroup.alpha = 0f;
                endScreenGroup.interactable = false;
                endScreenGroup.blocksRaycasts = false;
                endScreenGroup.gameObject.SetActive(false);
            }
        }

        public void ShowPrologueCompletion()
        {
            if (shown) return;
            shown = true;

            PlayerPrefs.SetInt("MUUKIA_PrologueCompleted", 1);
            PlayerPrefs.Save();

            if (GustavoController.Instance != null)
            {
                GustavoController.Instance.LockPlayerForCutscene(true, true);
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            EnsureEndUI();
            StartCoroutine(FadeInEndScreen());
        }

        private void EnsureEndUI()
        {
            if (endScreenGroup != null && mainMenuButton != null)
            {
                endScreenGroup.gameObject.SetActive(true);
                WireButton(mainMenuButton, ReturnToMainMenu);
                WireButton(replayPrologueButton, ReplayPrologue);
                return;
            }

            Canvas canvas = null;
            foreach (Canvas c in FindObjectsByType<Canvas>())
            {
                if (c != null && c.isActiveAndEnabled && c.renderMode == RenderMode.ScreenSpaceOverlay && c.name != "TransitionCanvas")
                {
                    canvas = c;
                    break;
                }
            }

            if (canvas == null)
            {
                GameObject cGo = new GameObject("PrologueEndCanvas");
                canvas = cGo.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 500;
                CanvasScaler scaler = cGo.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(640, 480);
                cGo.AddComponent<GraphicRaycaster>();
            }

            GameObject root = new GameObject("PrologueCompletionPanel");
            root.transform.SetParent(canvas.transform, false);
            RectTransform rt = root.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Image bg = root.AddComponent<Image>();
            bg.color = new Color(0.01f, 0.01f, 0.015f, 0.98f);

            endScreenGroup = root.AddComponent<CanvasGroup>();
            endScreenGroup.alpha = 0f;
            endScreenGroup.interactable = true;
            endScreenGroup.blocksRaycasts = true;

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            CreateText(root.transform, font, "FinTitle", new Vector2(0.1f, 0.64f), new Vector2(0.9f, 0.78f),
                "FIN DEL PRÓLOGO", 24, new Color(0.85f, 0.25f, 0.16f));

            CreateText(root.transform, font, "FinSub", new Vector2(0.1f, 0.54f), new Vector2(0.9f, 0.64f),
                "«EL ACCIDENTE»", 16, new Color(0.90f, 0.86f, 0.80f));

            CreateText(root.transform, font, "FinEpilogue", new Vector2(0.15f, 0.38f), new Vector2(0.85f, 0.52f),
                "Años después, el sonido de los tenábaris nunca dejó de resonar en la memoria de Gustavo.\n\nMUUKIA — Continuará...",
                13, new Color(0.70f, 0.68f, 0.65f));

            mainMenuButton = CreateButton(root.transform, font, "Btn_MainMenu", new Vector2(0.28f, 0.20f), new Vector2(0.72f, 0.29f),
                "VOLVER AL MENÚ PRINCIPAL", ReturnToMainMenu);

            replayPrologueButton = CreateButton(root.transform, font, "Btn_Replay", new Vector2(0.28f, 0.09f), new Vector2(0.72f, 0.18f),
                "REPETIR PRÓLOGO", ReplayPrologue);
        }

        private void WireButton(Button btn, UnityEngine.Events.UnityAction action)
        {
            if (btn == null) return;
            Image img = btn.GetComponent<Image>();
            if (img == null)
            {
                img = btn.gameObject.AddComponent<Image>();
                img.color = new Color(0.14f, 0.10f, 0.09f, 0.85f);
            }
            img.raycastTarget = true;
            if (btn.targetGraphic == null) btn.targetGraphic = img;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(action);
        }

        private Text CreateText(Transform parent, Font font, string name, Vector2 min, Vector2 max, string content, int size, Color col)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Text txt = go.AddComponent<Text>();
            txt.font = font;
            txt.fontSize = size;
            txt.color = col;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.text = content;
            txt.raycastTarget = false;
            return txt;
        }

        private Button CreateButton(Transform parent, Font font, string name, Vector2 min, Vector2 max, string label, UnityEngine.Events.UnityAction action)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Image img = go.AddComponent<Image>();
            img.color = new Color(0.12f, 0.08f, 0.07f, 0.9f);
            img.raycastTarget = true;

            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(action);

            CreateText(go.transform, font, "Text", Vector2.zero, Vector2.one, label, 14, new Color(0.95f, 0.90f, 0.82f));
            return btn;
        }

        private IEnumerator FadeInEndScreen()
        {
            if (endScreenGroup == null) yield break;
            endScreenGroup.interactable = true;
            endScreenGroup.blocksRaycasts = true;

            float elapsed = 0f;
            float duration = 1.6f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                endScreenGroup.alpha = Mathf.Clamp01(elapsed / duration);
                yield return null;
            }
            endScreenGroup.alpha = 1f;

            if (mainMenuButton != null) mainMenuButton.Select();
        }

        private void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuSceneName);
        }

        private void ReplayPrologue()
        {
            Time.timeScale = 1f;
            SaveSystem.DeleteSave();
            SceneManager.LoadScene(prologueFirstSceneName);
        }
    }
}
