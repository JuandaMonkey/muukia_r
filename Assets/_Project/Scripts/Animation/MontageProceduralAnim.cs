using System;
using UnityEngine;

namespace MUUKIA
{
    [Serializable]
    public sealed class MontageHumanRigRefs
    {
        public string label;
        public Transform root;
        public Transform spine;
        public Transform chest;
        public Transform head;
        public Transform leftArm;
        public Transform rightArm;
        public Transform leftLeg;
        public Transform rightLeg;
        public Transform leftEyelid;
        public Transform rightEyelid;
        public Transform flashlightPivot;
        public float phaseOffset;
        public float speedScale = 1f;
        public bool isWalking;
        public bool isSeatedDangling;
        public bool isWeeping;
        public bool isClutchingPhoto;
        public bool isFlashlightSweep;
        public Vector3 baseLocalPos;
        public float baseYaw;
    }

    /// <summary>
    /// Animación procedural determinística por tiempo para personajes y entorno en MONTAGE_01.
    /// Garantiza movimiento real tanto en ejecución PlayMode como en capturas cuadro a cuadro.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MontageProceduralAnim : MonoBehaviour
    {
        [Header("Vehículos y Siluetas")]
        [SerializeField] private Transform ambulanceRoot;
        [SerializeField] private Vector3 ambulanceStartLocalPos;
        [SerializeField] private Vector3 ambulanceEndLocalPos;
        [SerializeField] private Transform[] beaconTransforms = Array.Empty<Transform>();
        [SerializeField] private Light[] emergencyLights = Array.Empty<Light>();
        [SerializeField] private Transform[] rescueFlashlights = Array.Empty<Transform>();

        [Header("Entorno y Utilería Animada")]
        [SerializeField] private Transform[] windSwayObjects = Array.Empty<Transform>();
        [SerializeField] private Transform[] tapeReels = Array.Empty<Transform>();
        [SerializeField] private Transform[] newspaperPages = Array.Empty<Transform>();
        [SerializeField] private GameObject childReflectionObj;
        [SerializeField] private GameObject adultReflectionObj;

        [Header("Rigs de Personajes")]
        [SerializeField] private MontageHumanRigRefs[] characters = Array.Empty<MontageHumanRigRefs>();

        public void ConfigureVehicles(Transform amb, Vector3 startPos, Vector3 endPos, Transform[] beacons, Light[] lights, Transform[] flashlights)
        {
            ambulanceRoot = amb;
            ambulanceStartLocalPos = startPos;
            ambulanceEndLocalPos = endPos;
            beaconTransforms = beacons ?? Array.Empty<Transform>();
            emergencyLights = lights ?? Array.Empty<Light>();
            rescueFlashlights = flashlights ?? Array.Empty<Transform>();
        }

        public void ConfigurePropsAndReflections(Transform[] windItems, Transform[] reels, Transform[] pages, GameObject childRefl, GameObject adultRefl)
        {
            windSwayObjects = windItems ?? Array.Empty<Transform>();
            tapeReels = reels ?? Array.Empty<Transform>();
            newspaperPages = pages ?? Array.Empty<Transform>();
            childReflectionObj = childRefl;
            adultReflectionObj = adultRefl;
        }

        public void ConfigureCharacters(MontageHumanRigRefs[] rigs)
        {
            characters = rigs ?? Array.Empty<MontageHumanRigRefs>();
        }

        public void EvaluateAt(float globalTime, string shotId, float localTime, float shotDuration)
        {
            float shotU = Mathf.Clamp01(localTime / Mathf.Max(0.1f, shotDuration));

            if (ambulanceRoot != null && shotId == "P1")
            {
                float moveU = shotU * shotU * 0.35f + shotU * 0.65f;
                ambulanceRoot.localPosition = Vector3.Lerp(ambulanceStartLocalPos, ambulanceEndLocalPos, moveU);
            }

            // Parpadeo seguro de luces de emergencia (~1.1 Hz) sin destellos agresivos
            for (int i = 0; i < emergencyLights.Length; i++)
            {
                if (emergencyLights[i] == null) continue;
                float phase = i * 1.57f;
                float pulse = 0.45f + 0.55f * Mathf.Sin(globalTime * 6.8f + phase);
                if (shotId == "P1") pulse *= Mathf.Lerp(1f, 0.15f, shotU);
                emergencyLights[i].intensity = 1.8f * pulse;
            }
            for (int i = 0; i < beaconTransforms.Length; i++)
            {
                if (beaconTransforms[i] != null) beaconTransforms[i].Rotate(0f, 180f * Time.deltaTime, 0f, Space.Self);
            }
            for (int i = 0; i < rescueFlashlights.Length; i++)
            {
                if (rescueFlashlights[i] == null) continue;
                float sweep = Mathf.Sin(globalTime * 1.4f + i * 2.1f) * 26f;
                rescueFlashlights[i].localRotation = Quaternion.Euler(14f, sweep, 0f);
            }

            // Viento suave en carteles, cinta y cortinas
            for (int i = 0; i < windSwayObjects.Length; i++)
            {
                if (windSwayObjects[i] == null) continue;
                float f = Mathf.Sin(globalTime * 2.2f + i * 1.3f) * 5.5f + Mathf.Cos(globalTime * 3.7f + i) * 2.2f;
                windSwayObjects[i].localRotation = Quaternion.Euler(f, 0f, f * 0.35f);
            }

            // Carretes de grabadora y cambio de fechas en periódicos (P6)
            for (int i = 0; i < tapeReels.Length; i++)
            {
                if (tapeReels[i] != null) tapeReels[i].localEulerAngles = new Vector3(0f, globalTime * 110f * (i % 2 == 0 ? 1f : -1f), 0f);
            }
            if (shotId == "P6" && newspaperPages.Length > 0)
            {
                int pageIdx = Mathf.Clamp(Mathf.FloorToInt(shotU * newspaperPages.Length), 0, newspaperPages.Length - 1);
                for (int i = 0; i < newspaperPages.Length; i++)
                {
                    if (newspaperPages[i] != null) newspaperPages[i].gameObject.SetActive(i == pageIdx);
                }
            }

            // Match cut en P12: niño reflejado -> Gustavo adulto (28 años, 1.80 m)
            if (shotId == "P12")
            {
                bool showAdult = shotU >= 0.45f;
                if (childReflectionObj != null) childReflectionObj.SetActive(!showAdult);
                if (adultReflectionObj != null) adultReflectionObj.SetActive(showAdult);
            }

            for (int i = 0; i < characters.Length; i++)
            {
                EvaluateCharacter(characters[i], globalTime, shotId, shotU);
            }
        }

        private static void EvaluateCharacter(MontageHumanRigRefs rig, float t, string shotId, float shotU)
        {
            if (rig == null || rig.root == null) return;
            float lt = t * rig.speedScale + rig.phaseOffset;

            // Respiración continua sutil en pecho
            if (rig.chest != null)
            {
                float breath = Mathf.Sin(lt * 1.7f) * 1.8f;
                rig.chest.localRotation = Quaternion.Euler(breath + (rig.isWeeping ? 10f : 0f), 0f, 0f);
            }

            // Parpadeo lento natural cada ~4.2 s
            float blinkCycle = Mathf.Repeat(lt, 4.2f);
            float blinkScaleY = blinkCycle > 4.02f ? 0.12f : 1.0f;
            if (rig.leftEyelid != null) rig.leftEyelid.localScale = new Vector3(1f, blinkScaleY, 1f);
            if (rig.rightEyelid != null) rig.rightEyelid.localScale = new Vector3(1f, blinkScaleY, 1f);

            if (rig.isSeatedDangling)
            {
                float swing = Mathf.Sin(lt * 1.35f) * 5.5f;
                if (rig.leftLeg != null) rig.leftLeg.localRotation = Quaternion.Euler(-78f + swing, 0f, 0f);
                if (rig.rightLeg != null) rig.rightLeg.localRotation = Quaternion.Euler(-78f - swing * 0.8f, 0f, 0f);
                if (rig.head != null) rig.head.localRotation = Quaternion.Euler(8f + Mathf.Sin(lt * 0.5f) * 3f, Mathf.Sin(lt * 0.35f) * 6f, 0f);
                if (rig.leftArm != null) rig.leftArm.localRotation = Quaternion.Euler(-18f + Mathf.Sin(lt * 0.9f) * 2f, 0f, 4f);
                if (rig.rightArm != null) rig.rightArm.localRotation = Quaternion.Euler(-18f - Mathf.Sin(lt * 0.9f) * 2f, 0f, -4f);
            }
            else if (rig.isWalking)
            {
                float walk = Mathf.Sin(lt * 3.1f);
                if (rig.leftLeg != null) rig.leftLeg.localRotation = Quaternion.Euler(walk * 18f, 0f, 0f);
                if (rig.rightLeg != null) rig.rightLeg.localRotation = Quaternion.Euler(-walk * 18f, 0f, 0f);
                if (rig.leftArm != null) rig.leftArm.localRotation = Quaternion.Euler(-walk * 14f, 0f, 5f);
                if (rig.rightArm != null) rig.rightArm.localRotation = Quaternion.Euler(walk * (rig.isFlashlightSweep ? 8f : 14f), rig.isFlashlightSweep ? Mathf.Sin(lt * 1.3f) * 18f : 0f, -5f);
                if (rig.head != null) rig.head.localRotation = Quaternion.Euler(6f, Mathf.Sin(lt * 0.8f) * 8f, 0f);

                if (shotId == "P7" && rig.label.Contains("MotherCorridor"))
                {
                    float walkDist = Mathf.Lerp(0f, 11f, shotU);
                    rig.root.localPosition = rig.baseLocalPos + Vector3.forward * walkDist + Vector3.up * Mathf.Abs(walk) * 0.025f;
                }
            }
            else if (rig.isWeeping)
            {
                float sob = Mathf.Sin(lt * 2.8f) * 1.4f;
                if (rig.spine != null) rig.spine.localRotation = Quaternion.Euler(14f + sob, 0f, 0f);
                if (rig.head != null) rig.head.localRotation = Quaternion.Euler(22f + sob * 1.2f, 0f, 0f);
                if (rig.leftArm != null) rig.leftArm.localRotation = Quaternion.Euler(-52f + sob, 14f, 10f);
                if (rig.rightArm != null) rig.rightArm.localRotation = Quaternion.Euler(-50f - sob, -14f, -10f);
            }
            else if (rig.isClutchingPhoto)
            {
                float grip = Mathf.Sin(lt * 1.9f) * 2.5f;
                if (rig.spine != null) rig.spine.localRotation = Quaternion.Euler(10f, 0f, 0f);
                if (rig.head != null) rig.head.localRotation = Quaternion.Euler(18f + Mathf.Sin(lt * 0.6f) * 2f, 0f, 0f);
                if (rig.leftArm != null) rig.leftArm.localRotation = Quaternion.Euler(-48f + grip, 18f, 8f);
                if (rig.rightArm != null) rig.rightArm.localRotation = Quaternion.Euler(-48f - grip, -18f, -8f);
            }
            else
            {
                if (rig.head != null) rig.head.localRotation = Quaternion.Euler(12f + Mathf.Sin(lt * 0.6f) * 3f, Mathf.Sin(lt * 0.4f) * 4f, 0f);
            }
        }
    }
}
