#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Validador de completitud de guion: detecta líneas o claves con "[PENDIENTE DE GUION]",
    /// genera Assets/_Project/Docs/SCRIPT_COMPLETENESS.md y falla en builds de release si queda pendiente alguno.
    /// </summary>
    public static class ScriptCompletenessValidator
    {
        public const string PendingMarker = "[PENDIENTE DE GUION]";
        public const string ReportPath = "Assets/_Project/Docs/SCRIPT_COMPLETENESS.md";

        [MenuItem("MUUKIA/Build/Validar Guion Release")]
        public static void ValidateReleaseMenu()
        {
            bool ok = Run(failOnPending: true, out List<string> pending);
            string msg = ok
                ? "Validación de guion Release: PASS (0 textos pendientes)."
                : $"Validación de guion Release: FAIL ({pending.Count} textos pendientes). Ver {ReportPath}.";
            if (!Application.isBatchMode)
            {
                EditorUtility.DisplayDialog("MUUKIA — ScriptCompleteness", msg, "Aceptar");
            }
        }

        public static bool Run(bool failOnPending, out List<string> pendingItems)
        {
            pendingItems = CollectPendingEntries();
            WriteReport(pendingItems, failOnPending);

            if (pendingItems.Count == 0)
            {
                Debug.Log($"[MUUKIA ScriptCompleteness] PASS (0 elementos pendientes). Reporte: {ReportPath}");
                return true;
            }

            string summary = $"[MUUKIA ScriptCompleteness] {(failOnPending ? "FAIL" : "PENDIENTE")}: {pendingItems.Count} elemento(s) con '{PendingMarker}'. Ver {ReportPath}.";
            if (failOnPending)
            {
                Debug.LogError(summary);
                return false;
            }

            Debug.Log(summary);
            return true;
        }

        public static List<string> CollectPendingEntries()
        {
            var findings = new List<string>();
            TextTableSO masterTable = AssetDatabase.LoadAssetAtPath<TextTableSO>(
                ScriptableObjectFactory.TextDir + "/SO_TextTable_Master.asset");

            if (masterTable != null && masterTable.Entries != null)
            {
                for (int i = 0; i < masterTable.Entries.Count; i++)
                {
                    TextEntry entry = masterTable.Entries[i];
                    if (entry == null) continue;
                    if (ContainsPendingMarker(entry.es) || ContainsPendingMarker(entry.en))
                    {
                        findings.Add($"TextTable '{masterTable.name}' clave `{entry.key}`: {entry.es}");
                    }
                }
            }

            string[] assetGuids = AssetDatabase.FindAssets("t:ScriptableObject", new[] { "Assets/_Project" });
            for (int i = 0; i < assetGuids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(assetGuids[i]);
                ScriptableObject asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
                if (asset == null) continue;

                if (asset is DialogueSequenceSO dlg && dlg.steps != null)
                {
                    for (int s = 0; s < dlg.steps.Count; s++)
                    {
                        DialogueStep step = dlg.steps[s];
                        if (step == null || step.stepType != DialogueStepType.Line) continue;
                        string resolved = TextLookup.Resolve(step.textKey, dlg.textTable != null ? dlg.textTable : masterTable, step.fallbackText);
                        TextTableSO tbl = dlg.textTable != null ? dlg.textTable : masterTable;
                        if (ContainsPendingMarker(step.fallbackText) || ContainsPendingMarker(resolved) || IsUnresolvedKey(step.textKey, tbl, resolved))
                        {
                            findings.Add($"Dialogue `{path}` paso #{s} (`{step.textKey}`): {resolved}");
                        }
                    }
                }
                else if (asset is ObjectiveDefinitionSO obj)
                {
                    TextTableSO tbl = obj.TextTable != null ? obj.TextTable : masterTable;
                    string title = TextLookup.Resolve(obj.TitleKey, tbl);
                    string desc = TextLookup.Resolve(obj.DescriptionKey, tbl);
                    if (ContainsPendingMarker(title) || ContainsPendingMarker(desc)
                        || IsUnresolvedKey(obj.TitleKey, tbl, title) || IsUnresolvedKey(obj.DescriptionKey, tbl, desc))
                    {
                        findings.Add($"Objective `{path}` (`{obj.ObjectiveId}`): {title} — {desc}");
                    }
                }
                else if (asset is DiaryEntrySO diary)
                {
                    TextTableSO tbl = diary.TextTable != null ? diary.TextTable : masterTable;
                    string title = TextLookup.Resolve(diary.TitleKey, tbl);
                    string body = TextLookup.Resolve(diary.BodyKey, tbl);
                    if (diary.PendingScriptContent || ContainsPendingMarker(title) || ContainsPendingMarker(body)
                        || IsUnresolvedKey(diary.TitleKey, tbl, title) || IsUnresolvedKey(diary.BodyKey, tbl, body))
                    {
                        findings.Add($"DiaryEntry `{path}` (`{diary.EntryId}`): {title}");
                    }
                }
                else if (asset is ClueDefinitionSO clue)
                {
                    TextTableSO tbl = clue.TextTable != null ? clue.TextTable : masterTable;
                    string title = clue.ResolveTitle();
                    string body = clue.ResolveContent();
                    if (ContainsPendingMarker(title) || ContainsPendingMarker(body)
                        || IsUnresolvedKey(clue.TitleKey, tbl, title) || IsUnresolvedKey(clue.ContentKey, tbl, body))
                    {
                        findings.Add($"Clue `{path}` (`{clue.ClueId}`): {title}");
                    }
                }
                else if (asset is PhoneMessageSO msg)
                {
                    TextTableSO tbl = msg.TextTable != null ? msg.TextTable : masterTable;
                    string body = TextLookup.Resolve(msg.BodyKey, tbl);
                    if (ContainsPendingMarker(body) || IsUnresolvedKey(msg.BodyKey, tbl, body))
                    {
                        findings.Add($"PhoneMessage `{path}` (`{msg.MessageId}`): {body}");
                    }
                }
            }

            return findings;
        }

        public static bool IsUnresolvedKey(string key, TextTableSO tbl, string resolved)
        {
            if (string.IsNullOrWhiteSpace(key)) return false;
            if (resolved == TextLookup.MissingTextPlaceholder) return true;
            return tbl == null || !tbl.HasKey(key);
        }

        public static bool ContainsPendingMarker(string text)
        {
            return !string.IsNullOrEmpty(text)
                && text.IndexOf(PendingMarker, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static void WriteReport(List<string> pending, bool failOnPending)
        {
            BuildReflect.EnsureDir("Assets/_Project/Docs");
            var sb = new StringBuilder();
            sb.AppendLine("# MUUKIA — Reporte de Completitud de Guion (`ScriptCompleteness`)");
            sb.AppendLine();
            sb.AppendLine($"- **Fecha:** `{DateTime.Now:yyyy-MM-dd HH:mm:ss}`");
            sb.AppendLine($"- **Modo:** `{(failOnPending ? "Release (bloqueante)" : "Desarrollo (informativo)")}`");
            sb.AppendLine($"- **Textos pendientes (`{PendingMarker}`):** `{pending.Count}`");
            sb.AppendLine();
            sb.AppendLine("## Elementos pendientes de guion del autor");
            if (pending.Count == 0)
            {
                sb.AppendLine("- Ninguno (0).");
            }
            else
            {
                for (int i = 0; i < pending.Count; i++)
                {
                    sb.AppendLine($"- {pending[i]}");
                }
            }

            File.WriteAllText(ReportPath, sb.ToString(), new UTF8Encoding(false));
        }
    }
}
#endif
