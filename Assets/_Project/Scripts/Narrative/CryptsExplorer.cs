using UnityEngine;

namespace MUUKIA
{
    /// <summary>Administra luz de guía legible en criptas sin volver obligatoria la visión nocturna.</summary>
    public sealed class CryptsExplorer : MonoBehaviour
    {
        [SerializeField] private CryptsLightingProfileSO profile;
        [SerializeField] private Light[] routeLights;
        [SerializeField] private float refreshInterval = 0.5f;
        private BatterySystem battery;
        private float refreshTimer;

        public void Configure(CryptsLightingProfileSO lightingProfile, Light[] guideLights)
        {
            profile = lightingProfile;
            routeLights = guideLights;
        }

        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) battery = player.GetComponentInChildren<BatterySystem>();
            SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_CRYPTS, "ch01_s7_crypts_entry");
            ApplyLighting();
        }

        private void Update()
        {
            refreshTimer -= Time.deltaTime;
            if (refreshTimer > 0f) return;
            refreshTimer = refreshInterval;
            ApplyLighting();
        }

        private void ApplyLighting()
        {
            if (profile == null || routeLights == null) return;
            bool low = battery != null && battery.CurrentCharge <= profile.LowBatteryThreshold;
            float target = low ? profile.LowBatteryGuideIntensity : profile.NormalGuideIntensity;
            for (int i = 0; i < routeLights.Length; i++)
                if (routeLights[i] != null) routeLights[i].intensity = Mathf.Max(profile.DarkAmbientIntensity, target);
        }
    }
}
