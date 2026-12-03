using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using MUUKIA;

namespace MUUKIA.Tests.EditMode
{
    /// <summary>
    /// Pruebas unitarias en EditMode para verificar orden del guion canon, pausas silenciosas,
    /// acción de sonrisa, espera por medicamentos, flag "gustavo_silencio_papa" y fallback EN→ES.
    /// </summary>
    public sealed class DialogueSystemTests
    {
        [Test]
        public void DialogueSequenceSO_PreservesStepOrderAndFatherSilenceFlag()
        {
            var seq = ScriptableObject.CreateInstance<DialogueSequenceSO>();
            seq.sequenceId = "Test_Canon_Order";

            seq.steps.Add(new DialogueStep { stepType = DialogueStepType.Line, speakerKey = "speaker.mama", fallbackText = "¿Cuántos días?" });
            seq.steps.Add(new DialogueStep { stepType = DialogueStepType.Pause, pauseSeconds = 2.5f });
            seq.steps.Add(new DialogueStep { stepType = DialogueStepType.WaitForInteraction, waitFlagKey = "ch01_s1_meds_arranged" });
            seq.steps.Add(new DialogueStep { stepType = DialogueStepType.Action, actionId = "mother_smile", actionDuration = 1.5f });
            seq.steps.Add(new DialogueStep { stepType = DialogueStepType.Pause, pauseSeconds = 3.0f });
            seq.steps.Add(new DialogueStep { stepType = DialogueStepType.SetFlag, setFlagKey = "gustavo_silencio_papa" });

            Assert.AreEqual(6, seq.steps.Count);
            Assert.AreEqual(DialogueStepType.Pause, seq.steps[1].stepType);
            Assert.AreEqual(2.5f, seq.steps[1].pauseSeconds, 0.01f);
            Assert.AreEqual(DialogueStepType.WaitForInteraction, seq.steps[2].stepType);
            Assert.AreEqual("ch01_s1_meds_arranged", seq.steps[2].waitFlagKey);
            Assert.AreEqual("mother_smile", seq.steps[3].actionId);
            Assert.AreEqual(3.0f, seq.steps[4].pauseSeconds, 0.01f);
            Assert.AreEqual("gustavo_silencio_papa", seq.steps[5].setFlagKey);

            Object.DestroyImmediate(seq);
        }

        [Test]
        public void TextLookup_FallsBackFromEmptyEnglishToSpanishBase()
        {
            var prevLang = TextLookup.CurrentLanguage;
            var table = ScriptableObject.CreateInstance<TextTableSO>();
            var so = new SerializedObject(table);
            var prop = so.FindProperty("entries");
            prop.InsertArrayElementAtIndex(0);
            var el = prop.GetArrayElementAtIndex(0);
            el.FindPropertyRelative("key").stringValue = "test.canon.fallback";
            el.FindPropertyRelative("es").stringValue = "No soy una niña, Gustavo.";
            el.FindPropertyRelative("en").stringValue = "";
            so.ApplyModifiedPropertiesWithoutUndo();

            TextLookup.CurrentLanguage = LanguageCode.EN;
            string resolved = TextLookup.Resolve("test.canon.fallback", table);
            Assert.AreEqual("No soy una niña, Gustavo.", resolved);

            TextLookup.CurrentLanguage = prevLang;
            Object.DestroyImmediate(table);
        }
    }
}
