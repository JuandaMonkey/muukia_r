using System.Collections;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Mesa de medicamentos en el comedor: permite inspeccionar antes o ejecutar la acción canónica
    /// de acomodar las pastillas de la mañana y de la noche manteniendo [E] durante la conversación con mamá.
    /// </summary>
    public sealed class MedicineTableInteractable : MonoBehaviour, IHoldInteractable
    {
        [Header("Referencias de Objetos")]
        [SerializeField] private Transform morningBottle;
        [SerializeField] private Transform nightBottle;
        [SerializeField] private Transform morningArrangedPose;
        [SerializeField] private Transform nightArrangedPose;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip pillsArrangeClip;

        [Header("Claves de UI y Pista")]
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private ClueDefinitionSO prescriptionClue;
        [SerializeField] private string arrangePromptKey = "ui.prompt.hold_arrange_meds";
        [SerializeField] private string inspectPromptKey = "ui.prompt.examine_meds";
        [SerializeField] private float holdDurationSeconds = 0.85f;

        private bool hasArranged;
        private InteractableOutline outline;

        public float HoldDuration => holdDurationSeconds;

        public bool CanStartHold(GameObject interactor)
        {
            return !hasArranged
                && NarrativeFlags.Instance != null
                && NarrativeFlags.Instance.HasFlag("ch01_s1_ready_arrange_meds");
        }

        public void OnHoldCompleted(GameObject interactor)
        {
            CompleteArrangeMeds();
        }

        public void OnHoldCancelled() { }

        private void Awake()
        {
            outline = GetComponent<InteractableOutline>();
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
        }

        public void Configure(
            Transform morning,
            Transform night,
            Transform morningTarget,
            Transform nightTarget,
            AudioClip clip,
            TextTableSO table,
            ClueDefinitionSO clue)
        {
            morningBottle = morning;
            nightBottle = night;
            morningArrangedPose = morningTarget;
            nightArrangedPose = nightTarget;
            pillsArrangeClip = clip;
            textTable = table;
            prescriptionClue = clue;
        }

        public string GetInteractionPrompt()
        {
            if (hasArranged) return string.Empty;

            bool readyToArrange = NarrativeFlags.Instance != null
                && NarrativeFlags.Instance.HasFlag("ch01_s1_ready_arrange_meds");

            if (readyToArrange)
            {
                return TextLookup.Resolve(arrangePromptKey, textTable);
            }

            bool clueSeen = prescriptionClue != null
                && ClueSystem.Instance != null
                && ClueSystem.Instance.HasDiscovered(prescriptionClue.ClueId);

            return clueSeen ? string.Empty : TextLookup.Resolve(inspectPromptKey, textTable);
        }

        public void Interact(GameObject interactor)
        {
            if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive) return;

            bool readyToArrange = NarrativeFlags.Instance != null
                && NarrativeFlags.Instance.HasFlag("ch01_s1_ready_arrange_meds");

            if (!readyToArrange)
            {
                if (prescriptionClue != null)
                {
                    ClueSystem.EnsureInstance().DiscoverClue(prescriptionClue);
                    if (DocumentViewerUI.Instance != null)
                    {
                        DocumentViewerUI.Instance.OpenClue(prescriptionClue);
                    }
                }
                return;
            }

            CompleteArrangeMeds();
        }

        private void CompleteArrangeMeds()
        {
            if (hasArranged) return;
            hasArranged = true;
            if (outline != null) outline.SetHighlighted(false);

            if (audioSource != null && pillsArrangeClip != null)
            {
                audioSource.PlayOneShot(pillsArrangeClip, 0.85f);
            }

            StartCoroutine(ArrangeRoutine());
        }

        private IEnumerator ArrangeRoutine()
        {
            Vector3 mStart = morningBottle != null ? morningBottle.position : Vector3.zero;
            Quaternion mRotStart = morningBottle != null ? morningBottle.rotation : Quaternion.identity;
            Vector3 nStart = nightBottle != null ? nightBottle.position : Vector3.zero;
            Quaternion nRotStart = nightBottle != null ? nightBottle.rotation : Quaternion.identity;

            float elapsed = 0f;
            const float duration = 0.55f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));

                if (morningBottle != null && morningArrangedPose != null)
                {
                    morningBottle.SetPositionAndRotation(
                        Vector3.Lerp(mStart, morningArrangedPose.position, t),
                        Quaternion.Slerp(mRotStart, morningArrangedPose.rotation, t));
                }

                if (nightBottle != null && nightArrangedPose != null)
                {
                    nightBottle.SetPositionAndRotation(
                        Vector3.Lerp(nStart, nightArrangedPose.position, t),
                        Quaternion.Slerp(nRotStart, nightArrangedPose.rotation, t));
                }

                yield return null;
            }

            NarrativeFlags.EnsureInstance().SetFlag("ch01_s1_meds_arranged", true);

            if (CH01CasaDirector.Instance != null)
            {
                CH01CasaDirector.Instance.NotifyMedicationsArranged();
            }
        }
    }
}
