using System;
using UnityEngine;

namespace MUUKIA
{
    public interface IBatteryConsumer
    {
        float BatteryNormalized { get; }
        bool HasUsablePower { get; }
        void NotifyBatteryChanged(float batteryNormalized);
    }

    /// <summary>
    /// Gestiona la carga de batería de la videocámara y baterías de repuesto de Gustavo.
    /// Se sincroniza con VideoCameraRig y persiste en CheckpointSystem/SaveSystem.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BatterySystem : MonoBehaviour
    {
        [Header("Configuración")]
        [SerializeField] [Range(0f, 1f)] private float initialCharge = 0.85f;
        [SerializeField] [Range(0f, 0.25f)] private float minReserveFloor = 0.05f;
        [SerializeField] private int initialReserveBatteries = 1;
        [SerializeField] private int maxReserveBatteries = 4;
        [SerializeField] private float reloadAmount = 1.0f;

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip reloadClip;
        [SerializeField] private AudioClip lowBatteryClip;

        private float currentCharge;
        private int reserveBatteries;
        private bool lowWarningTriggered;

        public float CurrentCharge => currentCharge;
        public int ReserveBatteries => reserveBatteries;
        public bool IsLowBattery => currentCharge <= 0.20f;
        public bool HasUsablePower => currentCharge > minReserveFloor + 0.001f;

        public event Action<float> OnBatteryChanged;
        public event Action<int> OnReserveCountChanged;
        public event Action OnBatteryDepleted;

        private void Awake()
        {
            currentCharge = Mathf.Clamp01(initialCharge);
            reserveBatteries = Mathf.Clamp(initialReserveBatteries, 0, maxReserveBatteries);
        }

        private void Update()
        {
            if (Time.timeScale == 0f) return;
            if (MUUKIAInput.WasReloadBatteryPressedThisFrame())
            {
                TryReloadFromReserve();
            }
        }

        public void Configure(float charge, int reserves, AudioSource src = null, AudioClip reload = null, AudioClip low = null)
        {
            initialCharge = Mathf.Clamp01(charge);
            currentCharge = initialCharge;
            reserveBatteries = Mathf.Clamp(reserves, 0, maxReserveBatteries);
            if (src != null) audioSource = src;
            if (reload != null) reloadClip = reload;
            if (low != null) lowBatteryClip = low;
            lowWarningTriggered = currentCharge <= 0.20f;
            OnBatteryChanged?.Invoke(currentCharge);
            OnReserveCountChanged?.Invoke(reserveBatteries);
        }

        public void SetChargeDirect(float normalized)
        {
            float next = Mathf.Clamp(normalized, minReserveFloor, 1f);
            if (Mathf.Abs(next - currentCharge) < 0.0005f) return;

            currentCharge = next;
            EvaluateThresholds();
            OnBatteryChanged?.Invoke(currentCharge);
        }

        public void Consume(float amount)
        {
            if (amount <= 0f) return;
            SetChargeDirect(currentCharge - amount);
        }

        public bool AddReserveBattery(int count = 1)
        {
            if (count <= 0 || reserveBatteries >= maxReserveBatteries) return false;
            reserveBatteries = Mathf.Min(maxReserveBatteries, reserveBatteries + count);
            OnReserveCountChanged?.Invoke(reserveBatteries);
            return true;
        }

        public bool TryReloadFromReserve()
        {
            if (reserveBatteries <= 0 || currentCharge >= 0.98f) return false;

            reserveBatteries--;
            currentCharge = Mathf.Clamp01(currentCharge + reloadAmount);
            lowWarningTriggered = false;

            if (audioSource != null && reloadClip != null)
            {
                audioSource.PlayOneShot(reloadClip, 0.7f);
            }

            OnReserveCountChanged?.Invoke(reserveBatteries);
            OnBatteryChanged?.Invoke(currentCharge);
            return true;
        }

        public void ImportState(float charge, int reserves)
        {
            currentCharge = Mathf.Clamp(charge, minReserveFloor, 1f);
            reserveBatteries = Mathf.Clamp(reserves, 0, maxReserveBatteries);
            lowWarningTriggered = currentCharge <= 0.20f;
            OnReserveCountChanged?.Invoke(reserveBatteries);
            OnBatteryChanged?.Invoke(currentCharge);
        }

        private void EvaluateThresholds()
        {
            if (currentCharge <= 0.20f && !lowWarningTriggered)
            {
                lowWarningTriggered = true;
                if (audioSource != null && lowBatteryClip != null)
                {
                    audioSource.PlayOneShot(lowBatteryClip, 0.65f);
                }
            }
            else if (currentCharge > 0.25f)
            {
                lowWarningTriggered = false;
            }

            if (currentCharge <= minReserveFloor + 0.001f)
            {
                OnBatteryDepleted?.Invoke();
            }
        }
    }
}
