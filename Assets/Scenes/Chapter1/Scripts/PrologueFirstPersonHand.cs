using System;
using System.Collections;
using UnityEngine;

namespace MUUKIA.Chapter1
{
    /// <summary>
    /// Mano y antebrazo infantil en primera persona para Gustavo.
    /// Ejecuta animaciones procedurals con anticipación, flexión al recoger objetos del suelo/mesas,
    /// contacto real en el socket de la palma, entrega a NPCs, guardado en bolsillo/mochila
    /// y empuje físico de puertas desde la bisagra.
    /// </summary>
    public class PrologueFirstPersonHand : MonoBehaviour
    {
        [Header("Jerarquía de Mano en Primera Persona")]
        [SerializeField] private Transform armPivot;
        [SerializeField] private Transform forearmPivot;
        [SerializeField] private Transform handSocket;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private PlayerCrouch playerCrouch;

        [Header("Poses Base (Espacio de Cámara)")]
        [SerializeField] private Vector3 restLocalPos = new Vector3(0.26f, -0.54f, 0.12f);
        [SerializeField] private Vector3 restArmEuler = new Vector3(18f, 0f, -8f);
        [SerializeField] private Vector3 restForearmEuler = new Vector3(-25f, 0f, 0f);

        private bool isAnimating;
        public bool IsAnimating => isAnimating;
        public Transform HandSocket => handSocket;

        private void Awake()
        {
            if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>();
            if (playerCrouch == null) playerCrouch = GetComponent<PlayerCrouch>();
            ResetPoseImmediate();
        }

        public void ConfigureRig(Transform arm, Transform forearm, Transform socket, Camera cam, PlayerCrouch crouch)
        {
            armPivot = arm;
            forearmPivot = forearm;
            handSocket = socket;
            playerCamera = cam;
            playerCrouch = crouch;
            ResetPoseImmediate();
        }

        private void ResetPoseImmediate()
        {
            if (armPivot != null)
            {
                armPivot.localPosition = restLocalPos;
                armPivot.localRotation = Quaternion.Euler(restArmEuler);
            }
            if (forearmPivot != null)
            {
                forearmPivot.localRotation = Quaternion.Euler(restForearmEuler);
            }
        }

