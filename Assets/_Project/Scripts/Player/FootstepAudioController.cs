using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Controla el headbob sutil, pasos 3D según superficie y parámetros del Animator de Gustavo.
    /// </summary>
    public sealed class FootstepAudioController : MonoBehaviour
    {
        private static readonly int HashSpeed = Animator.StringToHash("Speed");
        private static readonly int HashIsCrouching = Animator.StringToHash("IsCrouching");

        [Header("Referencias")]
        [SerializeField] private CharacterController controller;
        [SerializeField] private PlayerCrouch crouch;
        [SerializeField] private Animator characterAnimator;

        [Header("Audio por Superficie (SFX)")]
        [SerializeField] private AudioSource stepAudioSource;
        [SerializeField] private AudioClip tileStepClip;
        [SerializeField] private AudioClip woodStepClip;
        [SerializeField] private AudioClip dirtStepClip;
        [SerializeField] private AudioClip asphaltStepClip;
        [SerializeField] private AudioClip concreteStepClip;
        [SerializeField] private AudioClip gravelStepClip;

        [Header("Cadencia y Headbob")]
        [SerializeField] private float walkStepInterval = 0.52f;
        [SerializeField] private float runStepInterval = 0.34f;
        [SerializeField] private float headbobAmplitude = 0.028f;
        [SerializeField] private float crouchHeadbobScale = 0.55f;

        private float stepPhase;
        private float lastStepTrigger;

        private void Awake()
        {
            if (controller == null) controller = GetComponent<CharacterController>();
            if (crouch == null) crouch = GetComponent<PlayerCrouch>();
            if (stepAudioSource == null) stepAudioSource = GetComponent<AudioSource>();
            if (AudioSettingsService.Instance != null && stepAudioSource != null)
            {
                AudioSettingsService.Instance.Route(stepAudioSource);
            }
        }

        private void Update()
        {
            if (Time.timeScale == 0f || controller == null) return;

            Vector3 horizVel = new Vector3(controller.velocity.x, 0f, controller.velocity.z);
            float speed = horizVel.magnitude;
            bool isCrouching = crouch != null && crouch.IsCrouching;

            if (characterAnimator != null && characterAnimator.runtimeAnimatorController != null)
            {
                characterAnimator.SetFloat(HashSpeed, speed);
                characterAnimator.SetBool(HashIsCrouching, isCrouching);
            }

            if (speed < 0.25f || !controller.isGrounded)
            {
                stepPhase = 0f;
                if (crouch != null) crouch.ExternalCameraDipOffset = 0f;
                return;
            }

            bool isRunning = speed > 2.6f;
            float interval = isRunning ? runStepInterval : walkStepInterval;
            stepPhase += (Time.deltaTime / Mathf.Max(0.15f, interval)) * Mathf.PI;

            float motionMult = GameSettings.ReducedMotion ? 0.15f : 1.0f;
            float amp = headbobAmplitude * motionMult * (isRunning ? 1.35f : 1.0f) * (isCrouching ? crouchHeadbobScale : 1.0f);
            float bob = Mathf.Max(0f, -Mathf.Sin(stepPhase)) * amp;
            if (crouch != null) crouch.ExternalCameraDipOffset = bob;

            if (Time.time - lastStepTrigger >= interval)
            {
                lastStepTrigger = Time.time;
                PlaySurfaceStep(isCrouching ? 0.22f : (isRunning ? 0.42f : 0.30f));
            }
        }

        private void PlaySurfaceStep(float volume)
        {
            if (stepAudioSource == null) return;

            SurfaceType surf = DetectSurfaceBelow();
            AudioClip clip = surf switch
            {
                SurfaceType.Wood => woodStepClip != null ? woodStepClip : tileStepClip,
                SurfaceType.Dirt => dirtStepClip != null ? dirtStepClip : tileStepClip,
                SurfaceType.Asphalt => asphaltStepClip != null ? asphaltStepClip : (concreteStepClip != null ? concreteStepClip : tileStepClip),
                SurfaceType.Concrete => concreteStepClip != null ? concreteStepClip : tileStepClip,
                SurfaceType.Gravel => gravelStepClip != null ? gravelStepClip : (dirtStepClip != null ? dirtStepClip : tileStepClip),
                _ => tileStepClip != null ? tileStepClip : dirtStepClip
            };

            if (clip == null) return;
            stepAudioSource.pitch = Random.Range(0.93f, 1.07f);
            stepAudioSource.PlayOneShot(clip, volume);
        }

        private SurfaceType DetectSurfaceBelow()
        {
            Ray ray = new Ray(transform.position + Vector3.up * 0.25f, Vector3.down);
            if (Physics.Raycast(ray, out RaycastHit hit, 1.4f, ~0, QueryTriggerInteraction.Ignore))
            {
                SurfaceTag tag = hit.collider.GetComponentInParent<SurfaceTag>();
                if (tag != null) return tag.SurfaceType;

                string n = hit.collider.name.ToLowerInvariant();
                if (n.Contains("asphalt") || n.Contains("parking") || n.Contains("road") || n.Contains("street")) return SurfaceType.Asphalt;
                if (n.Contains("gravel") || n.Contains("grava") || n.Contains("stone") || n.Contains("planter")) return SurfaceType.Gravel;
                if (n.Contains("concrete") || n.Contains("ramp") || n.Contains("sidewalk") || n.Contains("landing") || n.Contains("curb")) return SurfaceType.Concrete;
                if (n.Contains("dirt") || n.Contains("patio") || n.Contains("cochera")) return SurfaceType.Dirt;
                if (n.Contains("wood") || n.Contains("tarima")) return SurfaceType.Wood;
            }

            return SurfaceType.Tile;
        }
    }
}
