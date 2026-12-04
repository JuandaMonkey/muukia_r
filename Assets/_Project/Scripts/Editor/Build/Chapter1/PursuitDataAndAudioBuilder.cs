#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using MUUKIA;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Fase 1 de CH01_06_Pursuit: crea la estructura de carpetas bajo
    /// Assets/_Project/Scenes/Chapter1/CH01_06_Pursuit/{Prefabs,Materials,Textures,Meshes,Audio,Data},
    /// genera los objetivos encadenados, registra en TextTable las líneas literales del guion,
    /// sintetiza los placeholders WAV subterráneos/posicionales y construye SO_Pursuit_NarrativeData.
    /// </summary>
    public static class PursuitDataAndAudioBuilder
    {
        public const string SceneRoot = "Assets/_Project/Scenes/Chapter1/CH01_06_Pursuit";
        public const string DataDir = SceneRoot + "/Data";
        public const string AudioDir = SceneRoot + "/Audio";

        [MenuItem("MUUKIA/Build/Chapter 1/Generar Datos y Audio CH01_06_Pursuit")]
        public static void BuildFromMenu()
        {
            var audio = AudioFactory.BuildAllAudio();
            var so = ScriptableObjectFactory.BuildAllScriptableObjects(audio);
            BuildData(so.TextTableMaster as TextTableSO, forceRegenAudio: true);
            Debug.Log("[PursuitDataAndAudioBuilder] Datos y audio de CH01_06_Pursuit generados.");
        }

        public static PursuitVoiceCueSO BuildData(TextTableSO masterTable, bool forceRegenAudio = false)
        {
            foreach (string sub in new[] { "Prefabs", "Materials", "Textures", "Meshes", "Audio", "Data" })
                BuildReflect.EnsureDir(SceneRoot + "/" + sub);

            var entries = new List<(string key, string es)>
            {
                ("obj.ch01.s6.follow_dancer.title", "Sigue al danzante"),
                ("obj.ch01.s6.follow_dancer.desc", "Adéntrate en los pasillos subterráneos tras la silueta."),
                ("obj.ch01.s6.follow_voices.title", "Sigue las voces en el laberinto"),
                ("obj.ch01.s6.follow_voices.desc", "Escucha los corredores y busca la salida."),
                ("obj.ch01.s6.reach_exit.title", "Sal del laberinto"),
                ("obj.ch01.s6.reach_exit.desc", "Acércate a la puerta metálica entreabierta."),
                ("speaker.pursuit.kike", "KIKE (V.O.)"),
                ("speaker.pursuit.carlitos", "CARLITOS (V.O.)"),
                ("speaker.pursuit.alexito", "ALEXITO (V.O.)"),
                ("speaker.pursuit.juanda", "JUANDA (V.O.)"),
                ("speaker.pursuit.sofi", "SOFI (V.O.)"),
                ("speaker.pursuit.gustavo", "GUSTAVO"),
                ("dlg.ch01.s6.kike_1", "¡Gustavo! ¡Apúrate, güey!"),
                ("dlg.ch01.s6.carlitos_1", "¡Nos van a dejar!"),
                ("dlg.ch01.s6.gus_what", "¿Qué…? No puede ser."),
                ("dlg.ch01.s6.alexito_1", "¡Por acá, Gus!"),
                ("dlg.ch01.s6.juanda_1", "¡JAJAJA! ¡Te gané!"),
                ("dlg.ch01.s6.gus_thought_them", "Son ellos… ¿por qué estoy escuchándolos?"),
                ("dlg.ch01.s6.sofi_gus", "Gus…"),
                ("dlg.ch01.s6.gus_sofi", "¿Sofi?"),
                ("dlg.ch01.s6.sofi_where", "¿Dónde estás?"),
                ("dlg.ch01.s6.sofi_promise", "Me dijiste que me ibas a cuidar…"),
                ("dlg.ch01.s6.gus_looked", "¡Yo te busqué!"),
                ("dlg.ch01.s6.gus_thought_leave", "Tengo que salir de aquí…"),
                ("dlg.ch01.s6.sofi_here", "Gus… por aquí."),
                ("ui.prompt.pursuit_open_door", "[E] Abrir puerta metálica")
            };
            Chapter1SoFactory.UpsertTextEntries(masterTable, entries);

            var oExit = Chapter1SoFactory.MakeObjective(DataDir + "/SO_Objective_CH01_06_ReachExit.asset",
                "ch01_06_reach_exit", "obj.ch01.s6.reach_exit.title", "obj.ch01.s6.reach_exit.desc", null, masterTable) as ObjectiveDefinitionSO;
            var oVoices = Chapter1SoFactory.MakeObjective(DataDir + "/SO_Objective_CH01_06_FollowVoices.asset",
                "ch01_06_follow_voices", "obj.ch01.s6.follow_voices.title", "obj.ch01.s6.follow_voices.desc", oExit, masterTable) as ObjectiveDefinitionSO;
            var oDancer = Chapter1SoFactory.MakeObjective(DataDir + "/SO_Objective_CH01_06_FollowDancer.asset",
                "ch01_06_follow_dancer", "obj.ch01.s6.follow_dancer.title", "obj.ch01.s6.follow_dancer.desc", oVoices, masterTable) as ObjectiveDefinitionSO;

            AudioClip clipAmb = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Pursuit_SubterraneanAmbience.wav", 6.0f, true, 601, forceRegenAudio, SampleSubterraneanAmbience);
            AudioClip clipBuzz = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Pursuit_FluorescentBuzz.wav", 3.5f, true, 602, forceRegenAudio, SampleFluorescentBuzz);
            AudioClip clipDrip = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Pursuit_WaterDrip.wav", 1.2f, false, 603, forceRegenAudio, SampleWaterDrip);
            AudioClip clipShift = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Pursuit_WallShiftGrind.wav", 1.8f, false, 604, forceRegenAudio, SampleConcreteShift);
            AudioClip clipShk = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Pursuit_Tenabaris_Shk.wav", 2.4f, false, 605, forceRegenAudio, ObregonDataAndAudioBuilder.SampleTenabarisThreePulses);
            AudioClip clipPowerOut = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Pursuit_PowerOut.wav", 1.5f, false, 606, forceRegenAudio, SamplePowerOut);
            AudioClip clipPowerOn = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Pursuit_PowerRestore.wav", 1.2f, false, 607, forceRegenAudio, SamplePowerRestore);
            AudioClip clipDoor = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Pursuit_MetalDoorOpen.wav", 1.6f, false, 608, forceRegenAudio, SampleMetalDoorOpen);
            AudioClip clipStep = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Pursuit_StepConcrete.wav", 0.22f, false, 609, forceRegenAudio,
                (t, r) => ObregonDataAndAudioBuilder.SampleStep(t, r, 185f, 0.038f, 0.24f));

            AudioClip voBoy = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Pursuit_VO_BoyCall.wav", 1.4f, false, 610, forceRegenAudio, (t, r) => SampleVoiceFormant(t, r, 315f, 1.0f, false));
            AudioClip voLaugh = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Pursuit_VO_BoyLaugh.wav", 1.5f, false, 611, forceRegenAudio, (t, r) => SampleVoiceFormant(t, r, 355f, 1.8f, false));
            AudioClip voBoyWarp = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Pursuit_VO_BoyDistorted.wav", 1.6f, false, 612, forceRegenAudio, (t, r) => SampleVoiceFormant(t, r, 235f, 1.0f, true));
            AudioClip voSofi = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Pursuit_VO_SofiCall.wav", 1.5f, false, 613, forceRegenAudio, (t, r) => SampleVoiceFormant(t, r, 390f, 0.7f, false));
            AudioClip voSofiWarp = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Pursuit_VO_SofiDistorted.wav", 1.8f, false, 614, forceRegenAudio, (t, r) => SampleVoiceFormant(t, r, 290f, 0.8f, true));

            var data = BuildReflect.LoadOrCreateSO(DataDir + "/SO_Pursuit_NarrativeData.asset", "MUUKIA.PursuitVoiceCueSO") as PursuitVoiceCueSO;
            data.name = "SO_Pursuit_NarrativeData";
            data.textTable = masterTable;
            data.objFollowDancer = oDancer;
            data.objFollowVoices = oVoices;
            data.objReachExit = oExit;
            data.undergroundAmbience = clipAmb;
            data.fluorescentBuzz = clipBuzz;
            data.waterDrip = clipDrip;
            data.wallShiftGrind = clipShift;
            data.tenabarisShk = clipShk;
            data.powerOut = clipPowerOut;
            data.powerRestore = clipPowerOn;
            data.metalDoorOpen = clipDoor;
            data.concreteStep = clipStep;
            data.flashlightRange = 24f;
            data.flashlightIntensity = 8.2f;
            data.cues.Clear();

            AddCue(data, "kike_1", "speaker.pursuit.kike", "dlg.ch01.s6.kike_1", "KIKE (V.O.)", "¡Gustavo! ¡Apúrate, güey!", voBoy, voBoyWarp, 2.4f, false, false);
            AddCue(data, "carlitos_1", "speaker.pursuit.carlitos", "dlg.ch01.s6.carlitos_1", "CARLITOS (V.O.)", "¡Nos van a dejar!", voBoy, voBoyWarp, 2.2f, false, false);
            AddCue(data, "gus_what", "speaker.pursuit.gustavo", "dlg.ch01.s6.gus_what", "GUSTAVO", "¿Qué…? No puede ser.", null, null, 2.2f, false, true);
            AddCue(data, "alexito_1", "speaker.pursuit.alexito", "dlg.ch01.s6.alexito_1", "ALEXITO (V.O.)", "¡Por acá, Gus!", voBoy, voBoyWarp, 2.2f, false, false);
            AddCue(data, "juanda_1", "speaker.pursuit.juanda", "dlg.ch01.s6.juanda_1", "JUANDA (V.O.)", "¡JAJAJA! ¡Te gané!", voLaugh, voBoyWarp, 2.3f, false, false);
            AddCue(data, "gus_thought_them", string.Empty, "dlg.ch01.s6.gus_thought_them", string.Empty, "Son ellos… ¿por qué estoy escuchándolos?", null, null, 2.7f, true, false);
            AddCue(data, "sofi_gus", "speaker.pursuit.sofi", "dlg.ch01.s6.sofi_gus", "SOFI (V.O.)", "Gus…", voSofi, voSofiWarp, 2.0f, false, true);
            AddCue(data, "gus_sofi", "speaker.pursuit.gustavo", "dlg.ch01.s6.gus_sofi", "GUSTAVO", "¿Sofi?", null, null, 1.9f, false, false);
            AddCue(data, "sofi_where", "speaker.pursuit.sofi", "dlg.ch01.s6.sofi_where", "SOFI (V.O.)", "¿Dónde estás?", voSofi, voSofiWarp, 2.2f, false, false);
            AddCue(data, "sofi_promise", "speaker.pursuit.sofi", "dlg.ch01.s6.sofi_promise", "SOFI (V.O.)", "Me dijiste que me ibas a cuidar…", voSofiWarp, voSofiWarp, 2.8f, false, false);
            AddCue(data, "gus_looked", "speaker.pursuit.gustavo", "dlg.ch01.s6.gus_looked", "GUSTAVO", "¡Yo te busqué!", null, null, 2.2f, false, false);
            AddCue(data, "gus_thought_leave", string.Empty, "dlg.ch01.s6.gus_thought_leave", string.Empty, "Tengo que salir de aquí…", null, null, 2.4f, true, false);
            AddCue(data, "sofi_here", "speaker.pursuit.sofi", "dlg.ch01.s6.sofi_here", "SOFI (V.O.)", "Gus… por aquí.", voSofi, voSofiWarp, 2.4f, false, false);

            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssets();
            return data;
        }

        private static void AddCue(PursuitVoiceCueSO so, string id, string spkKey, string txtKey, string spk, string txt,
            AudioClip normal, AudioClip warp, float secs, bool thought, bool freeze)
        {
            so.cues.Add(new PursuitVoiceEntry
            {
                cueId = id, speakerKey = spkKey, textKey = txtKey, fallbackSpeaker = spk, fallbackText = txt,
                normalClip = normal, distortedClip = warp, displaySeconds = secs, isThought = thought, briefMovementFreeze = freeze
            });
        }

        private static float SampleSubterraneanAmbience(float t, System.Random r)
        {
            float rumble = Mathf.Sin(t * 2f * Mathf.PI * 44f) * 0.14f + Mathf.Sin(t * 2f * Mathf.PI * 66f) * 0.08f;
            float air = ((float)r.NextDouble() * 2f - 1f) * (0.045f + 0.02f * Mathf.Sin(t * 0.7f));
            return rumble + air;
        }

        private static float SampleFluorescentBuzz(float t, System.Random r)
        {
            float hum = Mathf.Sin(t * 2f * Mathf.PI * 120f) * 0.11f + Mathf.Sin(t * 2f * Mathf.PI * 240f) * 0.04f;
            float arc = (Mathf.Sin(t * 17f) > 0.78f ? 1f : 0.15f) * ((float)r.NextDouble() * 2f - 1f) * 0.06f;
            return hum + arc;
        }

        private static float SampleWaterDrip(float t, System.Random _) =>
            Mathf.Sin(t * 2f * Mathf.PI * (780f + 420f * Mathf.Exp(-t * 14f))) * Mathf.Exp(-t * 8.5f) * 0.34f;

        private static float SampleConcreteShift(float t, System.Random r)
        {
            float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / 1.8f));
            float low = Mathf.Sin(t * 2f * Mathf.PI * 56f) * 0.16f;
            float grit = ((float)r.NextDouble() * 2f - 1f) * 0.22f * (0.5f + 0.5f * Mathf.Sin(t * 24f));
            return (low + grit) * env;
        }

        private static float SamplePowerOut(float t, System.Random r)
        {
            float clunk = t < 0.12f ? Mathf.Sin(t * 2f * Mathf.PI * 95f) * Mathf.Exp(-t * 28f) * 0.65f : 0f;
            float spinDown = Mathf.Sin(t * 2f * Mathf.PI * Mathf.Lerp(180f, 38f, Mathf.Clamp01(t / 1.4f))) * Mathf.Exp(-t * 2.4f) * 0.28f;
            return clunk + spinDown + ((float)r.NextDouble() * 2f - 1f) * 0.03f * Mathf.Exp(-t * 3f);
        }

        private static float SamplePowerRestore(float t, System.Random r)
        {
            float click = t < 0.08f ? ((float)r.NextDouble() * 2f - 1f) * Mathf.Exp(-t * 35f) * 0.5f : 0f;
            float strike = t > 0.10f ? Mathf.Sin(t * 2f * Mathf.PI * 120f) * (1f - Mathf.Exp(-(t - 0.1f) * 6f)) * 0.18f : 0f;
            return click + strike;
        }

        private static float SampleMetalDoorOpen(float t, System.Random r)
        {
            float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / 1.6f));
            float creak = Mathf.Sin(t * 2f * Mathf.PI * (145f + 22f * Mathf.Sin(t * 5.2f))) * 0.24f;
            float latch = t < 0.14f ? ((float)r.NextDouble() * 2f - 1f) * 0.45f * Mathf.Exp(-t * 18f) : 0f;
            return creak * env + latch;
        }

        private static float SampleVoiceFormant(float t, System.Random r, float pitchHz, float cadence, bool distorted)
        {
            float dur = 1.45f;
            float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / dur)) * (0.45f + 0.55f * Mathf.Abs(Mathf.Sin(t * MathF.PI * cadence)));
            float f = distorted ? pitchHz * (0.94f - 0.08f * Mathf.Sin(t * 9f)) : pitchHz * (1f + 0.03f * Mathf.Sin(t * 5f));
            float formant = Mathf.Sin(t * 2f * Mathf.PI * f) * 0.35f + Mathf.Sin(t * 2f * Mathf.PI * f * 2.02f) * 0.18f;
            float breath = ((float)r.NextDouble() * 2f - 1f) * (distorted ? 0.14f : 0.05f);
            float echo = (t > 0.24f) ? Mathf.Sin((t - 0.24f) * 2f * Mathf.PI * f) * 0.14f : 0f;
            return (formant + breath + echo) * env * 0.42f;
        }
    }
}
#endif
