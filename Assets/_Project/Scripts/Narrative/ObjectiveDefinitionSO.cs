using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Definición de objetivo desacoplada mediante ScriptableObject y claves de texto.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_OBJ_New", menuName = "MUUKIA/Narrative/Objective Definition")]
    public class ObjectiveDefinitionSO : ScriptableObject
    {
        [Header("Identidad")]
        [SerializeField] private string objectiveId;
        [SerializeField] private bool isOptional = false;

        [Header("Claves de Texto (ES base / EN ready)")]
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private string headerKey = "ui.objective.header";
        [SerializeField] private string titleKey;
        [SerializeField] private string descriptionKey;

        [Header("Flujo y Guardado")]
        [SerializeField] private bool triggersCheckpointOnComplete = false;
        [SerializeField] private ObjectiveDefinitionSO nextObjective;

        public string ObjectiveId => objectiveId;
        public bool IsOptional => isOptional;
        public TextTableSO TextTable => textTable;
        public string HeaderKey => headerKey;
        public string TitleKey => titleKey;
        public string DescriptionKey => descriptionKey;
        public bool TriggersCheckpointOnComplete => triggersCheckpointOnComplete;
        public ObjectiveDefinitionSO NextObjective => nextObjective;

        public string ResolveHeader() => TextLookup.Resolve(headerKey, textTable);
        public string ResolveTitle() => TextLookup.Resolve(titleKey, textTable);
        public string ResolveDescription() => TextLookup.Resolve(descriptionKey, textTable);
    }
}
