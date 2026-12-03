using System;
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Registro genérico de pistas descubiertas (documentos, fotos, audios y cintas VHS).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ClueSystem : MonoBehaviour
    {
        public static ClueSystem Instance { get; private set; }

        [Header("Catálogo Registrado")]
        [SerializeField] private List<ClueDefinitionSO> clueCatalog = new List<ClueDefinitionSO>();

        private readonly Dictionary<string, ClueDefinitionSO> catalogById = new Dictionary<string, ClueDefinitionSO>(StringComparer.Ordinal);
        private readonly HashSet<string> discoveredIds = new HashSet<string>(StringComparer.Ordinal);
        private readonly List<ClueDefinitionSO> discoveredClues = new List<ClueDefinitionSO>();

        public IReadOnlyList<ClueDefinitionSO> DiscoveredClues => discoveredClues;
        public int TotalDiscoveredCount => discoveredIds.Count;

        public event Action<ClueDefinitionSO> OnClueDiscovered;
        public event Action OnClueStateRestored;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            EnsureInstance();
        }

        public static ClueSystem EnsureInstance()
        {
            if (Instance != null) return Instance;

            GameObject go = new GameObject("[MUUKIA] ClueSystem");
            DontDestroyOnLoad(go);
            return go.AddComponent<ClueSystem>();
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

        public void RegisterClue(ClueDefinitionSO definition)
        {
            if (definition == null || string.IsNullOrEmpty(definition.ClueId)) return;
            catalogById[definition.ClueId] = definition;
        }

        public bool DiscoverClue(ClueDefinitionSO definition)
        {
            if (definition == null || string.IsNullOrEmpty(definition.ClueId)) return false;

            RegisterClue(definition);
            if (!discoveredIds.Add(definition.ClueId)) return false;

            discoveredClues.Add(definition);
            ApplyDiscoveryEffects(definition);
            OnClueDiscovered?.Invoke(definition);
            return true;
        }

        public bool DiscoverClueById(string clueId)
        {
            if (string.IsNullOrEmpty(clueId)) return false;
            if (catalogById.TryGetValue(clueId, out ClueDefinitionSO definition))
            {
                return DiscoverClue(definition);
            }

            return discoveredIds.Add(clueId);
        }

        public bool HasDiscovered(string clueId)
        {
            return !string.IsNullOrEmpty(clueId) && discoveredIds.Contains(clueId);
        }

        public int GetDiscoveredCount(ClueType? filterType = null)
        {
            if (!filterType.HasValue) return discoveredClues.Count;

            int count = 0;
            for (int i = 0; i < discoveredClues.Count; i++)
            {
                if (discoveredClues[i] != null && discoveredClues[i].Type == filterType.Value)
                {
                    count++;
                }
            }
            return count;
        }

        public string[] ExportDiscoveredIds()
        {
            string[] ids = new string[discoveredIds.Count];
            discoveredIds.CopyTo(ids);
            return ids;
        }

        public void ImportDiscoveredIds(string[] ids)
        {
            ClearAll();
            if (ids == null) return;

            for (int i = 0; i < ids.Length; i++)
            {
                string id = ids[i];
                if (string.IsNullOrEmpty(id)) continue;

                if (discoveredIds.Add(id) && catalogById.TryGetValue(id, out ClueDefinitionSO def))
                {
                    discoveredClues.Add(def);
                }
            }

            OnClueStateRestored?.Invoke();
        }

        public void ClearAll()
        {
            discoveredIds.Clear();
            discoveredClues.Clear();
        }

        private void ApplyDiscoveryEffects(ClueDefinitionSO definition)
        {
            if (!string.IsNullOrEmpty(definition.FlagOnDiscover))
            {
                NarrativeFlags.EnsureInstance().SetFlag(definition.FlagOnDiscover, true);
            }

            if (definition.ObjectiveToComplete != null)
            {
                ObjectiveSystem.EnsureInstance().CompleteObjective(definition.ObjectiveToComplete);
            }

            if (definition.ObjectiveToActivate != null)
            {
                ObjectiveSystem.EnsureInstance().ActivateObjective(definition.ObjectiveToActivate);
            }
        }

        private void RebuildCatalog()
        {
            catalogById.Clear();
            for (int i = 0; i < clueCatalog.Count; i++)
            {
                RegisterClue(clueCatalog[i]);
            }
        }
    }
}
