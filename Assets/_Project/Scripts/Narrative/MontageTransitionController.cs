using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MUUKIA
{
    /// <summary>
    /// Biblioteca de transiciones cinematográficas guiada por datos y tarjetas serif finitas (~3 s, no bloqueantes).
    /// Mantiene seguridad fotosensible (sin cambios de luminancia bruscos ni destellos &gt; 3/s).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MontageTransitionController : MonoBehaviour
    {
        [Header("Overlays y Tarjetas")]
        [SerializeField] private CanvasGroup fadeOverlayGroup;
        [SerializeField] private Image fadeOverlayImage;
        [SerializeField] private CanvasGroup wipeStripGroup;
        [SerializeField] private RectTransform wipeStripRect;
        [SerializeField] private CanvasGroup captionGroup;
        [SerializeField] private TMP_Text captionText;
        [SerializeField] private CanvasGroup centerCardGroup;
        [SerializeField] private TMP_Text centerCardText;
        [SerializeField] private CanvasGroup skipPromptGroup;
        [SerializeField] private TMP_Text skipPromptText;

        private static readonly Color BlackColor = new Color(0.01f, 0.01f, 0.012f, 1f);
        private static readonly Color DustColor = new Color(0.64f, 0.53f, 0.39f, 1f);
        private static readonly Color PaperColor = new Color(0.76f, 0.71f, 0.61f, 1f);
        private static readonly Color TapeBarColor = new Color(0.14f, 0.13f, 0.12f, 0.85f);

        public void Configure(
            CanvasGroup fadeGroup, Image fadeImg,
            CanvasGroup wipeGroup, RectTransform wipeRect,
            CanvasGroup capGroup, TMP_Text capTmp,
            CanvasGroup centerGroup, TMP_Text centerTmp,
            CanvasGroup skipGroup, TMP_Text skipTmp)
        {
            fadeOverlayGroup = fadeGroup;
            fadeOverlayImage = fadeImg;
            wipeStripGroup = wipeGroup;
            wipeStripRect = wipeRect;
            captionGroup = capGroup;
            captionText = capTmp;
            centerCardGroup = centerGroup;
            centerCardText = centerTmp;
            skipPromptGroup = skipGroup;
            skipPromptText = skipTmp;
        }

        public void EvaluateAtShotTime(MontageShotData shot, float localTime, float shotDuration, TextTableSO table, bool skipAllowed, float skipHoldNormalized)
        {
            if (shot == null) return;

            EvaluateTransitions(shot, localTime, shotDuration);
            EvaluateCards(shot, localTime, shotDuration, table);
            EvaluateSkipIndicator(skipAllowed, skipHoldNormalized);
        }

        public void SetFullBlack(float alpha)
        {
            if (fadeOverlayImage != null) fadeOverlayImage.color = BlackColor;
            if (fadeOverlayGroup != null) fadeOverlayGroup.alpha = Mathf.Clamp01(alpha);
            if (wipeStripGroup != null) wipeStripGroup.alpha = 0f;
            if (captionGroup != null) captionGroup.alpha = 0f;
            if (centerCardGroup != null) centerCardGroup.alpha = 0f;
        }

        private void EvaluateTransitions(MontageShotData shot, float localTime, float shotDuration)
        {
            float transDur = Mathf.Clamp(shot.transitionDuration, 0.18f, Mathf.Min(2.0f, shotDuration * 0.4f));
            float overlayAlpha = 0f;
            Color overlayTint = BlackColor;
            float wipeAlpha = 0f;
            float wipeAnchorX = 0f;

            if (localTime < transDur)
            {
                float p = Mathf.Clamp01(localTime / transDur); // 0 -> 1 entrando
                ApplyTransitionCurve(shot.entryTransition, 1f - p, p, ref overlayAlpha, ref overlayTint, ref wipeAlpha, ref wipeAnchorX);
            }
            else if (shotDuration - localTime < transDur)
            {
                float p = Mathf.Clamp01((shotDuration - localTime) / transDur); // 1 -> 0 saliendo
                ApplyTransitionCurve(shot.exitTransition, 1f - p, 1f - p, ref overlayAlpha, ref overlayTint, ref wipeAlpha, ref wipeAnchorX);
            }

            if (fadeOverlayImage != null) fadeOverlayImage.color = overlayTint;
            if (fadeOverlayGroup != null) fadeOverlayGroup.alpha = Mathf.Clamp(overlayAlpha, 0f, 1f);
            if (wipeStripGroup != null) wipeStripGroup.alpha = Mathf.Clamp(wipeAlpha, 0f, 0.72f);
            if (wipeStripRect != null) wipeStripRect.anchoredPosition = new Vector2(wipeAnchorX, 0f);
        }

        private static void ApplyTransitionCurve(
            MontageTransitionType type, float strength, float phase,
            ref float alpha, ref Color tint, ref float wipeAlpha, ref float wipeX)
        {
            float smooth = strength * strength * (3f - 2f * strength);
            switch (type)
            {
                case MontageTransitionType.FadeBlack:
                    alpha = Mathf.Max(alpha, smooth);
                    tint = BlackColor;
                    break;
                case MontageTransitionType.CrossFade:
                case MontageTransitionType.MatchCutMirror:
                    alpha = Mathf.Max(alpha, smooth * 0.65f);
                    tint = BlackColor;
                    break;
                case MontageTransitionType.DustLightDissolve:
                    alpha = Mathf.Max(alpha, smooth * 0.75f);
                    tint = DustColor;
                    break;
                case MontageTransitionType.PhotoFillToScene:
                    alpha = Mathf.Max(alpha, smooth * 0.60f);
                    tint = PaperColor;
                    wipeAlpha = smooth * 0.45f;
                    wipeX = Mathf.Lerp(-420f, 420f, phase);
                    break;
                case MontageTransitionType.NewspaperPageTurn:
                    alpha = Mathf.Max(alpha, smooth * 0.42f);
                    tint = PaperColor;
                    wipeAlpha = smooth * 0.55f;
                    wipeX = Mathf.Lerp(540f, -540f, phase);
                    break;
                case MontageTransitionType.TapeGlitchWipe:
                    // Suave y seguro (sin destellos ni saltos > 0.35 lum)
                    alpha = Mathf.Max(alpha, smooth * 0.32f);
                    tint = TapeBarColor;
                    wipeAlpha = smooth * 0.50f;
                    wipeX = Mathf.Sin(phase * Mathf.PI) * 140f;
                    break;
            }
        }

        private void EvaluateCards(MontageShotData shot, float localTime, float shotDuration, TextTableSO table)
        {
            bool hasSecondary = shot.showSecondaryTitleAtEnd && !string.IsNullOrEmpty(shot.secondaryTitleKey) && localTime >= shotDuration * 0.52f;
            string activeKey = hasSecondary ? shot.secondaryTitleKey : shot.captionKey;
            string activeFallback = hasSecondary ? shot.secondaryTitleFallback : shot.fallbackCaption;

            string text = !string.IsNullOrEmpty(activeKey)
                ? TextLookup.Resolve(activeKey, table, activeFallback)
                : activeFallback;

            bool hasText = !string.IsNullOrEmpty(text) && GameSettings.SubtitlesEnabled;
            float cardAlpha = 0f;

            if (hasText)
            {
                if (hasSecondary)
                {
                    float secStart = shotDuration * 0.52f;
                    float secElapsed = Mathf.Max(0f, localTime - secStart);
                    float secDur = Mathf.Max(1.0f, shotDuration - secStart);
                    cardAlpha = ComputeCardEnvelope(secElapsed, secDur);
                }
                else
                {
                    float maxVis = Mathf.Clamp(shot.cardDuration, 1.5f, shotDuration);
                    cardAlpha = ComputeCardEnvelope(localTime, maxVis);
                }
            }

            bool centered = shot.useTitleCardComposition || hasSecondary;
            if (captionGroup != null) captionGroup.alpha = !centered ? cardAlpha : 0f;
            if (captionText != null && !centered) captionText.text = text;
            if (centerCardGroup != null) centerCardGroup.alpha = centered ? cardAlpha : 0f;
            if (centerCardText != null && centered) centerCardText.text = text;
        }

        private static float ComputeCardEnvelope(float elapsed, float total)
        {
            if (elapsed < 0f || elapsed > total) return 0f;
            float fadeIn = Mathf.Clamp01(elapsed / 0.45f);
            float fadeOut = Mathf.Clamp01((total - elapsed) / 0.55f);
            return Mathf.Min(fadeIn, fadeOut);
        }

        private void EvaluateSkipIndicator(bool allowed, float holdNormalized)
        {
            if (skipPromptGroup == null) return;
            skipPromptGroup.alpha = allowed ? (holdNormalized > 0.01f ? 1f : 0.65f) : 0f;
            if (skipPromptText != null && allowed)
            {
                skipPromptText.text = holdNormalized > 0.01f
                    ? $"[E] Saltando... {Mathf.RoundToInt(holdNormalized * 100f)}%"
                    : "[Mantén E] Saltar montaje";
            }
        }
    }
}
