#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Fábrica visual compartida para TODO MUUKIA (Prólogo, CH01 y Montaje).
    /// Geometría esculpida estilizada con uniones articulares esféricas (0 huecos al doblar),
    /// rostro con puente nasal/ojos/cejas/cabello en capas, pliegues de tela y suciedad por vertex color.
    /// </summary>
    public static class CharacterStyleKit
    {
        public const string MeshRootDir = "Assets/_Project/Art/Meshes/Characters/StyleKit";
        public const string MatRootDir = "Assets/_Project/Art/Materials/Characters/StyleKit";

        public static CharacterVisualSpec GetPreset(string presetKey) => CharacterPresets.Get(presetKey);

        public static CharacterRigHierarchy BuildRiggedHierarchy(
            Transform parent,
            string visualContainerName,
            CharacterVisualSpec spec,
            Material skinOverride = null,
            Material hairOverride = null,
            Material topOverride = null,
            Material bottomOverride = null,
            Material layerOverride = null,
            Material shoeOverride = null)
        {
            BuildReflect.EnsureDir(MeshRootDir);
            BuildReflect.EnsureDir(MatRootDir);

            Material mSkin = skinOverride ?? SolidMat($"{spec.Id}_Skin", spec.SkinColor, 0.14f);
            Material mHair = hairOverride ?? SolidMat($"{spec.Id}_Hair", spec.HairColor, 0.10f);
            Material mTop = topOverride ?? SolidMat($"{spec.Id}_Top", spec.TopColor, 0.08f);
            Material mBottom = bottomOverride ?? SolidMat($"{spec.Id}_Bottom", spec.BottomColor, 0.07f);
            Material mLayer = layerOverride ?? SolidMat($"{spec.Id}_Layer", spec.LayerColor, 0.08f);
            Material mShoe = shoeOverride ?? SolidMat($"{spec.Id}_Shoe", spec.ShoeColor, 0.15f);
            Material mEyeIris = SolidMat("Shared_EyeIris", new Color(0.08f, 0.07f, 0.07f), 0.25f);
            Material mWrap = SolidMat("Shared_ForearmWrap", new Color(0.76f, 0.73f, 0.67f), 0.06f);

            float H = Mathf.Max(1.0f, spec.HeightMeters);
            float s = H / 1.80f;
            float w = s * spec.WidthScale;
            float d = s * spec.DepthScale;

            float footH = 0.045f * H;
            float shinLen = 0.240f * H;
            float thighLen = 0.245f * H;
            float hipBaseY = thighLen + shinLen + footH; // 0.530 * H
            float spineLen = 0.135f * H;
            float chestLen = 0.155f * H;
            float neckLen = 0.045f * H;
            float headLen = 0.135f * H;
            float upArmLen = 0.150f * H;
            float foreArmLen = 0.140f * H;

            Transform visual = new GameObject(string.IsNullOrEmpty(visualContainerName) ? "Visual" : visualContainerName).transform;
            visual.SetParent(parent, false);
            visual.gameObject.isStatic = false;

            Transform hips = Joint("Hips", visual, new Vector3(0f, hipBaseY, 0f));
            Transform spine = Joint("Spine", hips, new Vector3(0f, 0.045f * H, 0f));
            Transform chest = Joint("Chest", spine, new Vector3(0f, spineLen * 0.72f, 0f));
            Transform neck = Joint("Neck", chest, new Vector3(0f, chestLen, 0f));
            Transform head = Joint("Head", neck, new Vector3(0f, neckLen, 0f));

            Transform lHip = Joint("Hip_L", hips, new Vector3(-0.084f * w, 0f, 0f));
            Transform lKnee = Joint("Knee_L", lHip, new Vector3(0f, -thighLen, 0f));
            Transform lAnkle = Joint("Ankle_L", lKnee, new Vector3(0f, -shinLen, 0f));
            Transform rHip = Joint("Hip_R", hips, new Vector3(0.084f * w, 0f, 0f));
            Transform rKnee = Joint("Knee_R", rHip, new Vector3(0f, -thighLen, 0f));
            Transform rAnkle = Joint("Ankle_R", rKnee, new Vector3(0f, -shinLen, 0f));

            float shX = 0.178f * w;
            float shY = chestLen * 0.84f;
            Transform lSh = Joint("Shoulder_L", chest, new Vector3(-shX, shY, 0f));
            Transform lElb = Joint("Elbow_L", lSh, new Vector3(0f, -upArmLen, 0f));
            Transform lWri = Joint("Wrist_L", lElb, new Vector3(0f, -foreArmLen, 0f));
            Transform rSh = Joint("Shoulder_R", chest, new Vector3(shX, shY, 0f));
            Transform rElb = Joint("Elbow_R", rSh, new Vector3(0f, -upArmLen, 0f));
            Transform rWri = Joint("Wrist_R", rElb, new Vector3(0f, -foreArmLen, 0f));
            Transform propAnchor = Joint("HoldingPropAnchor", chest, new Vector3(0f, 0.06f * H, 0.19f * d));

            string pfx = $"MESH_CK2_{spec.Id}";
            Mesh pelvisM = BoxPivot($"{pfx}_Pelvis", new Vector3(0.28f * w, 0.13f * H, 0.185f * d), 0.032f, new Vector3(0f, 0.025f * H, 0f), 0.25f);
            Mesh spineM = LatheTorso($"{pfx}_Waist", 0.140f * w, 0.128f * w, 0.138f * w, spineLen * 1.15f, d / Mathf.Max(0.01f, w));
            Mesh chestM = LatheTorso($"{pfx}_Chest", 0.145f * w, 0.172f * w, 0.138f * w, chestLen * 1.08f, d / Mathf.Max(0.01f, w));
            Mesh neckM = LimbPivot($"{pfx}_Neck", 0.044f * w, 0.050f * w, neckLen * 1.35f, goDown: false, dirt: 0.05f);
            Mesh headM = SculptHeadMesh($"{pfx}_Head", w, d, headLen);

            Mesh thighM = LimbPivot($"{pfx}_Thigh", 0.072f * w, 0.056f * w, thighLen * 1.04f, goDown: true, dirt: 0.18f);
            Mesh shinM = LimbPivot($"{pfx}_Shin", 0.056f * w, 0.043f * w, shinLen * 1.04f, goDown: true, dirt: 0.34f);
            Mesh shoeM = SculptShoeMesh($"{pfx}_Shoe", w, d, footH);

            Mesh upArmM = LimbPivot($"{pfx}_UpArm", 0.048f * w, 0.041f * w, upArmLen * 1.04f, goDown: true, dirt: 0.10f);
            Mesh foreM = LimbPivot($"{pfx}_ForeArm", 0.040f * w, 0.033f * w, foreArmLen * 1.04f, goDown: true, dirt: 0.16f);
            Mesh jointCapM = SphereCap($"{pfx}_JointCap", 0.048f * w);
            Mesh kneeCapM = SphereCap($"{pfx}_KneeCap", 0.055f * w);

            SpawnPart("PelvisMesh", hips, pelvisM, mBottom);
            SpawnPart("SpineMesh", spine, spineM, mTop);
            SpawnPart("ChestMesh", chest, chestM, mTop);
            SpawnPart("NeckMesh", neck, neckM, mSkin);
            SpawnPart("HeadMesh", head, headM, mSkin);

            AddGarmentLayers(spec, H, w, d, chestLen, hips, spine, chest, mLayer, mBottom, mTop);
            AddFacialAndHairDetails(spec, H, w, d, headLen, head, mSkin, mHair, mLayer, mEyeIris, out Transform lidL, out Transform lidR);

            // Piernas con rótula articular en rodilla para 0 huecos al sentarse
            SpawnPart("Thigh_L", lHip, thighM, mBottom);
            SpawnPart("KneeCap_L", lKnee, kneeCapM, mBottom);
            SpawnPart("Shin_L", lKnee, shinM, mBottom);
            SpawnPart("Shoe_L", lAnkle, shoeM, mShoe);
            SpawnPart("Thigh_R", rHip, thighM, mBottom);
            SpawnPart("KneeCap_R", rKnee, kneeCapM, mBottom);
            SpawnPart("Shin_R", rKnee, shinM, mBottom);
            SpawnPart("Shoe_R", rAnkle, shoeM, mShoe);

            // Brazos con esfera deltoidea y codo + mano articulada (solo venda/manga en antebrazo derecho si Gustavo adulto)
            SpawnPart("ShoulderCap_L", lSh, jointCapM, mTop);
            SpawnPart("UpperArm_L", lSh, upArmM, mTop);
            SpawnPart("ElbowCap_L", lElb, jointCapM, mSkin, Vector3.zero, Vector3.zero, Vector3.one * 0.85f);
            SpawnPart("Forearm_L", lElb, foreM, mSkin);
            BuildStylizedHand(lWri, "Hand_L", isLeft: true, w, d, H, mSkin);

            SpawnPart("ShoulderCap_R", rSh, jointCapM, mTop);
            SpawnPart("UpperArm_R", rSh, upArmM, mTop);
            SpawnPart("ElbowCap_R", rElb, jointCapM, spec.RolledRightSleeve ? mWrap : mSkin, Vector3.zero, Vector3.zero, Vector3.one * 0.85f);
            SpawnPart("Forearm_R", rElb, foreM, spec.RolledRightSleeve ? mWrap : mSkin);
            BuildStylizedHand(rWri, "Hand_R", isLeft: false, w, d, H, mSkin);

            var hierarchy = new CharacterRigHierarchy
            {
                root = parent, visual = visual, hips = hips, spine = spine, chest = chest, neck = neck, head = head,
                leftShoulder = lSh, leftElbow = lElb, leftWrist = lWri,
                rightShoulder = rSh, rightElbow = rElb, rightWrist = rWri,
                leftHip = lHip, leftKnee = lKnee, leftAnkle = lAnkle,
                rightHip = rHip, rightKnee = rKnee, rightAnkle = rAnkle,
                leftEyelid = lidL, rightEyelid = lidR, holdingPropAnchor = propAnchor,
                heightMeters = H, hipStandingY = hipBaseY,
                thighLength = thighLen, shinLength = shinLen, footHeight = footH
            };
            CharacterPoseLibrary.ApplyPose(in hierarchy, spec.DefaultPose, spec.SeatHeight, 0f, spec.Hunched);
            return hierarchy;
        }

        private static void AddGarmentLayers(
            CharacterVisualSpec spec, float H, float w, float d, float chestLen,
            Transform hips, Transform spine, Transform chest, Material mLayer, Material mBottom, Material mTop)
        {
            string pfx = $"MESH_CK2_{spec.Id}";
            Mesh lapelM = BoxPivot($"{pfx}_FoldCollar", new Vector3(0.22f * w, 0.045f * H, 0.195f * d), 0.012f, new Vector3(0f, chestLen * 0.94f, 0.008f * d), 0.08f);
            SpawnPart("CollarFold", chest, lapelM, mLayer);

            if (spec.GarmentLayer == CharacterGarmentLayer.CardiganFold || spec.GarmentLayer == CharacterGarmentLayer.ClinicCoat || spec.GarmentLayer == CharacterGarmentLayer.JacketCollar)
            {
                float panelH = spec.GarmentLayer == CharacterGarmentLayer.ClinicCoat ? 0.28f * H : 0.19f * H;
                Mesh flapM = BoxPivot($"{pfx}_FoldPanel", new Vector3(0.11f * w, panelH, 0.21f * d), 0.015f, Vector3.zero, 0.22f);
                SpawnPart("GarmentFold_L", chest, flapM, mLayer, new Vector3(-0.095f * w, chestLen * 0.24f, 0.004f * d));
                SpawnPart("GarmentFold_R", chest, flapM, mLayer, new Vector3(0.095f * w, chestLen * 0.24f, 0.004f * d));
            }
            if (spec.GarmentLayer == CharacterGarmentLayer.SkirtHem)
            {
                // Falda acampanada: cintura arriba (0) más estrecha y ruedo amplio abajo (-0.23*H)
                string path = $"{MeshRootDir}/{pfx}_SkirtHem.asset";
                var b = new MeshBuilderUtil();
                float skirtLen = 0.23f * H;
                b.AddLathe(new[] {
                    new Vector2(0f, -skirtLen), new Vector2(0.210f * w, -skirtLen),
                    new Vector2(0.185f * w, -skirtLen * 0.5f), new Vector2(0.150f * w, 0.02f * H), new Vector2(0f, 0.02f * H)
                }, Vector3.zero, Quaternion.identity, 12, 0.28f);
                Mesh skirtM = MeshBuilderUtil.PersistMeshAsset(path, b.ToMesh(false));
                SpawnPart("SkirtHem", hips, skirtM, mBottom, new Vector3(0f, 0.03f * H, 0f));
            }
            if (spec.GarmentLayer == CharacterGarmentLayer.SafetyVest)
            {
                Mesh vestM = BoxPivot($"{pfx}_SafetyVest", new Vector3(0.355f * w, chestLen * 0.90f, 0.220f * d), 0.02f, new Vector3(0f, chestLen * 0.48f, 0f), 0.12f);
                SpawnPart("SafetyVest", chest, vestM, mLayer);
            }
        }

        private static void AddFacialAndHairDetails(
            CharacterVisualSpec spec, float H, float w, float d, float headLen, Transform head,
            Material mSkin, Material mHair, Material mCap, Material mIris, out Transform lidL, out Transform lidR)
        {
            string pfx = $"MESH_CK2_{spec.Id}";
            lidL = null; lidR = null;

            // Puente nasal, orejas, iris oscuro y párpados discretos integrados
            Mesh noseM = BoxPivot($"{pfx}_Nose", new Vector3(0.022f * w, 0.036f * H, 0.026f * d), 0.006f, Vector3.zero, 0f);
            Mesh earM = BoxPivot($"{pfx}_Ear", new Vector3(0.018f * w, 0.040f * H, 0.028f * d), 0.006f, Vector3.zero, 0f);
            SpawnPart("NoseBridge", head, noseM, mSkin, new Vector3(0f, headLen * 0.46f, 0.088f * d), new Vector3(-12f, 0f, 0f));
            SpawnPart("Ear_L", head, earM, mSkin, new Vector3(-0.078f * w, headLen * 0.50f, 0f));
            SpawnPart("Ear_R", head, earM, mSkin, new Vector3(0.078f * w, headLen * 0.50f, 0f));

            if (spec.IncludeEyelids)
            {
                Mesh irisM = BoxPivot("MESH_CK2_Iris", new Vector3(0.014f * w, 0.014f * H, 0.006f * d), 0.002f, Vector3.zero, 0f);
                Mesh lidM = BoxPivot("MESH_CK2_Eyelid", new Vector3(0.020f * w, 0.016f * H, 0.008f * d), 0.002f, Vector3.zero, 0f);
                Mesh browM = BoxPivot("MESH_CK2_Brow", new Vector3(0.028f * w, 0.008f * H, 0.010f * d), 0.002f, Vector3.zero, 0f);
                float eyeY = headLen * 0.54f;
                float eyeZ = 0.080f * d;
                SpawnPart("Eye_L", head, irisM, mIris, new Vector3(-0.030f * w, eyeY, eyeZ));
                SpawnPart("Eye_R", head, irisM, mIris, new Vector3(0.030f * w, eyeY, eyeZ));
                lidL = SpawnPart("Eyelid_L", head, lidM, mSkin, new Vector3(-0.030f * w, eyeY + 0.005f * H, eyeZ + 0.002f));
                lidR = SpawnPart("Eyelid_R", head, lidM, mSkin, new Vector3(0.030f * w, eyeY + 0.005f * H, eyeZ + 0.002f));
                SpawnPart("Brow_L", head, browM, mHair, new Vector3(-0.030f * w, eyeY + 0.020f * H, eyeZ + 0.004f), new Vector3(0f, 0f, 5f));
                SpawnPart("Brow_R", head, browM, mHair, new Vector3(0.030f * w, eyeY + 0.020f * H, eyeZ + 0.004f), new Vector3(0f, 0f, -5f));
            }

            // Cabello esculpido con flequillo lateral + coronilla + nuca
            Mesh capBaseM = BoxPivot($"{pfx}_HairCap", new Vector3(0.166f * w, headLen * 0.44f, 0.184f * d), 0.036f, new Vector3(0f, headLen * 0.84f, -0.008f * d), 0.04f);
            Mesh backHairM = BoxPivot($"{pfx}_HairBack", new Vector3(0.158f * w, headLen * 0.58f, 0.054f * d), 0.020f, new Vector3(0f, headLen * 0.56f, -0.074f * d), 0.06f);
            Mesh bangM = BoxPivot($"{pfx}_HairBang", new Vector3(0.136f * w, headLen * 0.18f, 0.034f * d), 0.010f, new Vector3(0f, headLen * 0.78f, 0.070f * d), 0.04f);
            SpawnPart("HairCrown", head, capBaseM, mHair);
            SpawnPart("HairBack", head, backHairM, mHair);
            SpawnPart("HairBang", head, bangM, mHair, Vector3.zero, new Vector3(10f, 0f, spec.HairStyle == CharacterHairStyle.Parted ? -6f : 0f));

            if (spec.HairStyle == CharacterHairStyle.Bun || spec.HairStyle == CharacterHairStyle.Ponytail)
            {
                Mesh bunM = BoxPivot($"{pfx}_HairBun", new Vector3(0.072f * w, 0.072f * H, 0.068f * d), 0.026f, Vector3.zero, 0.05f);
                Vector3 bunPos = spec.HairStyle == CharacterHairStyle.Ponytail
                    ? new Vector3(0f, headLen * 0.52f, -0.108f * d)
                    : new Vector3(0f, headLen * 0.72f, -0.105f * d);
                SpawnPart("HairAccent_Bun", head, bunM, mHair, bunPos);
            }
            else if (spec.HairStyle == CharacterHairStyle.Cap)
            {
                Mesh domeM = BoxPivot($"{pfx}_CapCrown", new Vector3(0.174f * w, 0.050f * H, 0.192f * d), 0.026f, new Vector3(0f, headLen * 0.90f, 0.004f * d), 0.10f);
                Mesh visorM = BoxPivot($"{pfx}_CapVisor", new Vector3(0.152f * w, 0.014f * H, 0.095f * d), 0.006f, new Vector3(0f, headLen * 0.77f, 0.112f * d), 0.12f);
                SpawnPart("CapCrown", head, domeM, mCap);
                SpawnPart("CapVisor", head, visorM, mCap);
            }
        }

        private static void BuildStylizedHand(Transform wrist, string name, bool isLeft, float w, float d, float H, Material skinMat)
        {
            float sign = isLeft ? -1f : 1f;
            Mesh palmM = BoxPivot($"MESH_CK2_Palm_{w:F2}", new Vector3(0.034f * w, 0.052f * H, 0.060f * d), 0.008f, new Vector3(0f, -0.026f * H, 0f), 0.12f);
            Mesh fingersM = BoxPivot($"MESH_CK2_Fing_{w:F2}", new Vector3(0.024f * w, 0.038f * H, 0.054f * d), 0.006f, new Vector3(0f, -0.066f * H, 0.003f * d), 0.16f);
            Mesh thumbM = BoxPivot($"MESH_CK2_Thumb_{w:F2}", new Vector3(0.018f * w, 0.028f * H, 0.020f * d), 0.005f, new Vector3(-sign * 0.003f * w, -0.028f * H, 0.032f * d), 0.12f);
            Transform hand = new GameObject(name).transform;
            hand.SetParent(wrist, false);
            SpawnPart("Palm", hand, palmM, skinMat);
            SpawnPart("Fingers", hand, fingersM, skinMat, Vector3.zero, new Vector3(0f, 0f, -sign * 12f));
            SpawnPart("Thumb", hand, thumbM, skinMat, Vector3.zero, new Vector3(-16f, 0f, 0f));
        }

        public static CharacterRigController AttachControllerAndAnchor(
            GameObject host, CharacterRigHierarchy rig, CharacterVisualSpec spec,
            string speakerKey = "", string fallbackSpeaker = "", bool allowHeadLook = true)
        {
            var ctrl = host.GetComponent<CharacterRigController>() ?? host.AddComponent<CharacterRigController>();
            ctrl.Configure(rig, spec.DefaultPose, spec.SeatHeight, spec.Hunched, allowHeadLook, (host.name.GetHashCode() & 0xFF) * 0.13f);
            if (!string.IsNullOrEmpty(speakerKey) || !string.IsNullOrEmpty(fallbackSpeaker))
            {
                var anchor = host.GetComponent<SpeakerAnchor>() ?? host.AddComponent<SpeakerAnchor>();
                anchor.Configure(speakerKey, fallbackSpeaker, rig.head != null ? rig.head : rig.chest);
            }
            return ctrl;
        }

        private static Transform Joint(string name, Transform parent, Vector3 localPos) { var go = new GameObject(name); go.transform.SetParent(parent, false); go.transform.localPosition = localPos; return go.transform; }

        private static Transform SpawnPart(string name, Transform parent, Mesh mesh, Material mat, Vector3 localPos = default, Vector3 euler = default, Vector3? scale = null)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localEulerAngles = euler;
            if (scale.HasValue) go.transform.localScale = scale.Value;
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.GetComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            return go.transform;
        }

        private static Mesh LatheTorso(string name, float botR, float midR, float topR, float h, float zScale)
        {
            string path = $"{MeshRootDir}/{name}.asset";
            var b = new MeshBuilderUtil();
            b.AddLathe(new[] { new Vector2(0f, -0.02f * h), new Vector2(botR, 0f), new Vector2(midR, h * 0.60f), new Vector2(topR, h * 0.96f), new Vector2(0f, h) }, Vector3.zero, Quaternion.identity, 12, 0.12f);
            Mesh m = b.ToMesh(false);
            Vector3[] v = m.vertices;
            for (int i = 0; i < v.Length; i++) v[i].z *= Mathf.Clamp(zScale * 0.68f, 0.55f, 0.85f);
            m.vertices = v; m.RecalculateNormals(); m.RecalculateBounds();
            ApplyVerticalDirtTint(m, 0f, h, 0.14f);
            return MeshBuilderUtil.PersistMeshAsset(path, m);
        }

        private static Mesh SculptHeadMesh(string name, float w, float d, float headLen)
        {
            string path = $"{MeshRootDir}/{name}.asset";
            var b = new MeshBuilderUtil();
            b.AddLathe(new[] {
                new Vector2(0f, 0f), new Vector2(0.044f * w, 0.015f * headLen),
                new Vector2(0.068f * w, 0.28f * headLen), new Vector2(0.076f * w, 0.68f * headLen),
                new Vector2(0.064f * w, 0.94f * headLen), new Vector2(0f, headLen)
            }, Vector3.zero, Quaternion.identity, 14, 0.05f);
            Mesh m = b.ToMesh(false);
            Vector3[] v = m.vertices;
            float zStretch = d > 0.001f ? (1.12f * d / Mathf.Max(0.001f, w)) : 1.12f;
            for (int i = 0; i < v.Length; i++) v[i].z *= zStretch;
            m.vertices = v; m.RecalculateNormals(); m.RecalculateBounds();
            ApplyVerticalDirtTint(m, 0f, headLen, 0.06f);
            return MeshBuilderUtil.PersistMeshAsset(path, m);
        }

        private static Mesh SculptShoeMesh(string name, float w, float d, float footH)
        {
            string path = $"{MeshRootDir}/{name}.asset";
            var b = new MeshBuilderUtil();
            b.AddBevelBox(new Vector3(0f, -footH * 0.52f, 0.036f * d), new Vector3(0.088f * w, footH * 0.92f, 0.185f * d), 0.012f, 1.5f, footH, 1);
            b.AddBevelBox(new Vector3(0f, -footH * 0.86f, 0.038f * d), new Vector3(0.094f * w, footH * 0.26f, 0.194f * d), 0.005f, 1.5f, footH, 1);
            Mesh m = b.ToMesh(false);
            ApplyVerticalDirtTint(m, -footH, 0f, 0.42f);
            return MeshBuilderUtil.PersistMeshAsset(path, m);
        }

        private static Mesh SphereCap(string name, float r)
        {
            string path = $"{MeshRootDir}/{name}.asset";
            var b = new MeshBuilderUtil();
            b.AddSphere(Vector3.zero, Vector3.one * r, 8, 10, 0f);
            return MeshBuilderUtil.PersistMeshAsset(path, b.ToMesh(false));
        }

        private static Mesh BoxPivot(string name, Vector3 size, float bevel, Vector3 offset, float dirtStrength)
        {
            string path = $"{MeshRootDir}/{name}.asset";
            var b = new MeshBuilderUtil();
            b.AddBevelBox(offset, size, Mathf.Clamp(bevel, 0.002f, Mathf.Min(size.x, Mathf.Min(size.y, size.z)) * 0.25f), 1.5f, dirtStrength > 0.05f ? size.y : 0f, 1);
            Mesh m = b.ToMesh(false);
            ApplyVerticalDirtTint(m, offset.y - size.y * 0.5f, offset.y + size.y * 0.5f, dirtStrength);
            return MeshBuilderUtil.PersistMeshAsset(path, m);
        }

        private static Mesh LimbPivot(string name, float topR, float botR, float len, bool goDown, float dirt)
        {
            string path = $"{MeshRootDir}/{name}.asset";
            var b = new MeshBuilderUtil();
            if (goDown)
                b.AddLathe(new[] { new Vector2(0f, -len), new Vector2(botR, -len + 0.004f), new Vector2(topR, -0.004f), new Vector2(0f, 0f) }, Vector3.zero, Quaternion.identity, 10, dirt);
            else
                b.AddLathe(new[] { new Vector2(0f, 0f), new Vector2(botR, 0.004f), new Vector2(topR, len - 0.004f), new Vector2(0f, len) }, Vector3.zero, Quaternion.identity, 10, dirt);
            Mesh m = b.ToMesh(false);
            ApplyVerticalDirtTint(m, goDown ? -len : 0f, goDown ? 0f : len, dirt);
            return MeshBuilderUtil.PersistMeshAsset(path, m);
        }

        private static void ApplyVerticalDirtTint(Mesh m, float minY, float maxY, float dirtStrength)
        {
            Vector3[] verts = m.vertices;
            var cols = new Color[verts.Length];
            float span = Mathf.Max(0.01f, maxY - minY);
            for (int i = 0; i < verts.Length; i++)
            {
                float t = Mathf.Clamp01((verts[i].y - minY) / span);
                float shade = Mathf.Lerp(1f - dirtStrength * 0.42f, 1f, Mathf.SmoothStep(0f, 0.75f, t));
                cols[i] = new Color(shade, shade * 0.97f, shade * 0.93f, 1f);
            }
            m.colors = cols;
        }

        private static Material SolidMat(string name, Color col, float smoothness)
        {
            string path = $"{MatRootDir}/{name}.mat";
            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(lit); mat.name = name; AssetDatabase.CreateAsset(mat, path); }
            else if (lit != null && mat.shader != lit) mat.shader = lit;
            mat.name = name; mat.SetColor("_BaseColor", col); mat.SetFloat("_Smoothness", smoothness); mat.SetFloat("_Metallic", 0f);
            mat.enableInstancing = true; EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
#endif
