using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Controla la mirada suave de cabeza y torso de Mamá hacia Gustavo,
    /// además de respiración sutil y parpadeo natural en tiempo real.
    /// Usa hashes precalculados para el Animator Humanoid.
    /// </summary>
    public sealed class MotherLookAtController : MonoBehaviour
    {
        private static readonly int HashIsSeated = Animator.StringToHash("IsSeated");
        private static readonly int HashLookDown = Animator.StringToHash("LookDown");
        private static readonly int HashSmile = Animator.StringToHash("Smile");

        [Header("Huesos y Referencias")]
        [SerializeField] private Animator animator;
        [SerializeField] private Transform torsoBone;
        [SerializeField] private Transform headBone;
        [SerializeField] private Transform leftEyelid;
        [SerializeField] private Transform rightEyelid;
        [SerializeField] private Transform playerTarget;
        [SerializeField] private SkinnedMeshRenderer faceBlendRenderer;

        private Coroutine smileCoroutine;

        [Header("Seguimiento Suave")]
        [SerializeField] private float lookRange = 7.5f;
        [SerializeField] private float torsoWeight = 0.25f;
        [SerializeField] private float headTurnSpeed = 3.0f;
        [SerializeField] private float maxYawAngle = 55f;
        [SerializeField] private float maxPitchAngle = 22f;

        [Header("Respiración y Parpadeo")]
        [SerializeField] private float breathRate = 1.45f;
        [SerializeField] private float breathScaleAmount = 0.015f;

        private bool isLookingDown;
        private bool isSeated = true;
        private float currentYaw;
        private float currentPitch;
        private float nextBlinkTime = 2.4f;
        private float blinkTimer;
        private Vector3 torsoBaseScale = Vector3.one;

        private void Awake()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>();
            ResolveBonesFromAnimatorIfEmpty();

            if (torsoBone != null)
            {
                torsoBaseScale = torsoBone.localScale;
            }

            ApplyAnimatorState();
        }

        private void Start()
        {
            ResolvePlayer();
        }

        private void LateUpdate()
        {
            if (playerTarget == null) ResolvePlayer();

            UpdateBreathing();
            UpdateBlink();
            UpdateLookAt();
        }

        public void SetSeated(bool seated)
        {
            isSeated = seated;
            if (animator != null && animator.runtimeAnimatorController != null)
            {
                animator.SetBool(HashIsSeated, seated);
            }
        }

        public void SetLookDown(bool lookDown)
        {
            isLookingDown = lookDown;
            if (animator != null && animator.runtimeAnimatorController != null)
            {
                animator.SetBool(HashLookDown, lookDown);
            }
        }

        public void TriggerGentleSmile()
        {
            if (animator != null && animator.runtimeAnimatorController != null)
            {
                animator.SetTrigger(HashSmile);
            }
            if (faceBlendRenderer != null && faceBlendRenderer.sharedMesh != null && faceBlendRenderer.sharedMesh.blendShapeCount > 0)
            {
                if (smileCoroutine != null) StopCoroutine(smileCoroutine);
                smileCoroutine = StartCoroutine(AnimateSmileRoutine(1.5f));
            }
        }

        private System.Collections.IEnumerator AnimateSmileRoutine(float totalDuration)
        {
            float rise = 0.45f;
            float hold = Mathf.Max(0.2f, totalDuration - 0.85f);
            float relax = 0.40f;
            float t = 0f;
            while (t < rise)
            {
                t += Time.deltaTime;
                faceBlendRenderer.SetBlendShapeWeight(0, Mathf.SmoothStep(0f, 92f, Mathf.Clamp01(t / rise)));
                yield return null;
            }
            yield return new WaitForSeconds(hold);
            t = 0f;
            while (t < relax)
            {
                t += Time.deltaTime;
                faceBlendRenderer.SetBlendShapeWeight(0, Mathf.SmoothStep(92f, 18f, Mathf.Clamp01(t / relax)));
                yield return null;
            }
            smileCoroutine = null;
        }

        public void ConfigureBones(Transform chest, Transform head, Transform lidL, Transform lidR)
        {
            torsoBone = chest;
            headBone = head;
            leftEyelid = lidL;
            rightEyelid = lidR;
            if (torsoBone != null)
            {
                torsoBaseScale = torsoBone.localScale;
            }
        }

        private void ResolveBonesFromAnimatorIfEmpty()
        {
            if (animator == null || !animator.isHuman) return;
            if (torsoBone == null) torsoBone = animator.GetBoneTransform(HumanBodyBones.Chest);
            if (headBone == null) headBone = animator.GetBoneTransform(HumanBodyBones.Head);
        }

        private void ApplyAnimatorState()
        {
            if (animator != null && animator.runtimeAnimatorController != null)
            {
                animator.SetBool(HashIsSeated, isSeated);
                animator.SetBool(HashLookDown, isLookingDown);
            }
        }

        private void ResolvePlayer()
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                playerTarget = cam.transform;
                return;
            }
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTarget = p.transform;
        }

        private void UpdateBreathing()
        {
            if (torsoBone == null) return;
            float breath = (Mathf.Sin(Time.time * breathRate) + 1f) * 0.5f;
            float expand = 1f + breath * breathScaleAmount;
            torsoBone.localScale = new Vector3(torsoBaseScale.x * expand, torsoBaseScale.y, torsoBaseScale.z * expand);
        }

        private void UpdateBlink()
        {
            if (leftEyelid == null && rightEyelid == null) return;

            nextBlinkTime -= Time.deltaTime;
            if (nextBlinkTime <= 0f)
            {
                blinkTimer = 0.14f;
                nextBlinkTime = Random.Range(3.2f, 5.8f);
            }

            float lidScaleY = 0.12f;
            if (blinkTimer > 0f)
            {
                blinkTimer -= Time.deltaTime;
                lidScaleY = 1.0f;
            }

            if (leftEyelid != null)
            {
                Vector3 s = leftEyelid.localScale;
                leftEyelid.localScale = new Vector3(s.x, lidScaleY, s.z);
            }
            if (rightEyelid != null)
            {
                Vector3 s = rightEyelid.localScale;
                rightEyelid.localScale = new Vector3(s.x, lidScaleY, s.z);
            }
        }

        private void UpdateLookAt()
        {
            if (headBone == null) return;

            float targetYaw = 0f;
            float targetPitch = isLookingDown ? 18f : 0f;

            if (!isLookingDown && playerTarget != null)
            {
                Vector3 toPlayer = playerTarget.position - headBone.position;
                if (toPlayer.sqrMagnitude <= lookRange * lookRange && toPlayer.sqrMagnitude > 0.05f)
                {
                    Vector3 localDir = transform.InverseTransformDirection(toPlayer.normalized);
                    targetYaw = Mathf.Clamp(Mathf.Atan2(localDir.x, localDir.z) * Mathf.Rad2Deg, -maxYawAngle, maxYawAngle);
                    targetPitch = Mathf.Clamp(-Mathf.Asin(Mathf.Clamp(localDir.y, -0.8f, 0.8f)) * Mathf.Rad2Deg, -maxPitchAngle, maxPitchAngle);
                }
            }

            currentYaw = Mathf.Lerp(currentYaw, targetYaw, headTurnSpeed * Time.deltaTime);
            currentPitch = Mathf.Lerp(currentPitch, targetPitch, headTurnSpeed * Time.deltaTime);

            if (torsoBone != null)
            {
                torsoBone.localRotation = torsoBone.localRotation * Quaternion.Euler(currentPitch * torsoWeight, currentYaw * torsoWeight, 0f);
            }

            headBone.localRotation = headBone.localRotation * Quaternion.Euler(currentPitch * (1f - torsoWeight), currentYaw * (1f - torsoWeight), 0f);
        }
    }
}
