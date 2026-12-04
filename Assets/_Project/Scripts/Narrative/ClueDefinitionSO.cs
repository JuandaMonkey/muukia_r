using UnityEngine;

namespace MUUKIA
{
    public enum ClueType
    {
        Document = 0,
        Photo = 1,
        AudioRecording = 2,
        VHSTape = 3,
        EnvironmentalNote = 4
    }

    /// <summary>
    /// Definición ScriptableObject para pistas y evidencias narrativas
    /// (documentos, fotografías, grabaciones de audio, cintas VHS y notas ambientales).
    /// </summary>
    [CreateAssetMenu(fileName = "SO_CLUE_New", menuName = "MUUKIA/Narrative/Clue Definition")]
    public class ClueDefinitionSO : ScriptableObject
    {
        [Header("Identidad y Categoría")]
        [SerializeField] private string clueId;
        [SerializeField] private ClueType clueType = ClueType.Document;
        [SerializeField] private bool countsTowardCompletion = true;

        [Header("Claves de Texto (ES base / EN ready)")]
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private string titleKey;
        [SerializeField] private string dateOrLocationKey;
        [SerializeField] private string contentKey;
        [SerializeField] private string promptKey = "ui.clue.examine";

        [Header("Media Asociada")]
        [SerializeField] private Sprite visualSprite;
        [SerializeField] private AudioClip audioClip;

        [Header("Progreso Opcional")]
        [SerializeField] private string flagOnDiscover;
        [SerializeField] private ObjectiveDefinitionSO objectiveToActivate;
        [SerializeField] private ObjectiveDefinitionSO objectiveToComplete;

        public string ClueId => clueId;
        public string TitleKey => titleKey;
        public string ContentKey => contentKey;
        public ClueType Type => clueType;
        public bool CountsTowardCompletion => countsTowardCompletion;
        public TextTableSO TextTable => textTable;
        public Sprite VisualSprite => visualSprite;
        public AudioClip AudioClip => audioClip;
        public string FlagOnDiscover => flagOnDiscover;
        public ObjectiveDefinitionSO ObjectiveToActivate => objectiveToActivate;
        public ObjectiveDefinitionSO ObjectiveToComplete => objectiveToComplete;

        public string ResolveTitle() => TextLookup.Resolve(titleKey, textTable);
        public string ResolveDateOrLocation() => TextLookup.Resolve(dateOrLocationKey, textTable);
        public string ResolveContent() => TextLookup.Resolve(contentKey, textTable);
        public string ResolvePrompt() => TextLookup.Resolve(promptKey, textTable);
    }
}
