using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MUUKIA
{
    /// <summary>
    /// Rig de cámara cinematográfico propio (sin Cinemachine):
    /// evalúa curvas suavizadas, empuje/dolly/paneo/paralaje, FOV dinámico,
    /// enfoque DoF por plano y micro-vaivén Perlin desactivable con movimiento reducido.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CinematicCameraRig : MonoBehaviour
    {
        public const string KeyReducedMotion = "MUUKIA_ReducedMotion";

        [SerializeField] private Camera targetCamera;
        [SerializeField] private Volume postVolume;
        private bool forceReducedMotionForTests;

        private DepthOfField dof;

        public Camera TargetCamera => targetCamera;

        public void SetForceReducedMotion(bool value) => forceReducedMotionForTests = value;

        public static bool IsReducedMotionEnabled
        {
            get => PlayerPrefs.GetInt(KeyReducedMotion, 0) != 0;
            set
            {
                PlayerPrefs.SetInt(KeyReducedMotion, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public void Configure(Camera cam, Volume vol)
        {
            targetCamera = cam;
            postVolume = vol;
            dof = null;
        }

        public void EvaluateShot(MontageShotData shot, Transform setRoot, float normalizedTime, float globalTime, bool previewMode = false)
        {
            if (shot == null || targetCamera == null) return;

            bool reduced = forceReducedMotionForTests || IsReducedMotionEnabled;
            float u = SmoothEaseInOut(Mathf.Clamp01(normalizedTime));
            if (reduced && shot.reducedMotionStaticHold)
            {
                u = 0.5f;
            }

            Vector3 localPos = Vector3.Lerp(shot.camStartLocalPos, shot.camEndLocalPos, u);
            Vector3 localLook = Vector3.Lerp(shot.camStartLocalLook, shot.camEndLocalLook, u);

            Vector3 worldPos = setRoot != null ? setRoot.TransformPoint(localPos) : localPos;
            Vector3 worldLook = setRoot != null ? setRoot.TransformPoint(localLook) : localLook;

            if (!reduced && !previewMode)
            {
                float breath = Mathf.Sin(globalTime * 1.15f) * shot.breathAmplitude;
                float nX = (Mathf.PerlinNoise(globalTime * 0.72f, 11.3f) - 0.5f) * 2f * shot.handheldAmplitude;
                float nY = (Mathf.PerlinNoise(3.7f, globalTime * 0.81f) - 0.5f) * 2f * shot.handheldAmplitude;
                float nRoll = (Mathf.PerlinNoise(globalTime * 0.55f, 29.1f) - 0.5f) * 2f * (shot.handheldAmplitude * 24f);

                worldPos += new Vector3(nX, nY + breath, 0f);
                Vector3 fwd = (worldLook - worldPos).sqrMagnitude > 0.0001f
                    ? (worldLook - worldPos).normalized
                    : Vector3.forward;
                Quaternion baseRot = Quaternion.LookRotation(fwd, Vector3.up);
                targetCamera.transform.SetPositionAndRotation(worldPos, baseRot * Quaternion.Euler(0f, 0f, nRoll));
            }
            else
            {
                Vector3 fwd = (worldLook - worldPos).sqrMagnitude > 0.0001f
                    ? (worldLook - worldPos).normalized
                    : Vector3.forward;
                targetCamera.transform.SetPositionAndRotation(worldPos, Quaternion.LookRotation(fwd, Vector3.up));
            }

            targetCamera.fieldOfView = Mathf.Lerp(shot.fovStart, shot.fovEnd, u);
            ApplyVolumeAndDof(shot, u);
        }

        private void ApplyVolumeAndDof(MontageShotData shot, float u)
        {
            if (postVolume == null) return;
            if (shot.postProfile != null && postVolume.sharedProfile != shot.postProfile)
            {
                postVolume.sharedProfile = shot.postProfile;
                dof = null;
            }

            if (postVolume.sharedProfile == null) return;
            if (dof == null) postVolume.sharedProfile.TryGet(out dof);
            if (dof != null)
            {
                dof.active = true;
                dof.mode.Override(DepthOfFieldMode.Bokeh);
                dof.focusDistance.Override(Mathf.Max(0.4f, Mathf.Lerp(shot.focusDistanceStart, shot.focusDistanceEnd, u)));
                dof.aperture.Override(Mathf.Clamp(shot.aperture, 1.4f, 16f));
                dof.focalLength.Override(50f);
            }
        }

        private static float SmoothEaseInOut(float t)
        {
            return t * t * (3f - 2f * t);
        }
    }
}
