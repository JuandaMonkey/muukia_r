using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace MUUKIA
{
    /// <summary>
    /// Enlace periodístico de videocámara para CH01_04_Obregon:
    /// clic derecho (o C) para levantar/bajar visor, rueda 1x-6x, clic izquierdo sostenido para registrar
    /// puntos de evidencia (~2 s rutina / ~3 s castillo) y distorsión segura (<=3 cambios lum/s) con opción accesible.
    /// </summary>
    public sealed class ObregonCamcorderReporter : MonoBehaviour
    {
        [Header("Referencias de Cámara y Grabación")]
        [SerializeField] private VideoCameraRig cameraRig;
        [SerializeField] private Camera aimCamera;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip savedChimeClip;
        [SerializeField] private AudioClip distortHumClip;

        [Header("UI de Anillo y Aviso")]
        [SerializeField] private CanvasGroup ringGroup;
        [SerializeField] private Image ringFill;
        [SerializeField] private TMP_Text savedToastText;
        [SerializeField] private CanvasGroup distortOverlay;
        [SerializeField] private TMP_Text viewfinderHintText;

        private EvidenceTarget focusedTarget;
        private float holdProgress;
        private bool suppressNormalInput;
        private float toastTimer;
        private int totalRecordedRoutine;

        public event Action<EvidenceTarget> OnPoiCaptured;

        public void Configure(
            VideoCameraRig rig, Camera cam, AudioSource src, AudioClip savedClip, AudioClip humClip,
            CanvasGroup rGroup, Image rFill, TMP_Text toastTmp, CanvasGroup distGroup, TMP_Text hintTmp)
        {
            cameraRig = rig; aimCamera = cam; sfxSource = src;
            savedChimeClip = savedClip; distortHumClip = humClip;
            ringGroup = rGroup; ringFill = rFill; savedToastText = toastTmp;
            distortOverlay = distGroup; viewfinderHintText = hintTmp;
            if (ringGroup != null) ringGroup.alpha = 0f;
            if (distortOverlay != null) distortOverlay.alpha = 0f;
            if (savedToastText != null) savedToastText.alpha = 0f;
        }

        private void Awake()
        {
            if (cameraRig == null) cameraRig = GetComponent<VideoCameraRig>();
            if (aimCamera == null) aimCamera = GetComponentInChildren<Camera>();
        }

        private void Update()
        {
            if (Time.timeScale == 0f || cameraRig == null) return;

            if (toastTimer > 0f && savedToastText != null)
            {
                toastTimer -= Time.deltaTime;
                savedToastText.alpha = Mathf.Clamp01(toastTimer * 1.4f);
            }

            // Clic derecho cuando el cursor está bloqueado permite levantar/bajar la videocámara cómodamente
            if (!suppressNormalInput && Cursor.lockState == CursorLockMode.Locked && Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
            {
                cameraRig.SetCameraEquipped(!cameraRig.IsCameraEquipped);
            }

            if (viewfinderHintText != null)
            {
                viewfinderHintText.gameObject.SetActive(!cameraRig.IsCameraEquipped && !suppressNormalInput);
            }

            if (!cameraRig.IsCameraEquipped || suppressNormalInput || aimCamera == null)
            {
                ResetProgress();
                return;
            }

            bool holdingRecord = Mouse.current != null && Mouse.current.leftButton.isPressed;
            Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            EvidenceTarget hitTarget = null;
            if (Physics.Raycast(ray, out RaycastHit hit, 150f, ~0, QueryTriggerInteraction.Collide))
            {
                hitTarget = hit.collider.GetComponent<EvidenceTarget>() ?? hit.collider.GetComponentInParent<EvidenceTarget>();
                if (hitTarget != null && (!hitTarget.gameObject.activeInHierarchy || hitTarget.IsRecorded || hit.distance > hitTarget.MaxRecordDistance))
                    hitTarget = null;
            }

            if (hitTarget != null && (holdingRecord || cameraRig.IsRecording))
            {
                if (focusedTarget != hitTarget) { focusedTarget = hitTarget; holdProgress = 0f; }
                float req = Mathf.Max(0.4f, hitTarget.RequiredFocusSeconds);
                holdProgress += Time.deltaTime / req;
                UpdateRingUi(true, holdProgress);
                if (holdProgress >= 1f)
                {
                    CapturePoi(hitTarget);
                    ResetProgress();
                }
            }
            else
            {
                ResetProgress();
            }
        }

        public void CapturePoi(EvidenceTarget target)
        {
            if (target == null || target.IsRecorded) return;
            target.MarkRecorded();
            if (target.EvidenceId.StartsWith("ch01_obr_poi_", StringComparison.Ordinal) && target.EvidenceId != "ch01_obr_poi_castle")
                totalRecordedRoutine++;

            if (sfxSource != null && savedChimeClip != null) sfxSource.PlayOneShot(savedChimeClip, 0.72f);
            if (savedToastText != null)
            {
                savedToastText.text = target.EvidenceId == "ch01_obr_poi_castle" ? "Grabado" : $"Grabado ({Mathf.Min(5, totalRecordedRoutine)}/5)";
                savedToastText.alpha = 1f;
                toastTimer = 2.0f;
            }
            OnPoiCaptured?.Invoke(target);
        }

        public IEnumerator PlaySafeCastleDistortionRoutine(Renderer shadowRenderer, float durationSeconds = 6.5f)
        {
            suppressNormalInput = true;
            if (cameraRig != null && !cameraRig.IsCameraEquipped) cameraRig.SetCameraEquipped(true);

            bool reduced = GameSettings.ReduceCameraEffects;
            float intensityScale = reduced ? 0.22f : 1.0f;
            float startFov = aimCamera != null ? aimCamera.fieldOfView : 48f;
            Color baseShadowCol = shadowRenderer != null ? shadowRenderer.material.color : new Color(0.05f, 0.04f, 0.05f, 0f);

            if (sfxSource != null && distortHumClip != null)
            {
                sfxSource.clip = distortHumClip;
                sfxSource.loop = true;
                sfxSource.volume = reduced ? 0.14f : 0.36f;
                sfxSource.Play();
            }
            if (VHSCameraEffect.Instance != null) VHSCameraEffect.Instance.TriggerGlitchSpike(0.75f * intensityScale, durationSeconds * 0.85f);

            float elapsed = 0f;
            while (elapsed < durationSeconds)
            {
                elapsed += Time.deltaTime;
                float norm = elapsed / durationSeconds;
                float env = Mathf.Sin(Mathf.PI * norm);

                // Máx. ~1.4 ciclos/s (seguro, <= 3 cambios de luminancia/s, cero flashes)
                if (distortOverlay != null)
                {
                    float slowWave = 0.5f + 0.5f * Mathf.Sin(elapsed * Mathf.PI * 1.4f);
                    distortOverlay.alpha = Mathf.Clamp(env * (0.20f + 0.16f * slowWave) * intensityScale, 0f, 0.42f);
                }

                if (aimCamera != null && !reduced)
                {
                    float focusHunt = Mathf.Sin(elapsed * 2.2f) * 2.1f * env;
                    aimCamera.fieldOfView = Mathf.Clamp(startFov + focusHunt, 22f, 65f);
                }

                if (shadowRenderer != null)
                {
                    float fadeOutAsFocused = Mathf.Clamp01(1f - Mathf.InverseLerp(0.45f, 0.90f, norm));
                    Color c = baseShadowCol;
                    c.a = env * fadeOutAsFocused * (reduced ? 0.18f : 0.36f);
                    shadowRenderer.material.color = c;
                }
                yield return null;
            }

            if (distortOverlay != null) distortOverlay.alpha = 0f;
            if (shadowRenderer != null) { Color c = baseShadowCol; c.a = 0f; shadowRenderer.material.color = c; }
            if (sfxSource != null && sfxSource.clip == distortHumClip) sfxSource.Stop();
            if (aimCamera != null) aimCamera.fieldOfView = GameSettings.Fov;
            if (cameraRig != null && cameraRig.IsCameraEquipped) cameraRig.SetCameraEquipped(false);
            suppressNormalInput = false;
        }

        private void UpdateRingUi(bool show, float p)
        {
            if (ringGroup != null) ringGroup.alpha = show ? 1f : 0f;
            if (ringFill != null) ringFill.fillAmount = Mathf.Clamp01(p);
        }

        private void ResetProgress()
        {
            focusedTarget = null;
            holdProgress = 0f;
            UpdateRingUi(false, 0f);
        }
    }
}
