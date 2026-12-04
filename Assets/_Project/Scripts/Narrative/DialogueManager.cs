using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

namespace MUUKIA
{
    public readonly struct DialogueLineInfo
    {
        public readonly string SpeakerKey;
        public readonly string SpeakerName;
        public readonly bool IsOffscreen;
        public readonly bool IsUiOnly;

        public DialogueLineInfo(string speakerKey, string speakerName, bool isOffscreen, bool isUiOnly)
        {
            SpeakerKey = speakerKey ?? string.Empty;
            SpeakerName = speakerName ?? string.Empty;
            IsOffscreen = isOffscreen;
            IsUiOnly = isUiOnly;
        }
    }

    /// <summary>
    /// Administrador de subtítulos y diálogos cinematográficos de MUUKIA.
    /// Soporta efecto máquina de escribir, avance manual con tecla o temporizador automático,
    /// sonidos de máquina de escribir y sincronización con cinemáticas.
    /// </summary>
    public class DialogueManager : MonoBehaviour
    {
        public static DialogueManager Instance { get; private set; }

        [Header("UI Referencias")]
        [SerializeField] private CanvasGroup dialogueCanvasGroup;
        [SerializeField] private Text speakerTextLegacy;
        [SerializeField] private TMP_Text speakerTextTMP;
        [SerializeField] private Text contentTextLegacy;
        [SerializeField] private TMP_Text contentTextTMP;
        [SerializeField] private GameObject promptAdvanceIndicator;

        [Header("Audio")]
        [SerializeField] private AudioSource dialogueAudioSource;
        [SerializeField] private AudioSource voiceAudioSource;
        [SerializeField] private AudioClip defaultTypewriterBlip;

        public bool IsDialogueActive { get; private set; }

        public event Action<string> OnBeatCueTriggered;
        public event Action<DialogueLineInfo> OnLineStarted;
        public event Action OnLineEnded;
        public event Action OnDialogueEnded;

        private readonly Queue<DialogueLine> currentLineQueue = new Queue<DialogueLine>();
        private DialogueLine currentLine;
        private TextTableSO activeSequenceTable;
        private Coroutine typewriterCoroutine;
        private Coroutine stepSequenceCoroutine;
        private Action onSequenceCompletedCallback;
        private Action<string> onStepActionCallback;
        private bool isTyping = false;
        private bool isInDramaticPause = false;
        private bool advanceRequested = false;
        private string fullTextTarget = "";

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this) Destroy(gameObject);

