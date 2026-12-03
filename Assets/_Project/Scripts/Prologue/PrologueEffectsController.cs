using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MUUKIA
{
    /// <summary>
    /// Controlador de post-proceso URP (Vignette, DepthOfField, FilmGrain, ChromaticAberration),
    /// camera shake procedural, variación de FOV y fades de pantalla para el Prólogo.
    /// </summary>
    public sealed class PrologueEffectsController : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private Volume postProcessVolume;
        [SerializeField] private Camera targetCamera;
        [SerializeField] private CanvasGroup fadeOverlay;

        [Header("Parámetros de Cámara y Efectos")]
        [SerializeField] private float normalFov = 60f;
        [SerializeField] private float baseVignette = 0.22f;
        [SerializeField] private float baseGrain = 0.18f;
        [SerializeField] private float crashFovDelta = 11f;
        [SerializeField] private float faintCameraDrop = 0.72f;
        [SerializeField] private float faintRollDegrees = -38f;
        [SerializeField] private float faintPitchDegrees = 26f;

        private Vignette vignette;
        private DepthOfField dof;
        private FilmGrain grain;
        private ChromaticAberration chromatic;
        private Coroutine activeRoutine;
        private float currentShakeIntensity;
        private float shakeTimer;
        private Vector3 cameraRestLocalPos;
        private bool hasRestPos;

        private void Awake()
        {
            ResolveReferences();
            CacheVolumeOverrides();
            if (targetCamera != null)
            {
                cameraRestLocalPos = targetCamera.transform.localPosition;
                hasRestPos = true;
            }
        }

        private void LateUpdate()
        {
            if (targetCamera == null || !hasRestPos) return;

            if (shakeTimer > 0f && currentShakeIntensity > 0.0001f)
            {
                shakeTimer -= Time.deltaTime;
                Vector3 rnd = UnityEngine.Random.insideUnitSphere * currentShakeIntensity;
                targetCamera.transform.localPosition = new Vector3(
                    cameraRestLocalPos.x + rnd.x,
                    targetCamera.transform.localPosition.y + rnd.y * 0.5f,
                    cameraRestLocalPos.z + rnd.z * 0.4f);
            }
            else if (targetCamera.transform.localPosition.x != cameraRestLocalPos.x || targetCamera.transform.localPosition.z != cameraRestLocalPos.z)
            {
                targetCamera.transform.localPosition = new Vector3(
                    Mathf.Lerp(targetCamera.transform.localPosition.x, cameraRestLocalPos.x, Time.deltaTime * 16f),
                    targetCamera.transform.localPosition.y,
                    Mathf.Lerp(targetCamera.transform.localPosition.z, cameraRestLocalPos.z, Time.deltaTime * 16f));
            }
        }

        public void Configure(Volume volume, Camera cam, CanvasGroup fadeGroup)
        {
            postProcessVolume = volume;
            targetCamera = cam;
            fadeOverlay = fadeGroup;
            if (Application.isPlaying)
            {
                CacheVolumeOverrides();
            }
            if (targetCamera != null)
            {
                cameraRestLocalPos = targetCamera.transform.localPosition;
                hasRestPos = true;
            }
        }

        public void SetFadeAlpha(float alpha)
        {
            if (fadeOverlay != null)
            {
                fadeOverlay.alpha = Mathf.Clamp01(alpha);
                fadeOverlay.blocksRaycasts = alpha > 0.05f;
            }
        }

        public Coroutine FadeOverlay(float targetAlpha, float duration)
        {
            return StartCoroutine(FadeRoutine(targetAlpha, duration));
        }

        public void TriggerShake(float intensity, float duration)
        {
            currentShakeIntensity = Mathf.Max(0f, intensity);
            shakeTimer = Mathf.Max(0.05f, duration);
        }

        /// <summary>
        /// Ilusión psicológica en PR02_Autobus al acercarse a la gasolinera/estatua: sube FOV y aberración sutil.
        /// </summary>
        public void SetRoadStretchTension(float t01)
        {
            t01 = Mathf.Clamp01(t01);
            if (targetCamera != null) targetCamera.fieldOfView = Mathf.Lerp(normalFov, normalFov + crashFovDelta, t01);
            if (chromatic != null) chromatic.intensity.Override(Mathf.Lerp(0.03f, 0.36f, t01));
            if (vignette != null) vignette.intensity.Override(Mathf.Lerp(baseVignette, 0.42f, t01));
            if (grain != null) grain.intensity.Override(Mathf.Lerp(baseGrain, 0.34f, t01));
        }

        public void TriggerCrashImpact(float duration)
        {
            TriggerShake(0.095f, Mathf.Max(0.6f, duration));
            if (activeRoutine != null) StopCoroutine(activeRoutine);
            activeRoutine = StartCoroutine(CrashImpactRoutine(duration));
        }

        public void PlayWakeUpBlurClear(float duration, Action onCleared = null)
        {
            if (activeRoutine != null) StopCoroutine(activeRoutine);
            activeRoutine = StartCoroutine(WakeUpRoutine(duration, onCleared));
        }

        public void PlayFaintCollapse(Transform lookFocus, float duration, Action onBlackout)
        {
            if (activeRoutine != null) StopCoroutine(activeRoutine);
            activeRoutine = StartCoroutine(FaintRoutine(lookFocus, duration, onBlackout));
        }

        private IEnumerator CrashImpactRoutine(float duration)
        {
            SetDofBlur(1.4f);
            if (chromatic != null) chromatic.intensity.Override(0.75f);
            if (vignette != null) vignette.intensity.Override(0.65f);
            yield return new WaitForSeconds(Mathf.Max(0.2f, duration));
        }

        private IEnumerator WakeUpRoutine(float duration, Action onCleared)
        {
            SetFadeAlpha(1f);
            SetDofBlur(2.2f);
            if (vignette != null) vignette.intensity.Override(0.62f);

            float fadeInTime = Mathf.Min(1.2f, duration * 0.4f);
            yield return StartCoroutine(FadeRoutine(0f, fadeInTime));

            float elapsed = 0f;
            float clearDur = Mathf.Max(0.5f, duration - fadeInTime);
            while (elapsed < clearDur)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / clearDur);
                SetDofBlur(Mathf.Lerp(2.2f, 0.0f, t));
                if (vignette != null) vignette.intensity.Override(Mathf.Lerp(0.62f, baseVignette, t));
                if (chromatic != null) chromatic.intensity.Override(Mathf.Lerp(0.32f, 0.04f, t));
                yield return null;
            }

            SetDofBlur(0f);
            onCleared?.Invoke();
            activeRoutine = null;
        }

        private IEnumerator FaintRoutine(Transform lookFocus, float duration, Action onBlackout)
        {
            ResolveReferences();
            Quaternion startCamRot = targetCamera != null ? targetCamera.transform.localRotation : Quaternion.identity;
            Vector3 startCamPos = targetCamera != null ? targetCamera.transform.localPosition : Vector3.zero;
            Vector3 endCamPos = new Vector3(startCamPos.x, Mathf.Max(0.30f, startCamPos.y - faintCameraDrop), startCamPos.z);

            float elapsed = 0f;
            float dur = Mathf.Max(0.8f, duration);
            while (elapsed < dur)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / dur);
                float smooth = t * t * (3f - 2f * t);

                if (targetCamera != null)
                {
                    if (lookFocus != null && t < 0.45f)
                    {
                        Vector3 toTarget = (lookFocus.position - targetCamera.transform.position).normalized;
                        Quaternion desired = Quaternion.LookRotation(toTarget, Vector3.up);
                        targetCamera.transform.rotation = Quaternion.Slerp(targetCamera.transform.rotation, desired, Time.deltaTime * 4f);
                    }
                    else
                    {
                        float collapseT = Mathf.Clamp01((t - 0.35f) / 0.65f);
                        targetCamera.transform.localPosition = Vector3.Lerp(startCamPos, endCamPos, collapseT);
                        targetCamera.transform.localRotation = Quaternion.Slerp(
                            startCamRot,
                            Quaternion.Euler(faintPitchDegrees, 0f, faintRollDegrees),
                            collapseT);
                    }
                }

                SetDofBlur(Mathf.Lerp(0.0f, 1.9f, smooth));
                if (vignette != null) vignette.intensity.Override(Mathf.Lerp(baseVignette, 0.85f, smooth));
                if (chromatic != null) chromatic.intensity.Override(Mathf.Lerp(0.05f, 0.65f, smooth));
                SetFadeAlpha(Mathf.Clamp01((t - 0.55f) / 0.45f));
                yield return null;
            }

            SetFadeAlpha(1f);
            onBlackout?.Invoke();
            activeRoutine = null;
        }

        private IEnumerator FadeRoutine(float targetAlpha, float duration)
        {
            if (fadeOverlay == null)
            {
                if (SceneTransitionManager.Instance != null)
                {
                    yield return SceneTransitionManager.Instance.Fade(targetAlpha, duration);
                }
                yield break;
            }

            float start = fadeOverlay.alpha;
            float elapsed = 0f;
            float dur = Mathf.Max(0.05f, duration);
            while (elapsed < dur)
            {
                elapsed += Time.unscaledDeltaTime;
                SetFadeAlpha(Mathf.Lerp(start, targetAlpha, elapsed / dur));
                yield return null;
            }
            SetFadeAlpha(targetAlpha);
        }

        private void SetDofBlur(float radius)
        {
            if (dof == null) return;
            dof.active = radius > 0.02f;
            dof.mode.Override(DepthOfFieldMode.Gaussian);
            dof.gaussianStart.Override(0.4f);
            dof.gaussianEnd.Override(6.0f);
            dof.gaussianMaxRadius.Override(Mathf.Clamp(radius, 0f, 2.5f));
        }

        private void ResolveReferences()
        {
            if (targetCamera == null) targetCamera = Camera.main;
            if (postProcessVolume == null) postProcessVolume = FindAnyObjectByType<Volume>();
        }

        private void CacheVolumeOverrides()
        {
            if (postProcessVolume == null || !Application.isPlaying) return;
            VolumeProfile prof = postProcessVolume.profile != null ? postProcessVolume.profile : postProcessVolume.sharedProfile;
            if (prof == null) return;

            if (!prof.TryGet(out vignette)) vignette = prof.Add<Vignette>(true);
            if (!prof.TryGet(out dof)) dof = prof.Add<DepthOfField>(false);
            if (!prof.TryGet(out grain)) grain = prof.Add<FilmGrain>(true);
            if (!prof.TryGet(out chromatic)) chromatic = prof.Add<ChromaticAberration>(true);
        }
    }
}
