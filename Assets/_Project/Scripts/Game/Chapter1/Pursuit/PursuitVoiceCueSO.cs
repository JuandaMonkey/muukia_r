using System;
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA
{
    [Serializable]
    public sealed class PursuitVoiceEntry
    {
        public string cueId;
        public string speakerKey;
        public string textKey;
        public string fallbackSpeaker;
        [TextArea(1, 3)] public string fallbackText;
        public AudioClip normalClip;
        public AudioClip distortedClip;
        public float displaySeconds = 2.6f;
        public bool isThought;
        public bool briefMovementFreeze;
    }

    /// <summary>
    /// Datos narrativos, audios posicionales, objetivos y parámetros de ritmo para CH01_06_Pursuit.
    /// Contiene exclusivamente las líneas literales aprobadas en SCRIPT_MONTAJE_CH01 §4.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_Pursuit_NarrativeData", menuName = "MUUKIA/Chapter1/Pursuit Narrative Data")]
    public sealed class PursuitVoiceCueSO : ScriptableObject
    {
        [Header("Localización y Objetivos")]
        public TextTableSO textTable;
        public ObjectiveDefinitionSO objFollowDancer;
        public ObjectiveDefinitionSO objFollowVoices;
        public ObjectiveDefinitionSO objReachExit;

        [Header("Voces y pensamientos (orden del guion)")]
        public List<PursuitVoiceEntry> cues = new List<PursuitVoiceEntry>();

        [Header("Audio ambiental y de eventos")]
        public AudioClip undergroundAmbience;
        public AudioClip fluorescentBuzz;
        public AudioClip waterDrip;
        public AudioClip wallShiftGrind;
        public AudioClip tenabarisShk;
        public AudioClip powerOut;
        public AudioClip powerRestore;
        public AudioClip metalDoorOpen;
        public AudioClip concreteStep;

        [Header("Ritmo y seguridad")]
        public float friendFreezeSeconds = 1.5f;
        public float sofiFreezeSeconds = 2.0f;
        public float dancerRedEyesStareSeconds = 2.2f;
        public float lightsOutDurationSeconds = 2.4f;
        public float flashlightRange = 24f;
        public float flashlightIntensity = 8.2f;

        public PursuitVoiceEntry FindCue(string id)
        {
            for (int i = 0; i < cues.Count; i++)
                if (cues[i] != null && cues[i].cueId == id) return cues[i];
            return null;
        }
    }
}
