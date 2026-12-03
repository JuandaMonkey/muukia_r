using System;
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA
{
    public enum LanguageCode
    {
        ES = 0,
        EN = 1
    }

    [Serializable]
    public sealed class TextEntry
    {
        public string key;
        [TextArea(1, 4)]
        public string es;
        [TextArea(1, 4)]
        public string en;
    }

    /// <summary>
    /// Tabla de textos por clave (español base, preparada para inglés).
    /// Evita hardcodear textos o diálogos en código C#.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_TextTable_New", menuName = "MUUKIA/Narrative/Text Table")]
    public class TextTableSO : ScriptableObject
    {
        [SerializeField] private List<TextEntry> entries = new List<TextEntry>();

        private Dictionary<string, TextEntry> cache;

        public IReadOnlyList<TextEntry> Entries => entries;

        private void OnEnable()
        {
            cache = null;
        }

        private void OnValidate()
        {
            cache = null;
        }

        public bool TryResolve(string key, LanguageCode language, out string value)
        {
            value = string.Empty;
            if (string.IsNullOrEmpty(key)) return false;

            EnsureCache();
            if (!cache.TryGetValue(key, out TextEntry entry) || entry == null)
            {
                return false;
            }

            if (language == LanguageCode.EN && !string.IsNullOrEmpty(entry.en))
            {
                value = entry.en;
                return true;
            }

            value = !string.IsNullOrEmpty(entry.es) ? entry.es : entry.en;
            return !string.IsNullOrEmpty(value);
        }

        private void EnsureCache()
        {
            if (cache != null) return;

            cache = new Dictionary<string, TextEntry>(entries.Count, StringComparer.Ordinal);
            for (int i = 0; i < entries.Count; i++)
            {
                TextEntry entry = entries[i];
                if (entry == null || string.IsNullOrEmpty(entry.key)) continue;
                cache[entry.key] = entry;
            }
        }
    }

    /// <summary>
    /// Servicio estático de resolución de textos por clave contra tablas ScriptableObject.
    /// </summary>
    public static class TextLookup
    {
        private static readonly List<TextTableSO> RegisteredTables = new List<TextTableSO>();

        public static LanguageCode CurrentLanguage { get; set; } = LanguageCode.ES;

        public static void RegisterTable(TextTableSO table)
        {
            if (table != null && !RegisteredTables.Contains(table))
            {
                RegisteredTables.Add(table);
            }
        }

        public static void UnregisterTable(TextTableSO table)
        {
            if (table != null)
            {
                RegisteredTables.Remove(table);
            }
        }

        public static string Resolve(string key, TextTableSO localTable = null, string fallbackIfMissing = null)
        {
            if (string.IsNullOrEmpty(key))
            {
                return fallbackIfMissing ?? string.Empty;
            }

            if (localTable != null && localTable.TryResolve(key, CurrentLanguage, out string localValue))
            {
                return localValue;
            }

            for (int i = RegisteredTables.Count - 1; i >= 0; i--)
            {
                TextTableSO table = RegisteredTables[i];
                if (table == null)
                {
                    RegisteredTables.RemoveAt(i);
                    continue;
                }

                if (table.TryResolve(key, CurrentLanguage, out string value))
                {
                    return value;
                }
            }

            return !string.IsNullOrEmpty(fallbackIfMissing) ? fallbackIfMissing : key;
        }
    }
}
