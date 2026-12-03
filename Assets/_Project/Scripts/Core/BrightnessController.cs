using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace MUUKIA
{
    /// <summary>
    /// Aplica el ajuste de brillo de GameSettings en vivo mediante un Volume URP aditivo
    /// de alta prioridad sin alterar los archivos VolumeProfile en disco.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BrightnessController : MonoBehaviour
    {
        public static BrightnessController Instance { get; private set; }

        private Volume runtimeVolume;
        private VolumeProfile runtimeProfile;
        private ColorAdjustments colorAdjustments;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            EnsureInstance();
        }

        public static BrightnessController EnsureInstance()
        {
            if (Instance != null) return Instance;

            GameObject go = new GameObject("[MUUKIA] BrightnessController");
            DontDestroyOnLoad(go);
            return go.AddComponent<BrightnessController>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            SetupVolume();
            GameSettings.Changed += ApplyBrightness;
            SceneManager.sceneLoaded += OnSceneLoaded;
            ApplyBrightness();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                GameSettings.Changed -= ApplyBrightness;
                SceneManager.sceneLoaded -= OnSceneLoaded;
                if (runtimeProfile != null) Destroy(runtimeProfile);
                Instance = null;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplyBrightness();
        }

        private void SetupVolume()
        {
            runtimeVolume = gameObject.AddComponent<Volume>();
            runtimeVolume.isGlobal = true;
            runtimeVolume.priority = 500f;

            runtimeProfile = ScriptableObject.CreateInstance<VolumeProfile>();
            colorAdjustments = runtimeProfile.Add<ColorAdjustments>(overrides: true);
            colorAdjustments.postExposure.overrideState = true;
            runtimeVolume.sharedProfile = runtimeProfile;
        }

        public void ApplyBrightness()
        {
            if (colorAdjustments == null) return;

            // Mapea [0..1] con centro 0.5 a ajuste suave de exposición [-0.90 .. +0.90] EV
            float offset = (GameSettings.Brightness - 0.5f) * 1.80f;
            colorAdjustments.postExposure.value = offset;
            runtimeVolume.weight = Mathf.Abs(offset) > 0.01f ? 1f : 0f;
        }
    }
}
