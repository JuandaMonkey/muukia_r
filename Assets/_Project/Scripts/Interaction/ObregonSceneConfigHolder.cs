using UnityEngine;

namespace MUUKIA
{
    public sealed class ObregonSceneConfigHolder : MonoBehaviour
    {
        [SerializeField] private ObregonSceneConfigSO configuration;
        [SerializeField] private GameObject crimeAccessBarrier;
        [SerializeField] private GameObject victimPlaceholder;
        public ObregonSceneConfigSO Configuration => configuration;

        public void Configure(ObregonSceneConfigSO config, GameObject accessBarrier, GameObject victimMarker)
        {
            configuration = config;
            crimeAccessBarrier = accessBarrier;
            victimPlaceholder = victimMarker;
            ApplyConfiguration();
        }

        private void Awake() => ApplyConfiguration();

        private void ApplyConfiguration()
        {
            if (configuration == null) return;
            if (crimeAccessBarrier != null) crimeAccessBarrier.SetActive(!configuration.CrimeSiteAccessible);
            if (victimPlaceholder != null) victimPlaceholder.SetActive(configuration.ShowVictimPlaceholder);
        }
    }
}
