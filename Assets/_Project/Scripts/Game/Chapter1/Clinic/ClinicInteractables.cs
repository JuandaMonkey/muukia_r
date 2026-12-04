using System.Collections;
using TMPro;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Rutinas compartidas de transición visual y animación de utilería en CH01_02_Clinic.
    /// </summary>
    public static class ClinicSceneHelpers
    {
        public static IEnumerator SwingDoorsRoutine(Transform leafL, Transform leafR, AudioSource src, AudioClip clip, bool open)
        {
            if (src != null && clip != null) src.PlayOneShot(clip, 0.72f);
            float targetY = open ? 78f : 0f;
            float elapsed = 0f;
            Quaternion lStart = leafL != null ? leafL.localRotation : Quaternion.identity;
            Quaternion rStart = leafR != null ? leafR.localRotation : Quaternion.identity;
            Quaternion lEnd = Quaternion.Euler(0f, -targetY, 0f);
            Quaternion rEnd = Quaternion.Euler(0f, targetY, 0f);
            while (elapsed < 0.55f)
            {
                elapsed += Time.deltaTime;
                float u = Mathf.SmoothStep(0f, 1f, elapsed / 0.55f);
                if (leafL != null) leafL.localRotation = Quaternion.Slerp(lStart, lEnd, u);
                if (leafR != null) leafR.localRotation = Quaternion.Slerp(rStart, rEnd, u);
                yield return null;
            }
        }

        public static IEnumerator AnimatePhoneRig(Transform phoneRoot, Camera playerCam, bool show)
        {
            if (phoneRoot == null) yield break;
            if (show) phoneRoot.gameObject.SetActive(true);
            Vector3 from = show ? new Vector3(0.18f, -0.45f, 0.32f) : new Vector3(0.16f, -0.14f, 0.34f);
            Vector3 to = show ? new Vector3(0.16f, -0.14f, 0.34f) : new Vector3(0.18f, -0.45f, 0.32f);
            float t = 0f;
            var look = playerCam != null ? playerCam.GetComponentInParent<PlayerLook>() : null;
            while (t < 0.28f)
            {
                t += Time.deltaTime;
                phoneRoot.localPosition = Vector3.Lerp(from, to, t / 0.28f);
                if (show && look != null && playerCam != null)
                {
                    look.StepTowardWorldTarget(playerCam.transform.position + playerCam.transform.forward * 1.2f + Vector3.down * 0.28f, 32f * Time.deltaTime);
                }
                yield return null;
            }
            if (!show) phoneRoot.gameObject.SetActive(false);
        }

        public static IEnumerator ShowBanner(CanvasGroup cg, TMP_Text txt, string message, float hold)
        {
            if (cg == null || txt == null) yield break;
            txt.text = message;
            yield return FadeCanvas(cg, 1f, 0.6f);
            yield return new WaitForSeconds(hold);
            yield return FadeCanvas(cg, 0f, 0.7f);
        }

        public static IEnumerator FadeCanvas(CanvasGroup cg, float target, float dur)
        {
            if (cg == null) yield break;
            float start = cg.alpha; float e = 0f;
            while (e < dur) { e += Time.unscaledDeltaTime; cg.alpha = Mathf.Lerp(start, target, e / Mathf.Max(0.01f, dur)); yield return null; }
            cg.alpha = target;
        }
    }
}
