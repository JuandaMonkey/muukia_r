using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Controlador de foco parpadeante motivado con perfil ScriptableObject y reacción a GlobalDecayController.
    /// NOTA TÉCNICA: El MaterialPropertyBlock se restringe EXCLUSIVAMENTE a los renderers de los focos/filamentos.
    /// Nunca debe usarse sobre arquitectura ni props con MUUKIA/Art/DecaySurface, porque rompe SRP Batcher y GPU Resident Drawer.
    /// </summary>
    public class FlickeringLightController : MonoBehaviour
    {
        private const string DecayShaderName = "MUUKIA/Art/DecaySurface";
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        [Header("Referencias")]
        [SerializeField] private Light targetLight;
        [Tooltip("SOLO asignar el MeshRenderer del foco/filamento (nunca arquitectura ni props DecaySurface).")]
        [SerializeField] private Renderer emissiveBulbRenderer;
        [SerializeField] private AudioSource buzzAudioSource;
        [SerializeField] private FlickerProfileSO flickerProfile;

        [Header("Ajustes")]
        [SerializeField] private float baseLightIntensity = 1.4f;
        [ColorUsage(false, true)]
        [SerializeField] private Color baseEmissionColor = new Color(1.0f, 0.86f, 0.64f, 1f);
        [SerializeField] private float randomPhaseOffset = 0.0f;

        private MaterialPropertyBlock bulbPropertyBlock;
        private float cachedDecay = 0.02f;
        private float timer;

        private void Awake()
        {
            if (targetLight == null) targetLight = GetComponent<Light>();
            if (targetLight != null) baseLightIntensity = targetLight.intensity;
            ValidateBulbRenderer();
            bulbPropertyBlock = new MaterialPropertyBlock();
            if (randomPhaseOffset <= 0f)
            {
                randomPhaseOffset = Mathf.Abs(transform.position.x * 0.37f + transform.position.z * 0.71f) % 1f;
            }
        }

        private void OnValidate()
        {
            ValidateBulbRenderer();
        }

        private void ValidateBulbRenderer()
        {
            if (emissiveBulbRenderer == null) return;
            Material mat = emissiveBulbRenderer.sharedMaterial;
            if (mat != null && mat.shader != null && mat.shader.name == DecayShaderName)
            {
                Debug.LogWarning(
                    $"[FlickeringLightController] '{emissiveBulbRenderer.name}' usa '{DecayShaderName}'. " +
                    "MaterialPropertyBlock está restringido solo a focos/filamentos para no romper SRP Batcher ni GPU Resident Drawer.",
                    this);
                emissiveBulbRenderer = null;
            }
        }

        private void OnEnable()
        {
            if (GlobalDecayController.Instance != null)
            {
                cachedDecay = GlobalDecayController.Instance.CurrentDecayLevel;
                GlobalDecayController.Instance.OnDecayChanged += HandleDecayChanged;
            }

            if (buzzAudioSource != null && flickerProfile != null && flickerProfile.BuzzLoopClip != null)
            {
                buzzAudioSource.clip = flickerProfile.BuzzLoopClip;
                buzzAudioSource.loop = true;
                buzzAudioSource.volume = flickerProfile.BuzzVolume;
                buzzAudioSource.Play();
            }
        }

        private void OnDisable()
        {
            if (GlobalDecayController.Instance != null)
            {
                GlobalDecayController.Instance.OnDecayChanged -= HandleDecayChanged;
            }
        }

        private void HandleDecayChanged(float decay)
        {
            cachedDecay = decay;
        }

        private void Update()
        {
            if (flickerProfile == null || targetLight == null) return;

            timer += Time.deltaTime;
            float normalizedTime = (timer / flickerProfile.CycleDuration) + randomPhaseOffset;
            float mul = flickerProfile.EvaluateMultiplier(normalizedTime, cachedDecay);

            targetLight.intensity = baseLightIntensity * mul;

            if (emissiveBulbRenderer != null)
            {
                emissiveBulbRenderer.GetPropertyBlock(bulbPropertyBlock);
                bulbPropertyBlock.SetColor(EmissionColorId, baseEmissionColor * mul);
                emissiveBulbRenderer.SetPropertyBlock(bulbPropertyBlock);
            }

            if (buzzAudioSource != null)
            {
                buzzAudioSource.volume = flickerProfile.BuzzVolume * Mathf.Clamp01(0.4f + mul * 0.6f);
            }
        }
    }
}
