#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Extiende SO_TextTable_Master y crea los ScriptableObjects de Montaje, Clínica y Capítulo 1
    /// manteniendo ScriptableObjectFactory por debajo de 500 líneas.
    /// </summary>
    public static class Chapter1SoFactory
    {
        public const string NarrativeSoDir = "Assets/_Project/ScriptableObjects/Narrative";
        public const string ClinicDir = "Assets/_Project/Scenes/Chapter1/CH01_02_Clinic";
        public const string ClinicDataDir = ClinicDir + "/Data";

        public sealed class ExtendedSoLibrary
        {
            public ScriptableObject StatuePresentState;
            public ScriptableObject ObjClinicAccompany;
            public ScriptableObject ObjClinicWaitEnter;
            public ScriptableObject ObjClinicCheckPhone;
            public ScriptableObject ObjClinicReturnCar;
            public ScriptableObject ObjClinicCar;
            public ScriptableObject PhoneMsgRamirez;
            public ScriptableObject DiaryCalendar;
            public ScriptableObject DiaryFamilyPhoto;
            public ScriptableObject DiaryFatherWatch;
            public ScriptableObject DiaryPrescription;
            public ScriptableObject DiaryStamp;
            public ScriptableObject DiaryClinicCard;
            public ScriptableObject DiaryMomTodo;
            public ScriptableObject DiaryPressClipping;
            public ScriptableObject DiaryPharmacyReceipt;
            public ScriptableObject DiaryGustavoNotes;
        }

        public static ExtendedSoLibrary BuildAll(AudioFactory.AudioLibrary audio, ScriptableObject masterTable)
        {
            BuildReflect.EnsureDir(NarrativeSoDir);
            BuildReflect.EnsureDir(ClinicDir);
            BuildReflect.EnsureDir(ClinicDataDir);
            BuildReflect.EnsureDir("Assets/_Project/ScriptableObjects/Diary");

            AppendChapterTextEntries(masterTable);

            var statueState = BuildReflect.LoadOrCreateSO(
                NarrativeSoDir + "/SO_StatuePresentState.asset",
                "MUUKIA.StatuePresentStateSO");
            BuildReflect.SetEnum(statueState, "mode", (int)StatuePresentMode.RestoredNewStatue);
            BuildReflect.SetBool(statueState, "fallsDuringCrashScene", true);
            BuildReflect.SetStr(statueState, "descriptionKey", "ch01.s5.statue_state");
            EditorUtility.SetDirty(statueState);

            MoveLegacyClinicAsset("SO_Objective_CH01_S2_BoardCar.asset");
            MoveLegacyClinicAsset("SO_Objective_CH01_S2_AccompanyMom.asset");
            MoveLegacyClinicAsset("SO_PhoneMsg_Ramirez.asset");

            var objClinicCar = MakeObjective(
                ClinicDataDir + "/SO_Objective_CH01_S2_BoardCar.asset",
                "ch01_s2_board_car",
                "obj.ch01.s2.car.title",
                "obj.ch01.s2.car.desc",
                null,
                masterTable);

            var objClinicReturn = MakeObjective(
                ClinicDataDir + "/SO_Objective_CH01_S2_ReturnToCar.asset",
                "ch01_s2_return_car",
                "obj.ch01.s2.return.title",
                "obj.ch01.s2.return.desc",
                objClinicCar,
                masterTable);

            var objClinicPhone = MakeObjective(
                ClinicDataDir + "/SO_Objective_CH01_S2_CheckPhone.asset",
                "ch01_s2_check_phone",
                "obj.ch01.s2.phone.title",
                "obj.ch01.s2.phone.desc",
                objClinicReturn,
                masterTable);

            var objClinicWait = MakeObjective(
                ClinicDataDir + "/SO_Objective_CH01_S2_WaitMomEnter.asset",
                "ch01_s2_wait_mom",
                "obj.ch01.s2.wait.title",
                "obj.ch01.s2.wait.desc",
                objClinicPhone,
                masterTable);

            var objClinicMom = MakeObjective(
                ClinicDataDir + "/SO_Objective_CH01_S2_AccompanyMom.asset",
                "ch01_s2_accompany_mom",
                "obj.ch01.s2.mom.title",
                "obj.ch01.s2.mom.desc",
                objClinicWait,
                masterTable);

            var ramirezMsg = BuildReflect.LoadOrCreateSO(
                ClinicDataDir + "/SO_PhoneMsg_Ramirez.asset",
                "MUUKIA.PhoneMessageSO");
            BuildReflect.SetStr(ramirezMsg, "messageId", "msg_ch01_s2_ramirez");
            BuildReflect.SetObj(ramirezMsg, "textTable", masterTable);
            BuildReflect.SetStr(ramirezMsg, "senderKey", "speaker.ramirez");
            BuildReflect.SetStr(ramirezMsg, "bodyKey", "dlg.ch01.s2.ramirez");
            BuildReflect.SetStr(ramirezMsg, "timestampText", "09:42");
            BuildReflect.SetFloat(ramirezMsg, "displayDuration", 6.5f);
            BuildReflect.SetObj(ramirezMsg, "vibrateClip", audio != null ? audio.CamcorderRecBeep : null);
            EditorUtility.SetDirty(ramirezMsg);

            AssetDatabase.SaveAssets();

            return new ExtendedSoLibrary
            {
                StatuePresentState = statueState,
                ObjClinicAccompany = objClinicMom,
                ObjClinicWaitEnter = objClinicWait,
                ObjClinicCheckPhone = objClinicPhone,
                ObjClinicReturnCar = objClinicReturn,
                ObjClinicCar = objClinicCar,
                PhoneMsgRamirez = ramirezMsg,
                DiaryCalendar = MakeDiary("SO_Diary_Calendar.asset", "diary_calendar", "clue.calendar.title", "clue.calendar.body", masterTable),
                DiaryFamilyPhoto = MakeDiary("SO_Diary_FamilyPhoto.asset", "diary_family_photo", "clue.photo.title", "clue.photo.body", masterTable),
                DiaryFatherWatch = MakeDiary("SO_Diary_FatherWatch.asset", "diary_father_watch", "clue.watch.title", "clue.watch.body", masterTable),
                DiaryPrescription = MakeDiary("SO_Diary_Prescription.asset", "diary_prescription", "clue.rx.title", "clue.rx.body", masterTable),
                DiaryStamp = MakeDiary("SO_Diary_Stamp.asset", "diary_stamp", "clue.stamp.title", "clue.stamp.body", masterTable),
                DiaryClinicCard = MakeDiary("SO_Diary_ClinicCard.asset", "diary_clinic_card", "clue.card.title", "clue.card.body", masterTable),
                DiaryMomTodo = MakeDiary("SO_Diary_MomTodo.asset", "diary_mom_todo", "clue.todo.title", "clue.todo.body", masterTable),
                DiaryPressClipping = MakeDiary("SO_Diary_PressClipping.asset", "diary_press_clipping", "clue.press.title", "clue.press.body", masterTable),
                DiaryPharmacyReceipt = MakeDiary("SO_Diary_PharmacyReceipt.asset", "diary_pharmacy_receipt", "clue.receipt.title", "clue.receipt.body", masterTable),
                DiaryGustavoNotes = MakeDiary("SO_Diary_GustavoNotes.asset", "diary_gustavo_notes", "clue.notes.title", "clue.notes.body", masterTable)
            };
        }

        private static void MoveLegacyClinicAsset(string fileName)
        {
            string oldPath = ClinicDir + "/" + fileName;
            string newPath = ClinicDataDir + "/" + fileName;
            if (AssetDatabase.LoadAssetAtPath<Object>(oldPath) != null && AssetDatabase.LoadAssetAtPath<Object>(newPath) == null)
            {
                AssetDatabase.MoveAsset(oldPath, newPath);
            }
        }

        private static ScriptableObject MakeDiary(string file, string id, string titleK, string bodyK, ScriptableObject table)
        {
            string path = "Assets/_Project/ScriptableObjects/Diary/" + file;
            var d = BuildReflect.LoadOrCreateSO(path, "MUUKIA.DiaryEntrySO");
            BuildReflect.SetStr(d, "entryId", id);
            BuildReflect.SetStr(d, "sceneId", "CH01_01_Home");
            BuildReflect.SetObj(d, "textTable", table);
            BuildReflect.SetStr(d, "titleKey", titleK);
            BuildReflect.SetStr(d, "bodyKey", bodyK);
            BuildReflect.SetBool(d, "pendingScriptContent", false);
            EditorUtility.SetDirty(d);
            return d;
        }

        public static void UpsertTextEntries(ScriptableObject table, IReadOnlyList<(string key, string es)> newEntries)
        {
            if (table == null || newEntries == null) return;
            LocalizationRegistry.EnsureBootstrapAsset(table as TextTableSO);

            var so = new SerializedObject(table);
            SerializedProperty prop = so.FindProperty("entries");
            var existingIndex = new Dictionary<string, int>();
            for (int i = 0; i < prop.arraySize; i++)
            {
                string k = prop.GetArrayElementAtIndex(i).FindPropertyRelative("key").stringValue;
                if (!string.IsNullOrEmpty(k) && !existingIndex.ContainsKey(k))
                {
                    existingIndex[k] = i;
                }
            }

            for (int i = 0; i < newEntries.Count; i++)
            {
                var item = newEntries[i];
                if (existingIndex.TryGetValue(item.key, out int idx))
                {
                    SerializedProperty el = prop.GetArrayElementAtIndex(idx);
                    el.FindPropertyRelative("es").stringValue = item.es;
                }
                else
                {
                    int newIdx = prop.arraySize;
                    prop.InsertArrayElementAtIndex(newIdx);
                    SerializedProperty el = prop.GetArrayElementAtIndex(newIdx);
                    el.FindPropertyRelative("key").stringValue = item.key;
                    el.FindPropertyRelative("es").stringValue = item.es;
                    el.FindPropertyRelative("en").stringValue = string.Empty;
                    existingIndex[item.key] = newIdx;
                }
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(table);
        }

        public static ScriptableObject MakeObjective(string assetPath, string id, string titleK, string descK, ScriptableObject nextObj, ScriptableObject table)
        {
            var o = BuildReflect.LoadOrCreateSO(assetPath, "MUUKIA.ObjectiveDefinitionSO");
            BuildReflect.SetStr(o, "objectiveId", id);
            BuildReflect.SetStr(o, "titleKey", titleK);
            BuildReflect.SetStr(o, "descriptionKey", descK);
            BuildReflect.SetObj(o, "nextObjective", nextObj);
            BuildReflect.SetObj(o, "textTable", table);
            EditorUtility.SetDirty(o);
            return o;
        }

        private static void AppendChapterTextEntries(ScriptableObject masterTable)
        {
            var entries = new List<(string key, string es)>
            {
                // Nombres de sección en SaveSystem
                ("scene.pr01.casa", "Prólogo · Casa"),
                ("scene.pr02.autobus", "Prólogo · Autobús"),
                ("scene.pr03.restos", "Prólogo · Restos"),
                ("scene.montage.01", "Montaje · Años posteriores"),
                ("scene.ch01.home", "CH01 · Hermosillo"),
                ("scene.ch01.clinic", "CH01 · Clínica"),
                ("scene.ch01.road", "CH01 · Carretera"),
                ("scene.ch01.obregon", "CH01 · Ciudad Obregón"),
                ("scene.ch01.crash", "CH01 · Accidente"),
                ("scene.ch01.pursuit", "CH01 · Persecución"),
                ("scene.ch01.crypts", "CH01 · Las criptas"),
                ("scene.ch01.end", "CH01 · Cierre"),
                ("scene.ch01.default", "Capítulo 1"),

                // Prompts nuevos
                ("ui.objective.header", "OBJETIVO"),
                ("ui.cam.controls", "[F] IR · [RUEDA] ZOOM · [R] REC · [C] SALIR"),
                ("ui.cam.toggle_hint", "[C] VIDEOCÁMARA"),
                ("ui.prompt.pickup_battery", "Tomar batería"),
                ("ui.prompt.start_car", "Mantener [E] Encender automóvil"),
                ("ui.prompt.clinic_wait_mom", "Acompaña a mamá a la entrada"),
                ("ui.prompt.talk_neighbor", "[E] Hablar con el vecino"),

                // Montaje literal §3
                ("montage.beat1.caption", "MONTAJE — AÑOS POSTERIORES AL ACCIDENTE"),
                ("montage.beat2.caption", "Búsqueda sin resultados — Fotografía y carteles de Sofía"),
                ("montage.beat3.missing", "La desaparición de Sofía y de los demás niños nunca fue esclarecida."),
                ("montage.beat3.mother", "Con el paso de los años, la madre de Gustavo comienza a presentar problemas psicológicos severos como consecuencia del trauma, el duelo y la incertidumbre que nunca pudo resolver. Su estado deteriora su vida cotidiana y necesita atención psiquiátrica."),
                ("montage.beat3.grows", "Gustavo crece."),
                ("montage.beat3.guilt", "Y con él, la culpa."),
                ("montage.beat3.grows_guilt", "Gustavo crece.\nY con él, la culpa."),
                ("montage.beat3.chapter", "CAPÍTULO 1 — EL REGRESO"),
                ("montage.prompt.continue", "[E] Continuar"),

                // CH01_02_Clinic literal §4
                ("ch01.s2.location", "EXT. CLÍNICA PSIQUIÁTRICA — HERMOSILLO — MAÑANA"),
                ("speaker.ramirez", "RAMÍREZ"),
                ("dlg.ch01.s2.ramirez", "Llegando a Obregón te vas directamente a Fernando Montes de Oca. Hay un asesinato. Necesito el reportaje hoy."),
                ("obj.ch01.s2.mom.title", "Acompaña a Mamá hasta la entrada"),
                ("obj.ch01.s2.mom.desc", "Acompaña a Mamá hasta la entrada"),
                ("obj.ch01.s2.wait.title", "Espera a que entre"),
                ("obj.ch01.s2.wait.desc", "Espera a que entre"),
                ("obj.ch01.s2.phone.title", "Revisa tu teléfono"),
                ("obj.ch01.s2.phone.desc", "Revisa tu teléfono"),
                ("obj.ch01.s2.return.title", "Vuelve al auto"),
                ("obj.ch01.s2.return.desc", "Vuelve al auto"),
                ("obj.ch01.s2.car.title", "Enciende el automóvil"),
                ("obj.ch01.s2.car.desc", "Enciende el automóvil"),
                ("ui.prompt.clinic_enter_car", "[E] Entrar"),
                ("ui.prompt.check_phone", "[E] Revisar teléfono"),
                ("ui.prompt.check_phone_hint", "[E] Revisar teléfono"),
                ("ch01.s2.door_plaque", "Acceso con cita"),

                // Estado provisional de estatua
                ("ch01.s5.statue_state", "Estatua ceremonial repuesta sobre el pedestal tras el accidente [PROVISIONAL]")
            };

            UpsertTextEntries(masterTable, entries);
        }
    }
}
#endif
