using System;
using UnityEngine;

namespace MUUKIA
{
    public enum CharacterPoseId
    {
        Standing = 0,
        Walking = 1,
        SeatedChair = 2,
        SeatedBus = 3,
        Crouching = 4,
        HoldingObject = 5,
        Weeping = 6
    }

    /// <summary>
    /// Referencias estándar de articulaciones para todos los personajes estilizados de MUUKIA.
    /// Todos los pivotes coinciden con los centros reales de rotación articular.
    /// </summary>
    [Serializable]
    public struct CharacterRigHierarchy
    {
        public Transform root;
        public Transform visual;
        public Transform hips;
        public Transform spine;
        public Transform chest;
        public Transform neck;
        public Transform head;
        public Transform leftShoulder;
        public Transform leftElbow;
        public Transform leftWrist;
        public Transform rightShoulder;
        public Transform rightElbow;
        public Transform rightWrist;
        public Transform leftHip;
        public Transform leftKnee;
        public Transform leftAnkle;
        public Transform rightHip;
        public Transform rightKnee;
        public Transform rightAnkle;
        public Transform leftEyelid;
        public Transform rightEyelid;
        public Transform holdingPropAnchor;
        public float heightMeters;
        public float hipStandingY;
        public float thighLength;
        public float shinLength;
        public float footHeight;
    }

