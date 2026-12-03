using System;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Controlador de interacción sostenida ([E] mantener) que coordina con PlayerInteraction
    /// sin interferir con interacciones instantáneas estándar.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HoldInteractionController : MonoBehaviour
    {
        [SerializeField] private PlayerInteraction playerInteraction;

        private IHoldInteractable activeHoldTarget;
        private float holdElapsed;
        private bool holdCompletedThisPress;

        public bool IsHolding => activeHoldTarget != null;
        public float HoldNormalized => activeHoldTarget != null && activeHoldTarget.HoldDuration > 0.01f
            ? Mathf.Clamp01(holdElapsed / activeHoldTarget.HoldDuration)
            : 0f;

        public event Action<float, string> OnHoldProgress;
        public event Action OnHoldEnded;

        private void Awake()
        {
            if (playerInteraction == null) playerInteraction = GetComponent<PlayerInteraction>();
        }

        private void Update()
        {
            if (Time.timeScale == 0f || playerInteraction == null)
            {
                CancelActiveHold();
                return;
            }

            if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive)
            {
                CancelActiveHold();
                return;
            }

            IHoldInteractable target = playerInteraction.CurrentInteractable as IHoldInteractable;
            if (target == null || !target.CanStartHold(gameObject))
            {
                holdCompletedThisPress = false;
                CancelActiveHold();
                return;
            }

            bool held = MUUKIAInput.IsInteractHeld();
            if (!held)
            {
                holdCompletedThisPress = false;
                CancelActiveHold();
                return;
            }

            if (holdCompletedThisPress) return;

            if (activeHoldTarget != target)
            {
                CancelActiveHold();
                activeHoldTarget = target;
                holdElapsed = 0f;
            }

            float duration = Mathf.Max(0.15f, activeHoldTarget.HoldDuration);
            holdElapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(holdElapsed / duration);
            OnHoldProgress?.Invoke(progress, activeHoldTarget.GetInteractionPrompt());

            if (progress >= 1f)
            {
                IHoldInteractable finished = activeHoldTarget;
                activeHoldTarget = null;
                holdElapsed = 0f;
                holdCompletedThisPress = true;
                OnHoldEnded?.Invoke();
                finished.OnHoldCompleted(gameObject);
            }
        }

        private void CancelActiveHold()
        {
            if (activeHoldTarget == null) return;
            activeHoldTarget.OnHoldCancelled();
            activeHoldTarget = null;
            holdElapsed = 0f;
            OnHoldEnded?.Invoke();
        }
    }
}
