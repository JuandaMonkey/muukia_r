using System;
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA
{
    [Serializable]
    public sealed class CryptsDialogueCue
    {
        public string cueId;
        public string speakerKey;
        public string textKey;
        public string fallbackSpeaker;
        [TextArea(1, 3)] public string fallbackText;
        public AudioClip clip;
        public float displaySeconds = 2.6f;
        public bool isThought;
    }

    /// <summary>
    /// Datos narrativos, audios, diario de Miguel Maderos y parámetros de ritmo para CH01_07_Crypts.
    /// Todas las líneas corresponden literalmente a SCRIPT_MONTAJE_CH01 §4.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_Crypts_NarrativeData", menuName = "MUUKIA/Chapter1/Crypts Narrative Data")]
    public sealed class CryptsNarrativeDataSO : ScriptableObject
    {
        [Header("Localización, Objetivos y Diario")]
        public TextTableSO textTable;
        public ObjectiveDefinitionSO objExploreCrypts;
        public ObjectiveDefinitionSO objInvestigateAbyss;
        public DiaryEntrySO diaryMaderosOrigin;

        [Header("Diálogos y pensamientos")]
        public List<CryptsDialogueCue> cues = new List<CryptsDialogueCue>();

        [Header("Audio ambiental y climax")]
        public AudioClip deepCryptAmbience;
        public AudioClip distantTenabarisShk;
        public AudioClip waterDrip;
        public AudioClip paperInspect;
        public AudioClip cameraInterference;
        public AudioClip violentStaticCut;
        public AudioClip concreteStep;

        [Header("Ritmo de escena")]
        public float preSilencePauseSeconds = 2.3f;
        public float pitStareFocusSeconds = 2.0f;
        public float blackoutHoldSeconds = 1.6f;

        public CryptsDialogueCue FindCue(string id)
        {
            for (int i = 0; i < cues.Count; i++)
                if (cues[i] != null && cues[i].cueId == id) return cues[i];
            return null;
        }
    }
}
