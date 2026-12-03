using System;
using UnityEngine;

namespace MUUKIA
{
    public interface ICamcorderController
    {
        bool IsEnabledForPlayer { get; }
        bool IsEquipped { get; }
        bool IsNightVisionActive { get; }
        float BatteryNormalized { get; }
        void SetEnabledForScene(bool enabled, bool equipImmediately = false);
        void SetNightVision(bool active);
    }

    /// <summary>
    /// Fachada unificada de alto nivel para la videocámara de Gustavo en Capítulo 1:
    /// enlaza VideoCameraRig (visor, zoom, visión nocturna), BatterySystem y EvidenceRecorder.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CamcorderController : MonoBehaviour, ICamcorderController
    {
        [SerializeField] private VideoCameraRig videoCameraRig;
        [SerializeField] private BatterySystem batterySystem;
        [SerializeField] private EvidenceRecorder evidenceRecorder;
        [SerializeField] private bool enabledOnSceneStart = true;

        private bool syncingBattery;

        public bool IsEnabledForPlayer => videoCameraRig != null && videoCameraRig.AllowFreeToggle;
        public bool IsEquipped => videoCameraRig != null && videoCameraRig.IsCameraEquipped;
        public bool IsNightVisionActive => videoCameraRig != null && videoCameraRig.IsNightVisionActive;
        public float BatteryNormalized => batterySystem != null ? batterySystem.CurrentCharge : (videoCameraRig != null ? videoCameraRig.BatteryNormalized : 1f);
        public VideoCameraRig Rig => videoCameraRig;
        public BatterySystem Battery => batterySystem;
        public EvidenceRecorder Recorder => evidenceRecorder;

        public event Action<bool> OnCamcorderEnabledChanged;

        private void Awake()
        {
            if (videoCameraRig == null) videoCameraRig = GetComponent<VideoCameraRig>();
            if (batterySystem == null) batterySystem = GetComponent<BatterySystem>();
            if (evidenceRecorder == null) evidenceRecorder = GetComponent<EvidenceRecorder>();
        }

        private void OnEnable()
        {
            if (videoCameraRig != null)
            {
                videoCameraRig.OnBatteryChanged += HandleRigBatteryChanged;
            }
            if (batterySystem != null)
            {
                batterySystem.OnBatteryChanged += HandleBatterySystemChanged;
                batterySystem.OnBatteryDepleted += HandleBatteryDepleted;
            }
        }

        private void OnDisable()
        {
            if (videoCameraRig != null)
            {
                videoCameraRig.OnBatteryChanged -= HandleRigBatteryChanged;
            }
            if (batterySystem != null)
            {
                batterySystem.OnBatteryChanged -= HandleBatterySystemChanged;
                batterySystem.OnBatteryDepleted -= HandleBatteryDepleted;
            }
        }

        private void Start()
        {
            if (enabledOnSceneStart && videoCameraRig != null && !videoCameraRig.AllowFreeToggle)
            {
                SetEnabledForScene(true, equipImmediately: false);
            }
        }

        public void Configure(VideoCameraRig rig, BatterySystem battery, EvidenceRecorder recorder, bool enableOnStart)
        {
            videoCameraRig = rig;
            batterySystem = battery;
            evidenceRecorder = recorder;
            enabledOnSceneStart = enableOnStart;
        }

        public void SetEnabledForScene(bool enabled, bool equipImmediately = false)
        {
            if (videoCameraRig == null) return;
            videoCameraRig.LockToggle(enabled);
            if (!enabled && videoCameraRig.IsCameraEquipped)
            {
                videoCameraRig.SetCameraEquipped(false);
            }
            else if (enabled && equipImmediately)
            {
                videoCameraRig.SetCameraEquipped(true);
            }
            OnCamcorderEnabledChanged?.Invoke(enabled);
        }

        public void SetNightVision(bool active)
        {
            if (videoCameraRig == null) return;
            if (active && batterySystem != null && !batterySystem.HasUsablePower) return;
            videoCameraRig.SetNightVision(active);
        }

        private void HandleRigBatteryChanged(float rigNormalized)
        {
            if (syncingBattery || batterySystem == null) return;
            syncingBattery = true;
            batterySystem.SetChargeDirect(rigNormalized);
            syncingBattery = false;
        }

        private void HandleBatterySystemChanged(float systemNormalized)
        {
            if (syncingBattery || videoCameraRig == null) return;
            syncingBattery = true;
            float delta = systemNormalized - videoCameraRig.BatteryNormalized;
            if (delta > 0.005f)
            {
                videoCameraRig.RechargeBattery(delta);
            }
            syncingBattery = false;
        }

        private void HandleBatteryDepleted()
        {
            if (videoCameraRig != null && videoCameraRig.IsNightVisionActive)
            {
                videoCameraRig.SetNightVision(false);
            }
        }
    }
}
