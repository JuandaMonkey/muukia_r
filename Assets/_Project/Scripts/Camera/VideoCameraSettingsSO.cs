using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Configuración física, óptica y diegética de la videocámara de Gustavo.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_VideoCamera_Default", menuName = "MUUKIA/Video Camera Settings")]
    public class VideoCameraSettingsSO : ScriptableObject
    {
        [Header("Óptica y Transición")]
        public float defaultFov = 60f;
        public float equippedFov = 54f;
        public float maxZoomFov = 22f;
        public float zoomSpeed = 40f;
        public float transitionDuration = 0.45f;

        [Header("Batería y Visión Nocturna")]
        [Range(0f, 1f)] public float initialBattery = 0.85f;
        public float batteryDrainPerMinute = 0.015f;
        public float nightVisionExtraDrainPerMinute = 0.09f;
        [Range(0f, 1f)] public float minBatteryFloor = 0.05f;

        [Header("Respiración y Pulso de Mano")]
        public float handheldSwayAmplitude = 0.0045f;
        public float handheldSwayFrequency = 1.85f;
        public float focusBreathingAmplitude = 0.40f;
    }
}
