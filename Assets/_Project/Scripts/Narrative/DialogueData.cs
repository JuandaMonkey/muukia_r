using System;
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA
{
    [Serializable]
    public class DialogueLine
    {
        [Header("Claves de Texto (preferido)")]
        public string speakerKey;
        public string textKey;

        [Header("Valores directos / ScriptableObject")]
        public string speakerName;
        [TextArea(2, 6)]
        public string text;
        public AudioClip voiceAudioClip;
        public float typewriterSpeed = 0.032f;
        public bool isOffscreen = false;
        public bool autoAdvance = false;
        public float autoAdvanceDelay = 2.5f;

        [Header("Pausas y Señales Narrativas")]
        [Tooltip("Pausa silenciosa real en segundos antes de permitir avanzar o pasar de línea.")]
        public float pauseAfterLine = 0f;
        [Tooltip("Clave de evento/gesto disparado al mostrar esta línea (ej. mother_look_down, mother_smile, gustavo_silence).")]
        public string beatCueId;
        [Tooltip("Flag opcional que se registra en NarrativeFlags al completar esta línea.")]
        public string setFlagOnComplete;

        public string ResolveSpeaker(TextTableSO table = null)
        {
            return !string.IsNullOrEmpty(speakerKey)
                ? TextLookup.Resolve(speakerKey, table, speakerName)
                : speakerName;
        }

        public string ResolveText(TextTableSO table = null)
        {
            return !string.IsNullOrEmpty(textKey)
                ? TextLookup.Resolve(textKey, table, text)
                : text;
        }
    }
}
