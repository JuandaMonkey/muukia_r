#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using MUUKIA;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Auditoría de claves de localización: recorre todos los ObjectiveDefinitionSO, DialogueSequenceSO,
    /// DialogueSequenceAsset, DiaryEntrySO y PhoneMessageSO del proyecto, compara cada clave con la tabla ES
    /// y genera Assets/_Project/Docs/LOCALIZATION_AUDIT.md.
    /// </summary>
    public static class LocalizationAuditTool
    {
        public const string ReportPath = "Assets/_Project/Docs/LOCALIZATION_AUDIT.md";
        public const string MasterTablePath = "Assets/_Project/ScriptableObjects/Localization/SO_TextTable_Master.asset";

        [MenuItem("MUUKIA/Build/Auditar Claves de Localización", priority = 40)]
        public static void RunAuditMenu()
        {
            bool ok = RunAudit(out string summary);
            EditorUtility.DisplayDialog("MUUKIA — Auditoría de Localización", summary, "Aceptar");
        }

        public static void RunAuditBatch()
        {
            bool ok = RunAudit(out _);
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        public static bool RunAudit(out string summary)
        {
            TextTableSO master = AssetDatabase.LoadAssetAtPath<TextTableSO>(MasterTablePath);
            var exactEs = new Dictionary<string, string>(StringComparer.Ordinal);
            var normEs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            void IndexTable(TextTableSO t)
            {
                if (t == null || t.Entries == null) return;
                for (int i = 0; i < t.Entries.Count; i++)
                {
                    var e = t.Entries[i];
                    if (e == null || string.IsNullOrEmpty(e.key)) continue;
                    if (!exactEs.ContainsKey(e.key) || string.IsNullOrEmpty(exactEs[e.key]))
                        exactEs[e.key] = e.es ?? string.Empty;
                    string n = TextLookup.NormalizeKey(e.key);
                    if (!normEs.ContainsKey(n)) normEs[n] = e.key;
                }
            }

            IndexTable(master);
            foreach (string guid in AssetDatabase.FindAssets("t:TextTableSO", new[] { "Assets/_Project" }))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                IndexTable(AssetDatabase.LoadAssetAtPath<TextTableSO>(p));
            }

            var usedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var missing = new List<(string asset, string field, string key)>();
            var formatDiff = new List<(string asset, string field, string key, string matched)>();

            void CheckKey(string assetPath, string field, string key)
            {
                if (string.IsNullOrEmpty(key)) return;
                usedKeys.Add(key);
                if (exactEs.TryGetValue(key, out string val) && !string.IsNullOrEmpty(val)) return;
                string n = TextLookup.NormalizeKey(key);
                if (normEs.TryGetValue(n, out string canonical) && !string.IsNullOrEmpty(exactEs[canonical]))
                {
                    formatDiff.Add((assetPath, field, key, canonical));
                    return;
                }
                missing.Add((assetPath, field, key));
            }

            foreach (string guid in AssetDatabase.FindAssets("t:ObjectiveDefinitionSO", new[] { "Assets/_Project" }))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                var obj = AssetDatabase.LoadAssetAtPath<ObjectiveDefinitionSO>(p);
                if (obj == null) continue;
                CheckKey(p, "headerKey", obj.HeaderKey);
                CheckKey(p, "titleKey", obj.TitleKey);
                CheckKey(p, "descriptionKey", obj.DescriptionKey);
            }

            foreach (string guid in AssetDatabase.FindAssets("t:DialogueSequenceSO", new[] { "Assets/_Project" }))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                var seq = AssetDatabase.LoadAssetAtPath<DialogueSequenceSO>(p);
                if (seq == null || seq.steps == null) continue;
                for (int i = 0; i < seq.steps.Count; i++)
                {
                    var st = seq.steps[i];
                    if (st == null || st.stepType != DialogueStepType.Line) continue;
                    CheckKey(p, $"steps[{i}].speakerKey", st.speakerKey);
                    CheckKey(p, $"steps[{i}].textKey", st.textKey);
                }
            }

            foreach (string guid in AssetDatabase.FindAssets("t:DiaryEntrySO", new[] { "Assets/_Project" }))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                var d = AssetDatabase.LoadAssetAtPath<DiaryEntrySO>(p);
                if (d == null) continue;
                CheckKey(p, "titleKey", d.TitleKey);
                CheckKey(p, "bodyKey", d.BodyKey);
            }

            foreach (string guid in AssetDatabase.FindAssets("t:PhoneMessageSO", new[] { "Assets/_Project" }))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                var pm = AssetDatabase.LoadAssetAtPath<PhoneMessageSO>(p);
                if (pm == null) continue;
                CheckKey(p, "senderKey", pm.SenderKey);
                CheckKey(p, "bodyKey", pm.BodyKey);
            }

            var orphans = new List<string>();
            foreach (string k in exactEs.Keys)
            {
                if (!usedKeys.Contains(k) && !k.StartsWith("ui.", StringComparison.Ordinal)
                    && !k.StartsWith("scene.", StringComparison.Ordinal)
                    && !k.StartsWith("dlg.", StringComparison.Ordinal)
                    && !k.StartsWith("speaker.", StringComparison.Ordinal)
                    && !k.StartsWith("ch01.", StringComparison.Ordinal))
                {
                    orphans.Add(k);
                }
            }

            bool hasBoot = AssetDatabase.LoadAssetAtPath<LocalizationBootstrapSO>(LocalizationRegistry.BootstrapResourcePath) != null;

            var sb = new StringBuilder();
            sb.AppendLine("# MUUKIA — Auditoría de Localización (`LOCALIZATION_AUDIT.md`)");
            sb.AppendLine();
            sb.AppendLine($"- **Tabla maestra:** `{MasterTablePath}` ({exactEs.Count} entradas)");
            sb.AppendLine($"- **Bootstrap garantizado en Resources:** {(hasBoot ? "OK (`SO_LocalizationBootstrap.asset`)" : "FALTA")}");
            sb.AppendLine($"- **Claves faltantes en ES:** {missing.Count}");
            sb.AppendLine($"- **Diferencias de formato (normalizadas):** {formatDiff.Count}");
            sb.AppendLine($"- **Entradas huérfanas de SO:** {orphans.Count}");
            sb.AppendLine();
            if (missing.Count > 0)
            {
                sb.AppendLine("## Claves sin entrada ES");
                foreach (var m in missing) sb.AppendLine($"- `{m.key}` en `{m.asset}` (`{m.field}`)");
                sb.AppendLine();
            }
            if (formatDiff.Count > 0)
            {
                sb.AppendLine("## Diferencias de formato");
                foreach (var f in formatDiff) sb.AppendLine($"- `{f.key}` → `{f.matched}` en `{f.asset}` (`{f.field}`)");
                sb.AppendLine();
            }
            if (orphans.Count > 0)
            {
                sb.AppendLine("## Entradas huérfanas");
                foreach (string o in orphans) sb.AppendLine($"- `{o}`");
            }

            File.WriteAllText(ReportPath, sb.ToString(), new UTF8Encoding(false));
            AssetDatabase.Refresh();
            summary = $"[LocalizationAudit] Missing={missing.Count}, FormatDiff={formatDiff.Count}, Bootstrap={(hasBoot ? "OK" : "MISSING")}";
            if (missing.Count > 0 || !hasBoot) Debug.LogError(summary);
            else Debug.Log(summary);
            return missing.Count == 0 && hasBoot;
        }
    }
}
#endif
