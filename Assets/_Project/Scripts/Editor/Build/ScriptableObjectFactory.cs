#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Crea y puebla de forma idempotente todos los ScriptableObjects del proyecto:
    /// SO_TextTable_Master, SO_Dialogue_CH01_S1 (15 pasos canon exactos), SO_VideoCamera_Default,
    /// Objetivos, Pistas opcionales, Decay, Flicker y Unease por progreso.
    /// </summary>
    public static class ScriptableObjectFactory
    {
        public const string TextDir = "Assets/_Project/ScriptableObjects/Localization";
        public const string DlgDir = "Assets/_Project/ScriptableObjects/Dialogues";
        public const string ObjDir = "Assets/_Project/ScriptableObjects/Objectives";
        public const string ClueDir = "Assets/_Project/ScriptableObjects/Clues";
        public const string CamDir = "Assets/_Project/ScriptableObjects/Camera";
        public const string ArtSoDir = "Assets/_Project/ScriptableObjects/Art";

        public sealed class SoLibrary
        {
            public ScriptableObject TextTableMaster;
            public ScriptableObject DialogueCH01S1;
            public ScriptableObject VideoCameraDefault;

            public ScriptableObject ObjPackGear;
            public ScriptableObject ObjTalkMother;
            public ScriptableObject ObjArrangeMeds;
            public ScriptableObject ObjGoToCar;

            public ScriptableObject ClueCalendar;
            public ScriptableObject ClueFamilyPhoto;
            public ScriptableObject ClueFatherWatch;
            public ScriptableObject CluePrescription;
            public ScriptableObject ClueReligiousStamp;

            public ScriptableObject DecayMenuRoom;
            public ScriptableObject DecayCasaInterior;
            public ScriptableObject DecayCasaPatio;
            public ScriptableObject FlickerHallway;
            public ScriptableObject UneaseClockCut;
            public ScriptableObject UneaseFridgeDip;
            public ScriptableObject UneaseDoorAjar;
            public ScriptableObject UneaseObjectShift;
        }

        public static SoLibrary BuildAllScriptableObjects(AudioFactory.AudioLibrary audio)
        {
            var textTable = BuildReflect.LoadOrCreateSO(TextDir + "/SO_TextTable_Master.asset", "MUUKIA.TextTableSO");
            PopulateTextTable(textTable);

            var dialogue = BuildReflect.LoadOrCreateSO(DlgDir + "/SO_Dialogue_CH01_S1.asset", "MUUKIA.DialogueSequenceSO");
            PopulateCanonDialogue(dialogue, textTable);

            var camSettings = BuildReflect.LoadOrCreateSO(CamDir + "/SO_VideoCamera_Default.asset", "MUUKIA.VideoCameraSettingsSO");
            BuildReflect.SetFloat(camSettings, "defaultFov", 60f);
            BuildReflect.SetFloat(camSettings, "equippedFov", 54f);
            BuildReflect.SetFloat(camSettings, "maxZoomFov", 22f);
            BuildReflect.SetFloat(camSettings, "zoomSpeed", 40f);
            BuildReflect.SetFloat(camSettings, "transitionDuration", 0.45f);
            EditorUtility.SetDirty(camSettings);

            var objCar = MakeObjective("SO_Objective_GoToCar.asset", "ch01_s1_go_to_car", "obj.ch01.s1.car.title", "obj.ch01.s1.car.desc", null, textTable);
            var objMeds = MakeObjective("SO_Objective_ArrangeMeds.asset", "ch01_s1_arrange_meds", "obj.ch01.s1.meds.title", "obj.ch01.s1.meds.desc", objCar, textTable);
            var objMother = MakeObjective("SO_Objective_TalkMother.asset", "ch01_s1_talk_mother", "obj.ch01.s1.mother.title", "obj.ch01.s1.mother.desc", objMeds, textTable);
            var objPack = MakeObjective("SO_Objective_PackGear.asset", "ch01_s1_pack_gear", "obj.ch01.s1.pack.title", "obj.ch01.s1.pack.desc", objMother, textTable);

            var lib = new SoLibrary
            {
                TextTableMaster = textTable,
                DialogueCH01S1 = dialogue,
                VideoCameraDefault = camSettings,

                ObjPackGear = objPack,
                ObjTalkMother = objMother,
                ObjArrangeMeds = objMeds,
                ObjGoToCar = objCar,

                ClueCalendar = MakeClue("SO_Clue_Calendar.asset", "clue_calendar", "clue.calendar.title", "clue.calendar.date", "clue.calendar.body", "ui.prompt.examine_calendar", textTable),
                ClueFamilyPhoto = MakeClue("SO_Clue_FamilyPhoto.asset", "clue_family_photo", "clue.photo.title", "clue.photo.date", "clue.photo.body", "ui.prompt.examine_photo", textTable),
                ClueFatherWatch = MakeClue("SO_Clue_FatherWatch.asset", "clue_father_watch", "clue.watch.title", "clue.watch.date", "clue.watch.body", "ui.prompt.examine_watch", textTable),
                CluePrescription = MakeClue("SO_Clue_Prescription.asset", "clue_prescription", "clue.rx.title", "clue.rx.date", "clue.rx.body", "ui.prompt.examine_meds", textTable),
                ClueReligiousStamp = MakeClue("SO_Clue_ReligiousStamp.asset", "clue_stamp", "clue.stamp.title", "clue.stamp.date", "clue.stamp.body", "ui.prompt.examine_stamp", textTable),

                DecayMenuRoom = MakeDecay("SO_Decay_MenuRoom.asset", "Menu_Room", 0.34f, 0.72f, 0.35f, 0.55f, 0.45f, 0.0f, 0.28f),
                DecayCasaInterior = MakeDecay("SO_Decay_CasaInterior.asset", "Casa_Interior", 0.14f, 0.55f, 0.12f, 0.25f, 0.18f, 0.0f, 0.12f),
                DecayCasaPatio = MakeDecay("SO_Decay_CasaPatio.asset", "Casa_Patio", 0.22f, 0.65f, 0.08f, 0.48f, 0.10f, 0.0f, 0.15f),
                FlickerHallway = MakeFlicker("SO_Flicker_Hallway.asset", audio.FridgeHumLoop),
                UneaseClockCut = MakeUnease("SO_Unease_ClockCut.asset", "unease_clock_cut", "anchor_clock", 9, 0f), // DisableObject (clock/hum dip)
                UneaseFridgeDip = MakeUnease("SO_Unease_FridgeDip.asset", "unease_fridge_dip", "anchor_fridge", 4, 0f), // SwapToDegradedVariant
                UneaseDoorAjar = MakeUnease("SO_Unease_DoorAjar.asset", "unease_door_ajar", "anchor_door", 6, 18f), // OpenDoorAjar
                UneaseObjectShift = MakeUnease("SO_Unease_ObjectShift.asset", "unease_object_shift", "anchor_book", 0, 0f) // DisplacePose
            };

            AssetDatabase.SaveAssets();
            return lib;
        }

        public static SoLibrary LoadExistingLibrary()
        {
            return new SoLibrary
            {
                TextTableMaster = AssetDatabase.LoadAssetAtPath<ScriptableObject>(TextDir + "/SO_TextTable_Master.asset"),
                DialogueCH01S1 = AssetDatabase.LoadAssetAtPath<ScriptableObject>(DlgDir + "/SO_Dialogue_CH01_S1.asset"),
                VideoCameraDefault = AssetDatabase.LoadAssetAtPath<ScriptableObject>(CamDir + "/SO_VideoCamera_Default.asset"),
                ObjPackGear = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ObjDir + "/SO_Objective_PackGear.asset"),
                ObjTalkMother = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ObjDir + "/SO_Objective_TalkMother.asset"),
                ObjArrangeMeds = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ObjDir + "/SO_Objective_ArrangeMeds.asset"),
                ObjGoToCar = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ObjDir + "/SO_Objective_GoToCar.asset"),
                ClueCalendar = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ClueDir + "/SO_Clue_Calendar.asset"),
                ClueFamilyPhoto = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ClueDir + "/SO_Clue_FamilyPhoto.asset"),
                ClueFatherWatch = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ClueDir + "/SO_Clue_FatherWatch.asset"),
                CluePrescription = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ClueDir + "/SO_Clue_Prescription.asset"),
                ClueReligiousStamp = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ClueDir + "/SO_Clue_ReligiousStamp.asset"),
                DecayMenuRoom = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ArtSoDir + "/SO_Decay_MenuRoom.asset"),
                DecayCasaInterior = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ArtSoDir + "/SO_Decay_CasaInterior.asset"),
                DecayCasaPatio = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ArtSoDir + "/SO_Decay_CasaPatio.asset"),
                FlickerHallway = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ArtSoDir + "/SO_Flicker_Hallway.asset"),
                UneaseClockCut = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ArtSoDir + "/SO_Unease_ClockCut.asset"),
                UneaseFridgeDip = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ArtSoDir + "/SO_Unease_FridgeDip.asset"),
                UneaseDoorAjar = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ArtSoDir + "/SO_Unease_DoorAjar.asset"),
                UneaseObjectShift = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ArtSoDir + "/SO_Unease_ObjectShift.asset")
            };
        }

        private static void PopulateTextTable(ScriptableObject table)
        {
            if (table == null) return;
            var entries = new List<(string key, string es)>
            {
                // Canon UI / Flujo
                ("ch01.s1.location", "Hermosillo, Sonora — Mañana"),
                ("ch01.s1.chapter_card", "Capítulo 1: El regreso"),
                ("ch01.s1.tutorial.camcorder", "C: Cámara   F: Visión nocturna   Rueda: Zoom"),
                ("ui.menu.title", "MUUKIA"),
                ("ui.menu.new_game", "Nueva partida"),
                ("ui.menu.continue", "Continuar"),
                ("ui.menu.options", "Opciones"),
                ("ui.menu.credits", "Créditos"),
                ("ui.menu.quit", "Salir"),
                ("ui.menu.loading_save", "Cargando"),
                ("ui.menu.loading_prologue", "Cargando Prólogo..."),
                ("ui.menu.loading_ch01", "Cargando Capítulo 1..."),
                ("ui.menu.confirm_overwrite", "¿Iniciar nueva partida y sobrescribir el progreso guardado?"),
                ("ui.menu.credits_body", "MUUKIA — Capítulo 1: El regreso\nHorror psicológico en primera persona\nDesarrollado en Sonora"),
                ("ui.dialogue.offscreen", "[FUERA DE PANTALLA]"),

                // Prompts breves (< 5 palabras tras [E])
                ("ui.prompt.interact", "Interactuar"),
                ("ui.prompt.pickup", "Recoger"),
                ("ui.prompt.drop", "Soltar"),
                ("ui.prompt.door_open", "Abrir puerta"),
                ("ui.prompt.door_close", "Cerrar puerta"),
                ("ui.prompt.door_locked", "Cerrada con llave"),
                ("ui.prompt.pack_shirts", "Empacar camisas"),
                ("ui.prompt.pack_camcorder", "Guardar videocámara"),
                ("ui.prompt.pack_chargers", "Empacar cargadores"),
                ("ui.prompt.pack_notebooks", "Guardar libretas"),
                ("ui.prompt.pack_reporter_kit", "Guardar equipo de reportero"),
                ("ui.prompt.talk_mother", "Hablar con mamá"),
                ("ui.prompt.finish_packing_first", "Empaca tu equipo primero"),
                ("ui.prompt.arrange_meds", "Acomodar medicamentos"),
                ("ui.prompt.examine_meds", "Revisar receta"),
                ("ui.prompt.enter_car", "Subir al auto"),
                ("ui.prompt.car_not_ready", "Falta hablar con mamá"),
                ("ui.prompt.examine_calendar", "Ver calendario"),
                ("ui.prompt.examine_photo", "Mirar fotografía"),
                ("ui.prompt.examine_watch", "Ver reloj"),
                ("ui.prompt.examine_stamp", "Ver estampa"),

                // Objetivos cortos (<= 5 palabras)
                ("obj.ch01.s1.pack.title", "Empacar equipaje"),
                ("obj.ch01.s1.pack.desc", "Recoge tus camisas, videocámara, cargadores, libretas y equipo de reportero."),
                ("obj.ch01.s1.mother.title", "Hablar con tu mamá"),
                ("obj.ch01.s1.mother.desc", "Ve al comedor antes de salir."),
                ("obj.ch01.s1.meds.title", "Acomodar medicamentos"),
                ("obj.ch01.s1.meds.desc", "Ordena las pastillas de mañana y noche en la mesa."),
                ("obj.ch01.s1.car.title", "Subir al auto"),
                ("obj.ch01.s1.car.desc", "Sal al patio y aborda el sedán."),

                // Guion Canon Textual 15 Pasos
                ("speaker.mama", "MAMÁ"),
                ("speaker.gustavo", "GUSTAVO"),
                ("dlg.ch01.s1.01", "¿Cuántos días vas a estar fuera?"),
                ("dlg.ch01.s1.02", "No sé, mamá. Depende de cómo salga el trabajo. Unos tres, cuatro días, máximo."),
                ("dlg.ch01.s1.03", "¿En Obregón?"),
                ("dlg.ch01.s1.04", "Sí. Me mandaron a cubrir unas notas."),
                ("dlg.ch01.s1.05", "No me gusta que te vayas tan lejos."),
                ("dlg.ch01.s1.06", "Ma, está a una hora y media. No me voy a otro país."),
                ("dlg.ch01.s1.07", "Ya sé…"),
                ("dlg.ch01.s1.10", "Mira. Aquí te dejé lo que necesitas. Las pastillas de la mañana y las de la noche. No te las vayas a saltar."),
                ("dlg.ch01.s1.11", "No soy una niña, Gustavo."),
                ("dlg.ch01.s1.12", "Ya sé, pero luego se te olvidan."),
                ("dlg.ch01.s1.13", "Eres igualito a tu papá cuando te pones así."),
                ("dlg.ch01.s1.15", "Bueno… tengo que llevarte a tu cita."),

                // Propuestas opcionales (apagadas por defecto, documentadas en NARRATIVE_PROPOSALS.md)
                ("ch01.s1.thought.shirts", "Con estas camisas aguanto hasta el viernes."),
                ("ch01.s1.thought.camcorder", "Cinta puesta, batería al ochenta y cinco."),
                ("ch01.s1.thought.chargers", "Sin cargadores me quedo a medias en Obregón."),
                ("ch01.s1.thought.notebooks", "Las dos libretas de cobertura."),
                ("ch01.s1.thought.reporter_kit", "Grabadora y micrófono de reserva listos."),
                ("ch01.s1.thought.car_not_ready", "Primero debo terminar lo de adentro."),

                ("clue.calendar.title", "Calendario de cocina"),
                ("clue.calendar.date", "Hermosillo — Mes actual"),
                ("clue.calendar.body", "Citas médicas rodeadas con pluma azul los días martes y viernes."),
                ("clue.photo.title", "Fotografía familiar"),
                ("clue.photo.date", "Sala — Año anterior"),
                ("clue.photo.body", "Foto enmarcada junto al patio; los bordes muestran humedad antigua."),
                ("clue.watch.title", "Reloj detenido"),
                ("clue.watch.date", "Buró de mamá"),
                ("clue.watch.body", "Reloj de pulsera antiguo con la manecilla detenida a las 4:15."),
                ("clue.rx.title", "Receta médica"),
                ("clue.rx.date", "Comedor — Control diario"),
                ("clue.rx.body", "Indicaciones claras para dosis matutina y nocturna."),
                ("clue.stamp.title", "Estampa religiosa"),
                ("clue.stamp.date", "Marco de puerta"),
                ("clue.stamp.body", "Estampa gastada por el sol y pegada con cinta transparente.")
            };

            var so = new SerializedObject(table);
            SerializedProperty prop = so.FindProperty("entries");
            prop.ClearArray();
            for (int i = 0; i < entries.Count; i++)
            {
                prop.InsertArrayElementAtIndex(i);
                SerializedProperty el = prop.GetArrayElementAtIndex(i);
                el.FindPropertyRelative("key").stringValue = entries[i].key;
                el.FindPropertyRelative("es").stringValue = entries[i].es;
                el.FindPropertyRelative("en").stringValue = string.Empty; // Fallback EN→ES automático
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(table);
        }

        private static void PopulateCanonDialogue(ScriptableObject seq, ScriptableObject textTable)
        {
            if (seq == null) return;
            BuildReflect.SetStr(seq, "sequenceId", "CH01_S1_Mother_Kitchen");
            BuildReflect.SetObj(seq, "textTable", textTable);

            var so = new SerializedObject(seq);
            SerializedProperty stepsProp = so.FindProperty("steps");
            stepsProp.ClearArray();

            void AddLine(string spk, string key, float delay)
            {
                int i = stepsProp.arraySize;
                stepsProp.InsertArrayElementAtIndex(i);
                var s = stepsProp.GetArrayElementAtIndex(i);
                s.FindPropertyRelative("stepType").enumValueIndex = 0; // Line
                s.FindPropertyRelative("speakerKey").stringValue = spk;
                s.FindPropertyRelative("textKey").stringValue = key;
                s.FindPropertyRelative("typewriterSpeed").floatValue = 0.0385f;
                s.FindPropertyRelative("autoAdvance").boolValue = true;
                s.FindPropertyRelative("autoAdvanceDelay").floatValue = delay;
            }
            void AddPause(float sec)
            {
                int i = stepsProp.arraySize;
                stepsProp.InsertArrayElementAtIndex(i);
                var s = stepsProp.GetArrayElementAtIndex(i);
                s.FindPropertyRelative("stepType").enumValueIndex = 1; // Pause
                s.FindPropertyRelative("pauseSeconds").floatValue = sec;
            }
            void AddAction(string id, float dur = 0f)
            {
                int i = stepsProp.arraySize;
                stepsProp.InsertArrayElementAtIndex(i);
                var s = stepsProp.GetArrayElementAtIndex(i);
                s.FindPropertyRelative("stepType").enumValueIndex = 2; // Action
                s.FindPropertyRelative("actionId").stringValue = id;
                s.FindPropertyRelative("actionDuration").floatValue = dur;
            }
            void AddWait(string id, string flagKey)
            {
                int i = stepsProp.arraySize;
                stepsProp.InsertArrayElementAtIndex(i);
                var s = stepsProp.GetArrayElementAtIndex(i);
                s.FindPropertyRelative("stepType").enumValueIndex = 3; // WaitForInteraction
                s.FindPropertyRelative("actionId").stringValue = id;
                s.FindPropertyRelative("waitFlagKey").stringValue = flagKey;
            }
            void AddFlag(string flagKey)
            {
                int i = stepsProp.arraySize;
                stepsProp.InsertArrayElementAtIndex(i);
                var s = stepsProp.GetArrayElementAtIndex(i);
                s.FindPropertyRelative("stepType").enumValueIndex = 4; // SetFlag
                s.FindPropertyRelative("setFlagKey").stringValue = flagKey;
            }

            // 15 pasos exactos del guion canon
            AddLine("speaker.mama", "dlg.ch01.s1.01", 1.2f);
            AddLine("speaker.gustavo", "dlg.ch01.s1.02", 1.4f);
            AddLine("speaker.mama", "dlg.ch01.s1.03", 0.8f);
            AddLine("speaker.gustavo", "dlg.ch01.s1.04", 1.2f);
            AddAction("mother_look_down");
            AddLine("speaker.mama", "dlg.ch01.s1.05", 1.4f);
            AddAction("gustavo_step_stop", 0.8f);
            AddLine("speaker.gustavo", "dlg.ch01.s1.06", 1.4f);
            AddLine("speaker.mama", "dlg.ch01.s1.07", 1.0f);
            AddPause(2.5f); // Paso 8: Silencio largo (~2.5s)
            AddWait("meds_wait", "ch01_s1_meds_arranged"); // Paso 9: Espera a interacción medicamentos
            AddLine("speaker.gustavo", "dlg.ch01.s1.10", 1.4f);
            AddLine("speaker.mama", "dlg.ch01.s1.11", 1.0f);
            AddLine("speaker.gustavo", "dlg.ch01.s1.12", 1.2f);
            AddAction("mother_smile", 1.5f);
            AddLine("speaker.mama", "dlg.ch01.s1.13", 1.8f);
            AddPause(3.0f); // Paso 14: Silencio largo (~3s)
            AddFlag("gustavo_silencio_papa");
            AddLine("speaker.gustavo", "dlg.ch01.s1.15", 2.0f);

            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(seq);
        }

        private static ScriptableObject MakeObjective(string file, string id, string titleK, string descK, ScriptableObject nextObj, ScriptableObject table)
        {
            var o = BuildReflect.LoadOrCreateSO(ObjDir + "/" + file, "MUUKIA.ObjectiveDefinitionSO");
            BuildReflect.SetStr(o, "objectiveId", id);
            BuildReflect.SetStr(o, "titleKey", titleK);
            BuildReflect.SetStr(o, "descriptionKey", descK);
            BuildReflect.SetObj(o, "nextObjective", nextObj);
            BuildReflect.SetObj(o, "textTable", table);
            EditorUtility.SetDirty(o);
            return o;
        }

        private static ScriptableObject MakeClue(string file, string id, string tK, string dK, string bK, string pK, ScriptableObject table)
        {
            var c = BuildReflect.LoadOrCreateSO(ClueDir + "/" + file, "MUUKIA.ClueDefinitionSO");
            BuildReflect.SetStr(c, "clueId", id);
            BuildReflect.SetStr(c, "titleKey", tK);
            BuildReflect.SetStr(c, "dateOrLocationKey", dK);
            BuildReflect.SetStr(c, "contentKey", bK);
            BuildReflect.SetStr(c, "promptKey", pK);
            BuildReflect.SetObj(c, "textTable", table);
            EditorUtility.SetDirty(c);
            return c;
        }

        private static ScriptableObject MakeDecay(string file, string profileId, float targetLevel, float dirt, float wet, float rust, float mold, float blood, float sickly)
        {
            var d = BuildReflect.LoadOrCreateSO(ArtSoDir + "/" + file, "MUUKIA.DecayProfileSO");
            BuildReflect.SetStr(d, "profileId", profileId);
            BuildReflect.SetFloat(d, "targetDecayLevel", targetLevel);
            BuildReflect.SetFloat(d, "dirtMaxBoost", dirt);
            BuildReflect.SetFloat(d, "wetnessMaxBoost", wet);
            BuildReflect.SetFloat(d, "rustMaxBoost", rust);
            BuildReflect.SetFloat(d, "moldMaxBoost", mold);
            BuildReflect.SetFloat(d, "bloodMaxBoost", blood);
            BuildReflect.SetFloat(d, "sicklyTintStrength", sickly);
            EditorUtility.SetDirty(d);
            return d;
        }

        private static ScriptableObject MakeFlicker(string file, AudioClip buzz)
        {
            var f = BuildReflect.LoadOrCreateSO(ArtSoDir + "/" + file, "MUUKIA.FlickerProfileSO");
            BuildReflect.SetObj(f, "buzzLoopClip", buzz);
            BuildReflect.SetFloat(f, "minIntensityMultiplier", 0.25f);
            BuildReflect.SetFloat(f, "maxIntensityMultiplier", 1.15f);
            EditorUtility.SetDirty(f);
            return f;
        }

        private static ScriptableObject MakeUnease(string file, string id, string anchorId, int actionIdx, float floatParam)
        {
            var u = BuildReflect.LoadOrCreateSO(ArtSoDir + "/" + file, "MUUKIA.UneaseEventSO");
            BuildReflect.SetStr(u, "eventId", id);
            BuildReflect.SetBool(u, "requirePlayerNotLooking", true);
            var so = new SerializedObject(u);
            var acts = so.FindProperty("actions");
            if (acts != null)
            {
                acts.ClearArray();
                acts.InsertArrayElementAtIndex(0);
                var el = acts.GetArrayElementAtIndex(0);
                el.FindPropertyRelative("targetAnchorId").stringValue = anchorId;
                el.FindPropertyRelative("actionType").enumValueIndex = actionIdx;
                el.FindPropertyRelative("floatParameter").floatValue = floatParam;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            EditorUtility.SetDirty(u);
            return u;
        }
    }
}
#endif
