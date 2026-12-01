using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MUUKIA.Chapter1
{
    public enum PrologueObjectiveId
    {
        None = 0,
        House_PrepareExcursion = 1,
        House_GiveMirrorToSofi = 2,
        House_ExitHome = 3,
        Bus_WatchRide = 4,
        Bus_WitnessAccident = 5,
        Wreck_Recover = 6,
        Wreck_FindExit = 7,
        Road_SearchForSofiAndFriends = 8,
        GasStation_FollowTenabaris = 9,
        Danzante_ApproachStatue = 10,
        Completed = 11
    }

    /// <summary>
    /// Sistema minimalista de objetivos para el Prólogo «El Accidente».
    /// Muestra en pantalla únicamente el objetivo actual sin revelar pasos futuros,
    /// manteniendo la inmersión y trazabilidad tipo Outlast.
    /// </summary>
    public class PrologueObjectiveManager : MonoBehaviour
    {
        public static PrologueObjectiveManager Instance { get; private set; }

        [Header("Estado Actual")]
        [SerializeField] private PrologueObjectiveId currentObjective = PrologueObjectiveId.None;
        [SerializeField] private string currentObjectiveText = "";

        [Header("UI (Opcional - se autocrea si falta)")]
        [SerializeField] private CanvasGroup objectiveCanvasGroup;
        [SerializeField] private Text objectiveLabelText;
        [SerializeField] private Text objectiveDetailText;

        [Header("Audio")]
        [SerializeField] private AudioSource uiAudioSource;
        [SerializeField] private AudioClip objectiveUpdatedClip;

        public PrologueObjectiveId CurrentObjective => currentObjective;
        public event Action<PrologueObjectiveId, string> OnObjectiveChanged;

        private Coroutine pulseCoroutine;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            EnsureUI();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void EnsureUI()
        {
            if (objectiveCanvasGroup != null && objectiveDetailText != null) return;

            Canvas targetCanvas = null;
            foreach (Canvas c in FindObjectsByType<Canvas>())
            {
                if (c != null && c.isActiveAndEnabled && c.renderMode == RenderMode.ScreenSpaceOverlay && c.name != "TransitionCanvas")
                {
                    targetCanvas = c;
                    break;
                }
            }

            if (targetCanvas == null)
            {
                GameObject cGo = new GameObject("PrologueObjectiveCanvas");
                targetCanvas = cGo.AddComponent<Canvas>();
                targetCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                targetCanvas.sortingOrder = 110;
                CanvasScaler scaler = cGo.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(640, 480);
            }

            GameObject root = new GameObject("ObjectivePanel");
            root.transform.SetParent(targetCanvas.transform, false);
            RectTransform rt = root.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(18f, -16f);
            rt.sizeDelta = new Vector2(310f, 52f);

            Image bg = root.AddComponent<Image>();
            bg.color = new Color(0.03f, 0.03f, 0.04f, 0.62f);
            bg.raycastTarget = false;

            objectiveCanvasGroup = root.AddComponent<CanvasGroup>();
            objectiveCanvasGroup.alpha = 0f;
            objectiveCanvasGroup.blocksRaycasts = false;
            objectiveCanvasGroup.interactable = false;

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            GameObject lblGo = new GameObject("ObjectiveHeader");
            lblGo.transform.SetParent(root.transform, false);
            RectTransform lrt = lblGo.AddComponent<RectTransform>();
            lrt.anchorMin = new Vector2(0f, 0.55f);
            lrt.anchorMax = new Vector2(1f, 0.95f);
            lrt.offsetMin = new Vector2(10f, 0f);
            lrt.offsetMax = new Vector2(-8f, 0f);
            objectiveLabelText = lblGo.AddComponent<Text>();
            objectiveLabelText.font = font;
            objectiveLabelText.fontSize = 10;
            objectiveLabelText.color = new Color(0.92f, 0.65f, 0.25f, 0.95f);
            objectiveLabelText.text = "OBJETIVO";
            objectiveLabelText.raycastTarget = false;

            GameObject detGo = new GameObject("ObjectiveText");
            detGo.transform.SetParent(root.transform, false);
            RectTransform drt = detGo.AddComponent<RectTransform>();
            drt.anchorMin = new Vector2(0f, 0.05f);
            drt.anchorMax = new Vector2(1f, 0.58f);
            drt.offsetMin = new Vector2(10f, 2f);
            drt.offsetMax = new Vector2(-8f, 0f);
            objectiveDetailText = detGo.AddComponent<Text>();
            objectiveDetailText.font = font;
            objectiveDetailText.fontSize = 13;
            objectiveDetailText.color = new Color(0.95f, 0.94f, 0.90f, 0.98f);
            objectiveDetailText.text = "";
            objectiveDetailText.raycastTarget = false;
        }

        public void SetObjective(PrologueObjectiveId id, string description, string header = "OBJETIVO ACTUAL")
        {
            if (id == currentObjective && currentObjectiveText == description) return;

            EnsureUI();
            currentObjective = id;
            currentObjectiveText = description;

            if (objectiveLabelText != null) objectiveLabelText.text = header;
            if (objectiveDetailText != null) objectiveDetailText.text = description;

            if (uiAudioSource != null && objectiveUpdatedClip != null)
            {
                uiAudioSource.PlayOneShot(objectiveUpdatedClip, 0.35f);
            }

            if (pulseCoroutine != null) StopCoroutine(pulseCoroutine);
            pulseCoroutine = StartCoroutine(ShowObjectiveRoutine(id != PrologueObjectiveId.Completed && id != PrologueObjectiveId.None));

            OnObjectiveChanged?.Invoke(id, description);
        }

        public void HideObjective()
        {
            if (pulseCoroutine != null) StopCoroutine(pulseCoroutine);
            if (objectiveCanvasGroup != null) objectiveCanvasGroup.alpha = 0f;
        }

        private IEnumerator ShowObjectiveRoutine(bool visible)
        {
            if (objectiveCanvasGroup == null) yield break;

            float targetAlpha = visible ? 1f : 0f;
            float duration = 0.45f;
            float startAlpha = objectiveCanvasGroup.alpha;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                objectiveCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
                yield return null;
            }

            objectiveCanvasGroup.alpha = targetAlpha;
        }
    }
}
