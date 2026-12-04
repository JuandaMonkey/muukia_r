using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Head-bob sutil para Gustavo joven conectado a PlayerCrouch.ExternalCameraDipOffset
    /// para no interferir con agacharse, gatear ni secuencias cinemáticas.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PrologueHeadBob : MonoBehaviour
    {
        [Header("Parametros")]
        [SerializeField] private float walkFrequency = 9.0f;
        [SerializeField] private float walkAmplitude = 0.022f;
        [SerializeField] private float crouchAmplitude = 0.015f;
        [SerializeField] private float crawlAmplitude = 0.012f;
        [SerializeField] private float minSpeedThreshold = 0.20f;
        [SerializeField] private float resetRate = 8.0f;

        private CharacterController controller;
        private PlayerCrouch playerCrouch;
        private float phase;
        private float currentDip;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            playerCrouch = GetComponent<PlayerCrouch>();
        }

        private void Update()
        {
            if (controller == null || playerCrouch == null) return;
            if (Time.timeScale == 0f || !enabled || !controller.isGrounded)
            {
                currentDip = Mathf.Lerp(currentDip, 0f, resetRate * Time.deltaTime);
                playerCrouch.ExternalCameraDipOffset = currentDip;
                return;
            }

            Vector3 flatVel = new Vector3(controller.velocity.x, 0f, controller.velocity.z);
            float speed = flatVel.magnitude;
            if (speed < minSpeedThreshold)
            {
                currentDip = Mathf.Lerp(currentDip, 0f, resetRate * Time.deltaTime);
                playerCrouch.ExternalCameraDipOffset = currentDip;
                return;
            }

            float motionMult = GameSettings.ReducedMotion ? 0.15f : 1.0f;
            float amp = (playerCrouch.IsCrawling ? crawlAmplitude : (playerCrouch.IsCrouching ? crouchAmplitude : walkAmplitude)) * motionMult;
            float freq = playerCrouch.IsCrawling ? walkFrequency * 0.72f : walkFrequency;
            phase += Time.deltaTime * freq * Mathf.Clamp(speed / 1.6f, 0.5f, 1.8f);
            currentDip = Mathf.Sin(phase) * amp;
            playerCrouch.ExternalCameraDipOffset = currentDip;
        }
    }
}
