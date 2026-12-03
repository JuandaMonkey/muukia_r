using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;

namespace MUUKIA
{
    [Serializable]
    public sealed class MontageBeatCue
    {
        public string beatId;
        public float triggerTimeSeconds;
        public float holdDurationSeconds = 5f;
        public string textKey;
        public bool requirePlayerAdvance;
        public Transform cameraPose;
        public GameObject activeSetRoot;
    }

    /// <summary>
    /// Orquesta MONTAGE_01 (85 s objetivo, tolerancia hasta 120 s configurable en Timeline sin recompilar).
    /// Mixto: reproducción cinematográfica por PlayableDirector con transiciones jugables entre beats.
    /// No guarda checkpoints intermedios.
    /// </summary>
    public sealed class MontageDirector : MonoBehaviour
    {
        public static MontageDirector Instance { get; private set; }

        [Header("Timeline y Datos")]
        [SerializeField] private PlayableDirector timelineDirector;
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private float minTargetDuration = 80f;
        [SerializeField] private float maxToleratedDuration = 120f;

        [Header("UI y Cámara")]
        [SerializeField] private Camera montageCamera;
        [SerializeField] private CanvasGroup fadeOverlayGroup;
        [SerializeField] private CanvasGroup captionGroup;
        [SerializeField] private TMP_Text captionText;
        [SerializeField] private CanvasGroup promptGroup;
        [SerializeField] private TMP_Text promptText;

        [Header("Audio")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource ambientSource;

        [Header("Beats y Sets")]
        [SerializeField] private MontageBeatCue[] beats = Array.Empty<MontageBeatCue>();

        private int currentBeatIndex = -1;
        private bool waitingPlayerTransition;
        private bool finished;

        public float TimelineDuration => timelineDirector != null && timelineDirector.playableAsset != null
            ? (float)timelineDirector.playableAsset.duration
            : 85f;

        public bool IsFinished => finished;

        public void Configure(
            PlayableDirector director,
            TextTableSO table,
            Camera cam,
            CanvasGroup fadeGroup,
            CanvasGroup capGroup,
            TMP_Text capText,
            CanvasGroup pGroup,
            TMP_Text pText,
            AudioSource music,
            AudioSource ambient,
            MontageBeatCue[] beatList)
        {
            timelineDirector = director;
            textTable = table;
            montageCamera = cam;
            fadeOverlayGroup = fadeGroup;
            captionGroup = capGroup;
            captionText = capText;
            promptGroup = pGroup;
            promptText = pText;
            musicSource = music;
            ambientSource = ambient;
            beats = beatList ?? Array.Empty<MontageBeatCue>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            if (textTable != null) TextLookup.RegisterTable(textTable);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private IEnumerator Start()
        {
            Time.timeScale = 1f;
            if (AudioSettingsService.Instance != null)
            {
                AudioSettingsService.Instance.ApplyVolumes();
                AudioSettingsService.Instance.RouteSceneAudioSources();
            }

            if (fadeOverlayGroup != null) fadeOverlayGroup.alpha = 1f;
            if (captionGroup != null) captionGroup.alpha = 0f;
            if (promptGroup != null) promptGroup.alpha = 0f;

            if (beats.Length > 0) ApplyBeatVisual(0);

            yield return FadeGroup(fadeOverlayGroup, 0f, 1.0f);

            if (timelineDirector != null && timelineDirector.playableAsset != null)
            {
                timelineDirector.Play();
            }

            float duration = Mathf.Clamp(TimelineDuration, minTargetDuration * 0.5f, maxToleratedDuration);
            float elapsed = 0f;
            int nextBeat = 0;

            while (!finished && elapsed < duration)
            {
                if (Time.timeScale > 0f)
                {
                    float currentTime = timelineDirector != null && timelineDirector.state == PlayState.Playing
                        ? (float)timelineDirector.time
                        : elapsed;

                    while (nextBeat < beats.Length && currentTime >= beats[nextBeat].triggerTimeSeconds)
                    {
                        ApplyBeatVisual(nextBeat);
                        if (beats[nextBeat].requirePlayerAdvance)
                        {
                            yield return WaitForPlayableTransition(beats[nextBeat]);
                        }
                        nextBeat++;
                    }

                    if (!waitingPlayerTransition)
                    {
                        elapsed = Mathf.Max(elapsed + Time.deltaTime, currentTime);
                    }
                }
                yield return null;
            }

            if (!finished)
            {
                yield return FinishMontageRoutine();
            }
        }

        public void AdvancePlayableTransition()
        {
            waitingPlayerTransition = false;
        }

        public void CompleteMontageImmediately()
        {
            if (finished) return;
            StopAllCoroutines();
            StartCoroutine(FinishMontageRoutine());
        }

        private void ApplyBeatVisual(int index)
        {
            if (index < 0 || index >= beats.Length || currentBeatIndex == index) return;
            currentBeatIndex = index;
            MontageBeatCue beat = beats[index];

            for (int i = 0; i < beats.Length; i++)
            {
                if (beats[i].activeSetRoot != null)
                {
                    beats[i].activeSetRoot.SetActive(beats[i].activeSetRoot == beat.activeSetRoot);
                }
            }

            if (montageCamera != null && beat.cameraPose != null)
            {
                montageCamera.transform.SetPositionAndRotation(beat.cameraPose.position, beat.cameraPose.rotation);
            }

            if (captionText != null && captionGroup != null)
            {
                string resolved = !string.IsNullOrEmpty(beat.textKey) ? TextLookup.Resolve(beat.textKey, textTable) : string.Empty;
                captionText.text = resolved;
                captionGroup.alpha = string.IsNullOrEmpty(resolved) ? 0f : 1f;
            }
        }

        private IEnumerator WaitForPlayableTransition(MontageBeatCue beat)
        {
            waitingPlayerTransition = true;
            if (timelineDirector != null && timelineDirector.state == PlayState.Playing)
            {
                timelineDirector.Pause();
            }

            if (promptText != null)
            {
                promptText.text = TextLookup.Resolve("montage.prompt.continue", textTable, "[E] Continuar");
            }
            if (promptGroup != null) promptGroup.alpha = 1f;

            float autoSafetyTimer = 8f;
            while (waitingPlayerTransition && autoSafetyTimer > 0f)
            {
                if (MUUKIAInput.WasInteractPressedThisFrame() || MUUKIAInput.WasPrimaryMousePressedThisFrame())
                {
                    waitingPlayerTransition = false;
                    break;
                }
                autoSafetyTimer -= Time.deltaTime;
                yield return null;
            }

            waitingPlayerTransition = false;
            if (promptGroup != null) promptGroup.alpha = 0f;

            if (timelineDirector != null)
            {
                timelineDirector.Resume();
            }
        }

        private IEnumerator FinishMontageRoutine()
        {
            finished = true;
            if (promptGroup != null) promptGroup.alpha = 0f;
            yield return FadeGroup(fadeOverlayGroup, 1f, 1.1f);

            string target = SceneTransitionManager.SCENE_CH01_HOME;
            if (SceneTransitionManager.Instance != null)
            {
                SceneTransitionManager.Instance.TransitionToScene(target, 0.5f);
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(target);
            }
        }

        private static IEnumerator FadeGroup(CanvasGroup group, float target, float duration)
        {
            if (group == null) yield break;
            float start = group.alpha;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                group.alpha = Mathf.Lerp(start, target, elapsed / Mathf.Max(0.01f, duration));
                yield return null;
            }
            group.alpha = target;
        }
    }
}
