#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>Genera las notas opcionales del Prólogo como pistas persistibles.</summary>
    public static class PrologueNotesFactory
    {
        private const string NotesDir = "Assets/_Project/ScriptableObjects/Prologue/Notes";

        private sealed class Note
        {
            public readonly string Id, Title, Location, Body;
            public Note(string id, string title, string location, string body)
            { Id = id; Title = title; Location = location; Body = body; }
        }

        public static ScriptableObject[] BuildAll(ScriptableObject textTable)
        {
            BuildReflect.EnsureDir(NotesDir);
            var notes = new[]
            {
                new Note("pr01_mom_list", "Pendientes", "PR01 · Refrigerador",
                    "Tortillas, jabón y café.\nGus: no te olvides la lonchera de Sofi.\nRevisar la boleta de la excursión.\n— Mamá"),
                new Note("pr01_trip_form", "Autorización escolar", "PR01 · Escritorio",
                    "Autorizo la salida escolar de Sofía y sus compañeros Kike, Carlitos, Alexito y Juanda.\nSalida: 7:45 a. m.\nRegresan antes de las 6:00 p. m.\nContacto familiar: 000-000-0000.\nFirma: Mamá"),
                new Note("pr01_sofi_drawing", "Dibujo de Sofi", "PR01 · Cuaderno",
                    "Un camión dibujado con lápiz. Frente a él están Sofi, Gustavo y sus amigos.\nEn una esquina, casi borrado, aparece un venado con listones en las patas."),
                new Note("pr01_father_letter", "Para Gus", "PR01 · Cajón del escritorio",
                    "Gus: cuida a tu hermana cuando yo no esté.\nConfío en ti.\n— Papá"),
                new Note("pr01_mom_lunch", "Una nota de Mamá", "PR01 · Cocina",
                    "Gus, les dejé pan y jugo.\nPórtense bien. Los quiero."),
                new Note("pr01_trip_calendar", "Calendario", "PR01 · Cocina",
                    "La salida de excursión está marcada a las 7:45.\nCumpleaños: Sofi, 12 de abril."),
                new Note("pr01_bus_flyer", "Boletín de la excursión", "PR01 · Escritorio",
                    "Punto de encuentro: la parada del barrio.\nSalida: 7:45 a. m.\nRegreso aproximado: antes de las 6:00 p. m.\nInformes: 000-000-0000."),
                new Note("pr01_mirror_note", "Nota junto al tocador", "PR01 · Recámara",
                    "Gus: si el espejo pequeño vuelve a mancharse, déjalo secar junto a la ventana. Luego lo limpio."),
            };

            AddTextEntries(textTable, notes);
            var assets = new ScriptableObject[notes.Length];
            for (int i = 0; i < notes.Length; i++)
            {
                Note note = notes[i];
                string file = "SO_PR01_Note_" + ToFileToken(note.Id) + ".asset";
                ScriptableObject clue = BuildReflect.LoadOrCreateSO(NotesDir + "/" + file, "MUUKIA.ClueDefinitionSO");
                BuildReflect.SetStr(clue, "clueId", note.Id);
                BuildReflect.SetEnum(clue, "clueType", 4);
                BuildReflect.SetBool(clue, "countsTowardCompletion", false);
                BuildReflect.SetObj(clue, "textTable", textTable);
                BuildReflect.SetStr(clue, "titleKey", "pr01.note." + note.Id + ".title");
                BuildReflect.SetStr(clue, "dateOrLocationKey", "pr01.note." + note.Id + ".location");
                BuildReflect.SetStr(clue, "contentKey", "pr01.note." + note.Id + ".body");
                BuildReflect.SetStr(clue, "promptKey", "pr01.note.prompt");
                BuildReflect.SetStr(clue, "flagOnDiscover", "ReadNote_" + note.Id);
                EditorUtility.SetDirty(clue);
                assets[i] = clue;
            }

            AssetDatabase.SaveAssets();
            return assets;
        }

        private static void AddTextEntries(ScriptableObject table, Note[] notes)
        {
            if (table == null) return;
            var serialized = new SerializedObject(table);
            SerializedProperty entries = serialized.FindProperty("entries");
            if (entries == null || !entries.isArray) return;

            var desired = new List<(string key, string value)> { ("pr01.note.prompt", "Leer nota") };
            for (int i = 0; i < notes.Length; i++)
            {
                Note note = notes[i];
                string prefix = "pr01.note." + note.Id;
                desired.Add((prefix + ".title", note.Title));
                desired.Add((prefix + ".location", note.Location));
                desired.Add((prefix + ".body", note.Body));
            }

            foreach (var item in desired)
            {
                SerializedProperty entry = null;
                for (int i = 0; i < entries.arraySize; i++)
                {
                    SerializedProperty current = entries.GetArrayElementAtIndex(i);
                    if (current.FindPropertyRelative("key")?.stringValue == item.key)
                    { entry = current; break; }
                }
                if (entry == null)
                {
                    int index = entries.arraySize++;
                    entry = entries.GetArrayElementAtIndex(index);
                }
                entry.FindPropertyRelative("key").stringValue = item.key;
                entry.FindPropertyRelative("es").stringValue = item.value;
                entry.FindPropertyRelative("en").stringValue = item.value;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(table);
        }

        private static string ToFileToken(string value)
        {
            return value.Replace("pr01_", string.Empty).Replace('_', '-');
        }
    }
}
#endif
