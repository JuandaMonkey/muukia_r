using System;
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Diario de notas y evidencias grabadas de Gustavo; persiste en SaveData / CheckpointSystem.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DiarySystem : MonoBehaviour
    {
        public static DiarySystem Instance { get; private set; }

        [SerializeField] private List<DiaryEntrySO> entryCatalog = new List<DiaryEntrySO>();

        private readonly Dictionary<string, DiaryEntrySO> catalogById = new Dictionary<string, DiaryEntrySO>(StringComparer.Ordinal);
        private readonly HashSet<string> unlockedEntryIds = new HashSet<string>(StringComparer.Ordinal);
        private readonly List<DiaryEntrySO> unlockedEntries = new List<DiaryEntrySO>();

        public IReadOnlyList<DiaryEntrySO> UnlockedEntries => unlockedEntries;
        public int EntryCount => unlockedEntryIds.Count;

        public event Action<DiaryEntrySO> OnEntryAdded;
        public event Action OnDiaryRestored;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            EnsureInstance();
        }

        public static DiarySystem EnsureInstance()
        {
            if (Instance != null) return Instance;
            GameObject go = new GameObject("[MUUKIA] DiarySystem");
            DontDestroyOnLoad(go);
            return go.AddComponent<DiarySystem>();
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

        public void RegisterEntry(DiaryEntrySO entry)
        {
            if (entry == null || string.IsNullOrEmpty(entry.EntryId)) return;
            catalogById[entry.EntryId] = entry;
        }

        public bool UnlockEntry(DiaryEntrySO entry)
        {
            if (entry == null || string.IsNullOrEmpty(entry.EntryId)) return false;
            RegisterEntry(entry);
            if (!unlockedEntryIds.Add(entry.EntryId)) return false;

            unlockedEntries.Add(entry);
            OnEntryAdded?.Invoke(entry);
            return true;
        }

        public bool UnlockEntryById(string entryId)
        {
            if (string.IsNullOrEmpty(entryId)) return false;
            if (catalogById.TryGetValue(entryId, out DiaryEntrySO def))
            {
                return UnlockEntry(def);
            }
            return unlockedEntryIds.Add(entryId);
        }

        public bool HasEntry(string entryId)
        {
            return !string.IsNullOrEmpty(entryId) && unlockedEntryIds.Contains(entryId);
        }

        public string[] ExportEntryIds()
        {
            string[] ids = new string[unlockedEntryIds.Count];
            unlockedEntryIds.CopyTo(ids);
            return ids;
        }

        public void ImportEntryIds(string[] ids)
        {
            ClearAll();
            if (ids == null) return;

            for (int i = 0; i < ids.Length; i++)
            {
                string id = ids[i];
                if (string.IsNullOrEmpty(id)) continue;
                if (unlockedEntryIds.Add(id) && catalogById.TryGetValue(id, out DiaryEntrySO def))
                {
                    unlockedEntries.Add(def);
                }
            }
            OnDiaryRestored?.Invoke();
        }

        public void ClearAll()
        {
            unlockedEntryIds.Clear();
            unlockedEntries.Clear();
        }

        private void RebuildCatalog()
        {
            catalogById.Clear();
            for (int i = 0; i < entryCatalog.Count; i++)
            {
                RegisterEntry(entryCatalog[i]);
            }
        }
    }
}
