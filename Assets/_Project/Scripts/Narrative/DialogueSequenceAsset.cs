using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Contenedor ScriptableObject para secuencias de diálogo canon (archivo independiente para Unity MonoScript).
    /// </summary>
    [CreateAssetMenu(fileName = "NewDialogueSequence", menuName = "MUUKIA/Dialogue Sequence")]
    public class DialogueSequenceAsset : ScriptableObject
    {
        public string sequenceId;
        public TextTableSO textTable;
        public List<DialogueLine> lines = new List<DialogueLine>();
    }
}
