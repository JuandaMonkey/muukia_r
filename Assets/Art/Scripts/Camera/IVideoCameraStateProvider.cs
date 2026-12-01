using System;

namespace MUUKIA
{
    /// <summary>
    /// Contrato de eventos de la videocámara de Gustavo para NightVision y UneaseManager.
    /// Permite suscripción pura por eventos sin polling en Update ni acoplamiento a Assembly-CSharp.
    /// </summary>
    public interface IVideoCameraStateProvider
    {
        bool IsCameraEquipped { get; }
        bool IsNightVisionActive { get; }
        float BatteryNormalized { get; }

        event Action<bool> OnCameraToggled;
        event Action<bool> OnNightVisionToggled;
        event Action<float> OnBatteryChanged;

        void TriggerGlitchSpike(float intensity, float duration);
    }

    /// <summary>
    /// Puente estático de eventos para desacoplar VideoCameraRig (Assembly-CSharp) de MUUKIA.Art.Runtime.
    /// </summary>
    public static class VideoCameraEventsBridge
    {
        public static IVideoCameraStateProvider CurrentProvider { get; private set; }

        public static event Action<IVideoCameraStateProvider> OnProviderRegistered;
        public static event Action<IVideoCameraStateProvider> OnProviderUnregistered;

        public static void RegisterProvider(IVideoCameraStateProvider provider)
        {
            if (provider == null) return;
            CurrentProvider = provider;
            OnProviderRegistered?.Invoke(provider);
        }

        public static void UnregisterProvider(IVideoCameraStateProvider provider)
        {
            if (provider == null || CurrentProvider != provider) return;
            OnProviderUnregistered?.Invoke(provider);
            CurrentProvider = null;
        }
    }
}