        /// <summary>
        /// Secuencia completa infantil: aproximación/flexión hacia objeto bajo, contacto con la palma,
        /// levantamiento con peso e inspección, y guardado suave hacia el bolsillo sin cortes en seco.
        /// </summary>
        public IEnumerator PlayPickupAndStowRoutine(Transform targetItem, bool hideAfterStow = true, float itemWeight = 0.25f)
        {
            if (targetItem == null || armPivot == null || handSocket == null || playerCamera == null)
                yield break;

            isAnimating = true;
            Vector3 originalScale = targetItem.localScale;

            // Calcular si Gustavo niño debe agacharse/flexionarse para alcanzar el objeto
            float itemRelY = targetItem.position.y - transform.position.y;
            float targetDip = itemRelY < 0.28f ? 0.38f : (itemRelY < 0.65f ? 0.16f : 0f);

            // 1. Anticipación y flexión de rodillas
            Vector3 antPos = new Vector3(0.22f, -0.26f, 0.24f);
            Vector3 antArm = new Vector3(-18f, -10f, 6f);
            Vector3 antForearm = new Vector3(-42f, 10f, 0f);
            yield return BlendArmPose(antPos, antArm, antForearm, targetDip * 0.65f, 0.18f);

            // 2. Extensión hacia el objeto dentro del alcance de brazo infantil
            Vector3 camLocalTarget = playerCamera.transform.InverseTransformPoint(targetItem.position);
            Vector3 reachPos = new Vector3(
                Mathf.Clamp(camLocalTarget.x + 0.08f, 0.04f, 0.34f),
                Mathf.Clamp(camLocalTarget.y - 0.04f, -0.34f, -0.02f),
                Mathf.Clamp(camLocalTarget.z - 0.14f, 0.32f, 0.56f));
            Vector3 reachArm = new Vector3(-48f, -8f, 4f);
            Vector3 reachForearm = new Vector3(-16f, 6f, 0f);
            yield return BlendArmPose(reachPos, reachArm, reachForearm, targetDip, 0.24f);

            // Contacto real: emparentar al socket de la mano y desactivar su collider mientras se sostiene
            foreach (Collider c in targetItem.GetComponentsInChildren<Collider>()) c.enabled = false;
            targetItem.SetParent(handSocket, true);
            float snapT = 0f;
            Vector3 grabStartLocal = targetItem.localPosition;
            Quaternion grabStartRot = targetItem.localRotation;
            while (snapT < 0.10f)
            {
                snapT += Time.deltaTime;
                float u = Mathf.Clamp01(snapT / 0.10f);
                targetItem.localPosition = Vector3.Lerp(grabStartLocal, Vector3.zero, u);
                targetItem.localRotation = Quaternion.Slerp(grabStartRot, Quaternion.Euler(15f, -20f, 0f), u);
                yield return null;
            }
            targetItem.localPosition = Vector3.zero;

            // 3. Levantarse con ligera sensación de peso hasta postura de inspección
            Vector3 inspectPos = new Vector3(0.18f, -0.14f - itemWeight * 0.08f, 0.42f);
            Vector3 inspectArm = new Vector3(-24f, -14f, 6f);
            Vector3 inspectForearm = new Vector3(-56f, 16f, -8f);
            yield return BlendArmPose(inspectPos, inspectArm, inspectForearm, 0f, 0.34f);
            yield return new WaitForSeconds(0.22f);

            // 4. Transición clara hacia guardar en bolsa/bolsillo lateral con follow-through
            Vector3 pocketPos = new Vector3(-0.10f, -0.44f, 0.22f);
            Vector3 pocketArm = new Vector3(14f, 24f, -14f);
            Vector3 pocketForearm = new Vector3(-68f, 22f, 0f);
            float stowDur = 0.32f;
            float elapsed = 0f;
            Vector3 startPos = armPivot.localPosition;
            Quaternion startRot = armPivot.localRotation;
            Quaternion startFore = forearmPivot != null ? forearmPivot.localRotation : Quaternion.identity;

            while (elapsed < stowDur)
            {
                elapsed += Time.deltaTime;
                float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / stowDur));
                armPivot.localPosition = Vector3.Lerp(startPos, pocketPos, u);
                armPivot.localRotation = Quaternion.Slerp(startRot, Quaternion.Euler(pocketArm), u);
                if (forearmPivot != null) forearmPivot.localRotation = Quaternion.Slerp(startFore, Quaternion.Euler(pocketForearm), u);
                targetItem.localScale = Vector3.Lerp(originalScale, originalScale * 0.45f, u);
                yield return null;
            }

            if (hideAfterStow)
            {
                targetItem.gameObject.SetActive(false);
            }
            targetItem.localScale = originalScale;

