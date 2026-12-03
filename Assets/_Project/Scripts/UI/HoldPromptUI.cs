using UnityEngine;
using UnityEngine.UI;

namespace MUUKIA
{
    /// <summary>
    /// Barra de progreso mínima en HUD para interacciones sostenidas (HoldInteractionController).
    /// </summary>
    public sealed class HoldPromptUI : MonoBehaviour
    {
        [SerializeField] private HoldInteractionController controller;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Image fillBarImage;

        private void OnEnable()
        {
            Bind();
        }

        private void OnDisable()
        {
            Unbind();
        }

        public void Configure(HoldInteractionController holdCtrl, CanvasGroup group, Image fill)
        {
            Unbind();
            controller = holdCtrl;
            canvasGroup = group;
            fillBarImage = fill;
            Bind();
            HideImmediate();
        }

        private void Bind()
        {
            if (controller == null) controller = FindAnyObjectByType<HoldInteractionController>();
            if (controller == null) return;
            controller.OnHoldProgress += HandleHoldProgress;
            controller.OnHoldEnded += HideImmediate;
        }

        private void Unbind()
        {
            if (controller == null) return;
            controller.OnHoldProgress -= HandleHoldProgress;
            controller.OnHoldEnded -= HideImmediate;
        }

        private void HandleHoldProgress(float progress, string _)
        {
            if (canvasGroup != null) canvasGroup.alpha = 1f;
            if (fillBarImage != null) fillBarImage.fillAmount = Mathf.Clamp01(progress);
        }

        private void HideImmediate()
        {
            if (canvasGroup != null) canvasGroup.alpha = 0f;
            if (fillBarImage != null) fillBarImage.fillAmount = 0f;
        }
    }
}
