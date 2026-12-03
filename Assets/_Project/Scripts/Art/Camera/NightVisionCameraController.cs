using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace MUUKIA
{
    /// <summary>
    /// Controlador 100% orientado a eventos (SIN polling en Update) para el visor y Night Vision.
    /// Se conecta a VideoCameraRig vía VideoCameraEventsBridge.
    /// </summary>
    public class NightVisionCameraController : MonoBehaviour
    {
        private static readonly int NightVisionBatteryShaderId = Shader.PropertyToID("_MUUKIA_NightVisionBattery");

        [Header("Volumes URP")]
        [SerializeField] private Volume cameraViewfinderVolume;
        [SerializeField] private Volume nightVisionVolume;
        [Min(0.02f)]
        [SerializeField] private float volumeFadeDuration = 0.16f;

        [Header("Luz IR Motivada en Videocámara")]
        [SerializeField] private Light irSpotLight;
        [SerializeField] private float irBaseIntensity = 4.5f;
        [SerializeField] private Color irLightColor = new Color(0.75f, 1.0f, 0.80f);

        [Header("Audio del Visor IR")]
        [SerializeField] private AudioSource cameraAudioSource;
        [SerializeField] private AudioClip nightVisionOnClip;
        [SerializeField] private AudioClip nightVisionOffClip;

        private IVideoCameraStateProvider boundProvider;
        private Coroutine viewfinderFadeRoutine;
        private Coroutine nightVisionFadeRoutine;

        private void OnEnable()
        {
            VideoCameraEventsBridge.OnProviderRegistered += HandleProviderRegistered;
            VideoCameraEventsBridge.OnProviderUnregistered += HandleProviderUnregistered;

            if (VideoCameraEventsBridge.CurrentProvider != null)
            {
                HandleProviderRegistered(VideoCameraEventsBridge.CurrentProvider);
            }
            else
            {
                ApplyImmediateState(equipped: false, nightVision: false, battery: 1f);
            }
        }

        private void OnDisable()
        {
            VideoCameraEventsBridge.OnProviderRegistered -= HandleProviderRegistered;
            VideoCameraEventsBridge.OnProviderUnregistered -= HandleProviderUnregistered;
            UnbindProvider();
            NightVisionRendererFeature.IsNightVisionEnabled = false;
        }

        private void HandleProviderRegistered(IVideoCameraStateProvider provider)
        {
            if (provider == null || boundProvider == provider) return;
            UnbindProvider();

            boundProvider = provider;
            boundProvider.OnCameraToggled += HandleCameraToggled;
            boundProvider.OnNightVisionToggled += HandleNightVisionToggled;
            boundProvider.OnBatteryChanged += HandleBatteryChanged;

            ApplyImmediateState(
                boundProvider.IsCameraEquipped,
                boundProvider.IsNightVisionActive,
                boundProvider.BatteryNormalized);
        }

        private void HandleProviderUnregistered(IVideoCameraStateProvider provider)
        {
            if (boundProvider == provider)
            {
                UnbindProvider();
                ApplyImmediateState(false, false, 1f);
            }
        }

        private void UnbindProvider()
        {
            if (boundProvider == null) return;
            boundProvider.OnCameraToggled -= HandleCameraToggled;
            boundProvider.OnNightVisionToggled -= HandleNightVisionToggled;
            boundProvider.OnBatteryChanged -= HandleBatteryChanged;
            boundProvider = null;
        }

        private void HandleCameraToggled(bool equipped)
        {
            FadeVolume(cameraViewfinderVolume, equipped ? 1f : 0f, ref viewfinderFadeRoutine);
            if (!equipped)
            {
                HandleNightVisionToggled(false);
            }
        }

        private void HandleNightVisionToggled(bool active)
        {
            NightVisionRendererFeature.IsNightVisionEnabled = active;

            if (irSpotLight != null)
            {
                irSpotLight.enabled = active;
                irSpotLight.color = irLightColor;
            }

            FadeVolume(nightVisionVolume, active ? 1f : 0f, ref nightVisionFadeRoutine);

            if (cameraAudioSource != null)
            {
                AudioClip clip = active ? nightVisionOnClip : nightVisionOffClip;
                if (clip != null) cameraAudioSource.PlayOneShot(clip, 0.55f);
            }
        }

        private void HandleBatteryChanged(float batteryNormalized)
        {
            float clamped = Mathf.Clamp01(batteryNormalized);
            Shader.SetGlobalFloat(NightVisionBatteryShaderId, clamped);

            if (irSpotLight != null)
            {
                // Atenúa ligeramente el alcance IR cuando la batería cae bajo 25%
                float scale = clamped < 0.25f ? Mathf.Lerp(0.45f, 1.0f, clamped / 0.25f) : 1.0f;
                irSpotLight.intensity = irBaseIntensity * scale;
            }
        }

        private void ApplyImmediateState(bool equipped, bool nightVision, float battery)
        {
            if (cameraViewfinderVolume != null) cameraViewfinderVolume.weight = equipped ? 1f : 0f;
            if (nightVisionVolume != null) nightVisionVolume.weight = nightVision ? 1f : 0f;

            NightVisionRendererFeature.IsNightVisionEnabled = nightVision;

            if (irSpotLight != null)
            {
                irSpotLight.color = irLightColor;
                irSpotLight.enabled = nightVision;
            }

            HandleBatteryChanged(battery);
        }

        private void FadeVolume(Volume vol, float targetWeight, ref Coroutine routineSlot)
        {
            if (vol == null) return;
            if (!gameObject.activeInHierarchy)
            {
                vol.weight = targetWeight;
                return;
            }
            if (routineSlot != null) StopCoroutine(routineSlot);
            routineSlot = StartCoroutine(FadeVolumeRoutine(vol, targetWeight));
        }

        private IEnumerator FadeVolumeRoutine(Volume vol, float targetWeight)
        {
            float start = vol.weight;
            float elapsed = 0f;
            while (elapsed < volumeFadeDuration)
            {
                elapsed += Time.deltaTime;
                vol.weight = Mathf.Lerp(start, targetWeight, elapsed / volumeFadeDuration);
                yield return null;
            }
            vol.weight = targetWeight;
        }
    }
}
