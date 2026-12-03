using UnityEngine;

namespace MUUKIA
{
    [CreateAssetMenu(fileName = "SO_CH01_CryptsLighting", menuName = "MUUKIA/Chapter 1/Crypts Lighting Profile")]
    public sealed class CryptsLightingProfileSO : ScriptableObject
    {
        [SerializeField, Range(0f, 1f)] private float lowBatteryThreshold = 0.22f;
        [SerializeField, Min(0f)] private float normalGuideIntensity = 1.15f;
        [SerializeField, Min(0.05f)] private float lowBatteryGuideIntensity = 0.72f;
        [SerializeField, Min(0f)] private float darkAmbientIntensity = 0.12f;
        public float LowBatteryThreshold => lowBatteryThreshold;
        public float NormalGuideIntensity => normalGuideIntensity;
        public float LowBatteryGuideIntensity => lowBatteryGuideIntensity;
        public float DarkAmbientIntensity => darkAmbientIntensity;
    }
}
