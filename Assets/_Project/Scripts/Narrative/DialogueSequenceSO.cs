using System;
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA
{
    public enum DialogueStepType
    {
        Line,
        Pause,
        Action,
        WaitForInteraction,
        SetFlag
    }

    [Serializable]
    public class DialogueStep
    {
        public DialogueStepType stepType = DialogueStepType.Line;

        [Header("Diálogo (Line)")]
        public string speakerKey;
        public string textKey;
        public string fallbackSpeaker;
        [TextArea(2, 5)] public string fallbackText;
        public AudioClip voiceClip;
        public float typewriterSpeed = 0.0385f; // ~26 chars/s
        public bool autoAdvance = true;
        public float autoAdvanceDelay = 1.2f;

        [Header("Silencio / Espera / Acción / Flag")]
        public float pauseSeconds = 2.0f;
        public string actionId;
        public float actionDuration = 0f;
        public string waitFlagKey;
        public string setFlagKey;
    }

    /// <summary>
    /// Secuencia narrativa ordenada con líneas, pausas silenciosas reales, acciones en NPC/jugador,
    /// esperas por interacción (ej. acomodar medicamentos) y flags de estado.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_Dialogue_Sequence", menuName = "MUUKIA/Dialogue Sequence (Steps)")]
    public class DialogueSequenceSO : ScriptableObject
    {
        public string sequenceId;
        public TextTableSO textTable;
        public List<DialogueStep> steps = new List<DialogueStep>();
    }
}
