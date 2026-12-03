using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MUUKIA
{
    /// <summary>
    /// Interfaz reutilizable de notificación / mensaje de teléfono para Gustavo.
    /// </summary>
    public sealed class PhoneMessageUI : MonoBehaviour
    {
        public static PhoneMessageUI Instance { get; private set; }

        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TMP_Text senderText;
        [SerializeField] private TMP_Text timestampText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip defaultVibrateClip;

        private Coroutine displayRoutine;
        private Action currentCompletion;

        public bool IsShowing { get; private set; }

        public event Action<PhoneMessageSO> OnMessageShown;
        public event Action OnMessageDismissed;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            if (canvasGroup != null) canvasGroup.alpha = 0f;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void Configure(CanvasGroup group, TMP_Text sender, TMP_Text time, TMP_Text body, AudioSource src = null, AudioClip vibrateClip = null)
        {
            canvasGroup = group;
            senderText = sender;
            timestampText = time;
            bodyText = body;
            audioSource = src;
            defaultVibrateClip = vibrateClip;
            if (canvasGroup != null) canvasGroup.alpha = 0f;
        }

        public void ShowMessage(PhoneMessageSO message, Action onFinished = null)
        {
            if (message == null)
            {
                onFinished?.Invoke();
                return;
            }

            if (displayRoutine != null) StopCoroutine(displayRoutine);
            currentCompletion = onFinished;
            displayRoutine = StartCoroutine(ShowRoutine(message, onFinished));
        }

        public void DismissImmediate()
        {
            if (displayRoutine != null)
            {
                StopCoroutine(displayRoutine);
                displayRoutine = null;
            }
            if (canvasGroup != null) canvasGroup.alpha = 0f;
            if (IsShowing)
            {
                IsShowing = false;
                OnMessageDismissed?.Invoke();
            }
            Action finished = currentCompletion;
            currentCompletion = null;
            finished?.Invoke();
        }

        private IEnumerator ShowRoutine(PhoneMessageSO message, Action onFinished)
        {
            IsShowing = true;
            if (senderText != null) senderText.text = message.ResolveSender();
            if (timestampText != null) timestampText.text = message.TimestampText;
            if (bodyText != null) bodyText.text = message.ResolveBody();

            AudioClip clip = message.VibrateClip != null ? message.VibrateClip : defaultVibrateClip;
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip, 0.75f);
            }

            OnMessageShown?.Invoke(message);
            yield return FadeCanvas(1f, 0.35f);

            float hold = Mathf.Max(2.0f, message.DisplayDuration);
            float elapsed = 0f;
            while (elapsed < hold)
            {
                elapsed += Time.unscaledDeltaTime;
                if (MUUKIAInput.WasCloseOrBackPressedThisFrame() && elapsed > 0.6f) break;
                yield return null;
            }

            yield return FadeCanvas(0f, 0.4f);
            IsShowing = false;
            displayRoutine = null;
            OnMessageDismissed?.Invoke();
            currentCompletion = null;
            onFinished?.Invoke();
        }

        private IEnumerator FadeCanvas(float target, float duration)
        {
            if (canvasGroup == null) yield break;
            float start = canvasGroup.alpha;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                canvasGroup.alpha = Mathf.Lerp(start, target, elapsed / Mathf.Max(0.01f, duration));
                yield return null;
            }
            canvasGroup.alpha = target;
        }
    }
}
