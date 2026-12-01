using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace MUUKIA.Chapter1
{
    /// <summary>
    /// Objeto interactuable narrativo para el Prólogo «El Accidente».
    /// Extiende InteractableObject para integrarse directamente con PlayerInteraction y su contorno.
    /// Incluye protección contra activación múltiple y validación de objetivo requerido.
    /// </summary>
    public class PrologueInteractableClue : InteractableObject
    {
        [Header("Reglas de Progresión")]
        [SerializeField] private bool interactOnce = false;
        [SerializeField] private bool requireSpecificObjective = false;
        [SerializeField] private PrologueObjectiveId requiredObjective = PrologueObjectiveId.None;
        [SerializeField] private string lockedHintMessage = "";
        [SerializeField] private bool hideOutlineAfterUse = true;

        [Header("Diálogo o Pensamiento al Examinar")]
        [SerializeField] private string speakerName = "GUSTAVO";
        [TextArea(2, 4)]
        [SerializeField] private string[] dialogueTexts;
        [SerializeField] private AudioClip interactClip;

        [Header("Actualización de Objetivo (Opcional)")]
        [SerializeField] private bool advanceObjectiveOnInteract = false;
        [SerializeField] private PrologueObjectiveId nextObjectiveId = PrologueObjectiveId.None;
        [SerializeField] private string nextObjectiveText = "";

        [Header("Bisagra Opcional al Examinar")]
        [SerializeField] private Transform optionalHingeDoorPivot;
        [SerializeField] private float optionalDoorSwingAngle = 0f;

        [Header("Evento Adicional")]
        public UnityEvent onClueExamined = new UnityEvent();

        private bool hasBeenInteracted = false;
        private bool doorOpenedOnce = false;
        private AudioSource localAudio;
        private InteractableOutline outline;

        public bool HasBeenInteracted => hasBeenInteracted;

        private void Awake()
        {
            localAudio = GetComponent<AudioSource>();
            outline = GetComponent<InteractableOutline>();
        }

        public void ConfigureRuntime(
            string displayName,
            string prompt,
            bool onlyOnce,
            string speaker,
            string[] lines,
            AudioClip clip = null)
        {
            // Usa campos serializados vía SerializedObject en Editor o respaldo interno cuando se invoca en runtime
            dialogueTexts = lines;
            speakerName = speaker;
            interactOnce = onlyOnce;
            if (clip != null) interactClip = clip;
        }

        public override void Interact(GameObject interactor)
        {
            if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive)
            {
                return;
            }

            if (interactOnce && hasBeenInteracted)
            {
                return;
            }

            if (requireSpecificObjective && PrologueObjectiveManager.Instance != null &&
                PrologueObjectiveManager.Instance.CurrentObjective != requiredObjective)
            {
                if (!string.IsNullOrEmpty(lockedHintMessage))
                {
                    ShowHint(lockedHintMessage);
                }
                return;
            }

            hasBeenInteracted = true;

            if (interactClip != null)
            {
                if (localAudio == null) localAudio = gameObject.AddComponent<AudioSource>();
                localAudio.spatialBlend = 0.6f;
                localAudio.PlayOneShot(interactClip, 0.8f);
            }

            base.Interact(interactor);
            onClueExamined?.Invoke();

            if (optionalHingeDoorPivot != null && !doorOpenedOnce && Mathf.Abs(optionalDoorSwingAngle) > 0.5f)
            {
                doorOpenedOnce = true;
                StartCoroutine(SwingOptionalHingeRoutine());
            }

            if (dialogueTexts != null && dialogueTexts.Length > 0 && DialogueManager.Instance != null)
            {
                List<DialogueLine> seq = new List<DialogueLine>();
                foreach (string line in dialogueTexts)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    seq.Add(new DialogueLine
                    {
                        speakerName = string.IsNullOrEmpty(speakerName) ? "GUSTAVO" : speakerName,
                        text = line,
                        typewriterSpeed = 0.025f
                    });
                }

                if (seq.Count > 0)
                {
                    DialogueManager.Instance.PlayDialogueSequence(seq, OnDialogueDone);
                }
                else
                {
                    OnDialogueDone();
                }
            }
            else
            {
                OnDialogueDone();
            }

            if (interactOnce && hideOutlineAfterUse)
            {
                if (outline != null) outline.SetHighlighted(false);
                Collider col = GetComponent<Collider>();
                if (col != null) col.enabled = false;
            }
        }

        private void OnDialogueDone()
        {
            if (advanceObjectiveOnInteract && PrologueObjectiveManager.Instance != null && !string.IsNullOrEmpty(nextObjectiveText))
            {
                PrologueObjectiveManager.Instance.SetObjective(nextObjectiveId, nextObjectiveText);
            }
        }

        private IEnumerator SwingOptionalHingeRoutine()
        {
            Quaternion startRot = optionalHingeDoorPivot.localRotation;
            Quaternion endRot = startRot * Quaternion.Euler(0f, optionalDoorSwingAngle, 0f);
            float t = 0f;
            while (t < 0.45f)
            {
                t += Time.deltaTime;
                float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.45f));
                optionalHingeDoorPivot.localRotation = Quaternion.Slerp(startRot, endRot, u);
                yield return null;
            }
            optionalHingeDoorPivot.localRotation = endRot;
        }

        private void ShowHint(string msg)
        {
            PlayerHUD hud = FindAnyObjectByType<PlayerHUD>();
            if (hud != null)
            {
                hud.ShowDirectNotification(msg);
            }
        }
    }
}
