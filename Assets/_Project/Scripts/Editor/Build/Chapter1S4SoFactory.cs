#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>Datos de objetivos, perfiles de persecución/luz y VO placeholder para Crash–End.</summary>
    public static class Chapter1S4SoFactory
    {
        public const string CrashDir = CH01S4SceneBuilder.CrashDir;
        public const string PursuitDir = CH01S4SceneBuilder.PursuitDir;
        public const string CryptsDir = CH01S4SceneBuilder.CryptsDir;
        public const string EndDir = CH01S4SceneBuilder.EndDir;
        public sealed class SoSet
        {
            public ObjectiveDefinitionSO CrashObjective, PursuitObjective, CryptsObjective;
            public ChaseProfileSO ChaseProfile;
            public CryptsLightingProfileSO CryptsLighting;
            public DialogueSequenceSO SofiVoice;
            public PursuitVoiceCueSO PursuitNarrative;
            public CryptsNarrativeDataSO CryptsNarrative;
        }

        public static SoSet BuildAll(TextTableSO table)
        {
            BuildReflect.EnsureDir(CrashDir); BuildReflect.EnsureDir(PursuitDir);
            BuildReflect.EnsureDir(CryptsDir); BuildReflect.EnsureDir(EndDir);
            var entries = new List<(string key, string es)>
            {
                ("obj.ch01.s5.crash.title", "Investigar el lugar del accidente"),
                ("obj.ch01.s5.crash.desc", "Acércate a la estatua repuesta y continúa cuando termine la secuencia."),
                ("obj.ch01.s6.escape.title", "Alcanza la salida"),
                ("obj.ch01.s6.escape.desc", "Sigue la ruta iluminada y mantén distancia de la presencia."),
                ("obj.ch01.s7.crypts.title", "Explorar las criptas"),
                ("obj.ch01.s7.crypts.desc", "Avanza por la ruta principal; la videocámara y sus baterías son apoyo opcional."),
                ("dlg.ch01.end.sofi.pending", "[PENDIENTE DE GUION]"),
                ("speaker.ch01.end.sofi.pending", "SOFI [PENDIENTE DE GUION]"),
                ("ch01.end.credits.pending", "CRÉDITOS DEL CAPÍTULO · [PENDIENTE DE GUION]")
            };
            Chapter1SoFactory.UpsertTextEntries(table, entries);
            var crash = Objective(CrashDir + "/SO_Objective_CH01_S5_Crash.asset", "ch01_s5_crash", "obj.ch01.s5.crash.title", "obj.ch01.s5.crash.desc", table);
            var chase = Objective(PursuitDir + "/SO_Objective_CH01_S6_Escape.asset", "ch01_s6_escape", "obj.ch01.s6.escape.title", "obj.ch01.s6.escape.desc", table);
            var crypts = Objective(CryptsDir + "/SO_Objective_CH01_S7_Crypts.asset", "ch01_s7_crypts", "obj.ch01.s7.crypts.title", "obj.ch01.s7.crypts.desc", table);
            var chaseProfile = BuildReflect.LoadOrCreateSO(PursuitDir + "/SO_CH01_ChaseProfile.asset", "MUUKIA.ChaseProfileSO") as ChaseProfileSO;
            var cryptProfile = BuildReflect.LoadOrCreateSO(CryptsDir + "/SO_CH01_CryptsLighting.asset", "MUUKIA.CryptsLightingProfileSO") as CryptsLightingProfileSO;
            var voice = BuildReflect.LoadOrCreateSO(EndDir + "/SO_Dialogue_CH01_End_SofiPending.asset", "MUUKIA.DialogueSequenceSO") as DialogueSequenceSO;
            voice.sequenceId = "ch01_end_sofi_pending"; voice.textTable = table; voice.steps.Clear();
            voice.steps.Add(new DialogueStep { stepType = DialogueStepType.Line, speakerKey = "speaker.ch01.end.sofi.pending",
                textKey = "dlg.ch01.end.sofi.pending", fallbackSpeaker = "SOFI [PENDIENTE DE GUION]",
                fallbackText = "[PENDIENTE DE GUION]", autoAdvance = true, autoAdvanceDelay = 1.4f, typewriterSpeed = 0.025f });
            EditorUtility.SetDirty(voice);
            var statue = AssetDatabase.LoadAssetAtPath<StatuePresentStateSO>("Assets/_Project/ScriptableObjects/Narrative/SO_StatuePresentState.asset");
            if (statue != null) statue.Configure(StatuePresentMode.RestoredNewStatue, true, "ch01.s5.statue_state");
            var pursuitNarrative = PursuitDataAndAudioBuilder.BuildData(table);
            var cryptsNarrative = CryptsDataAndAudioBuilder.BuildData(table);
            EditorUtility.SetDirty(chaseProfile); EditorUtility.SetDirty(cryptProfile); EditorUtility.SetDirty(statue);
            AssetDatabase.SaveAssets();
            return new SoSet { CrashObjective = crash, PursuitObjective = chase, CryptsObjective = crypts,
                ChaseProfile = chaseProfile, CryptsLighting = cryptProfile, SofiVoice = voice,
                PursuitNarrative = pursuitNarrative, CryptsNarrative = cryptsNarrative };
        }

        private static ObjectiveDefinitionSO Objective(string path, string id, string title, string description, TextTableSO table)
            => Chapter1SoFactory.MakeObjective(path, id, title, description, null, table) as ObjectiveDefinitionSO;
    }
}
#endif
