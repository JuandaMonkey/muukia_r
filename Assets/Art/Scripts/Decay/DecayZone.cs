using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Zona espacial de override de Decay en World Space (máximo 8 activas por escena).
    /// No utiliza MaterialPropertyBlock para preservar SRP Batcher y GPU Resident Drawer.
    /// </summary>
    [ExecuteAlways]
    public class DecayZone : MonoBehaviour
    {
        [Header("Identificación y Alcance")]
        [SerializeField] private string zoneId = "Zone_Hallway";
        [Min(0.5f)]
        [SerializeField] private float radius = 4.5f;

        [Header("Override Local")]
        [Range(0f, 1f)]
        [SerializeField] private float targetDecay = 0.35f;
        [Range(0f, 1f)]
        [SerializeField] private float blendWeight = 1.0f;

        [Header("Acentos Locales de Habitación")]
        [Range(0f, 1f)]
        [SerializeField] private float extraWetness = 0.0f;
        [Range(0f, 1f)]
        [SerializeField] private float extraMold = 0.0f;

        public string ZoneId => zoneId;
        public float Radius => radius;
        public float TargetDecay => targetDecay;
        public float BlendWeight => blendWeight;
        public float ExtraWetness => extraWetness;
        public float ExtraMold => extraMold;

        private void OnEnable()
        {
            if (GlobalDecayController.Instance != null)
            {
                GlobalDecayController.Instance.RegisterZone(this);
            }
        }

        private void OnDisable()
        {
            if (GlobalDecayController.Instance != null)
            {
                GlobalDecayController.Instance.UnregisterZone(this);
            }
        }

        public void SetZoneParameters(float newTargetDecay, float newBlendWeight, float newExtraWetness = -1f, float newExtraMold = -1f)
        {
            targetDecay = Mathf.Clamp01(newTargetDecay);
            blendWeight = Mathf.Clamp01(newBlendWeight);
            if (newExtraWetness >= 0f) extraWetness = Mathf.Clamp01(newExtraWetness);
            if (newExtraMold >= 0f) extraMold = Mathf.Clamp01(newExtraMold);

            if (GlobalDecayController.Instance != null)
            {
                GlobalDecayController.Instance.MarkZonesDirty();
            }
        }

        public void AddZoneDecay(float delta)
        {
            targetDecay = Mathf.Clamp01(targetDecay + delta);
            if (GlobalDecayController.Instance != null)
            {
                GlobalDecayController.Instance.MarkZonesDirty();
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (GlobalDecayController.Instance != null)
            {
                GlobalDecayController.Instance.MarkZonesDirty();
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.Lerp(new Color(0.4f, 0.8f, 0.4f, 0.35f), new Color(0.6f, 0.15f, 0.12f, 0.55f), targetDecay);
            Gizmos.DrawWireSphere(transform.position, radius);
        }
#endif
    }
}