            HideDialogueBox();
        }

        private void Update()
        {
            if (!IsDialogueActive || isInDramaticPause) return;
            if (Time.timeScale == 0f) return;

            if (WasAdvancePressedThisFrame())
            {
                RequestSkipOrAdvance();
            }
        }

        public void RequestSkipOrAdvance()
        {
            if (!IsDialogueActive || isInDramaticPause) return;
            advanceRequested = true;
            if (isTyping)
            {
                CompleteTypewriterInstantly();
            }
            else if (stepSequenceCoroutine == null && (currentLine == null || !currentLine.autoAdvance))
            {
                CommitCurrentLineAndAdvance();
            }
        }

        private static bool WasAdvancePressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && (kb.eKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame))
            {
                return true;
            }

            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                return true;
            }

            Gamepad pad = Gamepad.current;
            if (pad != null && pad.buttonSouth.wasPressedThisFrame)
            {
                return true;
            }

            return false;
        }

        public void ShowThoughtByKey(string textKey, TextTableSO table = null, float duration = 2.6f)
        {
            if (IsDialogueActive) return;

            string text = TextLookup.Resolve(textKey, table);
            if (string.IsNullOrEmpty(text)) return;

            var line = new DialogueLine
            {
                speakerKey = string.Empty,
                speakerName = string.Empty,
                textKey = textKey,
                text = text,
                typewriterSpeed = 0.022f,
                autoAdvance = true,
                autoAdvanceDelay = duration
            };

            PlayDialogueSequence(new List<DialogueLine> { line }, null, table);
        }

        public void PlaySequence(DialogueSequenceSO sequence, Action onComplete = null, Action<string> onAction = null)
        {
            if (sequence == null || sequence.steps == null || sequence.steps.Count == 0)
            {
                if (onComplete != null) onComplete.Invoke();
                return;
            }

            if (stepSequenceCoroutine != null) StopCoroutine(stepSequenceCoroutine);
            if (typewriterCoroutine != null) StopCoroutine(typewriterCoroutine);

            activeSequenceTable = sequence.textTable;
            onSequenceCompletedCallback = onComplete;
            onStepActionCallback = onAction;
            IsDialogueActive = true;
            stepSequenceCoroutine = StartCoroutine(RunStepsRoutine(sequence));
        }

        private IEnumerator RunStepsRoutine(DialogueSequenceSO sequence)
        {
            for (int i = 0; i < sequence.steps.Count; i++)
            {
                DialogueStep step = sequence.steps[i];
                if (step == null) continue;

                switch (step.stepType)
                {
                    case DialogueStepType.Line:
                        yield return StartCoroutine(PlayStepLineRoutine(step, sequence.textTable));
                        break;

                    case DialogueStepType.Pause:
                        HideDialogueBox();
                        isInDramaticPause = true;
                        yield return new WaitForSeconds(Mathf.Max(0.05f, step.pauseSeconds));
                        isInDramaticPause = false;
                        break;

                    case DialogueStepType.Action:
                        if (!string.IsNullOrEmpty(step.actionId))
                        {
                            OnBeatCueTriggered?.Invoke(step.actionId);
                            if (onStepActionCallback != null) onStepActionCallback.Invoke(step.actionId);
                        }
                        if (step.actionDuration > 0.01f)
                        {
                            yield return new WaitForSeconds(step.actionDuration);
                        }
                        break;

                    case DialogueStepType.WaitForInteraction:
                        OnLineEnded?.Invoke();
                        HideDialogueBox();
                        IsDialogueActive = false;
                        if (!string.IsNullOrEmpty(step.actionId))
                        {
                            OnBeatCueTriggered?.Invoke(step.actionId);
                            if (onStepActionCallback != null) onStepActionCallback.Invoke(step.actionId);
                        }
                        NarrativeFlags flags = NarrativeFlags.EnsureInstance();
                        while (!string.IsNullOrEmpty(step.waitFlagKey) && !flags.HasFlag(step.waitFlagKey))
                        {
                            yield return null;
                        }
                        IsDialogueActive = true;
                        break;

                    case DialogueStepType.SetFlag:
                        if (!string.IsNullOrEmpty(step.setFlagKey))
                        {
                            NarrativeFlags.EnsureInstance().SetFlag(step.setFlagKey, true);
                        }
                        break;
                }
            }

            stepSequenceCoroutine = null;
            EndDialogue();
        }

        private IEnumerator PlayStepLineRoutine(DialogueStep step, TextTableSO table)
        {
            ShowDialogueBox();
            string speaker = !string.IsNullOrEmpty(step.speakerKey)
                ? TextLookup.Resolve(step.speakerKey, table, step.fallbackSpeaker)
                : step.fallbackSpeaker;
            OnLineStarted?.Invoke(new DialogueLineInfo(step.speakerKey, speaker, false, string.IsNullOrEmpty(speaker) && string.IsNullOrEmpty(step.speakerKey)));
            fullTextTarget = (!string.IsNullOrEmpty(step.textKey)
                ? TextLookup.Resolve(step.textKey, table, step.fallbackText)
                : step.fallbackText) ?? string.Empty;

            string formattedSpeaker = string.IsNullOrEmpty(speaker)
                ? string.Empty
                : $"<color=#A6A095><smallcaps>{speaker}</smallcaps></color>";
            if (speakerTextTMP != null) speakerTextTMP.text = formattedSpeaker;
            if (speakerTextLegacy != null) speakerTextLegacy.text = speaker;

            if (step.voiceClip != null && voiceAudioSource != null)
            {
                voiceAudioSource.clip = step.voiceClip;
                voiceAudioSource.Play();
            }

            isTyping = true;
            advanceRequested = false;
            SetContentText(string.Empty);

            float charInterval = Mathf.Max(0.01f, step.typewriterSpeed);
            int len = fullTextTarget.Length;
            for (int c = 0; c <= len; c++)
            {
                if (advanceRequested)
                {
                    advanceRequested = false;
                    break;
                }
                SetContentText(fullTextTarget.Substring(0, c));
                if (c > 0 && c % 2 == 0 && dialogueAudioSource != null && defaultTypewriterBlip != null)
                {
                    dialogueAudioSource.pitch = UnityEngine.Random.Range(0.96f, 1.04f);
                    dialogueAudioSource.PlayOneShot(defaultTypewriterBlip, 0.20f);
                }
                yield return new WaitForSeconds(charInterval);
            }

            isTyping = false;
            SetContentText(fullTextTarget);

            float wait = step.autoAdvanceDelay > 0.05f ? step.autoAdvanceDelay : 1.2f;
            float elapsed = 0f;
            while (elapsed < wait && !advanceRequested)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }
            advanceRequested = false;
            OnLineEnded?.Invoke();
        }

        public void PlaySequenceAsset(DialogueSequenceAsset sequenceAsset, Action onComplete = null)
        {
            if (sequenceAsset == null || sequenceAsset.lines == null || sequenceAsset.lines.Count == 0)
            {
                onComplete?.Invoke();
                return;
            }

            PlayDialogueSequence(sequenceAsset.lines, onComplete, sequenceAsset.textTable);
        }

        public void PlayDialogueSequence(List<DialogueLine> lines, Action onComplete = null, TextTableSO textTable = null)
        {
            if (lines == null || lines.Count == 0)
            {
                onComplete?.Invoke();
                return;
            }

            activeSequenceTable = textTable;
            onSequenceCompletedCallback = onComplete;
            currentLineQueue.Clear();

            foreach (var line in lines)
            {
                currentLineQueue.Enqueue(line);
            }

            IsDialogueActive = true;
            ShowDialogueBox();
            DisplayNextLine();
        }

        public void PlaySingleLine(DialogueLine line, Action onComplete = null, TextTableSO textTable = null)
        {
            PlayDialogueSequence(new List<DialogueLine> { line }, onComplete, textTable);
        }

        private void DisplayNextLine()
        {
            if (currentLineQueue.Count == 0)
            {
                EndDialogue();
                return;
            }

            isInDramaticPause = false;
            currentLine = currentLineQueue.Dequeue();
            fullTextTarget = currentLine.ResolveText(activeSequenceTable) ?? string.Empty;

            if (!string.IsNullOrEmpty(currentLine.beatCueId))
            {
                OnBeatCueTriggered?.Invoke(currentLine.beatCueId);
            }

            string speaker = currentLine.ResolveSpeaker(activeSequenceTable);
            bool uiOnly = string.IsNullOrEmpty(currentLine.speakerKey) && string.IsNullOrEmpty(speaker);
            OnLineStarted?.Invoke(new DialogueLineInfo(currentLine.speakerKey, speaker, currentLine.isOffscreen, uiOnly));
            string offscreenTag = TextLookup.Resolve("ui.dialogue.offscreen", activeSequenceTable, "[FUERA DE PANTALLA]");
            string speakerDisplay = string.IsNullOrEmpty(speaker)
                ? string.Empty
                : (currentLine.isOffscreen ? $"{speaker} {offscreenTag}" : speaker);
            if (speakerTextTMP != null) speakerTextTMP.text = speakerDisplay;
            if (speakerTextLegacy != null) speakerTextLegacy.text = speakerDisplay;

            if (currentLine.voiceAudioClip != null && voiceAudioSource != null)
            {
                voiceAudioSource.clip = currentLine.voiceAudioClip;
                voiceAudioSource.Play();
            }

            if (promptAdvanceIndicator != null)
            {
                promptAdvanceIndicator.SetActive(false);
            }

            if (typewriterCoroutine != null) StopCoroutine(typewriterCoroutine);
            typewriterCoroutine = StartCoroutine(TypewriterRoutine(currentLine, fullTextTarget));
        }

        private IEnumerator TypewriterRoutine(DialogueLine line, string resolvedText)
        {
            isTyping = true;
            SetContentText("");

            float speed = Mathf.Max(0.01f, line.typewriterSpeed);
            for (int i = 0; i <= resolvedText.Length; i++)
            {
                SetContentText(resolvedText.Substring(0, i));

                if (i > 0 && i % 2 == 0 && dialogueAudioSource != null && defaultTypewriterBlip != null)
                {
                    dialogueAudioSource.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
                    dialogueAudioSource.PlayOneShot(defaultTypewriterBlip, 0.22f);
                }

                yield return new WaitForSeconds(speed);
            }

            isTyping = false;

            if (line.autoAdvance)
            {
                yield return new WaitForSeconds(line.autoAdvanceDelay);
                CommitCurrentLineAndAdvance();
                yield break;
            }

            if (line.pauseAfterLine > 0.05f)
            {
                isInDramaticPause = true;
                yield return new WaitForSeconds(line.pauseAfterLine);
                isInDramaticPause = false;
            }

            if (promptAdvanceIndicator != null)
            {
                promptAdvanceIndicator.SetActive(true);
            }
        }

        private void CommitCurrentLineAndAdvance()
        {
            OnLineEnded?.Invoke();
            if (currentLine != null && !string.IsNullOrEmpty(currentLine.setFlagOnComplete))
            {
                NarrativeFlags.EnsureInstance().SetFlag(currentLine.setFlagOnComplete, true);
            }
            DisplayNextLine();
        }

        private void CompleteTypewriterInstantly()
        {
            if (typewriterCoroutine != null) StopCoroutine(typewriterCoroutine);
            isTyping = false;
            SetContentText(fullTextTarget);

            if (currentLine != null && currentLine.pauseAfterLine > 0.05f)
            {
                typewriterCoroutine = StartCoroutine(RunPostSkipPauseRoutine(currentLine.pauseAfterLine, currentLine.autoAdvance));
                return;
            }

            if (promptAdvanceIndicator != null && (currentLine == null || !currentLine.autoAdvance))
            {
                promptAdvanceIndicator.SetActive(true);
            }
        }

        private IEnumerator RunPostSkipPauseRoutine(float duration, bool autoAdvanceAfter)
        {
            isInDramaticPause = true;
            if (promptAdvanceIndicator != null) promptAdvanceIndicator.SetActive(false);
            yield return new WaitForSeconds(duration);
            isInDramaticPause = false;

            if (autoAdvanceAfter)
            {
                CommitCurrentLineAndAdvance();
            }
            else if (promptAdvanceIndicator != null)
            {
                promptAdvanceIndicator.SetActive(true);
            }
        }

        private void SetContentText(string text)
        {
            if (contentTextTMP != null) contentTextTMP.text = text;
            if (contentTextLegacy != null) contentTextLegacy.text = text;
        }

        private void EndDialogue()
        {
            OnLineEnded?.Invoke();
            IsDialogueActive = false;
            HideDialogueBox();
            OnDialogueEnded?.Invoke();

            Action callback = onSequenceCompletedCallback;
            onSequenceCompletedCallback = null;
            callback?.Invoke();
        }

        private void ShowDialogueBox()
        {
            if (dialogueCanvasGroup != null)
            {
                dialogueCanvasGroup.alpha = GameSettings.SubtitlesEnabled ? 1f : 0f;
                dialogueCanvasGroup.blocksRaycasts = GameSettings.SubtitlesEnabled;
                dialogueCanvasGroup.interactable = GameSettings.SubtitlesEnabled;
            }
        }

        private void HideDialogueBox()
        {
            if (dialogueCanvasGroup != null)
            {
                dialogueCanvasGroup.alpha = 0f;
                dialogueCanvasGroup.blocksRaycasts = false;
                dialogueCanvasGroup.interactable = false;
            }
            if (promptAdvanceIndicator != null)
            {
                promptAdvanceIndicator.SetActive(false);
            }
        }
    }
}