    /// <summary>
    /// Librería unificada de poses anatómicas (de pie, caminando, sentado en silla/autobús,
    /// agachado, aferrando un objeto y duelo) aplicada directamente sobre los pivotes articulares.
    /// </summary>
    public static class CharacterPoseLibrary
    {
        public static void ApplyPose(
            in CharacterRigHierarchy rig,
            CharacterPoseId pose,
            float seatHeightMeters = 0.45f,
            float walkCycleRadians = 0f,
            bool hunched = false)
        {
            if (rig.hips == null) return;

            float legSum = rig.thighLength + rig.shinLength + rig.footHeight;
            float standHipY = rig.hipStandingY > 0.1f ? rig.hipStandingY : legSum;

            ResetBone(rig.hips);
            ResetBone(rig.spine);
            ResetBone(rig.chest);
            ResetBone(rig.neck);
            ResetBone(rig.head);
            ResetBone(rig.leftShoulder); ResetBone(rig.leftElbow); ResetBone(rig.leftWrist);
            ResetBone(rig.rightShoulder); ResetBone(rig.rightElbow); ResetBone(rig.rightWrist);
            ResetBone(rig.leftHip); ResetBone(rig.leftKnee); ResetBone(rig.leftAnkle);
            ResetBone(rig.rightHip); ResetBone(rig.rightKnee); ResetBone(rig.rightAnkle);

            switch (pose)
            {
                case CharacterPoseId.Walking:
                {
                    float s = Mathf.Sin(walkCycleRadians);
                    float stride = s * 24f;
                    SetPosY(rig.hips, standHipY - Mathf.Abs(s) * 0.015f);
                    SetRot(rig.spine, hunched ? 12f : 3f, 0f, 0f);
                    SetRot(rig.neck, hunched ? -5f : 0f, 0f, 0f);
                    SetRot(rig.leftHip, stride, 0f, 0f);
                    SetRot(rig.rightHip, -stride, 0f, 0f);
                    SetRot(rig.leftKnee, Mathf.Max(0f, -s * 34f), 0f, 0f);
                    SetRot(rig.rightKnee, Mathf.Max(0f, s * 34f), 0f, 0f);
                    SetRot(rig.leftShoulder, -s * 18f, 0f, 7f);
                    SetRot(rig.rightShoulder, s * 18f, 0f, -7f);
                    SetRot(rig.leftElbow, -18f - Mathf.Max(0f, -s * 14f), 0f, 0f);
                    SetRot(rig.rightElbow, -18f - Mathf.Max(0f, s * 14f), 0f, 0f);
                    break;
                }

                case CharacterPoseId.SeatedChair:
                case CharacterPoseId.SeatedBus:
                {
                    bool isBus = pose == CharacterPoseId.SeatedBus;
                    float thighRadius = Mathf.Max(0.036f, rig.heightMeters * 0.028f);
                    float hipY = seatHeightMeters + thighRadius;
                    // Si es niño pequeño en asiento alto, inclina levemente piernas para evitar flotación rígida
                    float legReach = rig.shinLength + rig.footHeight;
                    float kneeFlex = legReach < hipY ? 76f : 86f;
                    float hipFlex = -(kneeFlex + 2f);

                    SetPosY(rig.hips, hipY);
                    SetRot(rig.spine, hunched ? 11f : (isBus ? 4f : 5f), 0f, 0f);
                    SetRot(rig.chest, hunched ? 4f : -1f, 0f, 0f);
                    SetRot(rig.neck, hunched ? -7f : 0f, 0f, 0f);
                    SetRot(rig.leftHip, hipFlex, -4f, 0f);
                    SetRot(rig.rightHip, hipFlex, 4f, 0f);
                    SetRot(rig.leftKnee, kneeFlex, 0f, 0f);
                    SetRot(rig.rightKnee, kneeFlex, 0f, 0f);
                    SetRot(rig.leftAnkle, 4f, 0f, 0f);
                    SetRot(rig.rightAnkle, 4f, 0f, 0f);

                    // Antebrazos descansando con naturalidad hacia regazo o mesa
                    SetRot(rig.leftShoulder, -18f, 8f, 8f);
                    SetRot(rig.rightShoulder, -18f, -8f, -8f);
                    SetRot(rig.leftElbow, isBus ? -56f : -66f, 14f, 0f);
                    SetRot(rig.rightElbow, isBus ? -56f : -66f, -14f, 0f);
                    SetRot(rig.leftWrist, 0f, 0f, 8f);
                    SetRot(rig.rightWrist, 0f, 0f, -8f);
                    break;
                }

                case CharacterPoseId.Crouching:
                {
                    SetPosY(rig.hips, standHipY * 0.62f);
                    SetRot(rig.spine, 20f, 0f, 0f);
                    SetRot(rig.chest, 8f, 0f, 0f);
                    SetRot(rig.neck, -18f, 0f, 0f);
                    SetRot(rig.leftHip, -74f, -8f, 0f);
                    SetRot(rig.rightHip, -74f, 8f, 0f);
                    SetRot(rig.leftKnee, 108f, 0f, 0f);
                    SetRot(rig.rightKnee, 108f, 0f, 0f);
                    SetRot(rig.leftAnkle, -34f, 0f, 0f);
                    SetRot(rig.rightAnkle, -34f, 0f, 0f);
                    SetRot(rig.leftShoulder, -16f, 0f, 10f);
                    SetRot(rig.rightShoulder, -16f, 0f, -10f);
                    SetRot(rig.leftElbow, -46f, 10f, 0f);
                    SetRot(rig.rightElbow, -46f, -10f, 0f);
                    break;
                }

                case CharacterPoseId.HoldingObject:
                {
                    SetPosY(rig.hips, standHipY);
                    SetRot(rig.spine, hunched ? 11f : 3f, 0f, 0f);
                    SetRot(rig.neck, hunched ? -5f : 0f, 0f, 0f);
                    SetRot(rig.leftShoulder, -32f, 14f, 6f);
                    SetRot(rig.rightShoulder, -32f, -14f, -6f);
                    SetRot(rig.leftElbow, -74f, 22f, 0f);
                    SetRot(rig.rightElbow, -74f, -22f, 0f);
                    break;
                }

                case CharacterPoseId.Weeping:
                {
                    SetPosY(rig.hips, seatHeightMeters + Mathf.Max(0.036f, rig.heightMeters * 0.028f));
                    SetRot(rig.spine, 16f, 0f, 0f);
                    SetRot(rig.chest, 8f, 0f, 0f);
                    SetRot(rig.head, 16f, 0f, 0f);
                    SetRot(rig.leftHip, -86f, -4f, 0f);
                    SetRot(rig.rightHip, -86f, 4f, 0f);
                    SetRot(rig.leftKnee, 84f, 0f, 0f);
                    SetRot(rig.rightKnee, 84f, 0f, 0f);
                    SetRot(rig.leftShoulder, -54f, 12f, 6f);
                    SetRot(rig.rightShoulder, -54f, -12f, -6f);
                    SetRot(rig.leftElbow, -94f, 20f, 0f);
                    SetRot(rig.rightElbow, -94f, -20f, 0f);
                    break;
                }

                default: // Standing
                {
                    SetPosY(rig.hips, standHipY);
                    SetRot(rig.spine, hunched ? 12f : 2f, 0f, 0f);
                    SetRot(rig.chest, hunched ? 4f : 0f, 0f, 0f);
                    SetRot(rig.neck, hunched ? -8f : 0f, 0f, 0f);
                    SetRot(rig.leftShoulder, 4f, 0f, 7f);
                    SetRot(rig.rightShoulder, 4f, 0f, -7f);
                    SetRot(rig.leftElbow, -12f, 0f, 0f);
                    SetRot(rig.rightElbow, -12f, 0f, 0f);
                    break;
                }
            }
        }

        private static void ResetBone(Transform t)
        {
            if (t != null) t.localRotation = Quaternion.identity;
        }

        private static void SetPosY(Transform t, float y)
        {
            if (t == null) return;
            Vector3 p = t.localPosition;
            p.y = y;
            t.localPosition = p;
        }

        private static void SetRot(Transform t, float x, float y, float z)
        {
            if (t != null) t.localRotation = Quaternion.Euler(x, y, z);
        }
    }
}
