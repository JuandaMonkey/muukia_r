using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Entrada de diario / registro de investigación de Gustavo en ScriptableObject.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_Diary_New", menuName = "MUUKIA/Narrative/Diary Entry")]
    public sealed class DiaryEntrySO : ScriptableObject
    {
        [SerializeField] private string entryId;
        [SerializeField] private string sceneId;
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private string titleKey;
        [SerializeField] private string bodyKey;
        [SerializeField] private bool pendingScriptContent;

        public string EntryId => entryId;
        public string SceneId => sceneId;
        public TextTableSO TextTable => textTable;
        public string TitleKey => titleKey;
        public string BodyKey => bodyKey;
        public bool PendingScriptContent => pendingScriptContent;

        public string ResolveTitle() => TextLookup.Resolve(titleKey, textTable);
        public string ResolveBody() => TextLookup.Resolve(bodyKey, textTable);
    }
}
