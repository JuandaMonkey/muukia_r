#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// PASO 1 & 4 de CH01_04_Obregon: garantiza la estructura de carpetas en
    /// Assets/_Project/Scenes/Chapter1/CH01_04_Obregon/{Prefabs,Materials,Textures,Meshes,Audio,Data,Timelines},
    /// crea SO_Obregon_NameTable, los 5 ObjectiveDefinitionSO, el diálogo PROVISIONAL del vecino,
    /// la entrada del diario y los WAV ambientales/tenábaris/cámara dedicados.
    /// </summary>
    public static class ObregonDataAndAudioBuilder
    {
        public const string SceneRoot = "Assets/_Project/Scenes/Chapter1/CH01_04_Obregon";
        public const string DataDir = SceneRoot + "/Data";
        public const string AudioDir = SceneRoot + "/Audio";
        private const int SampleRate = 44100;

        public sealed class ObregonDataBundle
        {
            public ObregonNameTableSO NameTable;
            public ObjectiveDefinitionSO ObjRoutine;
            public ObjectiveDefinitionSO ObjLookCastle;
            public ObjectiveDefinitionSO ObjFinishReport;
            public ObjectiveDefinitionSO ObjNeighbor;
            public ObjectiveDefinitionSO ObjLeave;
            public DialogueSequenceSO NeighborDialogue;
            public DiaryEntrySO MaderosDiary;
        }

        public sealed class ObregonAudioBundle
        {
            public AudioClip AfternoonAmbience;
            public AudioClip PatrolRadioDistant;
            public AudioClip CrowdMurmur;
            public AudioClip TenabarisPulse;
            public AudioClip CameraDistortHum;
            public AudioClip EvidenceSavedChime;
            public AudioClip HeartbeatAlter;
            public AudioClip StepAsphalt;
            public AudioClip StepConcrete;
            public AudioClip StepGravel;
        }

        public static ObregonDataBundle BuildData(TextTableSO masterTable)
        {
            foreach (string sub in new[] { "Prefabs", "Materials", "Textures", "Meshes", "Audio", "Data", "Timelines" })
                BuildReflect.EnsureDir(SceneRoot + "/" + sub);

            var nameTable = BuildReflect.LoadOrCreateSO(DataDir + "/SO_Obregon_NameTable.asset", "MUUKIA.ObregonNameTableSO") as ObregonNameTableSO;
            EditorUtility.SetDirty(nameTable);

            var entries = new List<(string key, string es)>
            {
                ("ch01.s4.location", "EXT. CIUDAD OBREGÓN — TARDE"),
                ("obj.ch01.s4.routine.title", "Graba la escena (0/5)"),
                ("obj.ch01.s4.routine.desc", "Levanta la cámara (Clic der.) y mantén grabado sobre el perímetro."),
                ("obj.ch01.s4.castle.title", "Mira hacia el castillo"),
                ("obj.ch01.s4.castle.desc", "Apunta y graba las ventanas del castillo al fondo."),
                ("obj.ch01.s4.finish.title", "Termina el reportaje (3/5)"),
                ("obj.ch01.s4.finish.desc", "Completa las últimas tomas del entorno."),
                ("obj.ch01.s4.neighbor.title", "Habla con el vecino"),
                ("obj.ch01.s4.neighbor.desc", "Pregunta al vecino cercano por la construcción."),
                ("obj.ch01.s4.leave.title", "Vuelve al auto"),
                ("obj.ch01.s4.leave.desc", "Regresa al sedán para marcharte."),
                ("speaker.gustavo", "GUSTAVO"),
                ("speaker.obregon.neighbor", "VECINO"),
                ("dlg.ch01.s4.nb.1", "Disculpe… ¿sabe quién construyó ese castillo?"),
                ("dlg.ch01.s4.nb.2", "Eso lo mandó hacer el doctor Miguel Maderos, el del Seguro."),
                ("dlg.ch01.s4.nb.3", "Si mal no recuerdo, también hizo las criptas de Obregón, por las Granjas Micas."),
                ("diary.obregon.maderos.title", "Castillo y criptas en Obregón"),
                ("diary.obregon.maderos.body", "Miguel Maderos — doctor del Seguro — castillo y criptas — Granjas Micas"),
                ("clue.ch01.s4.press_note.title", "Parte preliminar — C. Obregón"),
                ("clue.ch01.s4.press_note.loc", "CH01_04 · Perímetro policial"),
                ("clue.ch01.s4.press_note.body", "Perímetro acordonado en lote oeste. Vecinos reportan una silueta y sonido de tenábaris rumbo al castillo; cuerpo ya retirado."),
                ("ui.prompt.obregon_talk_neighbor", "[E] Hablar con el vecino"),
                ("ui.prompt.obregon_enter_car", "[E] Entrar"),
                ("ui.cam.evidence_saved", "Grabado")
            };
            Chapter1SoFactory.UpsertTextEntries(masterTable, entries);

            var oLeave = Chapter1SoFactory.MakeObjective(DataDir + "/SO_Objective_CH01_04_Leave.asset",
                "ch01_04_leave", "obj.ch01.s4.leave.title", "obj.ch01.s4.leave.desc", null, masterTable) as ObjectiveDefinitionSO;
            var oNeighbor = Chapter1SoFactory.MakeObjective(DataDir + "/SO_Objective_CH01_04_Neighbor.asset",
                "ch01_04_neighbor", "obj.ch01.s4.neighbor.title", "obj.ch01.s4.neighbor.desc", oLeave, masterTable) as ObjectiveDefinitionSO;
            var oFinish = Chapter1SoFactory.MakeObjective(DataDir + "/SO_Objective_CH01_04_FinishReport.asset",
                "ch01_04_finish_report", "obj.ch01.s4.finish.title", "obj.ch01.s4.finish.desc", oNeighbor, masterTable) as ObjectiveDefinitionSO;
            var oCastle = Chapter1SoFactory.MakeObjective(DataDir + "/SO_Objective_CH01_04_Castle.asset",
                "ch01_04_castle", "obj.ch01.s4.castle.title", "obj.ch01.s4.castle.desc", oFinish, masterTable) as ObjectiveDefinitionSO;
            var oRoutine = Chapter1SoFactory.MakeObjective(DataDir + "/SO_Objective_CH01_04_Routine.asset",
                "ch01_04_routine", "obj.ch01.s4.routine.title", "obj.ch01.s4.routine.desc", oCastle, masterTable) as ObjectiveDefinitionSO;

            var dlg = BuildReflect.LoadOrCreateSO(DataDir + "/SO_Dialogue_CH01_04_Neighbor.asset", "MUUKIA.DialogueSequenceSO") as DialogueSequenceSO;
            dlg.sequenceId = "ch01_04_neighbor_provisional";
            dlg.textTable = masterTable;
            dlg.steps.Clear();
            string q1 = "Disculpe… ¿sabe quién construyó ese castillo?";
            string q2 = nameTable.Format("Eso lo mandó hacer el doctor {Miguel Maderos}, el del Seguro.");
            string q3 = nameTable.Format("Si mal no recuerdo, también hizo las criptas de Obregón, por las {Granjas Micas}.");
            dlg.steps.Add(new DialogueStep { stepType = DialogueStepType.Line, speakerKey = "speaker.gustavo", textKey = "dlg.ch01.s4.nb.1", fallbackSpeaker = "GUSTAVO", fallbackText = q1, autoAdvance = false });
            dlg.steps.Add(new DialogueStep { stepType = DialogueStepType.Line, speakerKey = "speaker.obregon.neighbor", textKey = "dlg.ch01.s4.nb.2", fallbackSpeaker = "VECINO", fallbackText = q2, autoAdvance = false });
            dlg.steps.Add(new DialogueStep { stepType = DialogueStepType.Line, speakerKey = "speaker.obregon.neighbor", textKey = "dlg.ch01.s4.nb.3", fallbackSpeaker = "VECINO", fallbackText = q3, autoAdvance = false });
            var pressClue = BuildReflect.LoadOrCreateSO(DataDir + "/SO_Clue_CH01_04_PressNote.asset", "MUUKIA.ClueDefinitionSO");
            BuildReflect.SetStr(pressClue, "clueId", "ch01_04_press_note");
            BuildReflect.SetEnum(pressClue, "clueType", 4);
            BuildReflect.SetBool(pressClue, "countsTowardCompletion", false);
            BuildReflect.SetObj(pressClue, "textTable", masterTable);
            BuildReflect.SetStr(pressClue, "titleKey", "clue.ch01.s4.press_note.title");
            BuildReflect.SetStr(pressClue, "dateOrLocationKey", "clue.ch01.s4.press_note.loc");
            BuildReflect.SetStr(pressClue, "contentKey", "clue.ch01.s4.press_note.body");
            BuildReflect.SetStr(pressClue, "promptKey", "ui.clue.examine");
            EditorUtility.SetDirty(pressClue);

            EditorUtility.SetDirty(dlg);

            var diary = BuildReflect.LoadOrCreateSO(DataDir + "/SO_Diary_Obregon_Maderos.asset", "MUUKIA.DiaryEntrySO") as DiaryEntrySO;
            BuildReflect.SetStr(diary, "entryId", "diary_obregon_maderos");
            BuildReflect.SetStr(diary, "sceneId", SceneTransitionManager.SCENE_CH01_OBREGON);
            BuildReflect.SetObj(diary, "textTable", masterTable);
            BuildReflect.SetStr(diary, "titleKey", "diary.obregon.maderos.title");
            BuildReflect.SetStr(diary, "bodyKey", "diary.obregon.maderos.body");
            BuildReflect.SetBool(diary, "pendingScriptContent", false);
            EditorUtility.SetDirty(diary);

            AssetDatabase.SaveAssets();
            return new ObregonDataBundle
            {
                NameTable = nameTable, ObjRoutine = oRoutine, ObjLookCastle = oCastle,
                ObjFinishReport = oFinish, ObjNeighbor = oNeighbor, ObjLeave = oLeave,
                NeighborDialogue = dlg, MaderosDiary = diary
            };
        }

        public static ObregonAudioBundle BuildAllAudio(bool forceRegenerate = false)
        {
            BuildReflect.EnsureDir(AudioDir);
            var b = new ObregonAudioBundle
            {
                AfternoonAmbience = EnsureClip(AudioDir + "/AMB_Obregon_Afternoon.wav", 10.0f, true, 1201, forceRegenerate, SampleAfternoon),
                PatrolRadioDistant = EnsureClip(AudioDir + "/AMB_Obregon_PatrolRadio.wav", 6.0f, true, 1202, forceRegenerate, SamplePatrolRadio),
                CrowdMurmur = EnsureClip(AudioDir + "/AMB_Obregon_Murmur.wav", 8.0f, true, 1203, forceRegenerate, SampleMurmur),
                TenabarisPulse = EnsureClip(AudioDir + "/SFX_Obregon_Tenabaris.wav", 2.8f, false, 1204, forceRegenerate, SampleTenabarisThreePulses),
                CameraDistortHum = EnsureClip(AudioDir + "/SFX_Obregon_CamDistort.wav", 4.0f, true, 1205, forceRegenerate, SampleCamDistort),
                EvidenceSavedChime = EnsureClip(AudioDir + "/SFX_Obregon_Recorded.wav", 0.35f, false, 1206, forceRegenerate, SampleRecordedBeep),
                HeartbeatAlter = EnsureClip(AudioDir + "/SFX_Obregon_Heartbeat.wav", 0.90f, false, 1207, forceRegenerate, SampleHeartbeat),
                StepAsphalt = EnsureClip(AudioDir + "/SFX_Obregon_StepAsphalt.wav", 0.22f, false, 1208, forceRegenerate, (t, r) => SampleStep(t, r, 145f, 0.045f, 0.24f)),
                StepConcrete = EnsureClip(AudioDir + "/SFX_Obregon_StepConcrete.wav", 0.22f, false, 1209, forceRegenerate, (t, r) => SampleStep(t, r, 190f, 0.036f, 0.20f)),
                StepGravel = EnsureClip(AudioDir + "/SFX_Obregon_StepGravel.wav", 0.25f, false, 1210, forceRegenerate, SampleGravel)
            };
            AssetDatabase.SaveAssets();
            return b;
        }

        public static AudioClip EnsureClip(string path, float dur, bool loop, int seed, bool force, Func<float, System.Random, float> sampler)
        {
            if (force || !File.Exists(path))
            {
                int n = Mathf.Max(256, Mathf.RoundToInt(dur * SampleRate));
                var samples = new float[n];
                var rng = new System.Random(seed);
                for (int i = 0; i < n; i++) samples[i] = Mathf.Clamp(sampler(i / (float)SampleRate, rng), -0.98f, 0.98f);
                if (loop)
                {
                    int fade = Mathf.Min(n / 8, SampleRate / 3);
                    for (int i = 0; i < fade; i++) { float w = i / (float)fade; int tail = n - fade + i; samples[tail] = samples[tail] * (1f - w) + samples[i] * w; }
                }
                WriteWav(path, samples);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
            var c = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (c != null) c.name = Path.GetFileNameWithoutExtension(path);
            return c;
        }

        private static float SampleAfternoon(float t, System.Random r)
        {
            float wind = ((float)r.NextDouble() * 2f - 1f) * (0.035f + 0.015f * Mathf.Sin(t * 0.45f));
            float cicada = Mathf.Sin(t * 2f * Mathf.PI * 4250f) * 0.014f * (0.5f + 0.5f * Mathf.Sin(t * 2.2f));
            float traffic = Mathf.Sin(t * 2f * Mathf.PI * 52f) * 0.03f;
            return wind + cicada + traffic;
        }

        private static float SamplePatrolRadio(float t, System.Random r)
        {
            float burst = (t % 3.0f) < 0.75f ? 1f : 0.05f;
            float sq = Mathf.Exp(-Mathf.Abs((t % 3.0f) - 0.05f) * 45f) * 0.14f;
            float stat = ((float)r.NextDouble() * 2f - 1f) * 0.045f * burst;
            return sq + stat;
        }

        private static float SampleMurmur(float t, System.Random r) => ((float)r.NextDouble() * 2f - 1f) * 0.025f * (0.6f + 0.4f * Mathf.Sin(t * 1.1f));

        public static float SampleTenabarisThreePulses(float t, System.Random r)
        {
            // "Shk... shk... shk..." — tres pulsos orgánicos separados ~0.8 s
            float sum = 0f;
            foreach (float start in new[] { 0.15f, 0.95f, 1.75f })
            {
                float d = t - start;
                if (d >= 0f && d < 0.34f)
                {
                    float env = Mathf.Sin(Mathf.PI * (d / 0.34f)) * Mathf.Exp(-d * 4.5f);
                    float grain = (((float)r.NextDouble() * 2f - 1f) * 0.45f + Mathf.Sin(d * 2f * Mathf.PI * 3100f) * 0.12f);
                    sum += grain * env * 0.72f;
                }
            }
            return sum;
        }

        private static float SampleCamDistort(float t, System.Random r)
        {
            float sub = Mathf.Sin(t * 2f * Mathf.PI * 58f) * 0.22f + Mathf.Sin(t * 2f * Mathf.PI * 116f) * 0.09f;
            float flutter = ((float)r.NextDouble() * 2f - 1f) * 0.10f * (0.6f + 0.4f * Mathf.Sin(t * 19f));
            return sub + flutter;
        }

        private static float SampleRecordedBeep(float t, System.Random _) => Mathf.Sin(t * 2f * Mathf.PI * (t < 0.14f ? 1120f : 1480f)) * Mathf.Exp(-t * 10f) * 0.26f;

        private static float SampleHeartbeat(float t, System.Random _)
        {
            float thump1 = Mathf.Exp(-Mathf.Pow((t - 0.12f) * 14f, 2f)) * Mathf.Sin(t * 2f * Mathf.PI * 48f) * 0.55f;
            float thump2 = Mathf.Exp(-Mathf.Pow((t - 0.38f) * 14f, 2f)) * Mathf.Sin(t * 2f * Mathf.PI * 44f) * 0.40f;
            return thump1 + thump2;
        }

        public static float SampleStep(float t, System.Random r, float hz, float dec, float g) =>
            (Mathf.Sin(t * 2f * Mathf.PI * hz) * g + ((float)r.NextDouble() * 2f - 1f) * g * 0.5f) * Mathf.Exp(-t / dec);

        private static float SampleGravel(float t, System.Random r) => ((float)r.NextDouble() * 2f - 1f) * Mathf.Exp(-t * 22f) * 0.24f;

        private static void WriteWav(string path, float[] samples)
        {
            using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
            using var bw = new BinaryWriter(fs);
            int bl = samples.Length * 2;
            bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); bw.Write(36 + bl);
            bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVE")); bw.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
            bw.Write(16); bw.Write((short)1); bw.Write((short)1); bw.Write(SampleRate); bw.Write(SampleRate * 2); bw.Write((short)2); bw.Write((short)16);
            bw.Write(System.Text.Encoding.ASCII.GetBytes("data")); bw.Write(bl);
            for (int i = 0; i < samples.Length; i++) bw.Write((short)Mathf.RoundToInt(Mathf.Clamp(samples[i], -1f, 1f) * 32767f));
        }
    }
}
#endif
