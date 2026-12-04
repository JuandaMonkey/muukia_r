using System.Collections;
using UnityEngine;
using TMPro;

namespace MUUKIA
{
    /// <summary>
    /// Presentación HUD desacoplada para el objetivo activo de ObjectiveSystem.
    /// Usa referencias asignadas en prefab/escena (TMP_Text + CanvasGroup) y claves de texto.
    /// </summary>
    public sealed class ObjectiveHUD : MonoBehaviour
    {
        [Header("Referencias UI")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TMP_Text headerText;
        [SerializeField] private TMP_Text descriptionText;

        [Header("Audio y Transición")]
        [SerializeField] private AudioSource uiAudioSource;
        [SerializeField] private AudioClip objectiveUpdatedClip;
        [Min(0.05f)]
        [SerializeField] private float fadeDuration = 0.35f;
        [SerializeField] private bool autoFadeOut = true;
        [Min(1f)]
        [SerializeField] private float visibleHoldSeconds = 6.5f;

        private Coroutine fadeRoutine;

        private void Awake()
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                canvasGroup.blocksRaycasts = false;
                canvasGroup.interactable = false;
            }
        }

        private void OnEnable()
        {
            ObjectiveSystem system = ObjectiveSystem.EnsureInstance();
            system.OnPrimaryObjectiveChanged += HandlePrimaryObjectiveChanged;

            if (system.TryGetPrimaryObjective(out ObjectiveState activePrimary))
            {
                ApplyObjectiveVisuals(activePrimary, playSound: false);
            }
            else
            {
                FadeTo(0f);
            }
        }

        private void OnDisable()
        {
            if (ObjectiveSystem.Instance != null)
            {
                ObjectiveSystem.Instance.OnPrimaryObjectiveChanged -= HandlePrimaryObjectiveChanged;
            }
        }

        private void HandlePrimaryObjectiveChanged(ObjectiveState primary)
        {
            ApplyObjectiveVisuals(primary, playSound: primary != null);
        }

        public void SetCustomProgressText(string header, string desc)
        {
            if (headerText != null && !string.IsNullOrEmpty(header)) headerText.text = header;
            if (descriptionText != null) descriptionText.text = desc ?? string.Empty;
            FadeTo(1f, holdAndFadeOut: autoFadeOut);
        }

        private void ApplyObjectiveVisuals(ObjectiveState primary, bool playSound)
        {
            if (primary == null)
            {
                FadeTo(0f);
                return;
            }

            if (headerText != null) headerText.text = primary.ResolveHeader();
            if (descriptionText != null)
            {
                string desc = primary.ResolveDescription();
                descriptionText.text = !string.IsNullOrEmpty(desc) ? desc : primary.ResolveTitle();
            }

            if (playSound && uiAudioSource != null && objectiveUpdatedClip != null)
            {
                uiAudioSource.PlayOneShot(objectiveUpdatedClip, 0.35f);
            }

            FadeTo(1f, holdAndFadeOut: autoFadeOut);
        }

        private void FadeTo(float targetAlpha, bool holdAndFadeOut = false)
        {
            if (canvasGroup == null) return;

            if (!gameObject.activeInHierarchy)
            {
                canvasGroup.alpha = targetAlpha;
                return;
            }

            if (fadeRoutine != null) StopCoroutine(fadeRoutine);
            fadeRoutine = StartCoroutine(FadeRoutine(targetAlpha, holdAndFadeOut));
        }

        private IEnumerator FadeRoutine(float targetAlpha, bool holdAndFadeOut)
        {
            float startAlpha = canvasGroup.alpha;
            float elapsed = 0f;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / fadeDuration);
                yield return null;
            }

            canvasGroup.alpha = targetAlpha;

            if (holdAndFadeOut && targetAlpha > 0.5f)
            {
                yield return new WaitForSecondsRealtime(visibleHoldSeconds);

                elapsed = 0f;
                float outDuration = fadeDuration * 1.8f;
                while (elapsed < outDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / outDuration);
                    yield return null;
                }
                canvasGroup.alpha = 0f;
            }

            fadeRoutine = null;
        }
    }
}
