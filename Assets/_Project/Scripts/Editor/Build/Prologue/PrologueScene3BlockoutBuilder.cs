#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye PR03_Restos: BusWreck_Root en pose corregida (empuje hacia -X, yaw -22°),
    /// pedestal vacío + abolladura derecha + marcas de arrastre, gateo unificado (0.64 m), equipaje apartable [E],
    /// Danzante Yaqui a distancia con ojos rojos + tenábaris + desmayo y transición a CH01_Casa.
    /// </summary>
    public static class PrologueScene3BlockoutBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Prologue/PR03_Restos.unity";

        public static readonly Vector3 WreckPosition = PrologueMetrics.WreckBusPosition;
        public static readonly Vector3 WreckEuler = PrologueMetrics.WreckBusEuler;

        public static void Build()
        {
            BuildReflect.EnsureDir("Assets/_Project/Scenes/Prologue");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var pal = PrologueBlockoutUtil.CreatePalette();
            var audio = PrologueAudioFactory.BuildAll();
            var so = PrologueSoFactory.BuildAll();
            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Project/Settings/Input/InputSystem_Actions.inputactions");
            UIBuilderUtil.EnsureInputSystemEventSystem(actions);

            PrologueBlockoutUtil.SetupPrologueLighting(12f, -70f, 0.092f, new Color(0.07f, 0.07f, 0.09f));
            RenderSettings.ambientIntensity = 0.18f;
            foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include))
                if (l.type == LightType.Directional) l.intensity = 0.22f;

            var env = new GameObject("[PR03] Blockout_RestosDelAutobus").transform;
            PrologueScene2BlockoutBuilder.BuildHighway(env, pal, 250f, 410f);
            PrologueBlockoutUtil.BuildGasStationAndStatue(env, pal, wreckedMode: true);

            var dirGo = new GameObject("[PR03] PrologueWreckDirector");
            var director = dirGo.AddComponent<PrologueWreckDirector>();

            Transform wreck = PrologueBlockoutUtil.BuildBusBlockout(env, "BusWreck_Root", WreckPosition, WreckEuler, pal, wreckedMode: true, includeOccupants: false);
            Transform frontSafeCp = BuildInteriorPathObstacles(wreck, pal, audio, so, director);
            PrologueFaintTrigger faintTrg = BuildExteriorPathAndMarkers(env, pal, director);

            PrologueBlockoutUtil.CreateReferenceGauges(env, new Vector3(9.50f, 0f, 306.0f), pal);

            Vector3 spawnWorld = wreck.TransformPoint(PrologueMetrics.LocalPuntoA);
            GameObject player = PrologueBlockoutUtil.CreateYoungGustavoPlayer(spawnWorld, WreckEuler.y, actions);
            Camera mainCam = player.GetComponentInChildren<Camera>();

            CanvasGroup fadeOverlay = PrologueHudBuilder.BuildHUD(audio);
            PrologueEffectsController fx = PrologueHudBuilder.BuildEffects(mainCam, fadeOverlay);

            GameObject dancer = GameObject.Find("FIG_DanzanteYaqui_Distant");
            GameObject eyeL = dancer != null ? dancer.transform.Find("Eye_L")?.gameObject : null;
            GameObject eyeR = dancer != null ? dancer.transform.Find("Eye_R")?.gameObject : null;
            Transform focusPt = null;
            if (dancer != null)
            {
                var fpGo = new GameObject("Dancer_FocusPoint");
                fpGo.transform.SetParent(dancer.transform, false);
                fpGo.transform.localPosition = new Vector3(0f, 1.90f, 0f);
                focusPt = fpGo.transform;
            }
            AudioSource tenabarisSrc = PrologueHudBuilder.AddAudioSource(dirGo, 2, audio.TenabarisLoop, true, false, 0.85f, 0f);

            director.Configure(
                so.TextTable as TextTableSO,
                so.ObjFindSofi as ObjectiveDefinitionSO,
                fx, frontSafeCp, eyeL, eyeR, focusPt, tenabarisSrc);
            director.SetBridgeConfig(
                AssetDatabase.LoadAssetAtPath<FlowConfigSO>(ScriptableObjectFactory.FlowConfigPath),
                UIBuilderUtil.LoadTitleFont());
            if (faintTrg != null) faintTrg.Configure(director);

            PrologueArtPassScene2And3Builder.ApplyScene3();
            BuildReflect.AssignSceneAudioMixerGroups();
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
        }

        private static Transform BuildInteriorPathObstacles(
            Transform wreck, PrologueBlockoutUtil.BlockoutPalette pal,
            PrologueAudioFactory.PrologueAudioLibrary audio, PrologueSoFactory.PrologueSoLibrary so, PrologueWreckDirector director)
        {
            var wpA = new GameObject("Waypoint_PuntoA").transform;
            wpA.SetParent(wreck, false);
            wpA.localPosition = PrologueMetrics.LocalPuntoA;
            PrologueBlockoutUtil.CreateLabel(wpA, new Vector3(0f, 1.55f, 0f), "PUNTO A\nDespertar (\"!Sofi!\")", pal.LabelFont, 0.06f);

            float gapH = PrologueMetrics.CrawlGapHeight;
            var obs1 = new GameObject("Obstacle1_LowBeam_0p78x0p85").transform;
            obs1.SetParent(wreck, false);
            obs1.localPosition = PrologueMetrics.LocalObstacle1;
            PrologueBlockoutUtil.CreateBox(obs1, "Overhead_Beam", new Vector3(0f, gapH + 0.16f, 0f), new Vector3(2.38f, 0.32f, 0.45f), pal.Accent);
            PrologueBlockoutUtil.CreateBox(obs1, "SideDebris_L", new Vector3(-0.92f, gapH * 0.5f, 0f), new Vector3(0.60f, gapH, 0.45f), pal.BusSeat);
            PrologueBlockoutUtil.CreateBox(obs1, "SideDebris_R", new Vector3(0.92f, gapH * 0.5f, 0f), new Vector3(0.60f, gapH, 0.45f), pal.BusSeat);
            var crawlCol = obs1.gameObject.AddComponent<BoxCollider>();
            crawlCol.isTrigger = true;
            crawlCol.center = new Vector3(0f, 0.55f, 0f);
            crawlCol.size = new Vector3(1.10f, 1.30f, 2.30f);
            var crawlZone = obs1.gameObject.AddComponent<PrologueCrawlZone>();
            BuildReflect.SetObj(crawlZone, "textTable", so.TextTable);
            PrologueBlockoutUtil.CreateLabel(obs1, new Vector3(0f, 1.32f, 0f), "OBSTACULO 1 (Gateo [Ctrl])\nClaro 0.78m (0.74m vert.) x 0.85m", pal.LabelFont, 0.055f);

            var obs2 = new GameObject("Obstacle2_PushableLuggage");
            obs2.transform.SetParent(wreck, false);
            obs2.transform.localPosition = PrologueMetrics.LocalObstacle2;
            var obs2Col = obs2.AddComponent<BoxCollider>();
            obs2Col.center = new Vector3(0f, 0.40f, 0f);
            obs2Col.size = new Vector3(0.60f, 0.80f, 0.55f);
            PrologueBlockoutUtil.CreateBox(obs2.transform, "Blockout_Box", new Vector3(0f, 0.40f, 0f), new Vector3(0.60f, 0.80f, 0.55f), pal.Interactive, false, false);
            var slideSrc = PrologueHudBuilder.AddAudioSource(obs2, 1, null, false, false, 0.85f, 1f);
            var pushComp = obs2.AddComponent<ProloguePushableObstacle>();
            pushComp.Configure(director, so.TextTable as TextTableSO, slideSrc, audio.LuggageSlide);
            PrologueBlockoutUtil.CreateLabel(obs2.transform, new Vector3(0f, 1.05f, 0f), "OBSTACULO 2\n[E] Apartar equipaje", pal.LabelFont, 0.055f);

            var frontCp = new GameObject("SafeCheckpoint_FrontCabin").transform;
            frontCp.SetParent(wreck, false);
            frontCp.localPosition = new Vector3(0.15f, PrologueMetrics.BusFloorY + 0.02f, 4.20f);

            var wpB = new GameObject("Waypoint_PuntoB").transform;
            wpB.SetParent(wreck, false);
            wpB.localPosition = PrologueMetrics.LocalPuntoB;
            PrologueBlockoutUtil.CreateLabel(wpB, new Vector3(0f, 1.20f, 0f), "PUNTO B\nSalida del autobus", pal.LabelFont, 0.06f);

            return frontCp;
        }

        private static PrologueFaintTrigger BuildExteriorPathAndMarkers(Transform env, PrologueBlockoutUtil.BlockoutPalette pal, PrologueWreckDirector director)
        {
            var ext = new GameObject("Exterior_WreckPath").transform;
            ext.SetParent(env, false);

            var skid1 = PrologueBlockoutUtil.CreateBox(ext, "SkidMark_Impact_1", new Vector3(1.55f, 0.008f, 298.8f), new Vector3(0.32f, 0.01f, 5.20f), pal.Asphalt, false);
            skid1.transform.localEulerAngles = new Vector3(0f, -14f, 0f);
            var skid2 = PrologueBlockoutUtil.CreateBox(ext, "SkidMark_Impact_2", new Vector3(0.85f, 0.008f, 299.4f), new Vector3(0.32f, 0.01f, 4.80f), pal.Asphalt, false);
            skid2.transform.localEulerAngles = new Vector3(0f, -18f, 0f);

            PrologueBlockoutUtil.CreateBox(ext, "Debris_Luggage_1", new Vector3(-3.60f, 0.16f, 308.8f), new Vector3(0.65f, 0.32f, 0.45f), pal.BusSeat);
            PrologueBlockoutUtil.CreateBox(ext, "Debris_Luggage_2", new Vector3(4.40f, 0.18f, 309.6f), new Vector3(0.75f, 0.36f, 0.50f), pal.BusSeat);
            PrologueBlockoutUtil.CreateBox(ext, "Debris_Luggage_3", new Vector3(-3.10f, 0.14f, 312.4f), new Vector3(0.55f, 0.28f, 0.42f), pal.Accent);

            var trgC = PrologueBlockoutUtil.CreateBox(ext, "Trigger_PuntoC_Faint",
                PrologueMetrics.WorldTriggerCPos, new Vector3(4.00f, 1.80f, 2.50f), pal.Trigger, true, false);
            trgC.GetComponent<BoxCollider>().isTrigger = true;
            var faintTrg = trgC.AddComponent<PrologueFaintTrigger>();
            faintTrg.Configure(director);
            PrologueBlockoutUtil.CreateLabel(trgC.transform, new Vector3(0f, 1.25f, 0f), "PUNTO C\nTrigger Ojos Rojos + Tenabaris + Desmayo", pal.LabelFont, 0.07f);
            return faintTrg;
        }
    }
}
#endif