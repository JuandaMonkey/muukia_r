using System;
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Registra evidencias enfocadas por la videocámara (cuando está equipada y grabando),
    /// conectando ClueSystem, DiarySystem, Audio y NarrativeFlags.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EvidenceRecorder : MonoBehaviour
    {
        [SerializeField] private UnityEngine.Camera aimCamera;
        [SerializeField] private VideoCameraRig cameraRig;
        [SerializeField] private LayerMask detectionLayers = ~0;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip captureBeepClip;

        private readonly HashSet<string> recordedIds = new HashSet<string>(StringComparer.Ordinal);
        private EvidenceTarget currentFocusTarget;
        private float currentFocusElapsed;

        public IReadOnlyCollection<string> RecordedIds => recordedIds;
        public int RecordedCount => recordedIds.Count;
        public EvidenceTarget CurrentFocusTarget => currentFocusTarget;
        public float FocusNormalized => currentFocusTarget != null && currentFocusTarget.RequiredFocusSeconds > 0.01f
            ? Mathf.Clamp01(currentFocusElapsed / currentFocusTarget.RequiredFocusSeconds)
            : 0f;

        public event Action<EvidenceTarget> OnEvidenceRecorded;
        public event Action<EvidenceTarget, float> OnEvidenceFocusProgress;

        private void Awake()
        {
            if (cameraRig == null) cameraRig = GetComponent<VideoCameraRig>();
            if (aimCamera == null) aimCamera = GetComponentInChildren<UnityEngine.Camera>();
        }

        private void Update()
        {
            if (Time.timeScale == 0f || cameraRig == null || aimCamera == null)
            {
                ResetFocus();
                return;
            }

            if (!cameraRig.IsCameraEquipped || !cameraRig.IsRecording)
            {
                ResetFocus();
                return;
            }

            Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (!Physics.Raycast(ray, out RaycastHit hit, 150f, detectionLayers, QueryTriggerInteraction.Collide))
            {
                ResetFocus();
                return;
            }

            EvidenceTarget target = hit.collider.GetComponent<EvidenceTarget>()
                ?? hit.collider.GetComponentInParent<EvidenceTarget>();
            if (target == null || target.IsRecorded || HasRecorded(target.EvidenceId))
            {
                ResetFocus();
                return;
            }

            if (hit.distance > target.MaxRecordDistance)
            {
                ResetFocus();
                return;
            }

            if (target.RequireNightVision && !cameraRig.IsNightVisionActive)
            {
                ResetFocus();
                return;
            }

            if (currentFocusTarget != target)
            {
                currentFocusTarget = target;
                currentFocusElapsed = 0f;
            }

            currentFocusElapsed += Time.deltaTime;
            float progress = FocusNormalized;
            OnEvidenceFocusProgress?.Invoke(target, progress);

            if (currentFocusElapsed >= target.RequiredFocusSeconds)
            {
                CaptureTarget(target);
                ResetFocus();
            }
        }

        public bool CaptureTarget(EvidenceTarget target)
        {
            if (target == null || string.IsNullOrEmpty(target.EvidenceId)) return false;
            if (!recordedIds.Add(target.EvidenceId)) return false;

            target.MarkRecorded();
            if (audioSource != null && captureBeepClip != null)
            {
                audioSource.PlayOneShot(captureBeepClip, 0.65f);
            }
            if (cameraRig != null)
            {
                cameraRig.TriggerGlitchSpike(0.35f, 0.25f);
            }

            OnEvidenceRecorded?.Invoke(target);
            return true;
        }

        public bool HasRecorded(string evidenceId)
        {
            return !string.IsNullOrEmpty(evidenceId) && recordedIds.Contains(evidenceId);
        }

        public string[] ExportRecordedIds()
        {
            string[] ids = new string[recordedIds.Count];
            recordedIds.CopyTo(ids);
            return ids;
        }

        public void ImportRecordedIds(string[] ids)
        {
            recordedIds.Clear();
            if (ids == null) return;
            for (int i = 0; i < ids.Length; i++)
            {
                if (!string.IsNullOrEmpty(ids[i])) recordedIds.Add(ids[i]);
            }
        }

        private void ResetFocus()
        {
            if (currentFocusTarget != null)
            {
                currentFocusTarget = null;
                currentFocusElapsed = 0f;
                OnEvidenceFocusProgress?.Invoke(null, 0f);
            }
        }
    }
}
