using System;
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA
{
    [Serializable]
    public struct BoolFlagEntry
    {
        public string key;
        public bool value;
    }

    [Serializable]
    public struct IntFlagEntry
    {
        public string key;
        public int value;
    }

    [Serializable]
    public struct StringFlagEntry
    {
        public string key;
        public string value;
    }

    [Serializable]
    public sealed class NarrativeFlagSnapshot
    {
        public BoolFlagEntry[] boolFlags = Array.Empty<BoolFlagEntry>();
        public IntFlagEntry[] intFlags = Array.Empty<IntFlagEntry>();
        public StringFlagEntry[] stringFlags = Array.Empty<StringFlagEntry>();
    }

    /// <summary>
    /// Registro persistente y serializable de banderas narrativas (bool, int, string).
    /// Permite disparar eventos de historia, progresión y Unease por progreso real.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class NarrativeFlags : MonoBehaviour
    {
        public static NarrativeFlags Instance { get; private set; }

        private readonly Dictionary<string, bool> boolFlags = new Dictionary<string, bool>(StringComparer.Ordinal);
        private readonly Dictionary<string, int> intFlags = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly Dictionary<string, string> stringFlags = new Dictionary<string, string>(StringComparer.Ordinal);

        public event Action<string> OnFlagChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            EnsureInstance();
        }

        public static NarrativeFlags EnsureInstance()
        {
            if (Instance != null) return Instance;

            GameObject go = new GameObject("[MUUKIA] NarrativeFlags");
            DontDestroyOnLoad(go);
            return go.AddComponent<NarrativeFlags>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void SetFlag(string key, bool value = true)
        {
            if (string.IsNullOrEmpty(key)) return;
            if (boolFlags.TryGetValue(key, out bool current) && current == value) return;

            boolFlags[key] = value;
            OnFlagChanged?.Invoke(key);
        }

        public bool HasFlag(string key) => GetBool(key, false);

        public bool GetBool(string key, bool defaultValue = false)
        {
            if (string.IsNullOrEmpty(key)) return defaultValue;
            return boolFlags.TryGetValue(key, out bool val) ? val : defaultValue;
        }

        public void SetInt(string key, int value)
        {
            if (string.IsNullOrEmpty(key)) return;
            if (intFlags.TryGetValue(key, out int current) && current == value) return;

            intFlags[key] = value;
            OnFlagChanged?.Invoke(key);
        }

        public int GetInt(string key, int defaultValue = 0)
        {
            if (string.IsNullOrEmpty(key)) return defaultValue;
            return intFlags.TryGetValue(key, out int val) ? val : defaultValue;
        }

        public int IncrementInt(string key, int delta = 1)
        {
            int next = GetInt(key, 0) + delta;
            SetInt(key, next);
            return next;
        }

        public void SetString(string key, string value)
        {
            if (string.IsNullOrEmpty(key)) return;
            string normalized = value ?? string.Empty;
            if (stringFlags.TryGetValue(key, out string current) && current == normalized) return;

            stringFlags[key] = normalized;
            OnFlagChanged?.Invoke(key);
        }

        public string GetString(string key, string defaultValue = "")
        {
            if (string.IsNullOrEmpty(key)) return defaultValue;
            return stringFlags.TryGetValue(key, out string val) ? val : defaultValue;
        }

        public NarrativeFlagSnapshot ExportSnapshot()
        {
            var snapshot = new NarrativeFlagSnapshot
            {
                boolFlags = new BoolFlagEntry[boolFlags.Count],
                intFlags = new IntFlagEntry[intFlags.Count],
                stringFlags = new StringFlagEntry[stringFlags.Count]
            };

            int i = 0;
            foreach (KeyValuePair<string, bool> kvp in boolFlags)
            {
                snapshot.boolFlags[i++] = new BoolFlagEntry { key = kvp.Key, value = kvp.Value };
            }

            i = 0;
            foreach (KeyValuePair<string, int> kvp in intFlags)
            {
                snapshot.intFlags[i++] = new IntFlagEntry { key = kvp.Key, value = kvp.Value };
            }

            i = 0;
            foreach (KeyValuePair<string, string> kvp in stringFlags)
            {
                snapshot.stringFlags[i++] = new StringFlagEntry { key = kvp.Key, value = kvp.Value };
            }

            return snapshot;
        }

        public void ImportSnapshot(NarrativeFlagSnapshot snapshot)
        {
            ClearAll();
            if (snapshot == null) return;

            if (snapshot.boolFlags != null)
            {
                for (int i = 0; i < snapshot.boolFlags.Length; i++)
                {
                    if (!string.IsNullOrEmpty(snapshot.boolFlags[i].key))
                    {
                        boolFlags[snapshot.boolFlags[i].key] = snapshot.boolFlags[i].value;
                    }
                }
            }

            if (snapshot.intFlags != null)
            {
                for (int i = 0; i < snapshot.intFlags.Length; i++)
                {
                    if (!string.IsNullOrEmpty(snapshot.intFlags[i].key))
                    {
                        intFlags[snapshot.intFlags[i].key] = snapshot.intFlags[i].value;
                    }
                }
            }

            if (snapshot.stringFlags != null)
            {
                for (int i = 0; i < snapshot.stringFlags.Length; i++)
                {
                    if (!string.IsNullOrEmpty(snapshot.stringFlags[i].key))
                    {
                        stringFlags[snapshot.stringFlags[i].key] = snapshot.stringFlags[i].value ?? string.Empty;
                    }
                }
            }
        }

        public void ClearAll()
        {
            boolFlags.Clear();
            intFlags.Clear();
            stringFlags.Clear();
        }
    }
}
