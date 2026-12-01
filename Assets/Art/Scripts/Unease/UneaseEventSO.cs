using System;
using UnityEngine;

namespace MUUKIA
{
    public enum UneaseActionType
    {
        DisplacePose = 0,
        RestorePose = 1,
        RevealDecal = 2,
        HideDecal = 3,
        SwapToDegradedVariant = 4,
        SwapToCleanVariant = 5,
        OpenDoorAjar = 6,
        CloseDoor = 7,
        EnableObject = 8,
        DisableObject = 9
    }

    [Serializable]
    public struct UneaseActionEntry
    {
        [Tooltip("ID del UneaseAnchor objetivo en la escena.")]
        public string targetAnchorId;
        public UneaseActionType actionType;
        [Tooltip("Ángulo para puerta entreabierta o fadeTarget (0..1) para Decals.")]
        public float floatParameter;
    }

    /// <summary>
    /// Evento discreto de inquietud psicológica (ScriptableObject).
    /// Modifica props, decals o puertas con transición gradual fuera de vista y cancela si el jugador mira.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_UneaseEvent", menuName = "MUUKIA/Art/Unease Event")]
    public class UneaseEventSO : ScriptableObject
    {
        [Header("Identificación")]
        [SerializeField] private string eventId = "UE_House_MicroShift_01";
        [SerializeField] private bool oneShot = true;
        [Min(0f)]
        [SerializeField] private float cooldownSeconds = 18f;

        [Header("Ventana de Decay Permitida")]
        [Range(0f, 1f)] [SerializeField] private float minGlobalDecay = 0.0f;
        [Range(0f, 1f)] [SerializeField] private float maxGlobalDecay = 1.0f;

        [Header("Visibilidad y Transición Fade")]
        [Tooltip("Si es true, espera a que TODOS sus anchors queden fuera de cámara u ocluidos.")]
        [SerializeField] private bool requirePlayerNotLooking = true;
        [Tooltip("Duración del fade/transición gradual (evita pops).")]
        [Min(0.05f)]
        [SerializeField] private float transitionDuration = 1.25f;
        [Tooltip("Si es true, aborta y revierte la transición si el jugador vuelve a mirar antes de completarse.")]
        [SerializeField] private bool cancelIfPlayerLooksDuringTransition = true;

        [Header("Impacto en Degradación")]
        [Range(-0.25f, 0.5f)]
        [SerializeField] private float deltaGlobalDecay = 0.015f;
        [Tooltip("Opcional: ID de DecayZone para subir degradación localizada.")]
        [SerializeField] private string targetZoneId = "";
        [Range(-0.5f, 0.5f)]
        [SerializeField] private float deltaZoneDecay = 0.0f;

        [Header("Acciones sobre Anchors en Escena")]
        [SerializeField] private UneaseActionEntry[] actions;

        [Header("Feedback Audio / Videocámara (Opcional)")]
        [SerializeField] private AudioClip sfxClip;
        [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.45f;
        [SerializeField] private bool triggerVhsGlitchIfEquipped = false;
        [Range(0f, 1f)] [SerializeField] private float glitchIntensity = 0.35f;
        [Range(0.1f, 3f)] [SerializeField] private float glitchDuration = 0.55f;

        public string EventId => eventId;
        public bool OneShot => oneShot;
        public float CooldownSeconds => cooldownSeconds;
        public float MinGlobalDecay => minGlobalDecay;
        public float MaxGlobalDecay => maxGlobalDecay;
        public bool RequirePlayerNotLooking => requirePlayerNotLooking;
        public float TransitionDuration => transitionDuration;
        public bool CancelIfPlayerLooksDuringTransition => cancelIfPlayerLooksDuringTransition;
        public float DeltaGlobalDecay => deltaGlobalDecay;
        public string TargetZoneId => targetZoneId;
        public float DeltaZoneDecay => deltaZoneDecay;
        public UneaseActionEntry[] Actions => actions;
        public AudioClip SfxClip => sfxClip;
        public float SfxVolume => sfxVolume;
        public bool TriggerVhsGlitchIfEquipped => triggerVhsGlitchIfEquipped;
        public float GlitchIntensity => glitchIntensity;
        public float GlitchDuration => glitchDuration;

        public void ConfigureForTest(
            string id,
            float minDecay,
            float maxDecay,
            bool notLooking,
            float duration,
            bool cancelOnLook,
            float decayDelta,
            UneaseActionEntry[] entries,
            bool isOneShot = true)
        {
            eventId = id;
            minGlobalDecay = minDecay;
            maxGlobalDecay = maxDecay;
            requirePlayerNotLooking = notLooking;
            transitionDuration = Mathf.Max(0.05f, duration);
            cancelIfPlayerLooksDuringTransition = cancelOnLook;
            deltaGlobalDecay = decayDelta;
            actions = entries;
            oneShot = isOneShot;
        }
    }
}
