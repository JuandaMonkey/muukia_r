using System;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Enfoque cinematográfico suave hacia quien habla compartido por Prólogo y Capítulo 1.
    /// Solo actúa mientras se reproduce una línea hablada no-UI; se libera al terminar la línea,
    /// al activarse cualquier objetivo o inmediatamente si el jugador mueve la cámara.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SpeakerFocusController : MonoBehaviour
    {
        [Header("Ajustes de Enfoque")]
        [SerializeField] private float easeInSeconds = 0.40f;
        [SerializeField] private float maxTurnSpeedDegPerSec = 105f;
        [SerializeField] private float maxFocusDistance = 14f;
        [SerializeField] private float maxFocusAngleDeg = 72f;
        [SerializeField] private float breakInputThreshold = 0.14f;

        private PlayerLook playerLook;
        private DialogueManager subscribedDialogue;
        private ObjectiveSystem subscribedObjectives;

        private Transform activeSpeakerTarget;
        private float lineElapsed;
        private float nudgeRemaining;
        private bool hasActiveLine;
        private bool brokenByPlayerThisLine;
        private bool suppressedByObjective;

        private void Awake()
        {
            playerLook = GetComponent<PlayerLook>();
        }

        private void OnEnable()
        {
            BindEvents();
        }

        private void OnDisable()
        {
            UnbindEvents();
            ReleaseFocusImmediate();
        }

        private void LateUpdate()
        {
            BindEvents();

            if (Time.timeScale == 0f || !hasActiveLine || activeSpeakerTarget == null || playerLook == null)
                return;

            if (!GameSettings.DialogueAutoFocus || !playerLook.enabled || playerLook.IsLookLocked || suppressedByObjective)
            {
                ReleaseFocusImmediate();
                return;
            }

            if (GustavoController.Instance != null && GustavoController.Instance.IsCutsceneLocked)
            {
                ReleaseFocusImmediate();
                return;
            }

            // Si el jugador mueve el ratón o el stick por encima del umbral, rompe el enfoque de inmediato
            Vector2 delta = MUUKIAInput.GetLookDelta();
            if (delta.sqrMagnitude > breakInputThreshold * breakInputThreshold)
            {
                brokenByPlayerThisLine = true;
                ReleaseFocusImmediate();
                return;
            }

            if (brokenByPlayerThisLine) return;

            Transform camT = playerLook.PlayerCameraTransform;
            if (camT == null) return;

            Vector3 toTarget = activeSpeakerTarget.position - camT.position;
            float dist = toTarget.magnitude;
            if (dist < 0.25f || dist > maxFocusDistance) return;

            lineElapsed += Time.deltaTime;
            if (nudgeRemaining > 0f)
            {
                nudgeRemaining -= Time.deltaTime;
                if (nudgeRemaining <= 0f)
                {
                    ReleaseFocusImmediate();
                    return;
                }
            }
            float ramp = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(lineElapsed / Mathf.Max(0.1f, easeInSeconds)));
            float angToTarget = Vector3.Angle(camT.forward, toTarget.normalized);
            if (angToTarget > maxFocusAngleDeg) return;

            float stepDeg = maxTurnSpeedDegPerSec * ramp * Time.deltaTime;
            playerLook.StepTowardWorldTarget(activeSpeakerTarget.position, stepDeg);
        }

        public void NudgeTowardTarget(Transform target, float maxDuration = 2.0f)
        {
            if (target == null || !GameSettings.DialogueAutoFocus) return;
            brokenByPlayerThisLine = false;
            suppressedByObjective = false;
            activeSpeakerTarget = target;
            hasActiveLine = true;
            lineElapsed = 0f;
            nudgeRemaining = Mathf.Max(0.25f, maxDuration);
        }

        public void ReleaseFocusImmediate()
        {
            activeSpeakerTarget = null;
            hasActiveLine = false;
            lineElapsed = 0f;
            nudgeRemaining = 0f;
        }

        private void BindEvents()
        {
            if (subscribedDialogue != DialogueManager.Instance)
            {
                if (subscribedDialogue != null)
                {
                    subscribedDialogue.OnLineStarted -= HandleLineStarted;
                    subscribedDialogue.OnLineEnded -= HandleLineEnded;
                    subscribedDialogue.OnDialogueEnded -= HandleDialogueEnded;
                }
                subscribedDialogue = DialogueManager.Instance;
                if (subscribedDialogue != null)
                {
                    subscribedDialogue.OnLineStarted += HandleLineStarted;
                    subscribedDialogue.OnLineEnded += HandleLineEnded;
                    subscribedDialogue.OnDialogueEnded += HandleDialogueEnded;
                }
            }

            if (subscribedObjectives != ObjectiveSystem.Instance)
            {
                if (subscribedObjectives != null)
                {
                    subscribedObjectives.OnObjectiveActivated -= HandleObjectiveActivated;
                    subscribedObjectives.OnObjectivesCleared -= HandleObjectivesCleared;
                }
                subscribedObjectives = ObjectiveSystem.Instance;
                if (subscribedObjectives != null)
                {
                    subscribedObjectives.OnObjectiveActivated += HandleObjectiveActivated;
                    subscribedObjectives.OnObjectivesCleared += HandleObjectivesCleared;
                }
            }
        }

        private void UnbindEvents()
        {
            if (subscribedDialogue != null)
            {
                subscribedDialogue.OnLineStarted -= HandleLineStarted;
                subscribedDialogue.OnLineEnded -= HandleLineEnded;
                subscribedDialogue.OnDialogueEnded -= HandleDialogueEnded;
                subscribedDialogue = null;
            }
            if (subscribedObjectives != null)
            {
                subscribedObjectives.OnObjectiveActivated -= HandleObjectiveActivated;
                subscribedObjectives.OnObjectivesCleared -= HandleObjectivesCleared;
                subscribedObjectives = null;
            }
        }

        private void HandleLineStarted(DialogueLineInfo info)
        {
            brokenByPlayerThisLine = false;
            suppressedByObjective = false;
            lineElapsed = 0f;

            if (!GameSettings.DialogueAutoFocus || info.IsOffscreen || info.IsUiOnly)
            {
                ReleaseFocusImmediate();
                return;
            }

            if (!string.IsNullOrEmpty(info.SpeakerKey) && info.SpeakerKey.IndexOf("ramirez", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                ReleaseFocusImmediate();
                return;
            }

            Transform camT = playerLook != null ? playerLook.PlayerCameraTransform : transform;
            Vector3 listenerPos = camT != null ? camT.position : transform.position;
            SpeakerAnchor anchor = SpeakerAnchor.FindBestMatch(info.SpeakerKey, info.SpeakerName, listenerPos);
            if (anchor == null)
            {
                ReleaseFocusImmediate();
                return;
            }

            activeSpeakerTarget = anchor.FocusPoint;
            hasActiveLine = true;
        }

        private void HandleLineEnded()
        {
            ReleaseFocusImmediate();
        }

        private void HandleDialogueEnded()
        {
            suppressedByObjective = false;
            ReleaseFocusImmediate();
        }

        private void HandleObjectiveActivated(ObjectiveState state)
        {
            // Al activarse cualquier objetivo (ej. acomodar pastillas, tomar llaves), se libera la cámara AL INSTANTE
            suppressedByObjective = true;
            ReleaseFocusImmediate();
            if (playerLook != null)
            {
                playerLook.ClearSoftFocusTarget();
                playerLook.ReleaseLookLock("dialogue");
                playerLook.ReleaseLookLock("interaction");
            }
        }

        private void HandleObjectivesCleared()
        {
            suppressedByObjective = false;
        }
    }
}
