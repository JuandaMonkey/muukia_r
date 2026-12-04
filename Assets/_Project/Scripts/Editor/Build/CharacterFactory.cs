#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Orquesta los prefabs de personajes compartidos usando CharacterStyleKit (un solo estilo visual
    /// para Prólogo, CH01 y Montaje), AnimationClips y Avatar Humanoid limpio sin articulaciones sueltas.
    /// </summary>
    public static class CharacterFactory
    {
        public const string PrefabsCharDir = "Assets/_Project/Prefabs/Characters";
        public const string AnimDir = "Assets/_Project/Art/Animations";
        public const string DocsPath = "Assets/_Project/Docs/ANIMATION_PARAMS.md";

        public sealed class CharacterLibrary
        {
            public GameObject Gustavo;
            public GameObject Mother;
            public GameObject FPArmsCamcorder;
            public RuntimeAnimatorController GustavoController;
            public RuntimeAnimatorController MotherController;
            public RuntimeAnimatorController FPArmsController;
        }

        public static CharacterLibrary BuildAllCharacters(
            MaterialFactory.MaterialLibrary mats,
            MeshFactory.MeshLibrary meshes)
        {
            BuildReflect.EnsureDir(PrefabsCharDir);
            BuildReflect.EnsureDir(AnimDir);
            BuildReflect.EnsureDir("Assets/_Project/Docs");

            var gustavoCtrl = BuildGustavoController();
            var motherCtrl = BuildMotherController();
            var fpCtrl = BuildFPArmsController();
            WriteAnimationParamsDoc();

            var lib = new CharacterLibrary
            {
                GustavoController = gustavoCtrl,
                MotherController = motherCtrl,
                FPArmsController = fpCtrl,
                Gustavo = BuildGustavoPrefab(mats, gustavoCtrl),
                Mother = BuildMotherPrefab(mats, motherCtrl),
                FPArmsCamcorder = BuildFPArmsPrefab(mats, meshes, fpCtrl)
            };

            AssetDatabase.SaveAssets();
            return lib;
        }

        private static GameObject BuildGustavoPrefab(MaterialFactory.MaterialLibrary mats, RuntimeAnimatorController ctrl)
        {
            GameObject root = new GameObject("PF_CHAR_Gustavo");
            CharacterVisualSpec spec = CharacterStyleKit.GetPreset("GustavoAdult");
            spec.DefaultPose = CharacterPoseId.Standing;
            CharacterRigHierarchy rig = CharacterStyleKit.BuildRiggedHierarchy(
                root.transform, "Visual", spec,
                mats.SkinNatural, mats.HairDark, mats.ShirtOchre, mats.DenimJeans, mats.WoodDark, mats.CarRubber);

            Avatar avatar = BuildHumanAvatarInTPose(root, rig, AnimDir + "/AV_Gustavo.asset");
            CharacterPoseLibrary.ApplyPose(in rig, CharacterPoseId.Standing, spec.SeatHeight, 0f, hunched: false);
            Animator anim = root.AddComponent<Animator>();
            anim.avatar = avatar;
            anim.runtimeAnimatorController = ctrl;
            anim.applyRootMotion = false;

            CharacterStyleKit.AttachControllerAndAnchor(root, rig, spec, allowHeadLook: false);
            return BuildReflect.SavePrefab(root, PrefabsCharDir + "/PF_CHAR_Gustavo.prefab");
        }

        private static GameObject BuildMotherPrefab(MaterialFactory.MaterialLibrary mats, RuntimeAnimatorController ctrl)
        {
            GameObject root = new GameObject("PF_CHAR_Mother");
            CharacterVisualSpec spec = CharacterStyleKit.GetPreset("MotherAged");
            CharacterVisualSpec avatarSpec = spec;
            avatarSpec.DefaultPose = CharacterPoseId.Standing;

            CharacterRigHierarchy rig = CharacterStyleKit.BuildRiggedHierarchy(
                root.transform, "Visual", avatarSpec,
                mats.SkinNatural, mats.MotherHairGray, mats.MotherBlouse, mats.FabricSofa, mats.MotherCardigan, mats.WoodDark);

            SkinnedMeshRenderer faceBlend = CreateMotherFaceSmileMesh(rig.head, spec.HeightMeters / 1.80f, mats.SkinNatural);
            Avatar avatar = BuildHumanAvatarInTPose(root, rig, AnimDir + "/AV_Mother.asset");
            CharacterPoseLibrary.ApplyPose(in rig, CharacterPoseId.SeatedChair, spec.SeatHeight, 0f, hunched: true);

            Animator anim = root.AddComponent<Animator>();
            anim.avatar = avatar;
            anim.runtimeAnimatorController = ctrl;
            anim.applyRootMotion = false;

            CapsuleCollider col = root.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 0.72f, 0f);
            col.radius = 0.28f;
            col.height = 1.44f;

            Component lookAt = BuildReflect.AddComp(root, "MUUKIA.MotherLookAtController");
            BuildReflect.SetObj(lookAt, "animator", anim);
            BuildReflect.SetObj(lookAt, "torsoBone", rig.chest);
            BuildReflect.SetObj(lookAt, "headBone", rig.head);
            BuildReflect.SetObj(lookAt, "leftEyelid", rig.leftEyelid);
            BuildReflect.SetObj(lookAt, "rightEyelid", rig.rightEyelid);
            BuildReflect.SetObj(lookAt, "faceBlendRenderer", faceBlend);

            CharacterStyleKit.AttachControllerAndAnchor(root, rig, spec, "speaker.mother", "MAMÁ", allowHeadLook: false);
            BuildReflect.AddComp(root, "MUUKIA.MotherNPC");
            return BuildReflect.SavePrefab(root, PrefabsCharDir + "/PF_CHAR_Mother.prefab");
        }

        private static GameObject BuildFPArmsPrefab(MaterialFactory.MaterialLibrary mats, MeshFactory.MeshLibrary meshes, RuntimeAnimatorController ctrl)
        {
            GameObject root = new GameObject("PF_FP_Arms_Camcorder");
            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(root.transform, false);

            string pDir = "Assets/_Project/Art/Meshes/Characters";
            Mesh armUpper = BuildCylMesh($"{pDir}/MESH_FP_ArmUpper.asset", 0.048f, 0.056f, 0.14f, 12);
            Mesh forearm = BuildCylMesh($"{pDir}/MESH_FP_Forearm.asset", 0.036f, 0.044f, 0.22f, 12);
            Mesh hand = BuildBoxMesh($"{pDir}/MESH_FP_Hand.asset", 0.08f, 0.04f, 0.11f, 0.01f);
            Mesh led = BuildBoxMesh($"{pDir}/MESH_FP_Led.asset", 0.009f, 0.009f, 0.009f, 0.002f);
            Mesh lcd = BuildBoxMesh($"{pDir}/MESH_FP_Lcd.asset", 0.010f, 0.055f, 0.082f, 0.003f);

            Transform rightArm = Part("RightArmRig", visual.transform, new Vector3(0.18f, -0.16f, 0.24f), new Vector3(-22f, -12f, 8f), null, null);
            Part("RightRolledSleeve", rightArm, new Vector3(0f, 0f, -0.10f), new Vector3(90f, 0f, 0f), armUpper, mats.ShirtOchre);
            Part("RightBandagedForearm", rightArm, new Vector3(0f, 0f, 0.02f), new Vector3(90f, 0f, 0f), forearm, mats.BandageWhite);
            Part("RightHandGrip", rightArm, new Vector3(-0.01f, 0.02f, 0.25f), Vector3.zero, hand, mats.SkinNatural);

            Transform leftArm = Part("LeftArmRig", visual.transform, new Vector3(-0.06f, -0.19f, 0.22f), new Vector3(-16f, 22f, -10f), null, null);
            Part("LeftRolledSleeve", leftArm, new Vector3(0f, 0f, -0.10f), new Vector3(90f, 0f, 0f), armUpper, mats.ShirtOchre);
            Part("LeftBandagedForearm", leftArm, new Vector3(0f, 0f, 0.02f), new Vector3(90f, 0f, 0f), forearm, mats.BandageWhite);
            Part("LeftHandSupport", leftArm, new Vector3(0.02f, 0.02f, 0.24f), Vector3.zero, hand, mats.SkinNatural);

            Transform camPivot = Part("Camcorder_Hero", rightArm, new Vector3(-0.03f, 0.01f, 0.26f), new Vector3(6f, 4f, 0f), null, null);
            GameObject lod0Obj = Part("HeroBody_LOD0", camPivot, Vector3.zero, Vector3.zero, meshes.HeroCamcorderLod0, mats.CamcorderBody).gameObject;
            GameObject lod1Obj = Part("HeroBody_LOD1", camPivot, Vector3.zero, Vector3.zero, meshes.HeroCamcorderLod1, mats.CamcorderBody).gameObject;
            Part("FlipLCD", camPivot, new Vector3(-0.076f, 0.058f, 0.015f), new Vector3(0f, -24f, 0f), lcd, mats.CRTGlass);
            Part("RecLED", camPivot, new Vector3(0.032f, 0.095f, 0.045f), Vector3.zero, led, mats.EmissiveRedLED);

            LODGroup lg = camPivot.gameObject.AddComponent<LODGroup>();
            lg.SetLODs(new[]
            {
                new LOD(0.35f, new[] { lod0Obj.GetComponent<Renderer>() }),
                new LOD(0.02f, new[] { lod1Obj.GetComponent<Renderer>() })
            });

            Animator anim = root.AddComponent<Animator>();
            anim.runtimeAnimatorController = ctrl;
            return BuildReflect.SavePrefab(root, PrefabsCharDir + "/PF_FP_Arms_Camcorder.prefab");
        }

        private static SkinnedMeshRenderer CreateMotherFaceSmileMesh(Transform headBone, float scale, Material skinMat)
        {
            GameObject faceGo = new GameObject("MotherFace_Blend");
            faceGo.transform.SetParent(headBone, false);

            var mesh = new Mesh { name = "MESH_Mother_FaceSmile" };
            Vector3[] verts =
            {
                new Vector3(-0.042f, 0.042f, 0.092f) * scale,
                new Vector3( 0.000f, 0.040f, 0.096f) * scale,
                new Vector3( 0.042f, 0.042f, 0.092f) * scale,
                new Vector3(-0.048f, 0.068f, 0.089f) * scale,
                new Vector3( 0.000f, 0.072f, 0.098f) * scale,
                new Vector3( 0.048f, 0.068f, 0.089f) * scale
            };
            int[] tris = { 0, 3, 1, 1, 3, 4, 1, 4, 2, 2, 4, 5 };
            BoneWeight[] weights = new BoneWeight[verts.Length];
            for (int i = 0; i < weights.Length; i++) weights[i] = new BoneWeight { boneIndex0 = 0, weight0 = 1f };

            mesh.vertices = verts; mesh.triangles = tris; mesh.boneWeights = weights;
            mesh.bindposes = new[] { Matrix4x4.identity };
            mesh.RecalculateNormals(); mesh.RecalculateBounds();

            Vector3[] deltaV = new Vector3[verts.Length];
            deltaV[0] = new Vector3(-0.006f, 0.011f, -0.002f) * scale;
            deltaV[1] = new Vector3( 0.000f, 0.002f,  0.001f) * scale;
            deltaV[2] = new Vector3( 0.006f, 0.011f, -0.002f) * scale;
            deltaV[3] = new Vector3(-0.003f, 0.007f,  0.004f) * scale;
            deltaV[5] = new Vector3( 0.003f, 0.007f,  0.004f) * scale;
            mesh.AddBlendShapeFrame("Smile", 100f, deltaV, null, null);

            string faceMeshPath = AnimDir + "/MESH_Mother_FaceSmile.asset";
            if (File.Exists(faceMeshPath)) AssetDatabase.DeleteAsset(faceMeshPath);
            AssetDatabase.CreateAsset(mesh, faceMeshPath);

            var smr = faceGo.AddComponent<SkinnedMeshRenderer>();
            smr.sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(faceMeshPath);
            smr.sharedMaterial = skinMat;
            smr.bones = new[] { headBone };
            smr.rootBone = headBone;
            return smr;
        }

        private static AnimatorController BuildGustavoController()
        {
            var ctrl = CreateController(AnimDir + "/AC_Gustavo.controller");
            ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
            ctrl.AddParameter("IsCrouching", AnimatorControllerParameterType.Bool);

            var idle = ClipHum(AnimDir + "/CLIP_Gustavo_Idle.anim", true, 2.8f, (c, l) =>
            {
                MuscleWave(c, "Spine Front-Back", l, -0.02f, 0.02f);
                MuscleConst(c, "Left Arm Down-Up", -0.68f);
                MuscleConst(c, "Right Arm Down-Up", -0.68f);
                MuscleConst(c, "RootT.y", 0.95f);
            });
            var walk = ClipHum(AnimDir + "/CLIP_Gustavo_Walk.anim", true, 1.0f, (c, l) =>
            {
                MuscleConst(c, "RootT.y", 0.94f);
                MuscleWave(c, "Left Upper Leg Front-Back", l, -0.35f, 0.35f);
                MuscleWave(c, "Right Upper Leg Front-Back", l, 0.35f, -0.35f);
                MuscleWave(c, "Left Arm Front-Back", l, 0.22f, -0.22f);
                MuscleWave(c, "Right Arm Front-Back", l, -0.22f, 0.22f);
            });
            var run = ClipHum(AnimDir + "/CLIP_Gustavo_Run.anim", true, 0.65f, (c, l) =>
            {
                MuscleConst(c, "RootT.y", 0.90f);
                MuscleConst(c, "Spine Front-Back", -0.14f);
                MuscleWave(c, "Left Upper Leg Front-Back", l, -0.62f, 0.62f);
                MuscleWave(c, "Right Upper Leg Front-Back", l, 0.62f, -0.62f);
            });
            var crouch = ClipHum(AnimDir + "/CLIP_Gustavo_CrouchIdle.anim", true, 2.2f, (c, l) =>
            {
                MuscleConst(c, "RootT.y", 0.60f);
                MuscleConst(c, "Spine Front-Back", -0.22f);
                MuscleConst(c, "Left Upper Leg Front-Back", 0.65f);
                MuscleConst(c, "Right Upper Leg Front-Back", 0.65f);
            });

            var sm = ctrl.layers[0].stateMachine;
            var sIdle = sm.AddState("Idle_Standing"); sIdle.motion = idle;
            var sWalk = sm.AddState("Walk"); sWalk.motion = walk;
            var sRun = sm.AddState("Run"); sRun.motion = run;
            var sCrouch = sm.AddState("Crouch_Idle"); sCrouch.motion = crouch;
            sm.defaultState = sIdle;

            BoolTrans(sIdle, sCrouch, "IsCrouching", true, 0.14f);
            BoolTrans(sCrouch, sIdle, "IsCrouching", false, 0.14f);
            FloatTrans(sIdle, sWalk, AnimatorConditionMode.Greater, 0.25f, "Speed", 0.12f);
            FloatTrans(sWalk, sIdle, AnimatorConditionMode.Less, 0.20f, "Speed", 0.15f);
            FloatTrans(sWalk, sRun, AnimatorConditionMode.Greater, 2.4f, "Speed", 0.12f);
            FloatTrans(sRun, sWalk, AnimatorConditionMode.Less, 2.2f, "Speed", 0.15f);
            BoolTrans(sWalk, sCrouch, "IsCrouching", true, 0.14f);
            BoolTrans(sRun, sCrouch, "IsCrouching", true, 0.14f);
            EditorUtility.SetDirty(ctrl);
            return ctrl;
        }

        private static AnimatorController BuildMotherController()
        {
            var ctrl = CreateController(AnimDir + "/AC_Mother.controller");
            ctrl.AddParameter("IsSeated", AnimatorControllerParameterType.Bool);
            ctrl.AddParameter("IsWalking", AnimatorControllerParameterType.Bool);
            ctrl.AddParameter("LookDown", AnimatorControllerParameterType.Bool);
            ctrl.AddParameter("Smile", AnimatorControllerParameterType.Trigger);

            // Pose sentada erguida: muslos sobre silla 0.45m, pies tocando piso y antebrazos sobre regazo/mesa
            var seated = ClipHum(AnimDir + "/CLIP_Mother_SeatedTired.anim", true, 3.6f, (c, l) =>
            {
                MuscleConst(c, "RootT.y", 0.56f);
                MuscleConst(c, "Left Upper Leg Front-Back", 0.80f);
                MuscleConst(c, "Right Upper Leg Front-Back", 0.80f);
                MuscleConst(c, "Left Lower Leg Stretch", -0.80f);
                MuscleConst(c, "Right Lower Leg Stretch", -0.80f);
                MuscleWave(c, "Spine Front-Back", l, -0.07f, -0.03f);
                MuscleWave(c, "Chest Front-Back", l, -0.04f, 0.00f);
                MuscleConst(c, "Left Arm Down-Up", -0.68f);
                MuscleConst(c, "Right Arm Down-Up", -0.68f);
                MuscleConst(c, "Left Arm Front-Back", 0.26f);
                MuscleConst(c, "Right Arm Front-Back", 0.26f);
                MuscleWave(c, "Left Forearm Stretch", l, -0.64f, -0.58f);
                MuscleWave(c, "Right Forearm Stretch", l, -0.62f, -0.56f);
            });
            var lookDown = ClipHum(AnimDir + "/CLIP_Mother_SeatedLookDown.anim", true, 3.0f, (c, l) =>
            {
                MuscleConst(c, "RootT.y", 0.56f);
                MuscleConst(c, "Left Upper Leg Front-Back", 0.80f);
                MuscleConst(c, "Right Upper Leg Front-Back", 0.80f);
                MuscleConst(c, "Left Lower Leg Stretch", -0.80f);
                MuscleConst(c, "Right Lower Leg Stretch", -0.80f);
                MuscleWave(c, "Spine Front-Back", l, -0.12f, -0.08f);
                MuscleConst(c, "Left Arm Down-Up", -0.68f);
                MuscleConst(c, "Right Arm Down-Up", -0.68f);
                MuscleConst(c, "Left Arm Front-Back", 0.24f);
                MuscleConst(c, "Right Arm Front-Back", 0.24f);
                MuscleConst(c, "Left Forearm Stretch", -0.66f);
                MuscleConst(c, "Right Forearm Stretch", -0.66f);
                MuscleConst(c, "Head Nod Down-Up", -0.45f);
            });
            var standing = ClipHum(AnimDir + "/CLIP_Mother_IdleStanding.anim", true, 3.0f, (c, l) =>
            {
                MuscleConst(c, "RootT.y", 0.84f);
                MuscleConst(c, "Left Arm Down-Up", -0.72f);
                MuscleConst(c, "Right Arm Down-Up", -0.72f);
                MuscleWave(c, "Chest Front-Back", l, -0.02f, 0.02f);
            });
            var walk = ClipHum(AnimDir + "/CLIP_Mother_WalkSlow.anim", true, 1.35f, (c, l) =>
            {
                MuscleConst(c, "RootT.y", 0.84f);
                MuscleConst(c, "Left Arm Down-Up", -0.72f);
                MuscleConst(c, "Right Arm Down-Up", -0.72f);
                MuscleWave(c, "Left Upper Leg Front-Back", l, -0.25f, 0.25f);
                MuscleWave(c, "Right Upper Leg Front-Back", l, 0.25f, -0.25f);
            });

            var sm = ctrl.layers[0].stateMachine;
            var sSeated = sm.AddState("Idle_Seated_Tired"); sSeated.motion = seated;
            var sLookDown = sm.AddState("Seated_LookDown"); sLookDown.motion = lookDown;
            var sStanding = sm.AddState("Idle_Standing"); sStanding.motion = standing;
            var sWalk = sm.AddState("Walk_Slow"); sWalk.motion = walk;
            sm.defaultState = sSeated;

            BoolTrans(sSeated, sLookDown, "LookDown", true, 0.35f);
            BoolTrans(sLookDown, sSeated, "LookDown", false, 0.35f);
            BoolTrans(sSeated, sStanding, "IsSeated", false, 0.28f);
            BoolTrans(sLookDown, sStanding, "IsSeated", false, 0.28f);
            BoolTrans(sStanding, sSeated, "IsSeated", true, 0.32f);
            BoolTrans(sSeated, sWalk, "IsWalking", true, 0.22f);
            BoolTrans(sLookDown, sWalk, "IsWalking", true, 0.22f);
            BoolTrans(sStanding, sWalk, "IsWalking", true, 0.20f);
            var walkToSeat = sWalk.AddTransition(sSeated); walkToSeat.hasExitTime = false; walkToSeat.duration = 0.25f;
            walkToSeat.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsWalking");
            walkToSeat.AddCondition(AnimatorConditionMode.If, 0f, "IsSeated");
            var walkToStand = sWalk.AddTransition(sStanding); walkToStand.hasExitTime = false; walkToStand.duration = 0.22f;
            walkToStand.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsWalking");
            walkToStand.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsSeated");
            EditorUtility.SetDirty(ctrl);
            return ctrl;
        }

        private static AnimatorController BuildFPArmsController()
        {
            var ctrl = CreateController(AnimDir + "/AC_FP_Arms.controller");
            ctrl.AddParameter("EquipCamera", AnimatorControllerParameterType.Bool);
            var stowed = ClipGen(AnimDir + "/CLIP_FP_Stowed.anim", true, c =>
            {
                TransConst(c, "", "m_LocalPosition.y", -0.35f);
                TransConst(c, "", "m_LocalPosition.z", 0.12f);
            });
            var equipped = ClipGen(AnimDir + "/CLIP_FP_Equipped.anim", true, c =>
            {
                TransConst(c, "", "m_LocalPosition.z", 0.24f);
                c.SetCurve("", typeof(Transform), "m_LocalPosition.y",
                    new AnimationCurve(new Keyframe(0f, -0.14f), new Keyframe(1.3f, -0.134f), new Keyframe(2.6f, -0.14f)));
            });
            var sm = ctrl.layers[0].stateMachine;
            var sStow = sm.AddState("Stowed"); sStow.motion = stowed;
            var sEq = sm.AddState("Equipped"); sEq.motion = equipped;
            sm.defaultState = sStow;
            BoolTrans(sStow, sEq, "EquipCamera", true, 0.16f);
            BoolTrans(sEq, sStow, "EquipCamera", false, 0.16f);
            EditorUtility.SetDirty(ctrl);
            return ctrl;
        }

        private static Avatar BuildHumanAvatarInTPose(GameObject root, CharacterRigHierarchy rig, string path)
        {
            if (rig.leftShoulder != null) rig.leftShoulder.localRotation = Quaternion.Euler(0f, 0f, -90f);
            if (rig.rightShoulder != null) rig.rightShoulder.localRotation = Quaternion.Euler(0f, 0f, 90f);

            var skel = new List<SkeletonBone>();
            CollectBones(root.transform, skel);
            var map = new (string human, string bone)[]
            {
                ("Hips", "Hips"), ("Spine", "Spine"), ("Chest", "Chest"), ("Neck", "Neck"), ("Head", "Head"),
                ("LeftUpperLeg", "Hip_L"), ("LeftLowerLeg", "Knee_L"), ("LeftFoot", "Ankle_L"),
                ("RightUpperLeg", "Hip_R"), ("RightLowerLeg", "Knee_R"), ("RightFoot", "Ankle_R"),
                ("LeftUpperArm", "Shoulder_L"), ("LeftLowerArm", "Elbow_L"), ("LeftHand", "Wrist_L"),
                ("RightUpperArm", "Shoulder_R"), ("RightLowerArm", "Elbow_R"), ("RightHand", "Wrist_R")
            };
            var human = new HumanBone[map.Length];
            for (int i = 0; i < map.Length; i++)
                human[i] = new HumanBone { humanName = map[i].human, boneName = map[i].bone, limit = new HumanLimit { useDefaultValues = true } };

            var desc = new HumanDescription { skeleton = skel.ToArray(), human = human, upperArmTwist = 0.5f, lowerArmTwist = 0.5f, upperLegTwist = 0.5f, lowerLegTwist = 0.5f, armStretch = 0.05f, legStretch = 0.05f };
            Avatar av = AvatarBuilder.BuildHumanAvatar(root, desc);
            av.name = Path.GetFileNameWithoutExtension(path);
            if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(av, path);

            if (rig.leftShoulder != null) rig.leftShoulder.localRotation = Quaternion.identity;
            if (rig.rightShoulder != null) rig.rightShoulder.localRotation = Quaternion.identity;
            return AssetDatabase.LoadAssetAtPath<Avatar>(path);
        }

        private static void CollectBones(Transform t, List<SkeletonBone> list)
        {
            list.Add(new SkeletonBone { name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale });
            for (int i = 0; i < t.childCount; i++) CollectBones(t.GetChild(i), list);
        }

        private static Mesh BuildBoxMesh(string assetPath, float w, float h, float d, float bevel)
        {
            var b = new MeshBuilderUtil(); b.AddBevelBox(new Vector3(0f, h * 0.5f, 0f), new Vector3(w, h, d), bevel, 1f, 0f, 2);
            return MeshBuilderUtil.PersistMeshAsset(assetPath, b.ToMesh(false));
        }

        private static Mesh BuildCylMesh(string assetPath, float rb, float rt, float h, int seg)
        {
            var b = new MeshBuilderUtil(); b.AddLathe(new[] { new Vector2(0f, 0f), new Vector2(rb, 0.002f), new Vector2(rt, h - 0.002f), new Vector2(0f, h) }, Vector3.zero, Quaternion.identity, seg, 0f);
            return MeshBuilderUtil.PersistMeshAsset(assetPath, b.ToMesh(false));
        }

        private static AnimatorController CreateController(string path) { if (File.Exists(path)) AssetDatabase.DeleteAsset(path); return AnimatorController.CreateAnimatorControllerAtPath(path); }
        private static AnimationClip ClipHum(string path, bool loop, float len, Action<AnimationClip, float> b) { var clip = new AnimationClip { name = Path.GetFileNameWithoutExtension(path), frameRate = 30f }; b?.Invoke(clip, len); ConfigClip(clip, loop); if (File.Exists(path)) AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(clip, path); return clip; }
        private static AnimationClip ClipGen(string path, bool loop, Action<AnimationClip> b) { var clip = new AnimationClip { name = Path.GetFileNameWithoutExtension(path), frameRate = 30f }; b?.Invoke(clip); ConfigClip(clip, loop); if (File.Exists(path)) AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(clip, path); return clip; }
        private static void ConfigClip(AnimationClip clip, bool loop) { var s = AnimationUtility.GetAnimationClipSettings(clip); s.loopTime = loop; s.keepOriginalPositionY = true; s.keepOriginalOrientation = true; AnimationUtility.SetAnimationClipSettings(clip, s); }
        private static void MuscleConst(AnimationClip clip, string name, float val) => AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Animator), name), new AnimationCurve(new Keyframe(0f, val), new Keyframe(1f, val)));
        private static void MuscleWave(AnimationClip clip, string name, float len, float a, float b) => AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Animator), name), new AnimationCurve(new Keyframe(0f, a), new Keyframe(len * 0.5f, b), new Keyframe(len, a)));
        private static void TransConst(AnimationClip clip, string rel, string prop, float val) => AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(rel, typeof(Transform), prop), new AnimationCurve(new Keyframe(0f, val), new Keyframe(1f, val)));
        private static void BoolTrans(AnimatorState f, AnimatorState t, string p, bool exp, float dur) { var tr = f.AddTransition(t); tr.hasExitTime = false; tr.duration = dur; tr.AddCondition(exp ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0f, p); }
        private static void FloatTrans(AnimatorState f, AnimatorState t, AnimatorConditionMode mode, float val, string p, float dur) { var tr = f.AddTransition(t); tr.hasExitTime = false; tr.duration = dur; tr.AddCondition(mode, val, p); }
        private static Transform Part(string name, Transform p, Vector3 pos, Vector3 rot, Mesh m, Material mat) { var go = new GameObject(name); go.transform.SetParent(p, false); go.transform.localPosition = pos; go.transform.localEulerAngles = rot; if (m != null) { go.AddComponent<MeshFilter>().sharedMesh = m; go.AddComponent<MeshRenderer>().sharedMaterial = mat; } return go.transform; }

        private static void WriteAnimationParamsDoc()
        {
            var sb = new StringBuilder();
            sb.AppendLine("# MUUKIA — Especificación de Parámetros de Animator (`Animator.StringToHash`)\n\n| Controller | Parámetro | Tipo | Script | Notas |\n| :--- | :--- | :--- | :--- | :--- |");
            sb.AppendLine("| `AC_Gustavo` | `Speed`, `IsCrouching` | `Float`, `Bool` | `FootstepAudioController` | Walk `1.6 m/s`, Run `3.0 m/s`, Crouch `1.10 m`. |");
            sb.AppendLine("| `AC_Mother` | `IsSeated`, `IsWalking`, `LookDown`, `Smile` | `Bool`, `Bool`, `Bool`, `Trigger` | `MotherLookAtController` / `MotherNPC` | BlendShape `Smile` index `0` en `MotherFace_Blend`. |");
            sb.AppendLine("| `AC_FP_Arms` | `EquipCamera` | `Bool` | `VideoCameraRig` | Levanta/baja videocámara (`C`, transición `0.45 s`). |");
            File.WriteAllText(DocsPath, sb.ToString());
        }
    }
}
#endif
