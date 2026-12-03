using System;
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Estado en tiempo de ejecución de un objetivo activo.
    /// </summary>
    public sealed class ObjectiveState
    {
        public string ObjectiveId;
        public string HeaderKey;
        public string TitleKey;
        public string DescriptionKey;
        public bool IsOptional;
        public TextTableSO TextTable;
        public ObjectiveDefinitionSO Definition;

        public string ResolveHeader() => TextLookup.Resolve(HeaderKey, TextTable);
        public string ResolveTitle() => TextLookup.Resolve(TitleKey, TextTable);
        public string ResolveDescription() => TextLookup.Resolve(DescriptionKey, TextTable);
    }

    /// <summary>
    /// Sistema genérico de objetivos activos, opcionales y completados sin lógica ni textos propios de escena.
    /// Reemplaza al antiguo PrologueObjectiveManager acoplado a enum e UI legacy.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ObjectiveSystem : MonoBehaviour
    {
        public static ObjectiveSystem Instance { get; private set; }

        [Header("Catálogo Registrado")]
        [SerializeField] private List<ObjectiveDefinitionSO> registeredDefinitions = new List<ObjectiveDefinitionSO>();

        private readonly Dictionary<string, ObjectiveDefinitionSO> catalogById = new Dictionary<string, ObjectiveDefinitionSO>(StringComparer.Ordinal);
        private readonly List<ObjectiveState> activeObjectives = new List<ObjectiveState>();
        private readonly HashSet<string> completedObjectiveIds = new HashSet<string>(StringComparer.Ordinal);
        private string primaryObjectiveId = string.Empty;

        public string PrimaryObjectiveId => primaryObjectiveId;
        public IReadOnlyList<ObjectiveState> ActiveObjectives => activeObjectives;

        public event Action<ObjectiveState> OnObjectiveActivated;
        public event Action<string> OnObjectiveCompleted;
        public event Action<ObjectiveState> OnPrimaryObjectiveChanged;
        public event Action OnObjectivesCleared;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            EnsureInstance();
        }

        public static ObjectiveSystem EnsureInstance()
        {
            if (Instance != null) return Instance;

            GameObject go = new GameObject("[MUUKIA] ObjectiveSystem");
            DontDestroyOnLoad(go);
            return go.AddComponent<ObjectiveSystem>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            RebuildCatalog();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void RegisterDefinition(ObjectiveDefinitionSO definition)
        {
            if (definition == null || string.IsNullOrEmpty(definition.ObjectiveId)) return;
            catalogById[definition.ObjectiveId] = definition;
        }

        public void ActivateObjective(ObjectiveDefinitionSO definition, bool setAsPrimary = true)
        {
            if (definition == null || string.IsNullOrEmpty(definition.ObjectiveId)) return;

            RegisterDefinition(definition);
            ActivateObjectiveInternal(
                definition.ObjectiveId,
                definition.HeaderKey,
                definition.TitleKey,
                definition.DescriptionKey,
                definition.IsOptional,
                definition.TextTable,
                definition,
                setAsPrimary);
        }

        public void ActivateObjectiveById(
            string objectiveId,
            string titleKey = "",
            string descriptionKey = "",
            string headerKey = "ui.objective.header",
            bool isOptional = false,
            bool setAsPrimary = true)
        {
            if (string.IsNullOrEmpty(objectiveId)) return;

            if (catalogById.TryGetValue(objectiveId, out ObjectiveDefinitionSO def))
            {
                ActivateObjective(def, setAsPrimary);
                return;
            }

            ActivateObjectiveInternal(
                objectiveId,
                headerKey,
                string.IsNullOrEmpty(titleKey) ? objectiveId : titleKey,
                string.IsNullOrEmpty(descriptionKey) ? objectiveId : descriptionKey,
                isOptional,
                null,
                null,
                setAsPrimary);
        }

        private void ActivateObjectiveInternal(
            string id,
            string headerKey,
            string titleKey,
            string descriptionKey,
            bool isOptional,
            TextTableSO textTable,
            ObjectiveDefinitionSO definition,
            bool setAsPrimary)
        {
            if (completedObjectiveIds.Contains(id)) return;

            ObjectiveState existing = FindActive(id);
            if (existing == null)
            {
                existing = new ObjectiveState
                {
                    ObjectiveId = id,
                    HeaderKey = headerKey,
                    TitleKey = titleKey,
                    DescriptionKey = descriptionKey,
                    IsOptional = isOptional,
                    TextTable = textTable,
                    Definition = definition
                };
                activeObjectives.Add(existing);
                OnObjectiveActivated?.Invoke(existing);
            }

            if (setAsPrimary || string.IsNullOrEmpty(primaryObjectiveId))
            {
                primaryObjectiveId = id;
                OnPrimaryObjectiveChanged?.Invoke(existing);
            }
        }

        public void CompleteObjective(string objectiveId, bool autoActivateNext = true)
        {
            if (string.IsNullOrEmpty(objectiveId)) return;

            ObjectiveState removed = FindActive(objectiveId);
            ObjectiveDefinitionSO def = removed != null ? removed.Definition : null;
            if (def == null) catalogById.TryGetValue(objectiveId, out def);

            if (removed != null)
            {
                activeObjectives.Remove(removed);
            }

            bool addedToCompleted = completedObjectiveIds.Add(objectiveId);
            if (removed != null || addedToCompleted)
            {
                OnObjectiveCompleted?.Invoke(objectiveId);
            }

            if (def != null && def.TriggersCheckpointOnComplete && CheckpointSystem.Instance != null)
            {
                CheckpointSystem.Instance.SaveCheckpoint();
            }

            bool wasPrimary = primaryObjectiveId == objectiveId;
            if (wasPrimary)
            {
                primaryObjectiveId = string.Empty;
            }

            if (autoActivateNext && def != null && def.NextObjective != null)
            {
                ActivateObjective(def.NextObjective, setAsPrimary: true);
                return;
            }

            if (wasPrimary)
            {
                ObjectiveState nextPrimary = SelectFallbackPrimary();
                primaryObjectiveId = nextPrimary != null ? nextPrimary.ObjectiveId : string.Empty;
                OnPrimaryObjectiveChanged?.Invoke(nextPrimary);
            }
        }

        public void CompleteObjective(ObjectiveDefinitionSO definition, bool autoActivateNext = true)
        {
            if (definition == null) return;
            RegisterDefinition(definition);
            CompleteObjective(definition.ObjectiveId, autoActivateNext);
        }

        public void HidePrimaryObjective()
        {
            primaryObjectiveId = string.Empty;
            OnPrimaryObjectiveChanged?.Invoke(null);
        }

        public bool IsObjectiveActive(string objectiveId) => FindActive(objectiveId) != null;

        public bool IsObjectiveCompleted(string objectiveId)
        {
            return !string.IsNullOrEmpty(objectiveId) && completedObjectiveIds.Contains(objectiveId);
        }

        public bool TryGetPrimaryObjective(out ObjectiveState primary)
        {
            primary = FindActive(primaryObjectiveId);
            return primary != null;
        }

        public void ExportState(out string primaryId, out string[] activeIds, out string[] completedIdsArray)
        {
            primaryId = primaryObjectiveId;

            activeIds = new string[activeObjectives.Count];
            for (int i = 0; i < activeObjectives.Count; i++)
            {
                activeIds[i] = activeObjectives[i].ObjectiveId;
            }

            completedIdsArray = new string[completedObjectiveIds.Count];
            completedObjectiveIds.CopyTo(completedIdsArray);
        }

        public void ImportState(string primaryId, string[] activeIds, string[] completedIdsArray)
        {
            ClearAll();

            if (completedIdsArray != null)
            {
                for (int i = 0; i < completedIdsArray.Length; i++)
                {
                    if (!string.IsNullOrEmpty(completedIdsArray[i]))
                    {
                        completedObjectiveIds.Add(completedIdsArray[i]);
                    }
                }
            }

            if (activeIds != null)
            {
                for (int i = 0; i < activeIds.Length; i++)
                {
                    ActivateObjectiveById(activeIds[i], setAsPrimary: false);
                }
            }

            if (!string.IsNullOrEmpty(primaryId) && FindActive(primaryId) != null)
            {
                primaryObjectiveId = primaryId;
            }
            else
            {
                ObjectiveState fallback = SelectFallbackPrimary();
                primaryObjectiveId = fallback != null ? fallback.ObjectiveId : string.Empty;
            }

            OnPrimaryObjectiveChanged?.Invoke(FindActive(primaryObjectiveId));
        }

        public void ClearAll()
        {
            activeObjectives.Clear();
            completedObjectiveIds.Clear();
            primaryObjectiveId = string.Empty;
            OnObjectivesCleared?.Invoke();
            OnPrimaryObjectiveChanged?.Invoke(null);
        }

        private ObjectiveState FindActive(string objectiveId)
        {
            if (string.IsNullOrEmpty(objectiveId)) return null;
            for (int i = 0; i < activeObjectives.Count; i++)
            {
                if (activeObjectives[i].ObjectiveId == objectiveId)
                {
                    return activeObjectives[i];
                }
            }
            return null;
        }

        private ObjectiveState SelectFallbackPrimary()
        {
            for (int i = 0; i < activeObjectives.Count; i++)
            {
                if (!activeObjectives[i].IsOptional) return activeObjectives[i];
            }
            return activeObjectives.Count > 0 ? activeObjectives[0] : null;
        }

        private void RebuildCatalog()
        {
            catalogById.Clear();
            for (int i = 0; i < registeredDefinitions.Count; i++)
            {
                RegisterDefinition(registeredDefinitions[i]);
            }
        }
    }
}
