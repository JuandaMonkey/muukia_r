using System;
using UnityEngine;
using UnityEngine.Events;

namespace MUUKIA
{
    /// <summary>
    /// Punto grabable con la videocámara de Gustavo para registrar evidencia periodística/investigativa.
    /// </summary>
    public sealed class EvidenceTarget : MonoBehaviour
    {
        [Header("Identidad y Registro")]
        [SerializeField] private string evidenceId;
        [SerializeField] private float requiredFocusSeconds = 0.65f;
        [SerializeField] private float maxRecordDistance = 24f;
        [SerializeField] private bool requireNightVision = false;

        [Header("Vínculos Narrativos")]
        [SerializeField] private ClueDefinitionSO linkedClue;
        [SerializeField] private DiaryEntrySO linkedDiaryEntry;
        [SerializeField] private ObjectiveDefinitionSO objectiveToComplete;
        [SerializeField] private string flagOnRecorded;

        [Header("Eventos")]
        [SerializeField] private UnityEvent onRecorded;

        public string EvidenceId => evidenceId;
        public float RequiredFocusSeconds => requiredFocusSeconds;
        public float MaxRecordDistance => maxRecordDistance;
        public bool RequireNightVision => requireNightVision;
        public ClueDefinitionSO LinkedClue => linkedClue;
        public DiaryEntrySO LinkedDiaryEntry => linkedDiaryEntry;
        public ObjectiveDefinitionSO ObjectiveToComplete => objectiveToComplete;
        public string FlagOnRecorded => flagOnRecorded;
        public bool IsRecorded { get; private set; }

        public event Action<EvidenceTarget> OnEvidenceCaptured;

        public void Configure(
            string id,
            ClueDefinitionSO clue = null,
            DiaryEntrySO diary = null,
            ObjectiveDefinitionSO completeObj = null,
            string flag = "",
            float focusSec = 0.65f,
            float maxDist = 24f,
            bool needsNightVision = false)
        {
            evidenceId = id;
            linkedClue = clue;
            linkedDiaryEntry = diary;
            objectiveToComplete = completeObj;
            flagOnRecorded = flag;
            requiredFocusSeconds = Mathf.Max(0.1f, focusSec);
            maxRecordDistance = Mathf.Max(1f, maxDist);
            requireNightVision = needsNightVision;
        }

        public bool MarkRecorded()
        {
            if (IsRecorded) return false;
            IsRecorded = true;

            if (!string.IsNullOrEmpty(flagOnRecorded))
            {
                NarrativeFlags.EnsureInstance().SetFlag(flagOnRecorded, true);
            }
            if (linkedClue != null)
            {
                ClueSystem.EnsureInstance().DiscoverClue(linkedClue);
            }
            if (linkedDiaryEntry != null)
            {
                DiarySystem.EnsureInstance().UnlockEntry(linkedDiaryEntry);
            }
            if (objectiveToComplete != null)
            {
                ObjectiveSystem.EnsureInstance().CompleteObjective(objectiveToComplete);
            }

            onRecorded?.Invoke();
            OnEvidenceCaptured?.Invoke(this);
            return true;
        }
    }
}
