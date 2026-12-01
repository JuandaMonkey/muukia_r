using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Animador procedural articulado estilo PS2 para personajes low-poly.
    /// Anima jerarquías reales de huesos (pelvis, torso, cabeza, brazos/antebrazos, muslos/pantorrillas)
    /// con transiciones suavizadas sin alterar el Transform raíz durante desplazamientos.
    /// </summary>
    public class PS2CharacterAnimator : MonoBehaviour
    {
        public enum AnimationState { Idle, Walk, Run, Seated, Trembling, ScaryTwitch }

        [Header("Estado Actual")]
        [SerializeField] private AnimationState currentState = AnimationState.Idle;

        [Header("Jerarquía de Miembros (Opcional)")]
        [SerializeField] private Transform visualRoot;
        [SerializeField] private Transform pelvisBone;
        [SerializeField] private Transform headBone;
        [SerializeField] private Transform torsoBone;
        [SerializeField] private Transform leftArmBone;
        [SerializeField] private Transform leftForearmBone;
        [SerializeField] private Transform rightArmBone;
        [SerializeField] private Transform rightForearmBone;
        [SerializeField] private Transform leftLegBone;
        [SerializeField] private Transform leftShinBone;
        [SerializeField] private Transform rightLegBone;
        [SerializeField] private Transform rightShinBone;

        [Header("Ajustes de Movimiento")]
        [SerializeField] private float walkCycleSpeed = 6.2f;
        [SerializeField] private float breathingSpeed = 2.0f;
        [SerializeField] private float breathingAmount = 0.015f;
        [SerializeField] private float stepStride = 28f;

        private Vector3 initialRootLocalPos;
        private Quaternion initialRootLocalRot;
        private Vector3 initialPelvisLocalPos;
        private Quaternion initialPelvisLocalRot;
        private float animTime;
        private bool isTalking;
        private bool isInspectingHeldItem;
        private bool isTuckingToPocket;
        private bool wasSeated;

        private void Awake()
        {
            CacheRestPose();
        }

        private void Start()
        {
            CacheRestPose();
            animTime = Random.Range(0f, 12f);
            wasSeated = currentState == AnimationState.Seated;
            ApplyPoseImmediateIfNeeded();
        }

        private void CacheRestPose()
        {
            initialRootLocalPos = transform.localPosition;
            initialRootLocalRot = transform.localRotation;

            Transform bobTarget = GetBobTarget();
            if (bobTarget != null && bobTarget != transform)
            {
                initialPelvisLocalPos = bobTarget.localPosition;
                initialPelvisLocalRot = bobTarget.localRotation;
            }
        }

        private Transform GetBobTarget()
        {
            if (pelvisBone != null) return pelvisBone;
            if (visualRoot != null) return visualRoot;
            return null;
        }

        public void ConfigureRig(
            Transform vRoot,
            Transform pelvis,
            Transform torso,
            Transform head,
            Transform lArm,
            Transform lForearm,
            Transform rArm,
            Transform rForearm,
            Transform lLeg,
            Transform lShin,
            Transform rLeg,
            Transform rShin)
        {
            visualRoot = vRoot;
            pelvisBone = pelvis;
            torsoBone = torso;
            headBone = head;
            leftArmBone = lArm;
            leftForearmBone = lForearm;
            rightArmBone = rArm;
            rightForearmBone = rForearm;
            leftLegBone = lLeg;
            leftShinBone = lShin;
            rightLegBone = rLeg;
            rightShinBone = rShin;
            CacheRestPose();
        }

        public void SetState(AnimationState state)
        {
            if (state == AnimationState.Seated) wasSeated = true;
            else if (state == AnimationState.Idle || state == AnimationState.Walk || state == AnimationState.Run) wasSeated = false;
            currentState = state;
        }

        public void SetTalking(bool talking)
        {
            isTalking = talking;
        }

        public void SetInspectingHeldItem(bool inspecting)
        {
            isInspectingHeldItem = inspecting;
            if (inspecting) isTuckingToPocket = false;
        }

        public void SetTuckingToPocket(bool tucking)
        {
            isTuckingToPocket = tucking;
            if (tucking) isInspectingHeldItem = false;
        }

        private void ApplyPoseImmediateIfNeeded()
        {
            if (currentState == AnimationState.Seated)
            {
                EvaluatePose(1f);
            }
        }

        private void Update()
        {
            animTime += Time.deltaTime;
            float blend = 1f - Mathf.Exp(-10f * Time.deltaTime);
            EvaluatePose(blend);
        }

        private void EvaluatePose(float blend)
        {
            Vector3 pelvisOffset = Vector3.zero;
            Vector3 pelvisEuler = Vector3.zero;
            Vector3 torsoEuler = Vector3.zero;
            Vector3 headEuler = Vector3.zero;
            Vector3 lArmEuler = new Vector3(0f, 0f, 5f);
            Vector3 rArmEuler = new Vector3(0f, 0f, -5f);
            Vector3 lForearmEuler = new Vector3(-12f, 0f, 0f);
            Vector3 rForearmEuler = new Vector3(-12f, 0f, 0f);
            Vector3 lLegEuler = Vector3.zero;
            Vector3 rLegEuler = Vector3.zero;
            Vector3 lShinEuler = Vector3.zero;
            Vector3 rShinEuler = Vector3.zero;

            switch (currentState)
            {
                case AnimationState.Idle:
                {
                    float breath = Mathf.Sin(animTime * breathingSpeed);
                    float sway = Mathf.Sin(animTime * 0.7f);
                    pelvisOffset = new Vector3(sway * 0.008f, breath * breathingAmount * 0.5f, 0f);
                    pelvisEuler = new Vector3(0f, sway * 1.5f, sway * 0.8f);
                    torsoEuler = new Vector3(breath * 1.8f, -sway * 2.2f, 0f);
                    headEuler = new Vector3(
                        Mathf.Sin(animTime * 1.1f) * 2.5f + (isTalking ? Mathf.Sin(animTime * 7.5f) * 4f : 0f),
                        Mathf.Sin(animTime * 0.45f) * 6.5f,
                        Mathf.Sin(animTime * 0.65f) * 1.8f);
                    lArmEuler = new Vector3(breath * 2.5f + (isTalking ? Mathf.Sin(animTime * 4.2f) * 10f - 12f : 0f), 0f, 6f);
                    rArmEuler = new Vector3(-breath * 2.5f + (isTalking ? Mathf.Cos(animTime * 3.8f) * 8f - 10f : 0f), 0f, -6f);
                    lForearmEuler = new Vector3(isTalking ? -38f : -14f, 0f, 0f);
                    rForearmEuler = new Vector3(isTalking ? -34f : -14f, 0f, 0f);

                    if (isInspectingHeldItem)
                    {
                        // Levanta el brazo derecho al rostro para mirarse en el espejo portátil
                        rArmEuler = new Vector3(-62f, -14f, -8f);
                        rForearmEuler = new Vector3(-74f, 16f, 10f);
                        headEuler = new Vector3(8f, -6f, 2f);
                    }
                    else if (isTuckingToPocket)
                    {
                        // Lleva la mano derecha hacia el bolsillo de la falda antes de correr
                        rArmEuler = new Vector3(14f, -8f, -16f);
                        rForearmEuler = new Vector3(-34f, -12f, 0f);
                    }
                    break;
                }

                case AnimationState.Walk:
                case AnimationState.Run:
                {
                    float mult = currentState == AnimationState.Run ? 1.55f : 1.0f;
                    float t = animTime * walkCycleSpeed * mult;
                    float sinT = Mathf.Sin(t);
                    float stride = stepStride * (currentState == AnimationState.Run ? 1.25f : 1.0f);

                    // Doble frecuencia realista para el bote de cadera al apoyar cada pie
                    float bob = Mathf.Abs(sinT) * (currentState == AnimationState.Run ? 0.042f : 0.025f);
                    pelvisOffset = new Vector3(0f, bob, 0f);
                    pelvisEuler = new Vector3(currentState == AnimationState.Run ? 6f : 2f, sinT * 4.5f, sinT * 2.2f);
                    torsoEuler = new Vector3(currentState == AnimationState.Run ? 10f : 4f, -sinT * 5.5f, -sinT * 1.5f);
                    headEuler = new Vector3(currentState == AnimationState.Run ? -6f : -2f, sinT * 2f, 0f);

                    float legL = sinT * stride;
                    float legR = -sinT * stride;
                    lLegEuler = new Vector3(legL, 0f, 0f);
                    rLegEuler = new Vector3(legR, 0f, 0f);

                    // Flexión de rodilla en la fase de impulso/recobro
                    float kneeBendMax = currentState == AnimationState.Run ? 64f : 44f;
                    lShinEuler = new Vector3(Mathf.Max(0f, Mathf.Sin(t + 0.55f)) * kneeBendMax, 0f, 0f);
                    rShinEuler = new Vector3(Mathf.Max(0f, Mathf.Sin(t + Mathf.PI + 0.55f)) * kneeBendMax, 0f, 0f);

                    float armSwing = sinT * stride * 0.85f;
                    lArmEuler = new Vector3(-armSwing, 0f, 7f);
                    rArmEuler = new Vector3(armSwing, 0f, -7f);

                    float baseElbow = currentState == AnimationState.Run ? -48f : -20f;
                    lForearmEuler = new Vector3(baseElbow - Mathf.Max(0f, -armSwing) * 0.45f, 0f, 0f);
                    rForearmEuler = new Vector3(baseElbow - Mathf.Max(0f, armSwing) * 0.45f, 0f, 0f);
                    break;
                }

                case AnimationState.Seated:
                {
                    float sway = Mathf.Sin(animTime * 1.35f);
                    float glance = Mathf.Sin(animTime * 0.52f);
                    pelvisOffset = new Vector3(0f, sway * 0.005f, 0f);
                    torsoEuler = new Vector3(3.5f + sway * 1.8f, glance * 3f, Mathf.Sin(animTime * 0.9f) * 1.5f);
                    headEuler = new Vector3(
                        Mathf.Sin(animTime * 0.8f) * 4f,
                        glance * 14f,
                        Mathf.Sin(animTime * 0.6f) * 2.5f);
                    lArmEuler = new Vector3(-22f, 0f, 5f);
                    rArmEuler = new Vector3(-20f, 0f, -5f);
                    lForearmEuler = new Vector3(-42f, 8f, 0f);
                    rForearmEuler = new Vector3(-42f, -8f, 0f);
                    lLegEuler = new Vector3(-84f, -3f, 0f);
                    rLegEuler = new Vector3(-84f, 3f, 0f);
                    lShinEuler = new Vector3(84f, 0f, 0f);
                    rShinEuler = new Vector3(84f, 0f, 0f);
                    break;
                }

                case AnimationState.Trembling:
                {
                    float jx = Mathf.Sin(animTime * 34f) * 0.012f;
                    float jz = Mathf.Cos(animTime * 29f) * 0.012f;
                    pelvisOffset = new Vector3(jx, 0f, jz);
                    torsoEuler = new Vector3(8f + Mathf.Sin(animTime * 22f) * 2.5f, Mathf.Sin(animTime * 18f) * 3f, 0f);
                    headEuler = new Vector3(-6f, Mathf.Sin(animTime * 25f) * 6f, Mathf.Cos(animTime * 19f) * 3f);
                    lArmEuler = new Vector3(-38f, 0f, 12f);
                    rArmEuler = new Vector3(-38f, 0f, -12f);
                    lForearmEuler = new Vector3(-68f, 15f, 0f);
                    rForearmEuler = new Vector3(-68f, -15f, 0f);

                    if (wasSeated)
                    {
                        lLegEuler = new Vector3(-84f, -3f, 0f);
                        rLegEuler = new Vector3(-84f, 3f, 0f);
                        lShinEuler = new Vector3(84f, 0f, 0f);
                        rShinEuler = new Vector3(84f, 0f, 0f);
                    }
                    break;
                }

                case AnimationState.ScaryTwitch:
                {
                    float twitch = Random.value < 0.08f ? (Random.value - 0.5f) * 32f : 0f;
                    float sway = Mathf.Sin(animTime * 0.85f) * 4f;
                    torsoEuler = new Vector3(4f, sway, 0f);
                    headEuler = new Vector3(twitch, Mathf.Sin(animTime * 1.4f) * 12f, twitch * 0.5f);
                    break;
                }
            }

            Transform bobTarget = GetBobTarget();
            if (bobTarget != null && bobTarget != transform)
            {
                bobTarget.localPosition = Vector3.Lerp(bobTarget.localPosition, initialPelvisLocalPos + pelvisOffset, blend);
                bobTarget.localRotation = Quaternion.Slerp(bobTarget.localRotation, initialPelvisLocalRot * Quaternion.Euler(pelvisEuler), blend);
            }
            else if (headBone == null && torsoBone == null && currentState != AnimationState.Walk && currentState != AnimationState.Run)
            {
                // Compatibilidad para prefabs heredados sin jerarquía ósea cuando permanecen estáticos
                transform.localPosition = Vector3.Lerp(transform.localPosition, initialRootLocalPos + pelvisOffset, blend);
                transform.localRotation = Quaternion.Slerp(transform.localRotation, initialRootLocalRot * Quaternion.Euler(pelvisEuler), blend);
            }

            SlerpBone(torsoBone, torsoEuler, blend);
            SlerpBone(headBone, headEuler, blend);
            SlerpBone(leftArmBone, lArmEuler, blend);
            SlerpBone(rightArmBone, rArmEuler, blend);
            SlerpBone(leftForearmBone, lForearmEuler, blend);
            SlerpBone(rightForearmBone, rForearmEuler, blend);
            SlerpBone(leftLegBone, lLegEuler, blend);
            SlerpBone(rightLegBone, rLegEuler, blend);
            SlerpBone(leftShinBone, lShinEuler, blend);
            SlerpBone(rightShinBone, rShinEuler, blend);
        }

        private static void SlerpBone(Transform bone, Vector3 euler, float blend)
        {
            if (bone == null) return;
            bone.localRotation = Quaternion.Slerp(bone.localRotation, Quaternion.Euler(euler), blend);
        }
    }
}
