#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Crea y puebla ScriptableObjects de localización, diálogos canon y objetivos del Prólogo.
    /// </summary>
    public static class PrologueSoFactory
    {
        public const string BaseDir = "Assets/_Project/ScriptableObjects/Prologue";

        public sealed class PrologueSoLibrary
        {
            public ScriptableObject TextTable;
            public ScriptableObject DlgMomIntro;
            public ScriptableObject DlgSofiMirror;
            public ScriptableObject DlgMomFarewell;
            public ScriptableObject ObjMirror;
            public ScriptableObject ObjMom;
            public ScriptableObject ObjSofi;
            public ScriptableObject ObjFarewell;
            public ScriptableObject ObjBoardBus;
            public ScriptableObject ObjFindSofi;
        }

        public static PrologueSoLibrary BuildAll()
        {
            BuildReflect.EnsureDir(BaseDir);

            var table = BuildReflect.LoadOrCreateSO(BaseDir + "/SO_TextTable_Prologue.asset", "MUUKIA.TextTableSO");
            PopulateTextTable(table);

            var dlgMomIntro = BuildReflect.LoadOrCreateSO(BaseDir + "/SO_Dialogue_PR01_MomIntro.asset", "MUUKIA.DialogueSequenceSO");
            BuildMomIntro(dlgMomIntro, table);

            var dlgSofiMirror = BuildReflect.LoadOrCreateSO(BaseDir + "/SO_Dialogue_PR01_SofiMirror.asset", "MUUKIA.DialogueSequenceSO");
            BuildSofiMirror(dlgSofiMirror, table);

            var dlgMomFarewell = BuildReflect.LoadOrCreateSO(BaseDir + "/SO_Dialogue_PR01_MomFarewell.asset", "MUUKIA.DialogueSequenceSO");
            BuildMomFarewell(dlgMomFarewell, table);

            var objFindSofi = MakeObjective("SO_Objective_PR03_FindSofi.asset", "pr_obj_find_sofi", "pr.obj.find_sofi.title", "pr.obj.find_sofi.desc", null, table);
            var objBus = MakeObjective("SO_Objective_PR01_BoardBus.asset", "pr_obj_board_bus", "pr.obj.bus.title", "pr.obj.bus.desc", objFindSofi, table);
            var objFarewell = MakeObjective("SO_Objective_PR01_Farewell.asset", "pr_obj_farewell", "pr.obj.farewell.title", "pr.obj.farewell.desc", objBus, table);
            var objSofi = MakeObjective("SO_Objective_PR01_Sofi.asset", "pr_obj_sofi", "pr.obj.sofi.title", "pr.obj.sofi.desc", objFarewell, table);
            var objMom = MakeObjective("SO_Objective_PR01_Mom.asset", "pr_obj_mom", "pr.obj.mom.title", "pr.obj.mom.desc", objSofi, table);
            var objMirror = MakeObjective("SO_Objective_PR01_Mirror.asset", "pr_obj_mirror", "pr.obj.mirror.title", "pr.obj.mirror.desc", objMom, table);

            PrologueNotesFactory.BuildAll(table);
            AssetDatabase.SaveAssets();

            return new PrologueSoLibrary
            {
                TextTable = table,
                DlgMomIntro = dlgMomIntro,
                DlgSofiMirror = dlgSofiMirror,
                DlgMomFarewell = dlgMomFarewell,
                ObjMirror = objMirror,
                ObjMom = objMom,
                ObjSofi = objSofi,
                ObjFarewell = objFarewell,
                ObjBoardBus = objBus,
                ObjFindSofi = objFindSofi
            };
        }

        private static void PopulateTextTable(ScriptableObject table)
        {
            if (table == null) return;
            var entries = new List<(string key, string es)>
            {
                ("ui.objective.header", "OBJETIVO"),
                ("ui.prompt.drop", "Soltar"),
                ("ui.prompt.pickup", "Recoger"),
                ("ui.prompt.interact", "Interactuar"),
                ("ui.prompt.door_open", "Abrir puerta"),
                ("ui.prompt.door_close", "Cerrar puerta"),
                ("ui.prompt.door_locked", "Despídete primero"),
                ("pr.prompt.take_mirror", "Tomar espejo de mochila"),
                ("pr.prompt.talk_mom", "Hablar con mamá"),
                ("pr.prompt.give_mirror_sofi", "Hablar con Sofi"),
                ("pr.prompt.farewell_mom", "Despedirse de mamá"),
                ("pr.prompt.push_luggage", "Apartar equipaje"),
                ("pr.s1.blocked_bus", "Primero prepárate y despídete en casa."),
                ("pr.s3.hint_crawl", "Agáchate [Ctrl] para pasar por debajo"),

                ("pr.obj.mirror.title", "Prepara tu mochila"),
                ("pr.obj.mirror.desc", "Toma el espejo portátil de tu mochila."),
                ("pr.obj.mom.title", "Ve con mamá"),
                ("pr.obj.mom.desc", "Habla con mamá en la cocina antes de salir."),
                ("pr.obj.sofi.title", "Busca a Sofi"),
                ("pr.obj.sofi.desc", "Habla con Sofi en la sala."),
                ("pr.obj.farewell.title", "Despídete de mamá"),
                ("pr.obj.farewell.desc", "Habla con mamá junto a la salida."),
                ("pr.obj.bus.title", "Sube al autobús"),
                ("pr.obj.bus.desc", "Sal por la puerta y aborda el autobús escolar."),
                ("pr.obj.find_sofi.title", "Busca a Sofi"),
                ("pr.obj.find_sofi.desc", "Avanza entre los restos y sal del autobús."),

                ("speaker.mama", "MAMÁ"),
                ("speaker.sofi", "SOFI"),
                ("speaker.gustavo", "GUSTAVO"),
                ("speaker.ninos", "NIÑOS"),

                // Guion canon exacto del Prólogo
                ("pr.dlg.mom_1", "¡Gustavo! No te me separes de tu hermana, ¿eh?"),
                ("pr.dlg.gus_1", "Sí, mamá."),
                ("pr.dlg.sofi_1", "¡Ya vámonos! ¡Nos van a ganar los lugares!"),
                ("pr.dlg.sofi_2", "Gus… creo que me manché."),
                ("pr.dlg.gus_2", "Ten, mira. Para que te veas."),
                ("pr.dlg.sofi_3", "¿Me lo regalas?"),
                ("pr.dlg.gus_3", "Sí. Ya es tuyo."),
                ("pr.dlg.sofi_4", "¡Gracias!"),
                ("pr.dlg.mom_2", "Cuida mucho a tu hermanita."),
                ("pr.dlg.gus_4", "Siempre, mamá."),

                // Diálogos ambientales de autobús y despertar en restos
                ("pr.s2.ambient_laugh", "(Risas de los niños en los asientos delanteros)"),
                ("pr.s2.ambient_gasstation", "Mira allá adelante… junto a esa gasolinera."),
                ("pr.s3.wake_sofi", "¡Sofi!")
            };

            var so = new SerializedObject(table);
            SerializedProperty prop = so.FindProperty("entries");
            prop.ClearArray();
            for (int i = 0; i < entries.Count; i++)
            {
                prop.InsertArrayElementAtIndex(i);
                var el = prop.GetArrayElementAtIndex(i);
                el.FindPropertyRelative("key").stringValue = entries[i].key;
                el.FindPropertyRelative("es").stringValue = entries[i].es;
                el.FindPropertyRelative("en").stringValue = string.Empty;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(table);
        }

        private static void BuildMomIntro(ScriptableObject seq, ScriptableObject table)
        {
            ResetSequence(seq, "PR01_MomIntro", table, steps =>
            {
                AddLine(steps, "speaker.mama", "pr.dlg.mom_1", 1.8f);
                AddLine(steps, "speaker.gustavo", "pr.dlg.gus_1", 1.2f);
            });
        }

        private static void BuildSofiMirror(ScriptableObject seq, ScriptableObject table)
        {
            ResetSequence(seq, "PR01_SofiMirror", table, steps =>
            {
                AddLine(steps, "speaker.sofi", "pr.dlg.sofi_1", 1.4f);
                AddPause(steps, 0.7f);
                AddLine(steps, "speaker.sofi", "pr.dlg.sofi_2", 1.6f);
                AddAction(steps, "sofi_receive_mirror");
                AddLine(steps, "speaker.gustavo", "pr.dlg.gus_2", 1.5f);
                AddLine(steps, "speaker.sofi", "pr.dlg.sofi_3", 1.2f);
                AddLine(steps, "speaker.gustavo", "pr.dlg.gus_3", 1.2f);
                AddLine(steps, "speaker.sofi", "pr.dlg.sofi_4", 1.1f);
                AddAction(steps, "sofi_run_out", 0.25f);
            });
        }

        private static void BuildMomFarewell(ScriptableObject seq, ScriptableObject table)
        {
            ResetSequence(seq, "PR01_MomFarewell", table, steps =>
            {
                AddLine(steps, "speaker.mama", "pr.dlg.mom_2", 1.8f);
                AddLine(steps, "speaker.gustavo", "pr.dlg.gus_4", 1.4f);
            });
        }

        private static void ResetSequence(ScriptableObject seq, string id, ScriptableObject table, System.Action<SerializedProperty> fill)
        {
            if (seq == null) return;
            BuildReflect.SetStr(seq, "sequenceId", id);
            BuildReflect.SetObj(seq, "textTable", table);
            var so = new SerializedObject(seq);
            var steps = so.FindProperty("steps");
            steps.ClearArray();
            fill(steps);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(seq);
        }

        private static void AddLine(SerializedProperty steps, string spk, string key, float delay)
        {
            int i = steps.arraySize;
            steps.InsertArrayElementAtIndex(i);
            var s = steps.GetArrayElementAtIndex(i);
            s.FindPropertyRelative("stepType").enumValueIndex = 0;
            s.FindPropertyRelative("speakerKey").stringValue = spk;
            s.FindPropertyRelative("textKey").stringValue = key;
            s.FindPropertyRelative("typewriterSpeed").floatValue = 0.032f;
            s.FindPropertyRelative("autoAdvance").boolValue = true;
            s.FindPropertyRelative("autoAdvanceDelay").floatValue = delay;
        }

        private static void AddPause(SerializedProperty steps, float sec)
        {
            int i = steps.arraySize;
            steps.InsertArrayElementAtIndex(i);
            var s = steps.GetArrayElementAtIndex(i);
            s.FindPropertyRelative("stepType").enumValueIndex = 1;
            s.FindPropertyRelative("pauseSeconds").floatValue = sec;
        }

        private static void AddAction(SerializedProperty steps, string actionId, float dur = 0f)
        {
            int i = steps.arraySize;
            steps.InsertArrayElementAtIndex(i);
            var s = steps.GetArrayElementAtIndex(i);
            s.FindPropertyRelative("stepType").enumValueIndex = 2;
            s.FindPropertyRelative("actionId").stringValue = actionId;
            s.FindPropertyRelative("actionDuration").floatValue = dur;
        }

        private static ScriptableObject MakeObjective(string file, string id, string titleK, string descK, ScriptableObject nextObj, ScriptableObject table)
        {
            var o = BuildReflect.LoadOrCreateSO(BaseDir + "/" + file, "MUUKIA.ObjectiveDefinitionSO");
            BuildReflect.SetStr(o, "objectiveId", id);
            BuildReflect.SetStr(o, "headerKey", "ui.objective.header");
            BuildReflect.SetStr(o, "titleKey", titleK);
            BuildReflect.SetStr(o, "descriptionKey", descK);
            BuildReflect.SetObj(o, "nextObjective", nextObj);
            BuildReflect.SetObj(o, "textTable", table);
            EditorUtility.SetDirty(o);
            return o;
        }
    }
}
#endif