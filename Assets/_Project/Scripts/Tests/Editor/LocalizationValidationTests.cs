using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.Tests.EditMode
{
    /// <summary>
    /// Valida que todas las claves de objetivos, diálogos, diario, pistas y teléfono
    /// existan en SO_TextTable_Master y nunca resuelvan a la clave cruda.
    /// </summary>
    public sealed class LocalizationValidationTests
    {
        private static readonly Regex RawKeyRegex = new Regex(@"^[a-z0-9_]+(\.[a-z0-9_]+)+$", RegexOptions.Compiled);

        [Test]
        public void LocalizationBootstrap_AndAllNarrativeKeys_ResolveInMasterTable()
        {
            LocalizationBootstrapSO bootstrap = Resources.Load<LocalizationBootstrapSO>(LocalizationBootstrapSO.ResourceName);
            Assert.NotNull(bootstrap, $"Falta Resources/{LocalizationBootstrapSO.ResourceName}.asset.");
            Assert.NotNull(bootstrap.MasterTextTable, "SO_LocalizationBootstrap.masterTextTable es null.");

            TextTableSO master = bootstrap.MasterTextTable;
            var missing = new List<string>();
            var rawKeyResults = new List<string>();

            string[] guids = AssetDatabase.FindAssets("t:ScriptableObject", new[] { "Assets/_Project" });
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                ScriptableObject so = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
                if (so == null) continue;

                if (so is ObjectiveDefinitionSO obj)
                {
                    TextTableSO tbl = obj.TextTable != null ? obj.TextTable : master;
                    CheckKey(path, "TitleKey", obj.TitleKey, tbl, master, missing, rawKeyResults);
                    CheckKey(path, "DescriptionKey", obj.DescriptionKey, tbl, master, missing, rawKeyResults);
                }
                else if (so is DialogueSequenceSO dlg && dlg.steps != null)
                {
                    TextTableSO tbl = dlg.textTable != null ? dlg.textTable : master;
                    for (int s = 0; s < dlg.steps.Count; s++)
                    {
                        DialogueStep step = dlg.steps[s];
                        if (step == null || step.stepType != DialogueStepType.Line) continue;
                        CheckKey(path, $"step[{s}].textKey", step.textKey, tbl, master, missing, rawKeyResults);
                    }
                }
                else if (so is DiaryEntrySO diary)
                {
                    TextTableSO tbl = diary.TextTable != null ? diary.TextTable : master;
                    CheckKey(path, "TitleKey", diary.TitleKey, tbl, master, missing, rawKeyResults);
                    CheckKey(path, "BodyKey", diary.BodyKey, tbl, master, missing, rawKeyResults);
                }
                else if (so is PhoneMessageSO msg)
                {
                    TextTableSO tbl = msg.TextTable != null ? msg.TextTable : master;
                    CheckKey(path, "BodyKey", msg.BodyKey, tbl, master, missing, rawKeyResults);
                }
                else if (so is ClueDefinitionSO clue)
                {
                    TextTableSO tbl = clue.TextTable != null ? clue.TextTable : master;
                    CheckKey(path, "TitleKey", clue.TitleKey, tbl, master, missing, rawKeyResults);
                    CheckKey(path, "ContentKey", clue.ContentKey, tbl, master, missing, rawKeyResults);
                }
            }

            Assert.IsEmpty(missing, "Claves faltantes en TextTable:\n" + string.Join("\n", missing));
            Assert.IsEmpty(rawKeyResults, "Claves resueltas como clave cruda:\n" + string.Join("\n", rawKeyResults));
        }

        private static void CheckKey(
            string assetPath,
            string field,
            string key,
            TextTableSO tbl,
            TextTableSO master,
            List<string> missing,
            List<string> rawKeyResults)
        {
            if (string.IsNullOrWhiteSpace(key)) return;
            TextTableSO resolvedTable = (tbl != null && tbl.HasKey(key)) ? tbl : ((master != null && master.HasKey(key)) ? master : null);
            if (resolvedTable == null)
            {
                missing.Add($"{assetPath} ({field}): '{key}'");
                return;
            }

            string resolved = TextLookup.Resolve(key, resolvedTable);
            if (resolved == TextLookup.MissingTextPlaceholder || RawKeyRegex.IsMatch(resolved))
            {
                rawKeyResults.Add($"{assetPath} ({field}): '{key}' -> '{resolved}'");
            }
        }
    }
}
