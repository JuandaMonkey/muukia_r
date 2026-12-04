#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using MUUKIA;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Fase 1 de CH01_07_Crypts: estructura de carpetas en Assets/_Project/Scenes/Chapter1/CH01_07_Crypts/,
    /// localización literal, objetivos encadenados, diario sobre Miguel Maderos y placeholders WAV.
    /// </summary>
    public static class CryptsDataAndAudioBuilder
    {
        public const string SceneRoot = "Assets/_Project/Scenes/Chapter1/CH01_07_Crypts";
        public const string DataDir = SceneRoot + "/Data";
        public const string AudioDir = SceneRoot + "/Audio";

        [MenuItem("MUUKIA/Build/Chapter 1/Generar Datos y Audio CH01_07_Crypts")]
        public static void BuildFromMenu()
        {
            var audio = AudioFactory.BuildAllAudio();
            var so = ScriptableObjectFactory.BuildAllScriptableObjects(audio);
            BuildData(so.TextTableMaster as TextTableSO, forceRegenAudio: true);
            Debug.Log("[CryptsDataAndAudioBuilder] Datos y audio de CH01_07_Crypts generados.");
        }

        public static CryptsNarrativeDataSO BuildData(TextTableSO masterTable, bool forceRegenAudio = false)
        {
            foreach (string sub in new[] { "Prefabs", "Materials", "Textures", "Meshes", "Audio", "Data" })
                BuildReflect.EnsureDir(SceneRoot + "/" + sub);

            var entries = new List<(string key, string es)>
            {
                ("obj.ch01.s7.explore.title", "Explora las criptas"),
                ("obj.ch01.s7.explore.desc", "Avanza con cuidado en la oscuridad."),
                ("obj.ch01.s7.abyss.title", "Encuentra la entrada subterránea"),
                ("obj.ch01.s7.abyss.desc", "Acércate a la abertura con la escalera descendente."),
                ("speaker.crypts.gustavo", "GUSTAVO"),
                ("speaker.crypts.sofi", "SOFI (V.O.)"),
                ("dlg.ch01.s7.sofi_door", "Gus… ¿por qué tardaste tanto en venir por mí?"),
                ("dlg.ch01.s7.gus_door_thought", "No… no puede ser ella."),
                ("dlg.ch01.s7.gus_thought_maderos", "¿Qué hacía este lugar debajo de las criptas?"),
                ("dlg.ch01.s7.gus_impossible", "No… esto no puede ser."),
                ("dlg.ch01.s7.sofi_gus", "Gus…"),
                ("dlg.ch01.s7.gus_sofi_ask", "¿Sofi? ¿Eres tú?"),
                ("dlg.ch01.s7.sofi_found", "Ya te encontré."),
                ("diary.crypts.maderos.title", "Pasadizos bajo las criptas — Miguel Maderos"),
                ("diary.crypts.maderos.body", "Planos y fotografías antiguas enlazan las construcciones de Miguel Maderos con los túneles bajo las criptas."),
                ("ui.prompt.crypts_inspect_docs", "[E] Examinar documentos de Miguel Maderos")
            };
            Chapter1SoFactory.UpsertTextEntries(masterTable, entries);

            var oAbyss = Chapter1SoFactory.MakeObjective(DataDir + "/SO_Objective_CH01_07_InvestigateAbyss.asset",
                "ch01_07_investigate_abyss", "obj.ch01.s7.abyss.title", "obj.ch01.s7.abyss.desc", null, masterTable) as ObjectiveDefinitionSO;
            var oExplore = Chapter1SoFactory.MakeObjective(DataDir + "/SO_Objective_CH01_07_ExploreCrypts.asset",
                "ch01_07_explore_crypts", "obj.ch01.s7.explore.title", "obj.ch01.s7.explore.desc", oAbyss, masterTable) as ObjectiveDefinitionSO;

            var diary = BuildReflect.LoadOrCreateSO(DataDir + "/SO_Diary_Crypts_Maderos.asset", "MUUKIA.DiaryEntrySO") as DiaryEntrySO;
            diary.name = "SO_Diary_Crypts_Maderos";
            BuildReflect.SetStr(diary, "entryId", "ch01_07_diary_maderos");
            BuildReflect.SetStr(diary, "sceneId", SceneTransitionManager.SCENE_CH01_CRYPTS);
            BuildReflect.SetObj(diary, "textTable", masterTable);
            BuildReflect.SetStr(diary, "titleKey", "diary.crypts.maderos.title");
            BuildReflect.SetStr(diary, "bodyKey", "diary.crypts.maderos.body");
            BuildReflect.SetBool(diary, "pendingScriptContent", false);
            EditorUtility.SetDirty(diary);

            AudioClip clipAmb = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Crypts_DeepAmbience.wav", 6.0f, true, 701, forceRegenAudio, SampleDeepCryptAmbience);
            AudioClip clipShk = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Crypts_DistantTenabaris.wav", 2.4f, false, 702, forceRegenAudio,
                (t, r) => ObregonDataAndAudioBuilder.SampleTenabarisThreePulses(t, r) * 0.45f);
            AudioClip clipDrip = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Crypts_WaterDrip.wav", 1.2f, false, 703, forceRegenAudio,
                (t, _) => Mathf.Sin(t * 2f * Mathf.PI * (840f + 360f * Mathf.Exp(-t * 13f))) * Mathf.Exp(-t * 7.5f) * 0.30f);
            AudioClip clipPaper = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Crypts_PaperInspect.wav", 0.55f, false, 704, forceRegenAudio,
                (t, r) => ((float)r.NextDouble() * 2f - 1f) * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / 0.55f)) * 0.25f);
            AudioClip clipInterf = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Crypts_CamInterference.wav", 1.8f, false, 705, forceRegenAudio, SampleCamInterference);
            AudioClip clipViolent = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Crypts_ViolentStaticCut.wav", 1.4f, false, 706, forceRegenAudio, SampleViolentCut);
            AudioClip clipStep = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Crypts_StepStone.wav", 0.22f, false, 707, forceRegenAudio,
                (t, r) => ObregonDataAndAudioBuilder.SampleStep(t, r, 175f, 0.036f, 0.22f));
            AudioClip voSofiCall = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Crypts_VO_SofiGus.wav", 1.5f, false, 708, forceRegenAudio, (t, r) => SampleChildEchoVoice(t, r, 410f, 1.4f, false));
            AudioClip voSofiFound = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Crypts_VO_SofiFound.wav", 1.9f, false, 709, forceRegenAudio, (t, r) => SampleChildEchoVoice(t, r, 340f, 1.8f, true));
            AudioClip voSofiDoor = ObregonDataAndAudioBuilder.EnsureClip(AudioDir + "/AUD_Crypts_VO_SofiDoor.wav", 2.1f, false, 710, forceRegenAudio, (t, r) => SampleChildEchoVoice(t, r, 385f, 2.0f, false));

            var data = BuildReflect.LoadOrCreateSO(DataDir + "/SO_Crypts_NarrativeData.asset", "MUUKIA.CryptsNarrativeDataSO") as CryptsNarrativeDataSO;
            data.name = "SO_Crypts_NarrativeData";
            data.textTable = masterTable;
            data.objExploreCrypts = oExplore;
            data.objInvestigateAbyss = oAbyss;
            data.diaryMaderosOrigin = diary;
            data.deepCryptAmbience = clipAmb;
            data.distantTenabarisShk = clipShk;
            data.waterDrip = clipDrip;
            data.paperInspect = clipPaper;
            data.cameraInterference = clipInterf;
            data.violentStaticCut = clipViolent;
            data.concreteStep = clipStep;
            data.cues.Clear();

            AddCue(data, "sofi_door", "speaker.crypts.sofi", "dlg.ch01.s7.sofi_door", "SOFI (V.O.)", "Gus… ¿por qué tardaste tanto en venir por mí?", voSofiDoor, 2.8f, false);
            AddCue(data, "gus_door_thought", string.Empty, "dlg.ch01.s7.gus_door_thought", string.Empty, "No… no puede ser ella.", null, 2.4f, true);
            AddCue(data, "gus_thought_maderos", string.Empty, "dlg.ch01.s7.gus_thought_maderos", string.Empty, "¿Qué hacía este lugar debajo de las criptas?", null, 2.8f, true);
            AddCue(data, "gus_impossible", "speaker.crypts.gustavo", "dlg.ch01.s7.gus_impossible", "GUSTAVO", "No… esto no puede ser.", null, 2.3f, false);
            AddCue(data, "sofi_gus", "speaker.crypts.sofi", "dlg.ch01.s7.sofi_gus", "SOFI (V.O.)", "Gus…", voSofiCall, 2.0f, false);
            AddCue(data, "gus_sofi_ask", "speaker.crypts.gustavo", "dlg.ch01.s7.gus_sofi_ask", "GUSTAVO", "¿Sofi? ¿Eres tú?", null, 2.2f, false);
            AddCue(data, "sofi_found", "speaker.crypts.sofi", "dlg.ch01.s7.sofi_found", "SOFI (V.O.)", "Ya te encontré.", voSofiFound, 2.3f, false);

            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssets();
            return data;
        }

        private static void AddCue(CryptsNarrativeDataSO so, string id, string spkKey, string txtKey, string spk, string txt, AudioClip clip, float secs, bool thought)
        {
            so.cues.Add(new CryptsDialogueCue
            {
                cueId = id, speakerKey = spkKey, textKey = txtKey, fallbackSpeaker = spk, fallbackText = txt,
                clip = clip, displaySeconds = secs, isThought = thought
            });
        }

        private static float SampleDeepCryptAmbience(float t, System.Random r)
        {
            float cavern = Mathf.Sin(t * 2f * Mathf.PI * 36f) * 0.16f + Mathf.Sin(t * 2f * Mathf.PI * 54f) * 0.09f;
            float draft = ((float)r.NextDouble() * 2f - 1f) * (0.04f + 0.02f * Mathf.Sin(t * 0.55f));
            return cavern + draft;
        }

        private static float SampleCamInterference(float t, System.Random r)
        {
            float buzz = Mathf.Sin(t * 2f * Mathf.PI * 60f) * 0.22f + Mathf.Sin(t * 2f * Mathf.PI * 210f) * 0.10f;
            float burst = ((float)r.NextDouble() * 2f - 1f) * (0.14f + 0.10f * Mathf.Sin(t * 18f));
            return (buzz + burst) * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / 1.8f));
        }

        private static float SampleViolentCut(float t, System.Random r)
        {
            float drop = t < 1.05f ? (((float)r.NextDouble() * 2f - 1f) * 0.52f + Mathf.Sin(t * 2f * Mathf.PI * 72f) * 0.35f) : 0f;
            float clickCut = (t >= 1.05f && t < 1.12f) ? Mathf.Sin(t * 2f * Mathf.PI * 48f) * Mathf.Exp(-(t - 1.05f) * 40f) * 0.7f : 0f;
            return drop + clickCut;
        }

        private static float SampleChildEchoVoice(float t, System.Random r, float pitchHz, float dur, bool heavyEcho)
        {
            float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / dur));
            float baseTone = Mathf.Sin(t * 2f * Mathf.PI * pitchHz) * 0.32f + Mathf.Sin(t * 2f * Mathf.PI * pitchHz * 2.01f) * 0.16f;
            float tail = t > 0.32f ? Mathf.Sin((t - 0.32f) * 2f * Mathf.PI * (pitchHz * 0.96f)) * (heavyEcho ? 0.24f : 0.14f) : 0f;
            float air = ((float)r.NextDouble() * 2f - 1f) * (heavyEcho ? 0.12f : 0.05f);
            return (baseTone + tail + air) * env * 0.44f;
        }
    }
}
#endif
