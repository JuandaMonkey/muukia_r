#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Utilidades compartidas de blockout con primitivas (sin arte final) para las escenas del Prólogo.
    /// Todas las medidas están en metros (1 u = 1 m) conforme a PROLOGUE_MAP_ANALYSIS.md.
    /// </summary>
    public static class PrologueBlockoutUtil
    {
        public const string MatDir = "Assets/_Project/Art/Materials/Dev/Prologue";
        public const string FontPath = "Assets/ThirdParty/Fonts/CrimsonText/CrimsonText-Regular.ttf";

        public const float GustavoHeight = PrologueMetrics.GustavoHeight;
        public const float GustavoEyeHeight = PrologueMetrics.GustavoEyeHeight;
        public const float GustavoCrouchHeight = PrologueMetrics.GustavoCrouchHeight;
        public const float GustavoCrouchEyeHeight = PrologueMetrics.GustavoCrouchEyeHeight;
        public const float GustavoCrawlHeight = PrologueMetrics.GustavoCrawlHeight;
        public const float GustavoCrawlEyeHeight = PrologueMetrics.GustavoCrawlEyeHeight;
        public const float GustavoRadius = PrologueMetrics.GustavoRadius;
        public const float GustavoSkinWidth = PrologueMetrics.GustavoSkinWidth;
        public const float GustavoStepOffset = PrologueMetrics.GustavoStepOffset;
        public const float GustavoSlopeLimit = PrologueMetrics.GustavoSlopeLimit;

        public const float BusLength = PrologueMetrics.BusLength;
        public const float BusWidth = PrologueMetrics.BusWidth;
        public const float BusHeight = PrologueMetrics.BusHeight;
        public const float BusFloorY = PrologueMetrics.BusFloorY;
        public const float BusAisleWidth = PrologueMetrics.BusAisleWidth;
        public const float BusSeatWidth = PrologueMetrics.BusSeatWidth;
        public const float BusDoorWidth = PrologueMetrics.BusDoorWidth;
        public const float BusDoorHeight = PrologueMetrics.BusDoorHeight;

        public sealed class BlockoutPalette
        {
            public Material Floor, Wall, Accent, BusBody, BusFloor, BusSeat;
            public Material Asphalt, Shoulder, Desert, Statue, GasStation;
            public Material Interactive, Trigger, Character, DancerEyes;
            public Font LabelFont;
        }

        public static BlockoutPalette CreatePalette()
        {
            BuildReflect.EnsureDir(MatDir);
            Shader decay = Shader.Find("MUUKIA/Art/DecaySurface") ?? Shader.Find("Universal Render Pipeline/Lit");
            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? decay;

            return new BlockoutPalette
            {
                Floor = MakeMat("M_PR_Floor.mat", decay, new Color(0.56f, 0.52f, 0.46f, 1f)),
                Wall = MakeMat("M_PR_Wall.mat", decay, new Color(0.70f, 0.66f, 0.58f, 1f)),
                Accent = MakeMat("M_PR_Accent.mat", decay, new Color(0.76f, 0.48f, 0.22f, 1f)),
                BusBody = MakeMat("M_PR_BusBody.mat", decay, new Color(0.72f, 0.56f, 0.24f, 1f)),
                BusFloor = MakeMat("M_PR_BusFloor.mat", decay, new Color(0.32f, 0.31f, 0.30f, 1f)),
                BusSeat = MakeMat("M_PR_BusSeat.mat", decay, new Color(0.36f, 0.38f, 0.34f, 1f)),
                Asphalt = MakeMat("M_PR_Asphalt.mat", decay, new Color(0.24f, 0.24f, 0.25f, 1f)),
                Shoulder = MakeMat("M_PR_Shoulder.mat", decay, new Color(0.45f, 0.39f, 0.32f, 1f)),
                Desert = MakeMat("M_PR_Desert.mat", decay, new Color(0.62f, 0.50f, 0.36f, 1f)),
                Statue = MakeMat("M_PR_Statue.mat", decay, new Color(0.42f, 0.39f, 0.36f, 1f)),
                GasStation = MakeMat("M_PR_GasStation.mat", decay, new Color(0.66f, 0.64f, 0.60f, 1f)),
                Interactive = MakeMat("M_PR_Interactive.mat", decay, new Color(0.30f, 0.66f, 0.54f, 1f)),
                Trigger = MakeMat("M_PR_Trigger.mat", decay, new Color(0.82f, 0.62f, 0.24f, 1f)),
                Character = MakeMat("M_PR_Character.mat", decay, new Color(0.34f, 0.54f, 0.62f, 1f)),
                DancerEyes = MakeEmissiveMat("M_PR_DancerEyes.mat", unlit, new Color(0.95f, 0.12f, 0.10f, 1f)),
                LabelFont = AssetDatabase.LoadAssetAtPath<Font>(FontPath)
            };
        }

        private static Material MakeMat(string fileName, Shader shader, Color color)
        {
            Material mat = LoadOrMakeMat(fileName, shader, color);
            mat.SetFloat("_UseMaskMap", 0f); mat.DisableKeyword("_MASKMAP");
            mat.SetFloat("_UseDecayMaskMap", 0f); mat.DisableKeyword("_DECAYMASKMAP");
            mat.SetFloat("_Metallic", 0f); mat.SetFloat("_Smoothness", 0.18f);
            mat.SetFloat("_LocalDecayMix", 0f); mat.SetFloat("_Decay", 0f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material MakeEmissiveMat(string fileName, Shader shader, Color color)
        {
            Material mat = LoadOrMakeMat(fileName, shader, color);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material LoadOrMakeMat(string fileName, Shader shader, Color color)
        {
            string path = Path.Combine(MatDir, fileName).Replace('\\', '/');
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(shader); AssetDatabase.CreateAsset(mat, path); }
            else if (mat.shader != shader) mat.shader = shader;
            mat.SetColor("_BaseColor", color);
            return mat;
        }

        public static GameObject CreateBox(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, bool addCol = true, bool isStatic = true)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.isStatic = isStatic;
            if (!addCol) Object.DestroyImmediate(go.GetComponent<Collider>());
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        public static GameObject CreateCylinder(Transform parent, string name, Vector3 pos, Vector3 rot, Vector3 scale, Material mat, bool addCol = true, bool isStatic = true)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = rot;
            go.transform.localScale = scale;
            go.isStatic = isStatic;
            if (!addCol) Object.DestroyImmediate(go.GetComponent<Collider>());
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        public static void CreateLabel(Transform parent, Vector3 localPos, string text, Font font, float charSize = 0.08f)
        {
            var go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.characterSize = charSize;
            tm.fontSize = 32;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = new Color(0.95f, 0.93f, 0.86f, 1f);
            if (font != null)
            {
                tm.font = font;
                var mr = go.GetComponent<MeshRenderer>();
                if (mr != null && font.material != null) mr.sharedMaterial = font.material;
            }
        }

        public static void CreateWallWithOpening(
            Transform parent, string name, Vector3 pos, float yawDeg,
            float width, float thickness, float height, float openW, float sillH, float openH, Material mat)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            root.localPosition = pos;
            root.localEulerAngles = new Vector3(0f, yawDeg, 0f);

            float sideW = (width - openW) * 0.5f;
            float sideOff = (openW + sideW) * 0.5f;
            if (sideW > 0.01f)
            {
                CreateBox(root, "Pillar_L", new Vector3(-sideOff, height * 0.5f, 0f), new Vector3(sideW, height, thickness), mat);
                CreateBox(root, "Pillar_R", new Vector3(sideOff, height * 0.5f, 0f), new Vector3(sideW, height, thickness), mat);
            }
            if (sillH > 0.01f)
            {
                CreateBox(root, "Sill", new Vector3(0f, sillH * 0.5f, 0f), new Vector3(openW, sillH, thickness), mat);
            }
            float lintelBottom = sillH + openH;
            float lintelH = height - lintelBottom;
            if (lintelH > 0.01f)
            {
                CreateBox(root, "Lintel", new Vector3(0f, lintelBottom + lintelH * 0.5f, 0f), new Vector3(openW, lintelH, thickness), mat);
            }
        }

        public static void CreateReferenceGauges(Transform parent, Vector3 pos, BlockoutPalette pal)
        {
            var g = new GameObject("[ScaleRef] Gauges").transform;
            g.SetParent(parent, false);
            g.position = pos;

            CreateBox(g, "REF_Cube_1m", new Vector3(0f, 0.5f, 0f), Vector3.one, pal.Accent, addCol: false);
            CreateLabel(g, new Vector3(0f, 1.25f, 0f), "CUBO REF\n1.00 x 1.00 x 1.00 m", pal.LabelFont, 0.07f);

            Transform man = new GameObject("REF_Mannequin_1p50m").transform;
            man.SetParent(g, false);
            man.localPosition = new Vector3(1.40f, 0f, 0f);
            CreateCylinder(man, "Body", new Vector3(0f, 0.75f, 0f), Vector3.zero, new Vector3(0.48f, 0.75f, 0.48f), pal.Character, addCol: false);
            CreateBox(man, "EyeBar_1.36m", new Vector3(0f, GustavoEyeHeight, 0.24f), new Vector3(0.44f, 0.03f, 0.10f), pal.Accent, addCol: false);
            CreateBox(man, "CrouchBar_0.90m", new Vector3(0f, GustavoCrouchHeight, 0.24f), new Vector3(0.44f, 0.03f, 0.10f), pal.Interactive, addCol: false);
            CreateBox(man, "CrawlBar_0.64m", new Vector3(0f, GustavoCrawlHeight, 0.24f), new Vector3(0.44f, 0.03f, 0.10f), pal.Trigger, addCol: false);
            CreateLabel(man, new Vector3(0f, 1.75f, 0f), "MANIQUI 1.50 m\nOjos 1.36 | Agach. 0.90 | Gateo 0.64", pal.LabelFont, 0.07f);
        }

        public static GameObject CreateCharacterMannequin(
            Transform parent, string name, Vector3 pos, float yawDeg, float heightMeters, Material mat, Font font, string labelText,
            bool seated = false, bool addInteractionCollider = false)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = pos;
            root.transform.localEulerAngles = new Vector3(0f, yawDeg, 0f);

            float bodyH = seated ? heightMeters * 0.55f : heightMeters * 0.85f;
            float headR = heightMeters * 0.13f;
            CreateCylinder(root.transform, "Body", new Vector3(0f, bodyH * 0.5f, 0f), Vector3.zero,
                new Vector3(0.36f, bodyH * 0.5f, 0.28f), mat, addCol: false, isStatic: false);
            CreateBox(root.transform, "Head", new Vector3(0f, bodyH + headR * 0.5f, 0f),
                new Vector3(headR * 1.4f, headR * 1.6f, headR * 1.5f), mat, addCol: false, isStatic: false);
            if (addInteractionCollider)
            {
                var col = root.AddComponent<CapsuleCollider>();
                col.radius = 0.28f;
                col.height = Mathf.Max(1.0f, heightMeters);
                col.center = new Vector3(0f, col.height * 0.5f, 0f);
            }
            if (!string.IsNullOrEmpty(labelText))
                CreateLabel(root.transform, new Vector3(0f, bodyH + headR * 2.2f + 0.18f, 0f), labelText, font, 0.06f);
            return root;
        }

        public static GameObject CreateYoungGustavoPlayer(Vector3 spawnPos, float yawDeg, InputActionAsset actions)
        {
            var spGo = new GameObject("SpawnPoint_Prologue");
            spGo.transform.position = spawnPos;
            spGo.transform.rotation = Quaternion.Euler(0f, yawDeg, 0f);
            var sp = BuildReflect.AddComp(spGo, "MUUKIA.SpawnPoint");
            BuildReflect.SetBool(sp, "snapToGroundRaycast", false);
            BuildReflect.SetFloat(sp, "safetyOffset", 0.02f);

            var player = new GameObject("Player_Gustavo") { tag = "Player" };
            player.transform.position = spawnPos + Vector3.up * 0.02f;
            player.transform.rotation = Quaternion.Euler(0f, yawDeg, 0f);

            var cc = player.AddComponent<CharacterController>();
            cc.height = GustavoHeight;
            cc.radius = GustavoRadius;
            cc.center = new Vector3(0f, GustavoHeight * 0.5f, 0f);
            cc.skinWidth = GustavoSkinWidth;
            cc.stepOffset = GustavoStepOffset;
            cc.slopeLimit = GustavoSlopeLimit;

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
            camGo.transform.SetParent(player.transform, false);
            camGo.transform.localPosition = new Vector3(0f, GustavoEyeHeight, 0f);
            var cam = camGo.GetComponent<Camera>();
            cam.nearClipPlane = 0.06f; cam.farClipPlane = 450f; cam.fieldOfView = 60f;
            camGo.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;

            BuildReflect.AddComp(player, "PlayerStamina");
            BuildReflect.AddComp(player, "PlayerHealth");
            var inv = BuildReflect.AddComp(player, "MUUKIA.PlayerInventory");
            BuildReflect.SetObj(inv, "audioSource", PrologueHudBuilder.AddAudioSource(player, 1, null, false, false, 0.7f, 0f));

            var crouch = BuildReflect.AddComp(player, "PlayerCrouch");
            BuildReflect.SetObj(crouch, "playerCamera", camGo.transform);
            BuildReflect.SetFloat(crouch, "standingHeight", GustavoHeight);
            BuildReflect.SetFloat(crouch, "crouchingHeight", GustavoCrouchHeight);
            BuildReflect.SetFloat(crouch, "standingCameraHeight", GustavoEyeHeight);
            BuildReflect.SetFloat(crouch, "crouchingCameraHeight", GustavoCrouchEyeHeight);
            BuildReflect.SetBool(crouch, "allowCrawl", true);
            BuildReflect.SetFloat(crouch, "crawlingHeight", GustavoCrawlHeight);
            BuildReflect.SetFloat(crouch, "crawlingCameraHeight", GustavoCrawlEyeHeight);
            BuildReflect.AddComp(player, "MUUKIA.PrologueHeadBob");

            var move = BuildReflect.AddComp(player, "PlayerMovement");
            BuildReflect.SetFloat(move, "walkSpeed", 1.6f);
            BuildReflect.SetFloat(move, "runSpeed", 3.0f);
            BuildReflect.SetBool(move, "allowJump", false);

            var look = BuildReflect.AddComp(player, "PlayerLook");
            BuildReflect.SetObj(look, "playerCamera", camGo.transform);

            var inter = BuildReflect.AddComp(player, "PlayerInteraction");
            BuildReflect.SetObj(inter, "playerCamera", cam);
            BuildReflect.SetFloat(inter, "interactionDistance", 2.2f);

            BuildReflect.AddComp(player, "MUUKIA.GustavoController");

            // Hook de videocámara deshabilitado en el prólogo (sin baterías ni uso libre)
            var camRig = BuildReflect.AddComp(player, "MUUKIA.VideoCameraRig");
            BuildReflect.SetObj(camRig, "targetCamera", cam);
            BuildReflect.SetObj(camRig, "inputActionsAsset", actions);
            BuildReflect.SetBool(camRig, "allowFreeToggle", false);
            BuildReflect.SetBool(camRig, "requireUnlockFlag", true);
            BuildReflect.SetStr(camRig, "requiredUnlockFlagKey", "prologue_camcorder_disabled");

            return player;
        }

        public static Transform BuildBusBlockout(
            Transform parent, string name, Vector3 pos, Vector3 euler,
            BlockoutPalette pal, bool wreckedMode, bool includeOccupants)
        {
            var bus = new GameObject(name).transform;
            bus.SetParent(parent, false);
            bus.position = pos;
            bus.eulerAngles = euler;

            // Ruedas (r = 0.48 m) y chasis bajo piso a Y = 1.00 m
            float[] wx = { -1.12f, 1.12f };
            float[] wz = { -3.15f, 3.35f };
            for (int i = 0; i < 4; i++)
                CreateCylinder(bus, "Wheel_" + i, new Vector3(wx[i % 2], 0.48f, wz[i / 2]), new Vector3(0f, 0f, 90f),
                    new Vector3(0.96f, 0.14f, 0.96f), pal.Asphalt, addCol: false, isStatic: !includeOccupants);
            CreateBox(bus, "Chassis", new Vector3(0f, 0.68f, 0f), new Vector3(2.30f, 0.56f, 10.40f), pal.Asphalt, addCol: true, isStatic: !includeOccupants);

            // Piso a local Y = 1.00 m (hueco delantero derecho para escalera de puerta 0.85 m)
            CreateBox(bus, "Floor_Main", new Vector3(0f, 0.98f, -0.75f), new Vector3(2.56f, 0.04f, 8.90f), pal.BusFloor, true, !includeOccupants);
            CreateBox(bus, "Floor_Cabin", new Vector3(-0.415f, 0.98f, 4.45f), new Vector3(1.73f, 0.04f, 1.50f), pal.BusFloor, true, !includeOccupants);

            // Escalera delantera derecha sobre el casco (4 peldaños 0.175 m -> 1.00 m)
            for (int s = 0; s < 4; s++)
            {
                float sy = 0.30f + s * 0.175f;
                float sx = 1.12f - s * 0.19f;
                CreateBox(bus, "Step_" + s, new Vector3(sx, sy * 0.5f, 4.205f), new Vector3(0.20f, sy, BusDoorWidth), pal.BusFloor, true, !includeOccupants);
            }

            // Paredes laterales (ancho exterior 2.60 m -> muros en X = ±1.25 m, alféizar a +1.00 m del piso)
            CreateBox(bus, "Wall_Left_Lower", new Vector3(-1.25f, 1.50f, 0f), new Vector3(0.10f, 1.00f, BusLength), pal.BusBody, true, !includeOccupants);
            CreateBox(bus, "Wall_Left_Header", new Vector3(-1.25f, 2.98f, 0f), new Vector3(0.10f, 0.25f, BusLength), pal.BusBody, true, !includeOccupants);
            if (wreckedMode)
            {
                // Abolladura visible en costado derecho (+X, local Z: +1.20..+3.60) por impacto de estatua (sin invadir pasillo X<=0.32)
                CreateBox(bus, "Wall_Right_LowerRear", new Vector3(1.25f, 1.50f, -2.05f), new Vector3(0.10f, 1.00f, 6.50f), pal.BusBody, true, true);
                CreateBox(bus, "Wall_Right_DentPost", new Vector3(1.25f, 1.50f, 3.69f), new Vector3(0.10f, 1.00f, 0.18f), pal.BusBody, true, true);
                var dent = CreateBox(bus, "Wall_Right_Dent_Impact", new Vector3(0.96f, 1.56f, 2.40f), new Vector3(0.14f, 1.08f, 2.40f), pal.Accent, true, true);
                dent.transform.localEulerAngles = new Vector3(0f, 0f, 8f);
                var crease = CreateBox(bus, "Roof_Dent_Crease", new Vector3(1.02f, 2.98f, 2.40f), new Vector3(0.62f, 0.14f, 2.40f), pal.Accent, true, true);
                crease.transform.localEulerAngles = new Vector3(0f, 0f, -14f);
            }
            else
            {
                CreateBox(bus, "Wall_Right_LowerRear", new Vector3(1.25f, 1.50f, -0.76f), new Vector3(0.10f, 1.00f, 9.08f), pal.BusBody, true, !includeOccupants);
            }
            CreateBox(bus, "Wall_Right_LowerFront", new Vector3(1.25f, 1.50f, 4.96f), new Vector3(0.10f, 1.00f, 0.68f), pal.BusBody, true, !includeOccupants);
            CreateBox(bus, "Wall_Right_Header", new Vector3(1.25f, 2.98f, 0f), new Vector3(0.10f, 0.25f, BusLength), pal.BusBody, true, !includeOccupants);
            CreateBox(bus, "Wall_Rear", new Vector3(0f, 2.05f, -5.25f), new Vector3(BusWidth, 2.10f, 0.10f), pal.BusBody, true, !includeOccupants);

            // Pilares de ventana cada ~1.1 m
            for (float pz = -4.6f; pz <= 3.6f; pz += 1.15f)
            {
                CreateBox(bus, "WinPillarL_" + pz.ToString("F1"), new Vector3(-1.25f, 2.42f, pz), new Vector3(0.10f, 0.85f, 0.12f), pal.BusBody, false, !includeOccupants);
                CreateBox(bus, "WinPillarR_" + pz.ToString("F1"), new Vector3(1.25f, 2.42f, pz), new Vector3(0.10f, 0.85f, 0.12f), pal.BusBody, false, !includeOccupants);
            }

            if (wreckedMode)
            {
                CreateBox(bus, "Roof_Rear", new Vector3(0f, 3.12f, -2.10f), new Vector3(BusWidth, 0.12f, 6.40f), pal.BusBody, true, true);
                CreateBox(bus, "Roof_Front", new Vector3(0f, 3.12f, 4.10f), new Vector3(BusWidth, 0.12f, 2.40f), pal.BusBody, true, true);
                // Frente con parabrisas roto abierto (X = -0.50..+0.80) y rampa suave al suelo (borde bajo <= 0.82 m)
                CreateBox(bus, "Front_Lower", new Vector3(0f, 0.56f, 5.25f), new Vector3(BusWidth, 0.52f, 0.12f), pal.BusBody, true, true);
                CreateBox(bus, "Front_PostL", new Vector3(-0.90f, 2.05f, 5.25f), new Vector3(0.75f, 2.10f, 0.12f), pal.BusBody, true, true);
                CreateBox(bus, "Front_PostR", new Vector3(1.05f, 2.05f, 5.25f), new Vector3(0.50f, 2.10f, 0.12f), pal.BusBody, true, true);
                var ramp = CreateBox(bus, "Exit_WindshieldRamp", new Vector3(0.15f, 0.77f, 5.90f), new Vector3(1.20f, 0.10f, 1.85f), pal.Accent, true, true);
                ramp.transform.localEulerAngles = new Vector3(11f, 0f, 0f);
            }
            else
            {
                CreateBox(bus, "Roof_Full", new Vector3(0f, 3.12f, 0f), new Vector3(BusWidth, 0.12f, BusLength), pal.BusBody, true, !includeOccupants);
                CreateBox(bus, "Front_Dash", new Vector3(0f, 1.15f, 5.25f), new Vector3(BusWidth, 1.70f, 0.12f), pal.BusBody, true, !includeOccupants);
                CreateBox(bus, "Front_Header", new Vector3(0f, 2.98f, 5.25f), new Vector3(BusWidth, 0.25f, 0.12f), pal.BusBody, true, !includeOccupants);
            }

            // 10 filas de asientos 2+2 (0.42 m c/u) con pasillo libre 0.72 m (X: -0.36..+0.36) sin roces con alabeo 3.5°
            float[] seatXs = { -0.99f, -0.57f, 0.57f, 0.99f };
            for (int r = 0; r < 10; r++)
            {
                float rz = -4.20f + r * 0.78f;
                for (int s = 0; s < 4; s++)
                {
                    if (wreckedMode && r == 5 && (s == 1 || s == 2)) continue; // Despeja paso > 0.85 m en Obstáculo 1
                    Transform seat = new GameObject($"Seat_R{r}_{s}").transform;
                    seat.SetParent(bus, false);
                    bool crushed = wreckedMode && r >= 7 && r <= 9 && s == 3;
                    seat.localPosition = new Vector3(crushed ? 0.86f : seatXs[s], BusFloorY, rz);
                    if (crushed) seat.localEulerAngles = new Vector3(0f, -10f, 6f);
                    CreateBox(seat, "Cushion", new Vector3(0f, 0.22f, 0f), new Vector3(BusSeatWidth, 0.44f, 0.44f), pal.BusSeat, true, !includeOccupants);
                    CreateBox(seat, "Back", new Vector3(0f, 0.50f, -0.17f), new Vector3(BusSeatWidth, 1.00f, 0.08f), pal.BusSeat, true, !includeOccupants);
                }
            }

            // Asiento del conductor (cojín 0.44 m + respaldo 0.98 m para no enterrar al conductor)
            Transform driverSeat = new GameObject("DriverSeat").transform;
            driverSeat.SetParent(bus, false);
            driverSeat.localPosition = new Vector3(-0.75f, BusFloorY, 4.15f);
            CreateBox(driverSeat, "Cushion", new Vector3(0f, 0.22f, 0f), new Vector3(0.46f, 0.44f, 0.46f), pal.BusSeat, true, !includeOccupants);
            CreateBox(driverSeat, "Back", new Vector3(0f, 0.49f, -0.18f), new Vector3(0.46f, 0.98f, 0.09f), pal.BusSeat, true, !includeOccupants);
            if (includeOccupants)
            {
                CreateCharacterMannequin(bus, "NPC_Driver_1p75", new Vector3(-0.75f, BusFloorY, 4.15f), 0f, 1.75f, pal.Character, pal.LabelFont, "Conductor (1.75m)", true);
                CreateCharacterMannequin(bus, "NPC_Sofi_1p32", new Vector3(0.53f, BusFloorY, 1.26f), 0f, 1.32f, pal.Character, pal.LabelFont, "Sofi (1.32m)", true);
                CreateCharacterMannequin(bus, "NPC_Kike_1p52", new Vector3(-0.53f, BusFloorY, 2.04f), 0f, 1.52f, pal.Character, pal.LabelFont, "Kike (1.52m)", true);
                CreateCharacterMannequin(bus, "NPC_Carlitos_1p44", new Vector3(-0.95f, BusFloorY, 2.04f), 0f, 1.44f, pal.Character, pal.LabelFont, "Carlitos (1.44m)", true);
                CreateCharacterMannequin(bus, "NPC_Alexito_1p38", new Vector3(-0.53f, BusFloorY, 0.48f), 0f, 1.38f, pal.Character, pal.LabelFont, "Alexito (1.38m)", true);
                CreateCharacterMannequin(bus, "NPC_Juanda_1p50", new Vector3(-0.95f, BusFloorY, 0.48f), 0f, 1.50f, pal.Character, pal.LabelFont, "Juanda (1.50m)", true);
            }
            else if (wreckedMode)
            {
                // Gorra caída del conductor en el tablero (talla realista ~0.19x0.20m)
                CreateCylinder(bus, "Prop_DriverCap_EmptySeat", new Vector3(-0.68f, 1.54f, 4.88f), Vector3.zero, new Vector3(0.19f, 0.042f, 0.20f), pal.Accent, false, true);
            }

            return bus;
        }

        public static void BuildGasStationAndStatue(Transform parent, BlockoutPalette pal, bool wreckedMode)
        {
            var gs = new GameObject("GasStation_Blockout").transform;
            gs.SetParent(parent, false);

            // Marquesina (4.80 m altura libre, 8 x 14 m) + Islas dispensadoras (1.50 m) + Tienda + Tótem 8.5 m
            CreateBox(gs, "Canopy_Roof", new Vector3(14.0f, 5.05f, 315.0f), new Vector3(8.0f, 0.50f, 14.0f), pal.GasStation);
            float[] colX = { 11.2f, 16.8f };
            float[] colZ = { 310.0f, 320.0f };
            foreach (float cx in colX)
            foreach (float cz in colZ)
                CreateBox(gs, $"Canopy_Col_{cx}_{cz}", new Vector3(cx, 2.40f, cz), new Vector3(0.42f, 4.80f, 0.42f), pal.GasStation);

            float[] islX = { 12.2f, 15.8f };
            foreach (float ix in islX)
            {
                CreateBox(gs, "PumpIsland_" + ix, new Vector3(ix, 0.08f, 315.0f), new Vector3(1.10f, 0.16f, 3.60f), pal.Shoulder);
                CreateBox(gs, "PumpA_" + ix, new Vector3(ix, 0.91f, 313.8f), new Vector3(0.65f, 1.50f, 0.55f), pal.Accent);
                CreateBox(gs, "PumpB_" + ix, new Vector3(ix, 0.91f, 316.2f), new Vector3(0.65f, 1.50f, 0.55f), pal.Accent);
            }

            CreateBox(gs, "ConvenienceStore", new Vector3(23.5f, 1.70f, 315.0f), new Vector3(8.0f, 3.40f, 12.0f), pal.GasStation);
            CreateBox(gs, "Totem_Pole_8p5m", new Vector3(8.8f, 4.25f, 294.0f), new Vector3(0.35f, 8.50f, 0.35f), pal.GasStation);
            CreateBox(gs, "Totem_Sign", new Vector3(8.8f, 7.60f, 294.0f), new Vector3(2.20f, 1.40f, 0.40f), pal.Accent);

            if (!wreckedMode)
            {
                // Pedestal 2.0 x 1.2 x 2.0 m en (7.20, 0, 300.0) con pivote en borde oeste X = 6.20 m
                CreateBox(gs, "Statue_Pedestal_2x2", new Vector3(7.20f, 0.60f, 300.0f), new Vector3(2.00f, 1.20f, 2.00f), pal.Statue);
                var pivot = new GameObject("Pivot_StatueFall").transform;
                pivot.SetParent(gs, false);
                pivot.position = new Vector3(6.20f, 1.20f, 300.0f);

                var fig = new GameObject("Statue_DanzanteYaqui_6p5m").transform;
                fig.SetParent(pivot, false);
                fig.localPosition = new Vector3(1.00f, 0f, 0f);
                BuildYaquiDancerSilhouette(fig, 6.50f, pal.Statue, pal.DancerEyes, glowingEyes: false, isStatic: false);
                CreateLabel(fig, new Vector3(0f, 6.90f, 0f), "ESTATUA DANZANTE YAQUI (6.5m)\nPivote borde X=6.20", pal.LabelFont, 0.14f);
            }
            else
            {
                // Pedestal roto y vacío (desaparición sobrenatural tras impacto) + figura observando a distancia (Z=354)
                CreateBox(gs, "Pedestal_Shattered_Empty", new Vector3(7.20f, 0.38f, 300.0f), new Vector3(2.00f, 0.76f, 2.00f), pal.Statue);
                CreateBox(gs, "Pedestal_Rubble_1", new Vector3(5.80f, 0.20f, 299.6f), new Vector3(0.75f, 0.40f, 0.65f), pal.Statue);
                CreateBox(gs, "Pedestal_Rubble_2", new Vector3(5.20f, 0.15f, 300.8f), new Vector3(0.60f, 0.30f, 0.80f), pal.Statue);
                CreateBox(gs, "Pedestal_Rubble_3", new Vector3(4.70f, 0.12f, 299.2f), new Vector3(0.50f, 0.24f, 0.60f), pal.Statue);

                var fig = new GameObject("FIG_DanzanteYaqui_Distant").transform;
                fig.SetParent(parent, false);
                fig.position = PrologueMetrics.WorldDancerPos;
                fig.eulerAngles = new Vector3(0f, 180f, 0f);
                BuildYaquiDancerSilhouette(fig, 2.35f, pal.Statue, pal.DancerEyes, glowingEyes: true, isStatic: false);
                CreateLabel(fig, new Vector3(0f, 3.10f, 0f), "DANZANTE YAQUI (Ojos Rojos + Tenabaris)", pal.LabelFont, 0.12f);
            }
        }

        public static void BuildYaquiDancerSilhouette(Transform root, float totalH, Material bodyMat, Material eyeMat, bool glowingEyes, bool isStatic = false)
        {
            float s = totalH / 2.20f;
            CreateCylinder(root, "Leg_L", new Vector3(-0.17f * s, 0.50f * s, 0f), Vector3.zero, new Vector3(0.13f * s, 0.50f * s, 0.13f * s), bodyMat, false, isStatic);
            CreateCylinder(root, "Leg_R", new Vector3(0.17f * s, 0.50f * s, 0f), Vector3.zero, new Vector3(0.13f * s, 0.50f * s, 0.13f * s), bodyMat, false, isStatic);
            var torso = CreateBox(root, "Torso", new Vector3(0f, 1.32f * s, 0.04f * s), new Vector3(0.46f * s, 0.72f * s, 0.26f * s), bodyMat, false, isStatic);
            torso.transform.localEulerAngles = new Vector3(8f, 0f, 0f);
            var armL = CreateBox(root, "Arm_L", new Vector3(-0.38f * s, 1.24f * s, 0.16f * s), new Vector3(0.10f * s, 0.72f * s, 0.10f * s), bodyMat, false, isStatic);
            armL.transform.localEulerAngles = new Vector3(18f, 0f, 10f);
            var armR = CreateBox(root, "Arm_R", new Vector3(0.38f * s, 1.28f * s, 0.18f * s), new Vector3(0.10f * s, 0.74f * s, 0.10f * s), bodyMat, false, isStatic);
            armR.transform.localEulerAngles = new Vector3(22f, 0f, -10f);
            var head = CreateBox(root, "Head_Venado", new Vector3(0f, 1.84f * s, 0.10f * s), new Vector3(0.24f * s, 0.30f * s, 0.32f * s), bodyMat, false, isStatic);
            head.transform.localEulerAngles = new Vector3(12f, 0f, 0f);
            CreateBox(root, "Snout_Venado", new Vector3(0f, 1.78f * s, 0.28f * s), new Vector3(0.12f * s, 0.11f * s, 0.22f * s), bodyMat, false, isStatic).transform.localEulerAngles = new Vector3(16f, 0f, 0f);
            CreateBox(root, "Antler_L", new Vector3(-0.24f * s, 2.18f * s, 0.04f * s), new Vector3(0.045f * s, 0.56f * s, 0.045f * s), bodyMat, false, isStatic).transform.localEulerAngles = new Vector3(-8f, 0f, 26f);
            CreateBox(root, "Antler_R", new Vector3(0.24f * s, 2.18f * s, 0.04f * s), new Vector3(0.045f * s, 0.56f * s, 0.045f * s), bodyMat, false, isStatic).transform.localEulerAngles = new Vector3(-8f, 0f, -26f);
            CreateBox(root, "Antler_TineL", new Vector3(-0.34f * s, 2.34f * s, 0.14f * s), new Vector3(0.03f * s, 0.28f * s, 0.03f * s), bodyMat, false, isStatic).transform.localEulerAngles = new Vector3(28f, 0f, 38f);
            CreateBox(root, "Antler_TineR", new Vector3(0.34f * s, 2.34f * s, 0.14f * s), new Vector3(0.03f * s, 0.28f * s, 0.03f * s), bodyMat, false, isStatic).transform.localEulerAngles = new Vector3(28f, 0f, -38f);
            if (glowingEyes)
            {
                CreateBox(root, "Eye_L", new Vector3(-0.065f * s, 1.85f * s, 0.25f * s), new Vector3(0.062f * s, 0.042f * s, 0.045f * s), eyeMat, false, isStatic);
                CreateBox(root, "Eye_R", new Vector3(0.065f * s, 1.85f * s, 0.25f * s), new Vector3(0.062f * s, 0.042f * s, 0.045f * s), eyeMat, false, isStatic);
                var eyeLightGo = new GameObject("Dancer_EyeRimLight");
                eyeLightGo.transform.SetParent(root, false);
                eyeLightGo.transform.localPosition = new Vector3(0f, 1.85f * s, 0.36f * s);
                var pl = eyeLightGo.AddComponent<Light>();
                pl.type = LightType.Point;
                pl.color = new Color(1f, 0.10f, 0.08f);
                pl.intensity = 2.6f;
                pl.range = 4.4f;
                pl.shadows = LightShadows.None;
            }
        }

        public static void SetupPrologueLighting(float sunPitch, float sunYaw, float fogDensity, Color fogColor)
            => PrologueHudBuilder.SetupPrologueLighting(sunPitch, sunYaw, fogDensity, fogColor);
    }
}
#endif
