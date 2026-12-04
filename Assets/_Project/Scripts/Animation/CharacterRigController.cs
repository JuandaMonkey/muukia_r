using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Controlador unificado de respiración, parpadeo, mirada suave y poses procedurales
    /// para personajes estilizados del Prólogo, CH01 y Montaje.
    /// Si existe un Animator activo con controller asignado, cede las rotaciones principales
    /// y conserva respiración/parpadeo sin conflicto.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CharacterRigController : MonoBehaviour
    {
        [SerializeField] private CharacterRigHierarchy rig;
        [SerializeField] private CharacterPoseId defaultPose = CharacterPoseId.Standing;
        [SerializeField] private float seatHeightMeters = 0.45f;
        [SerializeField] private bool hunchedPosture;
        [SerializeField] private bool enableHeadLookAt = true;
        [SerializeField] private float lookRange = 6.5f;
        [SerializeField] private float maxLookYaw = 42f;
        [SerializeField] private float maxLookPitch = 18f;
        [SerializeField] private bool isWalking;
        [SerializeField] private bool isWeeping;
        [SerializeField] private float breathRate = 1.45f;
        [SerializeField] private float breathAmplitude = 0.016f;
        [SerializeField] private float phaseOffset;

        private Animator animator;
        private MotherLookAtController motherLookAt;
        private Transform cachedCameraTarget;
        private Vector3 chestBaseScale = Vector3.one;
        private float nextBlinkTime = 2.2f;
        private float blinkTimer;
        private float currentYaw;
        private float currentPitch;
        private bool hasInitialized;

        public CharacterRigHierarchy Rig => rig;
        public Transform HeadLookTarget => rig.head != null ? rig.head : (rig.chest != null ? rig.chest : transform);

        public void Configure(
            CharacterRigHierarchy rigRefs,
            CharacterPoseId pose,
            float seatHeight = 0.45f,
            bool hunched = false,
            bool allowHeadLook = true,
            float seedOffset = 0f)
        {
            rig = rigRefs;
            defaultPose = pose;
            seatHeightMeters = seatHeight;
            hunchedPosture = hunched;
            enableHeadLookAt = allowHeadLook;
            phaseOffset = seedOffset;
            if (rig.chest != null) chestBaseScale = rig.chest.localScale;
            CharacterPoseLibrary.ApplyPose(in rig, defaultPose, seatHeightMeters, 0f, hunchedPosture);
            hasInitialized = true;
        }

        public void SetWalking(bool walking) => isWalking = walking;
        public void SetWeeping(bool weeping) => isWeeping = weeping;
        public void SetPose(CharacterPoseId pose)
        {
            defaultPose = pose;
            if (!HasActiveAnimatorController())
            {
                CharacterPoseLibrary.ApplyPose(in rig, pose, seatHeightMeters, 0f, hunchedPosture);
            }
        }

        private void Awake()
        {
            animator = GetComponent<Animator>();
            motherLookAt = GetComponent<MotherLookAtController>();
            if (!hasInitialized && rig.chest != null)
            {
                chestBaseScale = rig.chest.localScale;
                hasInitialized = true;
            }
            nextBlinkTime = Random.Range(1.4f, 4.2f);
        }

        private void LateUpdate()
        {
            if (Time.timeScale == 0f) return;

            bool drivenByAnimator = HasActiveAnimatorController();
            bool drivenByMotherCtrl = motherLookAt != null && motherLookAt.enabled;

            if (!drivenByAnimator && !drivenByMotherCtrl)
            {
                CharacterPoseId activePose = isWeeping ? CharacterPoseId.Weeping : (isWalking ? CharacterPoseId.Walking : defaultPose);
                float walkPhase = (Time.time + phaseOffset) * 4.4f;
                CharacterPoseLibrary.ApplyPose(in rig, activePose, seatHeightMeters, walkPhase, hunchedPosture);
            }

            if (!drivenByMotherCtrl)
            {
                UpdateBreathing();
                UpdateBlink();
                if (!drivenByAnimator && enableHeadLookAt)
                {
                    UpdateSoftHeadLookAt();
                }
            }
        }

        private bool HasActiveAnimatorController()
        {
            return animator != null && animator.enabled && animator.runtimeAnimatorController != null;
        }

        private void UpdateBreathing()
        {
            if (rig.chest == null) return;
            float wave = (Mathf.Sin((Time.time + phaseOffset) * breathRate) + 1f) * 0.5f;
            float ex = 1f + wave * breathAmplitude;
            rig.chest.localScale = new Vector3(chestBaseScale.x * ex, chestBaseScale.y, chestBaseScale.z * ex);
            if (!HasActiveAnimatorController() && isWeeping)
            {
                float sob = Mathf.Sin((Time.time + phaseOffset) * 5.2f) * 2.2f;
                rig.chest.localRotation = rig.chest.localRotation * Quaternion.Euler(sob, 0f, 0f);
            }
        }

        private void UpdateBlink()
        {
            if (rig.leftEyelid == null && rig.rightEyelid == null) return;
            nextBlinkTime -= Time.deltaTime;
            if (nextBlinkTime <= 0f)
            {
                blinkTimer = 0.14f;
                nextBlinkTime = Random.Range(2.8f, 5.4f);
            }

            float sy = blinkTimer > 0f ? 1.0f : 0.14f;
            if (blinkTimer > 0f) blinkTimer -= Time.deltaTime;

            if (rig.leftEyelid != null)
            {
                Vector3 s = rig.leftEyelid.localScale;
                rig.leftEyelid.localScale = new Vector3(s.x, sy, s.z);
            }
            if (rig.rightEyelid != null)
            {
                Vector3 s = rig.rightEyelid.localScale;
                rig.rightEyelid.localScale = new Vector3(s.x, sy, s.z);
            }
        }

        private void UpdateSoftHeadLookAt()
        {
            if (rig.head == null) return;
            if (cachedCameraTarget == null)
            {
                Camera c = Camera.main;
                if (c != null) cachedCameraTarget = c.transform;
            }

            float targetYaw = 0f;
            float targetPitch = 0f;
            if (cachedCameraTarget != null)
            {
                Vector3 delta = cachedCameraTarget.position - rig.head.position;
                if (delta.sqrMagnitude <= lookRange * lookRange && delta.sqrMagnitude > 0.08f)
                {
                    Vector3 local = transform.InverseTransformDirection(delta.normalized);
                    targetYaw = Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, -maxLookYaw, maxLookYaw);
                    targetPitch = Mathf.Clamp(-Mathf.Asin(Mathf.Clamp(local.y, -0.7f, 0.7f)) * Mathf.Rad2Deg, -maxLookPitch, maxLookPitch);
                }
            }

            currentYaw = Mathf.Lerp(currentYaw, targetYaw, Time.deltaTime * 3.2f);
            currentPitch = Mathf.Lerp(currentPitch, targetPitch, Time.deltaTime * 3.2f);
            rig.head.localRotation = rig.head.localRotation * Quaternion.Euler(currentPitch, currentYaw, 0f);
        }
    }
}
