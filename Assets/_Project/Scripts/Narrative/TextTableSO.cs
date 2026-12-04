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
        [HideInInspector]
        public bool isProvisional;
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
        private int cachedCount = -1;

        public IReadOnlyList<TextEntry> Entries => entries;

        private void OnEnable()
        {
            cache = null;
            cachedCount = -1;
        }

        private void OnValidate()
        {
            cache = null;
            cachedCount = -1;
        }

        public bool HasKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return false;
            EnsureCache();
            return cache.ContainsKey(key.Trim()) || cache.ContainsKey(TextLookup.NormalizeKey(key));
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
            if (cache != null && cachedCount == entries.Count) return;
            cachedCount = entries.Count;

            cache = new Dictionary<string, TextEntry>(entries.Count * 2, StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < entries.Count; i++)
            {
                TextEntry entry = entries[i];
                if (entry == null || string.IsNullOrEmpty(entry.key)) continue;
                cache[entry.key.Trim()] = entry;
                string norm = TextLookup.NormalizeKey(entry.key);
                if (!cache.ContainsKey(norm)) cache[norm] = entry;
            }
        }
    }

    /// <summary>
    /// Servicio estático de resolución de textos por clave contra tablas ScriptableObject.
    /// Carga automáticamente SO_LocalizationBootstrap desde Resources para garantizar acceso en cualquier escena,
    /// normaliza claves y nunca devuelve una clave cruda al jugador.
    /// </summary>
    public static class TextLookup
    {
        private static readonly List<TextTableSO> RegisteredTables = new List<TextTableSO>();
        private static readonly HashSet<string> LoggedMissingKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private static bool bootstrapAttempted;

        public const string MissingTextPlaceholder = "[TEXTO PENDIENTE]";

        public static LanguageCode CurrentLanguage { get; set; } = LanguageCode.ES;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureBootstrapLoaded()
        {
            if (bootstrapAttempted) return;
            bootstrapAttempted = true;
            var boot = Resources.Load<LocalizationBootstrapSO>("SO_LocalizationBootstrap");
            if (boot != null && boot.masterTextTable != null)
            {
                RegisterTable(boot.masterTextTable);
            }
        }

        public static string NormalizeKey(string key)
        {
            if (string.IsNullOrEmpty(key)) return string.Empty;
            return key.Trim().Replace('_', '.').ToLowerInvariant();
        }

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

            EnsureBootstrapLoaded();
            string trimmed = key.Trim();
            string normalized = NormalizeKey(trimmed);

            if (TryResolveInTable(localTable, trimmed, normalized, out string localValue))
                return localValue;

            for (int i = RegisteredTables.Count - 1; i >= 0; i--)
            {
                TextTableSO table = RegisteredTables[i];
                if (table == null) { RegisteredTables.RemoveAt(i); continue; }
                if (TryResolveInTable(table, trimmed, normalized, out string value))
                    return value;
            }

            string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            string logId = sceneName + "|" + trimmed;
            if (LoggedMissingKeys.Add(logId))
            {
                Debug.LogError($"[MUUKIA TextLookup] Clave sin resolver '{trimmed}' en escena '{sceneName}'.");
            }

            if (!string.IsNullOrEmpty(fallbackIfMissing)) return fallbackIfMissing;
            return (Application.isEditor || Debug.isDebugBuild) ? MissingTextPlaceholder : "...";
        }

        private static bool TryResolveInTable(TextTableSO table, string trimmed, string normalized, out string value)
        {
            value = string.Empty;
            if (table == null) return false;
            return table.TryResolve(trimmed, CurrentLanguage, out value)
                || table.TryResolve(normalized, CurrentLanguage, out value);
        }
    }
}