            yield return BlendArmPose(restLocalPos, restArmEuler, restForearmEuler, 0f, 0.16f);
            isAnimating = false;
        }

        /// <summary>
        /// Saca un ítem guardado del bolsillo y lo extiende hasta la mano de otro personaje (ej. entregar espejo a Sofi).
        /// </summary>
        public IEnumerator PlayHandOverRoutine(Transform itemToTransfer, Transform receiverHandSocket, Action onTransferred)
        {
            if (armPivot == null || handSocket == null)
            {
                onTransferred?.Invoke();
                yield break;
            }

            isAnimating = true;

            if (itemToTransfer != null)
            {
                itemToTransfer.SetParent(handSocket, false);
                itemToTransfer.localPosition = Vector3.zero;
                itemToTransfer.localRotation = Quaternion.identity;
                itemToTransfer.gameObject.SetActive(true);
            }

            // Sacar del bolsillo lateral hacia frente
            yield return BlendArmPose(new Vector3(-0.08f, -0.40f, 0.24f), new Vector3(12f, 20f, -10f), new Vector3(-60f, 18f, 0f), 0f, 0.08f);
            yield return BlendArmPose(new Vector3(0.14f, -0.14f, 0.42f), new Vector3(-26f, -12f, 4f), new Vector3(-48f, 12f, 0f), 0f, 0.24f);

            // Extender hacia el socket receptor de Sofi
            yield return BlendArmPose(new Vector3(0.08f, -0.10f, 0.56f), new Vector3(-52f, -6f, 2f), new Vector3(-14f, 6f, 0f), 0f, 0.26f);

            if (itemToTransfer != null && receiverHandSocket != null)
            {
                itemToTransfer.SetParent(receiverHandSocket, true);
                float t = 0f;
                Vector3 p0 = itemToTransfer.localPosition;
                Quaternion r0 = itemToTransfer.localRotation;
                while (t < 0.14f)
                {
                    t += Time.deltaTime;
                    float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.14f));
                    itemToTransfer.localPosition = Vector3.Lerp(p0, new Vector3(0f, -0.02f, 0.04f), u);
                    itemToTransfer.localRotation = Quaternion.Slerp(r0, Quaternion.Euler(-75f, 0f, 0f), u);
                    yield return null;
                }
            }

            onTransferred?.Invoke();
            yield return BlendArmPose(restLocalPos, restArmEuler, restForearmEuler, 0f, 0.22f);
            isAnimating = false;
        }

        /// <summary>
        /// Mano extendida aplicando fuerza contra la puerta atascada o manija.
        /// </summary>
        public IEnumerator PlayPushDoorRoutine(float duration = 0.55f)
        {
            if (armPivot == null) yield break;
            isAnimating = true;

            yield return BlendArmPose(new Vector3(0.14f, -0.12f, 0.44f), new Vector3(-42f, -8f, 4f), new Vector3(-28f, 8f, 0f), 0f, 0.18f);

            float t = 0f;
            float pushDur = Mathf.Max(0.25f, duration - 0.18f);
            while (t < pushDur)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / pushDur);
                // Leve vibración inicial de resistencia al destrabar la puerta
                float resistJitter = u < 0.35f ? Mathf.Sin(t * 48f) * 0.012f : 0f;
                float pushZ = Mathf.Lerp(0.44f, 0.60f, Mathf.SmoothStep(0f, 1f, u));
                armPivot.localPosition = new Vector3(0.14f + resistJitter, -0.11f, pushZ);
                armPivot.localRotation = Quaternion.Euler(Mathf.Lerp(-42f, -62f, u), -6f, 2f);
                if (forearmPivot != null) forearmPivot.localRotation = Quaternion.Euler(Mathf.Lerp(-28f, -10f, u), 4f, 0f);
                yield return null;
            }

            yield return BlendArmPose(restLocalPos, restArmEuler, restForearmEuler, 0f, 0.20f);
            isAnimating = false;
        }

        private IEnumerator BlendArmPose(Vector3 targetPos, Vector3 targetArmEuler, Vector3 targetForearmEuler, float targetDip, float duration)
        {
            if (armPivot == null) yield break;
            Vector3 startPos = armPivot.localPosition;
            Quaternion startRot = armPivot.localRotation;
            Quaternion startFore = forearmPivot != null ? forearmPivot.localRotation : Quaternion.identity;
            float startDip = playerCrouch != null ? playerCrouch.ExternalCameraDipOffset : 0f;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / Mathf.Max(0.01f, duration)));
                armPivot.localPosition = Vector3.Lerp(startPos, targetPos, u);
                armPivot.localRotation = Quaternion.Slerp(startRot, Quaternion.Euler(targetArmEuler), u);
                if (forearmPivot != null)
                {
                    forearmPivot.localRotation = Quaternion.Slerp(startFore, Quaternion.Euler(targetForearmEuler), u);
                }
                if (playerCrouch != null)
                {
                    playerCrouch.ExternalCameraDipOffset = Mathf.Lerp(startDip, targetDip, u);
                }
                yield return null;
            }

            armPivot.localPosition = targetPos;
            armPivot.localRotation = Quaternion.Euler(targetArmEuler);
            if (forearmPivot != null) forearmPivot.localRotation = Quaternion.Euler(targetForearmEuler);
            if (playerCrouch != null) playerCrouch.ExternalCameraDipOffset = targetDip;
        }
    }
}
