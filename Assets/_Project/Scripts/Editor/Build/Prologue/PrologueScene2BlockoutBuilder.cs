#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye PR02_Autobus: carretera Sonora, autobús integrado a 23.5 s desde Z_inicial=+6.75 m,
    /// cámara sentada con clamp yaw/pitch junto a Sofi, gasolinera, caída de estatua y choque (Fase 3).
    /// </summary>
    public static class PrologueScene2BlockoutBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Prologue/PR02_Autobus.unity";

        public static void Build()
        {
            BuildReflect.EnsureDir("Assets/_Project/Scenes/Prologue");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var pal = PrologueBlockoutUtil.CreatePalette();
            var audio = PrologueAudioFactory.BuildAll();
            var so = PrologueSoFactory.BuildAll();
            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Project/Settings/Input/InputSystem_Actions.inputactions");
            UIBuilderUtil.EnsureInputSystemEventSystem(actions);

            PrologueBlockoutUtil.SetupPrologueLighting(28f, -70f, 0.0065f, new Color(0.14f, 0.13f, 0.16f));

            var env = new GameObject("[PR02] Blockout_CarreteraYAutobus").transform;
            BuildHighway(env, pal, -40f, 380f);
            PrologueBlockoutUtil.BuildGasStationAndStatue(env, pal, wreckedMode: false);

            AnimationCurve speedCurve = PrologueBusMotionMath.CreateDefaultSpeedCurve();
            float initialBusZ = PrologueBusMotionMath.ComputeInitialBusZ(speedCurve);

            var crashMarker = PrologueBlockoutUtil.CreateBox(env, "Marker_CrashZone_Z297",
                new Vector3(PrologueBusMotionMath.BusLaneX, 0.015f, PrologueBusMotionMath.ImpactBusCenterZ),
                new Vector3(3.40f, 0.03f, 4.00f), pal.Trigger, false);
            PrologueBlockoutUtil.CreateLabel(crashMarker.transform, new Vector3(0f, 0.85f, 0f), "PUNTO DE CHOQUE\n(23.5s integrada)", pal.LabelFont, 0.10f);

            Transform bus = PrologueBlockoutUtil.BuildBusBlockout(env, "Bus_Moving_Blockout",
                new Vector3(PrologueBusMotionMath.BusLaneX, 0f, initialBusZ), Vector3.zero, pal, wreckedMode: false, includeOccupants: true);
            Camera seatCam = BuildSeatedCameraRig(bus);

            CanvasGroup fadeOverlay = PrologueHudBuilder.BuildHUD(audio);
            PrologueEffectsController fx = PrologueHudBuilder.BuildEffects(seatCam, fadeOverlay);

            var audioEngineGo = new GameObject("Audio_Engine"); audioEngineGo.transform.SetParent(bus, false);
            var audioWindGo = new GameObject("Audio_Wind"); audioWindGo.transform.SetParent(bus, false);
            var audioChatterGo = new GameObject("Audio_Chatter"); audioChatterGo.transform.SetParent(bus, false);
            var audioSfxGo = new GameObject("Audio_SFX"); audioSfxGo.transform.SetParent(bus, false);

            var engineSrc = PrologueHudBuilder.AddAudioSource(audioEngineGo, 2, audio.BusEngineLoop, true, true, 0.50f, 0f);
            var windSrc = PrologueHudBuilder.AddAudioSource(audioWindGo, 2, audio.HighwayWindLoop, true, true, 0.34f, 0f);
            var chatterSrc = PrologueHudBuilder.AddAudioSource(audioChatterGo, 3, audio.KidsChatterLoop, true, true, 0.28f, 0f);
            var sfxSrc = PrologueHudBuilder.AddAudioSource(audioSfxGo, 1, null, false, false, 1.0f, 0f);

            GameObject pivotObj = GameObject.Find("Pivot_StatueFall");
            var seqGo = new GameObject("[PR02] BusSequenceController");
            var seq = seqGo.AddComponent<PrologueBusSequenceController>();
            seq.Configure(
                bus,
                pivotObj != null ? pivotObj.transform : null,
                fx,
                so.TextTable as TextTableSO,
                engineSrc, windSrc, chatterSrc, sfxSrc, audio.BusCrash);

            PrologueBlockoutUtil.CreateReferenceGauges(env, new Vector3(10.0f, 0f, 305.0f), pal);

            PrologueArtPassScene2And3Builder.ApplyScene2();
            BuildReflect.AssignSceneAudioMixerGroups();
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
        }

        public static void BuildHighway(Transform parent, PrologueBlockoutUtil.BlockoutPalette pal, float zMin, float zMax)
        {
            float length = zMax - zMin;
            float zMid = (zMin + zMax) * 0.5f;

            var road = new GameObject("Highway_Sonora_2Lanes").transform;
            road.SetParent(parent, false);

            PrologueBlockoutUtil.CreateBox(road, "Desert_West", new Vector3(-65.75f, -0.05f, zMid), new Vector3(120f, 0.10f, length), pal.Desert);
            PrologueBlockoutUtil.CreateBox(road, "Desert_East", new Vector3(65.75f, -0.05f, zMid), new Vector3(120f, 0.10f, length), pal.Desert);
            PrologueBlockoutUtil.CreateBox(road, "Shoulder_West_2p25m", new Vector3(-4.625f, -0.015f, zMid), new Vector3(2.25f, 0.03f, length), pal.Shoulder);
            PrologueBlockoutUtil.CreateBox(road, "Shoulder_East_2p25m", new Vector3(4.625f, -0.015f, zMid), new Vector3(2.25f, 0.03f, length), pal.Shoulder);
            PrologueBlockoutUtil.CreateBox(road, "Asphalt_7p00m", new Vector3(0f, -0.01f, zMid), new Vector3(7.00f, 0.02f, length), pal.Asphalt);

            for (float z = zMin + 4f; z < zMax - 4f; z += 10f)
            {
                PrologueBlockoutUtil.CreateBox(road, "LaneDash_" + Mathf.RoundToInt(z), new Vector3(0f, 0.005f, z), new Vector3(0.14f, 0.01f, 4.0f), pal.Wall, false);
            }
        }

        private static Camera BuildSeatedCameraRig(Transform bus)
        {
            var rig = new GameObject("Prologue_BusSeatRig");
            rig.transform.SetParent(bus, false);
            rig.transform.localPosition = new Vector3(0.95f, 2.16f, 1.26f);

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
            camGo.transform.SetParent(rig.transform, false);
            var cam = camGo.GetComponent<Camera>();
            cam.nearClipPlane = 0.06f;
            cam.farClipPlane = 500f;
            cam.fieldOfView = 60f;
            camGo.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;

            var look = BuildReflect.AddComp(rig, "PlayerLook");
            BuildReflect.SetObj(look, "playerCamera", camGo.transform);
            BuildReflect.SetBool(look, "clampHorizontal", true);
            BuildReflect.SetFloat(look, "minHorizontalAngle", -85f);
            BuildReflect.SetFloat(look, "maxHorizontalAngle", 85f);
            BuildReflect.SetFloat(look, "minVerticalAngle", -28f);
            BuildReflect.SetFloat(look, "maxVerticalAngle", 35f);
            return cam;
        }
    }
}
#endif