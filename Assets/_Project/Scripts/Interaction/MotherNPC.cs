using System;
using System.Collections;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Controlador del NPC de la Madre de Gustavo.
    /// Ejecuta secuencias ScriptableObject canon sin textos en código y anima transición de pie/sentada con hashes.
    /// </summary>
    public class MotherNPC : MonoBehaviour, IInteractable, IInteractablePrompt
    {
        private static readonly int HashIsWalking = Animator.StringToHash("IsWalking");

        [Header("Referencias")]
        [SerializeField] private Animator characterAnimator;
        [SerializeField] private MotherLookAtController lookAtController;
        [SerializeField] private Transform walkTargetDoor;
        [SerializeField] private Transform[] walkToCarWaypoints;
        [SerializeField] private Transform passengerSeatAnchor;
        [SerializeField] private Transform lookTargetPoint;

        [Header("Diálogos ScriptableObject")]
        [SerializeField] private DialogueSequenceSO houseDialogueSequence;
        [SerializeField] private DialogueSequenceAsset housePart1Sequence;
        [SerializeField] private DialogueSequenceAsset housePart2Sequence;
        [SerializeField] private DialogueSequenceAsset clinicDialogueSequence;

        [Header("Claves de UI y Flags")]
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private string requiredFlagBeforeTalk = "packed_all";
        [SerializeField] private string promptTalkKey = "ui.prompt.talk_mother";
        [SerializeField] private string promptFinishPackingKey = "ui.prompt.finish_packing_first";

        [Header("Estado")]
        [SerializeField] private bool isInClinicScene = false;

        private bool hasSpokenHousePart1;
        private bool hasSpokenHousePart2;
        private bool hasSpokenClinicDialogue;

        public Transform LookTargetPoint => lookTargetPoint != null ? lookTargetPoint : transform;
        public MotherLookAtController LookAt => lookAtController;

        private void Awake()
        {
            if (characterAnimator == null) characterAnimator = GetComponentInChildren<Animator>();
            if (lookAtController == null) lookAtController = GetComponent<MotherLookAtController>();
        }

        public void ConfigureForScene1(
            DialogueSequenceSO fullSequence,
            TextTableSO table,
            Transform lookPoint,
            Transform[] carWaypoints = null)
        {
            houseDialogueSequence = fullSequence;
            textTable = table;
            lookTargetPoint = lookPoint;
            if (carWaypoints != null && carWaypoints.Length > 0) walkToCarWaypoints = carWaypoints;
        }

        public void ConfigureForScene1(
            DialogueSequenceAsset part1,
            DialogueSequenceAsset part2,
            TextTableSO table,
            Transform lookPoint)
        {
            housePart1Sequence = part1;
            housePart2Sequence = part2;
            textTable = table;
            lookTargetPoint = lookPoint;
        }

        public string GetInteractionPrompt()
        {
            if (isInClinicScene || hasSpokenHousePart1) return string.Empty;

            bool ready = string.IsNullOrEmpty(requiredFlagBeforeTalk)
                || (NarrativeFlags.Instance != null && NarrativeFlags.Instance.HasFlag(requiredFlagBeforeTalk));

            return ready
                ? TextLookup.Resolve(promptTalkKey, textTable)
                : TextLookup.Resolve(promptFinishPackingKey, textTable);
        }

        public void Interact(GameObject interactor)
        {
            if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive) return;

            if (!isInClinicScene)
            {
                bool ready = string.IsNullOrEmpty(requiredFlagBeforeTalk)
                    || (NarrativeFlags.Instance != null && NarrativeFlags.Instance.HasFlag(requiredFlagBeforeTalk));
                if (!ready || hasSpokenHousePart1) return;

                if (CH01CasaDirector.Instance != null)
                {
                    CH01CasaDirector.Instance.StartMotherConversationPart1();
                }
                else
                {
                    TriggerHouseDialogue();
                }
            }
            else if (!hasSpokenClinicDialogue)
            {
                TriggerClinicDialogue();
            }
        }

        public void TriggerFullHouseDialogue(Action onComplete = null, Action<string> onAction = null)
        {
            if (DialogueManager.Instance == null || houseDialogueSequence == null)
            {
                if (onComplete != null) onComplete.Invoke();
                return;
            }
            hasSpokenHousePart1 = true;
            hasSpokenHousePart2 = true;
            DialogueManager.Instance.PlaySequence(houseDialogueSequence, onComplete, onAction);
        }

        public void WalkOutToCar(Action onArrived = null)
        {
            StartCoroutine(WalkWaypointsRoutine(walkToCarWaypoints, onArrived));
        }

        private IEnumerator WalkWaypointsRoutine(Transform[] waypoints, Action onArrived)
        {
            if (lookAtController != null) lookAtController.SetSeated(false);
            if (characterAnimator != null && characterAnimator.runtimeAnimatorController != null)
            {
                characterAnimator.SetBool(HashIsWalking, true);
            }

            if (waypoints != null && waypoints.Length > 0)
            {
                const float walkSpeed = 1.05f;
                for (int i = 0; i < waypoints.Length; i++)
                {
                    Transform wp = waypoints[i];
                    if (wp == null) continue;
                    Vector3 target = new Vector3(wp.position.x, transform.position.y, wp.position.z);
                    while ((transform.position - target).sqrMagnitude > 0.04f)
                    {
                        Vector3 dir = (target - transform.position);
                        dir.y = 0f;
                        if (dir.sqrMagnitude > 0.001f)
                        {
                            Quaternion look = Quaternion.LookRotation(dir.normalized, Vector3.up);
                            transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * 6f);
                        }
                        transform.position = Vector3.MoveTowards(transform.position, target, walkSpeed * Time.deltaTime);
                        yield return null;
                    }
                }
            }

            if (characterAnimator != null && characterAnimator.runtimeAnimatorController != null)
            {
                characterAnimator.SetBool(HashIsWalking, false);
            }
            if (passengerSeatAnchor != null)
            {
                transform.position = passengerSeatAnchor.position;
                transform.rotation = passengerSeatAnchor.rotation;
                if (lookAtController != null) lookAtController.SetSeated(true);
            }
            if (onArrived != null) onArrived.Invoke();
        }

        public void TriggerHouseDialogue(Action onComplete = null)
        {
            if (DialogueManager.Instance == null || housePart1Sequence == null)
            {
                onComplete?.Invoke();
                return;
            }

            hasSpokenHousePart1 = true;
            DialogueManager.Instance.PlaySequenceAsset(housePart1Sequence, onComplete);
        }

        public void TriggerHouseDialoguePart2(Action onComplete = null)
        {
            if (DialogueManager.Instance == null || housePart2Sequence == null || hasSpokenHousePart2)
            {
                onComplete?.Invoke();
                return;
            }

            hasSpokenHousePart2 = true;
            DialogueManager.Instance.PlaySequenceAsset(housePart2Sequence, onComplete);
        }

        public void TriggerClinicDialogue(Action onComplete = null)
        {
            if (DialogueManager.Instance == null || clinicDialogueSequence == null)
            {
                onComplete?.Invoke();
                return;
            }

            hasSpokenClinicDialogue = true;
            DialogueManager.Instance.PlaySequenceAsset(clinicDialogueSequence, () =>
            {
                StartCoroutine(WalkIntoClinicRoutine(onComplete));
            });
        }

        private IEnumerator WalkIntoClinicRoutine(Action onComplete)
        {
            if (lookAtController != null) lookAtController.SetSeated(false);
            if (characterAnimator != null && characterAnimator.runtimeAnimatorController != null)
            {
                characterAnimator.SetBool(HashIsWalking, true);
            }

            if (walkTargetDoor != null)
            {
                float timer = 0f;
                Vector3 startPos = transform.position;
                Vector3 endPos = walkTargetDoor.position;

                while (timer < 3.0f)
                {
                    timer += Time.deltaTime;
                    transform.position = Vector3.Lerp(startPos, endPos, timer / 3.0f);
                    transform.LookAt(new Vector3(endPos.x, transform.position.y, endPos.z));
                    yield return null;
                }
            }

            gameObject.SetActive(false);
            onComplete?.Invoke();
        }
    }
}
