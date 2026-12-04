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
        public const string FlowConfigPath = "Assets/_Project/Resources/SO_FlowConfig.asset";

        public sealed class SoLibrary
        {
            public ScriptableObject TextTableMaster;
            public ScriptableObject DialogueCH01S1;
            public ScriptableObject VideoCameraDefault;

            public ScriptableObject ObjPackGear;
            public ScriptableObject ObjTalkMother;
            public ScriptableObject ObjArrangeMeds;
            public ScriptableObject ObjTakeKeys;
            public ScriptableObject ObjGoToCar;

            public ScriptableObject ClueCalendar;
            public ScriptableObject ClueFamilyPhoto;
            public ScriptableObject ClueFatherWatch;
            public ScriptableObject CluePrescription;
            public ScriptableObject ClueReligiousStamp;
            public ScriptableObject ClueAppointmentCard;
            public ScriptableObject ClueMomTodoList;
            public ScriptableObject CluePressClipping;
            public ScriptableObject CluePharmacyReceipt;
            public ScriptableObject ClueGustavoNotes;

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
            BuildReflect.EnsureDir("Assets/_Project/Resources");
            if (AssetDatabase.LoadAssetAtPath<FlowConfigSO>(FlowConfigPath) == null)
            {
                var flowCfg = ScriptableObject.CreateInstance<FlowConfigSO>();
                flowCfg.name = "SO_FlowConfig";
                AssetDatabase.CreateAsset(flowCfg, FlowConfigPath);
                EditorUtility.SetDirty(flowCfg);
            }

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
            var objKeys = MakeObjective("SO_Objective_TakeKeys.asset", "ch01_s1_take_keys", "obj.ch01.s1.keys.title", "obj.ch01.s1.keys.desc", objCar, textTable);
            var objMeds = MakeObjective("SO_Objective_ArrangeMeds.asset", "ch01_s1_arrange_meds", "obj.ch01.s1.meds.title", "obj.ch01.s1.meds.desc", objKeys, textTable);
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
                ObjTakeKeys = objKeys,
                ObjGoToCar = objCar,

                ClueCalendar = MakeClue("SO_Clue_Calendar.asset", "clue_calendar", "clue.calendar.title", "clue.calendar.date", "clue.calendar.body", "ui.prompt.examine_calendar", textTable),
                ClueFamilyPhoto = MakeClue("SO_Clue_FamilyPhoto.asset", "clue_family_photo", "clue.photo.title", "clue.photo.date", "clue.photo.body", "ui.prompt.examine_photo", textTable),
                ClueFatherWatch = MakeClue("SO_Clue_FatherWatch.asset", "clue_father_watch", "clue.watch.title", "clue.watch.date", "clue.watch.body", "ui.prompt.examine_watch", textTable),
                CluePrescription = MakeClue("SO_Clue_Prescription.asset", "clue_prescription", "clue.rx.title", "clue.rx.date", "clue.rx.body", "ui.prompt.examine_meds", textTable),
                ClueReligiousStamp = MakeClue("SO_Clue_ReligiousStamp.asset", "clue_stamp", "clue.stamp.title", "clue.stamp.date", "clue.stamp.body", "ui.prompt.examine_stamp", textTable),
                ClueAppointmentCard = MakeClue("SO_Clue_ClinicCard.asset", "clue_clinic_card", "clue.card.title", "clue.card.date", "clue.card.body", "ui.prompt.examine_note", textTable),
                ClueMomTodoList = MakeClue("SO_Clue_MomTodo.asset", "clue_mom_todo", "clue.todo.title", "clue.todo.date", "clue.todo.body", "ui.prompt.examine_note", textTable),
                CluePressClipping = MakeClue("SO_Clue_PressClipping.asset", "clue_press_clipping", "clue.press.title", "clue.press.date", "clue.press.body", "ui.prompt.examine_note", textTable),
                CluePharmacyReceipt = MakeClue("SO_Clue_PharmacyReceipt.asset", "clue_pharmacy_receipt", "clue.receipt.title", "clue.receipt.date", "clue.receipt.body", "ui.prompt.examine_note", textTable),
                ClueGustavoNotes = MakeClue("SO_Clue_GustavoNotes.asset", "clue_gustavo_notes", "clue.notes.title", "clue.notes.date", "clue.notes.body", "ui.prompt.examine_note", textTable),

                DecayMenuRoom = MakeDecay("SO_Decay_MenuRoom.asset", "Menu_Room", 0.34f, 0.72f, 0.35f, 0.55f, 0.45f, 0.0f, 0.28f),
                DecayCasaInterior = MakeDecay("SO_Decay_CasaInterior.asset", "Casa_Interior", 0.04f, 0.08f, 0.02f, 0.02f, 0.02f, 0.0f, 0.04f),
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
                ObjTakeKeys = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ObjDir + "/SO_Objective_TakeKeys.asset"),
                ObjGoToCar = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ObjDir + "/SO_Objective_GoToCar.asset"),
                ClueCalendar = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ClueDir + "/SO_Clue_Calendar.asset"),
                ClueFamilyPhoto = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ClueDir + "/SO_Clue_FamilyPhoto.asset"),
                ClueFatherWatch = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ClueDir + "/SO_Clue_FatherWatch.asset"),
                CluePrescription = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ClueDir + "/SO_Clue_Prescription.asset"),
                ClueReligiousStamp = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ClueDir + "/SO_Clue_ReligiousStamp.asset"),
                ClueAppointmentCard = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ClueDir + "/SO_Clue_ClinicCard.asset"),
                ClueMomTodoList = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ClueDir + "/SO_Clue_MomTodo.asset"),
                CluePressClipping = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ClueDir + "/SO_Clue_PressClipping.asset"),
                CluePharmacyReceipt = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ClueDir + "/SO_Clue_PharmacyReceipt.asset"),
                ClueGustavoNotes = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ClueDir + "/SO_Clue_GustavoNotes.asset"),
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
                ("ui.prompt.hold_arrange_meds", "Mantener: Acomodar medicamentos"),
                ("ui.prompt.examine_meds", "Revisar receta"),
                ("ui.prompt.take_keys", "Tomar llaves"),
                ("ui.prompt.need_keys", "Tomar llaves primero"),
                ("ui.prompt.enter_car", "Subir al auto"),
                ("ui.prompt.car_not_ready", "Falta hablar con mamá"),
                ("ui.prompt.examine_calendar", "Ver calendario"),
                ("ui.prompt.examine_photo", "Mirar fotografía"),
                ("ui.prompt.examine_watch", "Ver reloj"),
                ("ui.prompt.examine_stamp", "Ver estampa"),
                ("ui.prompt.examine_note", "Leer nota"),
                ("ch01.s1.sofi_door_locked", "La recámara de Sofi sigue intacta. No es momento de entrar."),
                ("ch01.s1.thought.need_keys", "No puedo salir sin las llaves del auto."),

                // Objetivos cortos (<= 5 palabras)
                ("obj.ch01.s1.pack.title", "Empacar equipaje"),
                ("obj.ch01.s1.pack.desc", "Recoge tus camisas, videocámara, cargadores, libretas y equipo de reportero."),
                ("obj.ch01.s1.mother.title", "Hablar con tu mamá"),
                ("obj.ch01.s1.mother.desc", "Ve al comedor antes de salir."),
                ("obj.ch01.s1.meds.title", "Acomodar medicamentos"),
                ("obj.ch01.s1.meds.desc", "Mantén [E] para ordenar las pastillas de mañana y noche."),
                ("obj.ch01.s1.keys.title", "Tomar las llaves"),
                ("obj.ch01.s1.keys.desc", "Recoge tus llaves de la mesa de centro antes de salir."),
                ("obj.ch01.s1.car.title", "Subir al auto"),
                ("obj.ch01.s1.car.desc", "Sal al patio y aborda el sedán."),

                // Guion Canon Literal §4 (SCRIPT_MONTAJE_CH01.md)
                ("speaker.mama", "MAMÁ"),
                ("speaker.gustavo", "GUSTAVO"),
                ("dlg.ch01.s1.01", "¿Cuántos días vas a estar fuera?"),
                ("dlg.ch01.s1.02", "Unos tres o cuatro. Me mandaron a Obregón por trabajo."),
                ("dlg.ch01.s1.03", "No me gusta que te vayas."),
                ("dlg.ch01.s1.04", "Ma, no es tanto. Y te voy a estar marcando."),
                ("dlg.ch01.s1.10", "Aquí están tus pastillas. Las de la mañana y las de la noche."),
                ("dlg.ch01.s1.11", "Ya sé, Gustavo."),
                ("dlg.ch01.s1.12", "Sí, pero luego se te olvidan."),
                ("dlg.ch01.s1.13", "¿Y si no regresas pronto?"),
                ("dlg.ch01.s1.14", "Voy a regresar, mamá."),
                ("dlg.ch01.s1.15", "Siempre regreso."),

                // Pensamientos y notas coleccionables del jugador
                ("ch01.s1.thought.shirts", "Con estas camisas aguanto hasta el viernes."),
                ("ch01.s1.thought.camcorder", "Cinta puesta, batería al ochenta y cinco."),
                ("ch01.s1.thought.chargers", "Sin cargadores me quedo a medias en Obregón."),
                ("ch01.s1.thought.notebooks", "Las dos libretas de cobertura."),
                ("ch01.s1.thought.reporter_kit", "Credencial de prensa, grabadora y micrófono listos."),
                ("ch01.s1.thought.car_not_ready", "Primero debo terminar lo de adentro."),

                ("clue.calendar.title", "Calendario de cocina"),
                ("clue.calendar.date", "Hermosillo — Mes actual"),
                ("clue.calendar.body", "La cita clínica de mamá aparece rodeada en azul esta mañana."),
                ("clue.photo.title", "Fotografía familiar"),
                ("clue.photo.date", "Recámara — Antes del accidente"),
                ("clue.photo.body", "Gustavo adolescente, Sofi y mamá juntos antes de aquel viaje. Las esquinas están gastadas por el sol."),
                ("clue.watch.title", "Reloj detenido"),
                ("clue.watch.date", "Buró de mamá"),
                ("clue.watch.body", "Reloj antiguo junto a una veladora apagada de papá; la manecilla marca las 4:15."),
                ("clue.rx.title", "Receta médica"),
                ("clue.rx.date", "Comedor — Control diario"),
                ("clue.rx.body", "Indicaciones genéricas de seguimiento: toma matutina después del desayuno y toma nocturna antes de dormir."),
                ("clue.stamp.title", "Estampa religiosa"),
                ("clue.stamp.date", "Pasillo — Junto al cuarto de Sofi"),
                ("clue.stamp.body", "Estampa gastada por los años con una vela pequeña al pie del marco."),
                ("clue.card.title", "Tarjeta de cita clínica"),
                ("clue.card.date", "Clínica San Agustín — Hermosillo"),
                ("clue.card.body", "Control de seguimiento matutino en el área de atención psicológica. Presentarse diez minutos antes."),
                ("clue.todo.title", "Lista de pendientes"),
                ("clue.todo.date", "Puerta del refrigerador"),
                ("clue.todo.body", "1) Comprar garrafón de agua. 2) Regar el naranjo del patio. 3) No dejar la estufa abierta. 4) Tomar pastillas de la noche."),
                ("clue.press.title", "Recorte de prensa"),
                ("clue.press.date", "Archivo local — Hemeroteca"),
                ("clue.press.body", "Crónica breve sobre la búsqueda infructuosa de los menores tras el siniestro carretero en el tramo sur."),
                ("clue.receipt.title", "Recibo de farmacia"),
                ("clue.receipt.date", "Farmacia Pitic — Folio #0419"),
                ("clue.receipt.body", "Comprobante mensual de surtido genérico para control y descanso nocturno. Pagado en efectivo."),
                ("clue.notes.title", "Libreta de reportero"),
                ("clue.notes.date", "Escritorio — Cobertura Obregón"),
                ("clue.notes.body", "Notas de ruta Hermosillo–Obregón: entrevistar testigos en zona sur, llevar videocámara cargada y grabadora de respaldo.")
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

            // Guion literal canon §4 (SCRIPT_MONTAJE_CH01.md) con pausa de silencio y audio ducking
            AddLine("speaker.mama", "dlg.ch01.s1.01", 1.2f);
            AddLine("speaker.gustavo", "dlg.ch01.s1.02", 1.5f);
            AddLine("speaker.mama", "dlg.ch01.s1.03", 1.1f);
            AddLine("speaker.gustavo", "dlg.ch01.s1.04", 1.4f);
            AddWait("meds_wait", "ch01_s1_meds_arranged");
            AddLine("speaker.gustavo", "dlg.ch01.s1.10", 1.5f);
            AddLine("speaker.mama", "dlg.ch01.s1.11", 1.0f);
            AddLine("speaker.gustavo", "dlg.ch01.s1.12", 1.2f);
            AddAction("mother_look_down");
            AddLine("speaker.mama", "dlg.ch01.s1.13", 1.6f);
            AddAction("gustavo_step_stop", 0.8f);
            AddLine("speaker.gustavo", "dlg.ch01.s1.14", 1.5f);
            AddAction("audio_duck_silence", 0.05f);
            AddPause(2.5f);
            AddFlag("gustavo_silencio_papa");
            AddLine("speaker.gustavo", "dlg.ch01.s1.15", 2.0f);
            AddAction("audio_restore_silence", 0.05f);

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
