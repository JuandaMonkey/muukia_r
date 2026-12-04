#if UNITY_EDITOR
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye figuras humanoides estilizadas de MONTAGE_01 delegando directamente
    /// en la fábrica compartida CharacterStyleKit (mismo estilo, jerarquía y proporciones de SCALE_SPEC.md).
    /// </summary>
    public static class MontageCharacterRigBuilder
    {
        public static MontageHumanRigRefs BuildRiggedCharacter(
            Transform parent, string name, Vector3 localPos, float yaw,
            float heightMeters, Material shirtMat, Material pantsMat, Material skinMat, Material hairMat, Material shoeMat,
            bool addMotherBun = false, bool hunchedMother = false, bool addVest = false, bool addCap = false,
            Material accentMat = null, bool withFlashlight = false)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            root.localPosition = localPos;
            root.localEulerAngles = new Vector3(0f, yaw, 0f);

            string presetKey = addMotherBun
                ? (hunchedMother ? "MotherAged" : "MotherPrologue")
                : (addVest ? "Rescuer" : (Mathf.Abs(heightMeters - 1.48f) < 0.05f ? "GustavoChild" : "GustavoAdult"));

            CharacterVisualSpec spec = CharacterStyleKit.GetPreset(presetKey);
            spec.HeightMeters = heightMeters;
            spec.Hunched = hunchedMother;
            spec.DefaultPose = CharacterPoseId.Standing;
            if (addMotherBun) spec.HairStyle = CharacterHairStyle.Bun;
            if (addCap) spec.HairStyle = CharacterHairStyle.Cap;
            if (addVest) spec.GarmentLayer = CharacterGarmentLayer.SafetyVest;

            CharacterRigHierarchy rig = CharacterStyleKit.BuildRiggedHierarchy(
                root, "Visual", spec,
                skinOverride: skinMat, hairOverride: hairMat, topOverride: shirtMat,
                bottomOverride: pantsMat, layerOverride: accentMat, shoeOverride: shoeMat);

            Transform flashlightPivot = null;
            if (withFlashlight && rig.rightWrist != null)
            {
                Mesh torchM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Flashlight", new Vector3(0.05f, 0.05f, 0.22f), 0.01f, 0.5f);
                flashlightPivot = MontageMeshUtil.SpawnMesh(rig.rightWrist, "Flashlight", torchM, shoeMat,
                    new Vector3(0f, -0.04f, 0.11f), new Vector3(12f, 0f, 0f), Vector3.one).transform;
                var spot = new GameObject("Spot_Flashlight").AddComponent<Light>();
                spot.transform.SetParent(flashlightPivot, false);
                spot.type = LightType.Spot;
                spot.range = 24f;
                spot.spotAngle = 42f;
                spot.intensity = 28f;
                spot.color = new Color(0.95f, 0.96f, 0.90f);
                spot.shadows = LightShadows.None;
            }

            return new MontageHumanRigRefs
            {
                label = name,
                root = root,
                spine = rig.spine,
                chest = rig.chest,
                head = rig.head,
                leftArm = rig.leftShoulder,
                rightArm = rig.rightShoulder,
                leftLeg = rig.leftHip,
                rightLeg = rig.rightHip,
                leftEyelid = rig.leftEyelid,
                rightEyelid = rig.rightEyelid,
                flashlightPivot = flashlightPivot,
                baseLocalPos = localPos,
                baseYaw = yaw
            };
        }
    }
}
#endif
