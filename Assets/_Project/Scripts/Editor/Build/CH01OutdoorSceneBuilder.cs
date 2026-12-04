#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MUUKIA.BuildTools
{
    /// <summary>Builders regenerables de CH01_03_Road y CH01_04_Obregon.</summary>
    public static class CH01OutdoorSceneBuilder
    {
        public const string RoadDir = "Assets/_Project/Scenes/Chapter1/CH01_03_Road";
        public const string RoadPath = RoadDir + "/CH01_03_Road.unity";
        public const string ObregonDir = "Assets/_Project/Scenes/Chapter1/CH01_04_Obregon";
        public const string ObregonPath = ObregonDir + "/CH01_04_Obregon.unity";

        public static void BuildRoad(MaterialFactory.MaterialLibrary mats, AudioFactory.AudioLibrary audio,
            CharacterFactory.CharacterLibrary chars, ScriptableObjectFactory.SoLibrary so,
            InputActionAsset actions, Chapter1S3SoFactory.SoSet s3)
        {
            BuildReflect.EnsureDir(RoadDir);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var env = new GameObject("[CH01_03_Road] Blockout").transform;
            SceneMigrationUtil.CreateMetricReferenceGauges(env, new Vector3(-10f, 0f, -6f), mats.ConcreteBlock);
            Box(env, "Highway_Roadbed", new Vector3(0f, -0.18f, 18f), new Vector3(12f, 0.35f, 104f), mats.ConcreteBlock);
            Box(env, "Shoulder_West", new Vector3(-8f, -0.12f, 18f), new Vector3(4f, 0.25f, 104f), mats.PatioDirt);
            Box(env, "Shoulder_East", new Vector3(8f, -0.12f, 18f), new Vector3(4f, 0.25f, 104f), mats.PatioDirt);
            for (int i = 0; i < 8; i++)
            {
                float z = -24f + i * 12f;
                Box(env, "Road_Marker_" + i, new Vector3(0f, 0.015f, z), new Vector3(0.10f, 0.03f, 3.0f), mats.PaperPrinted, trigger: true);
                Spawn(env, "UtilityPole_W", new Vector3(-10f, 0f, z + 4f), new Vector3(0.35f, 5f, 0.35f), mats.MesquiteBark);
                Spawn(env, "UtilityPole_E", new Vector3(10f, 0f, z + 10f), new Vector3(0.35f, 5f, 0.35f), mats.MesquiteBark);
            }
            CreateRoadHorizon(env, mats);
            ApplyOutdoorLighting("Road_Sonora_Lighting", new Color(1f, 0.78f, 0.55f));

            GameObject player = CH01ClinicSceneBuilder.BuildPlayerForScene(audio, chars, so, actions, out Camera cam);
            PlacePlayer(player, new Vector3(0f, 0.05f, -28f), new Vector3(0f, 0f, 1f), "SpawnPoint_Road");
            BuildGameplayUI(so.TextTableMaster as TextTableSO, s3.RoadObjective);
            AddExit(env, new Vector3(0f, 0.9f, 61f), SceneTransitionManager.SCENE_CH01_OBREGON,
                "ch01_03_road_end", s3.RoadObjective.ObjectiveId);
            CH01V2RoadAndS4ArtPass.ApplyRoad(env, mats, null);
            BuildReflect.AssignSceneAudioMixerGroups();
            EditorSceneManager.SaveScene(scene, RoadPath);
        }

        public static void BuildObregon(MaterialFactory.MaterialLibrary mats, AudioFactory.AudioLibrary audio,
            CharacterFactory.CharacterLibrary chars, PrefabFactory_Props.PropsPrefabLibrary props,
            ScriptableObjectFactory.SoLibrary so, InputActionAsset actions, Chapter1S3SoFactory.SoSet s3)
        {
            BuildReflect.EnsureDir(ObregonDir);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var env = new GameObject("[CH01_04_Obregon] Blockout").transform;
            SceneMigrationUtil.CreateMetricReferenceGauges(env, new Vector3(-17f, 0f, -10f), mats.ConcreteBlock);
            Box(env, "Street_Surface", new Vector3(0f, -0.18f, 0f), new Vector3(48f, 0.35f, 48f), mats.ConcretePatio);
            BuildStreetFacades(env, mats);
            GameObject accessBarrier = BuildCrimePerimeter(env, mats);
            BuildCastlePlaceholder(env, mats);
            ApplyOutdoorLighting("Obregon_Afternoon_Lighting", new Color(1f, 0.67f, 0.43f));

            GameObject player = CH01ClinicSceneBuilder.BuildPlayerForScene(audio, chars, so, actions, out Camera cam);
            PlacePlayer(player, new Vector3(-13f, 0.05f, -14f), new Vector3(1f, 0f, 0.35f), "SpawnPoint_Obregon");
            BuildGameplayUI(so.TextTableMaster as TextTableSO, s3.ObregonObjective);

            GameObject neighbor = SpawnCharacter(null, env, "Vecino", new Vector3(-4f, 0f, 1f), new Vector3(1f, 0f, 0f));
            NeighborNPC npc = neighbor.AddComponent<NeighborNPC>();
            npc.Configure(s3.NeighborDialogue as DialogueSequenceSO, so.TextTableMaster as TextTableSO);
            AddEvidence(env, "evidence_obregon_perimeter", new Vector3(-7f, 1.2f, 5f), mats.MetalRustCorrugated, s3.ObregonObjective, "ch01_s4_evidence_perimeter");
            AddEvidence(env, "evidence_obregon_site_marker", new Vector3(7f, 1.2f, -2f), mats.PaperPrinted, s3.ObregonObjective, "ch01_s4_evidence_marker");
            AddExit(env, new Vector3(19f, 0.9f, 17f), SceneTransitionManager.SCENE_CH01_CRASH,
                "ch01_04_obregon_end", s3.ObregonObjective.ObjectiveId);

            ObregonSceneConfigSO config = AssetDatabase.LoadAssetAtPath<ObregonSceneConfigSO>(Chapter1S3SoFactory.ObregonConfigPath);
            var configHost = new GameObject("[CH01_04_Obregon] Config");
            GameObject victimPlaceholder = Spawn(env, "Victim_PLACEHOLDER_NoBody", new Vector3(2f, 0.08f, 1.5f), new Vector3(1.2f, 0.14f, 0.7f), mats.MetalBrushed);
            Collider victimCollider = victimPlaceholder.GetComponent<Collider>();
            if (victimCollider != null) victimCollider.isTrigger = true;
            configHost.AddComponent<ObregonSceneConfigHolder>().Configure(config, accessBarrier, victimPlaceholder);
            CH01V2RoadAndS4ArtPass.ApplyObregon(env, mats, props);
            BuildReflect.AssignSceneAudioMixerGroups();
            EditorSceneManager.SaveScene(scene, ObregonPath);
        }

        private static void BuildStreetFacades(Transform root, MaterialFactory.MaterialLibrary mats)
        {
            Box(root, "Facade_North_1", new Vector3(-15f, 2f, 19f), new Vector3(12f, 4f, 4f), mats.PlasterOchre);
            Box(root, "Facade_North_2", new Vector3(2f, 2.3f, 20f), new Vector3(17f, 4.6f, 3f), mats.PlasterHallway);
            Box(root, "Facade_East_1", new Vector3(22f, 2f, 2f), new Vector3(4f, 4f, 28f), mats.PlasterOchre);
            Box(root, "Facade_South_1", new Vector3(-16f, 1.8f, -19f), new Vector3(10f, 3.6f, 3f), mats.PlasterHallway);
            for (int i = 0; i < 8; i++)
            {
                float x = -18f + i * 5f;
                Box(root, "Facade_Window_" + i, new Vector3(x, 2.2f, 16.85f), new Vector3(1.2f, 1.4f, 0.12f), mats.WindowGlass, trigger: false);
            }
            LabelBlock(root, "StreetName_FernandoMontesDeOca", new Vector3(-11f, 2.0f, 15.8f), mats.MetalBrushed);
        }

        private static GameObject BuildCrimePerimeter(Transform root, MaterialFactory.MaterialLibrary mats)
        {
            for (int i = 0; i < 9; i++)
            {
                float x = -9f + i * 2.25f;
                Box(root, "PoliceLine_Post_" + i, new Vector3(x, 0.8f, 7f), new Vector3(0.08f, 1.6f, 0.08f), mats.MetalBrushed);
            }
            Box(root, "PoliceLine_Tape", new Vector3(0f, 1.3f, 7f), new Vector3(20f, 0.08f, 0.10f), mats.PillAmber);
            var marker = Spawn(root, "EvidenceMarker_Generic", new Vector3(4f, 0.10f, 0f), new Vector3(0.45f, 0.20f, 0.45f), mats.PaperPrinted);
            marker.name = "EvidenceMarker_Configurable_NoBody";
            return Box(root, "Site_Access_Blockout", new Vector3(0f, 1f, 9.5f), new Vector3(8f, 2f, 0.4f), mats.WoodDark);
        }

        private static void BuildCastlePlaceholder(Transform root, MaterialFactory.MaterialLibrary mats)
        {
            var place = new GameObject("Location_Castillo_PLACEHOLDER");
            place.transform.SetParent(root, false);
            place.transform.position = new Vector3(13f, 0f, 5f);
            var volume = place.AddComponent<BoxCollider>();
            volume.size = new Vector3(11f, 8f, 13f);
            volume.isTrigger = true;
            var visible = Spawn(place.transform, "BlockoutVolume_Visual", new Vector3(0f, 3.5f, 0f), new Vector3(11f, 7f, 13f), mats.MetalRustCorrugated);
            visible.transform.localPosition = new Vector3(0f, 3.5f, 0f);
            foreach (Collider collider in place.GetComponentsInChildren<Collider>())
                if (collider.gameObject != place) Object.DestroyImmediate(collider);
            BuildReflect.SetBool(place.AddComponent<PlaceholderLocationMarker>(), "isReplaceable", true);
        }

        private static void CreateRoadHorizon(Transform root, MaterialFactory.MaterialLibrary mats)
        {
            Box(root, "Distant_Ridge_W", new Vector3(-35f, 4f, 15f), new Vector3(28f, 8f, 140f), mats.DesertRidge);
            Box(root, "Distant_Ridge_E", new Vector3(35f, 3f, 22f), new Vector3(25f, 6f, 128f), mats.DesertRidge);
            Box(root, "Sign_Hermosillo_Obregon", new Vector3(4.5f, 2.3f, 53f), new Vector3(2.4f, 1.2f, 0.22f), mats.WoodDark);
        }

        public static void BuildGameplayUI(TextTableSO table, ObjectiveDefinitionSO objective)
        {
            Canvas canvas = UIBuilderUtil.CreateOverlayCanvas("Canvas_CH01_OutdoorHUD", 20);
            canvas.gameObject.AddComponent<PlayerHUD>();
            TMP_FontAsset font = UIBuilderUtil.LoadBodyFont();
            var objPanel = new GameObject("Panel_Objective", typeof(RectTransform), typeof(CanvasGroup));
            objPanel.transform.SetParent(canvas.transform, false);
            var rt = objPanel.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f); rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f); rt.anchoredPosition = new Vector2(36f, -32f); rt.sizeDelta = new Vector2(400f, 76f);
            var hud = objPanel.AddComponent<ObjectiveHUD>();
            TMP_Text header = AddText(objPanel.transform, "Header", font, "OBJETIVO", 12f, new Vector2(0f, 20f), new Vector2(380f, 20f));
            TMP_Text body = AddText(objPanel.transform, "Description", font, "", 18f, new Vector2(0f, -8f), new Vector2(380f, 38f));
            BuildReflect.SetObj(hud, "canvasGroup", objPanel.GetComponent<CanvasGroup>());
            BuildReflect.SetObj(hud, "headerText", header);
            BuildReflect.SetObj(hud, "descriptionText", body);

            var dialogue = new GameObject("Panel_Subtitles", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            dialogue.transform.SetParent(canvas.transform, false);
            dialogue.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -260f);
            dialogue.GetComponent<RectTransform>().sizeDelta = new Vector2(760f, 86f);
            dialogue.GetComponent<Image>().color = new Color(0.02f, 0.02f, 0.02f, 0.70f);
            TMP_Text speaker = AddText(dialogue.transform, "Speaker", font, "", 13f, new Vector2(0f, 23f), new Vector2(720f, 22f));
            TMP_Text line = AddText(dialogue.transform, "Line", font, "", 19f, new Vector2(0f, -10f), new Vector2(720f, 52f));
            var manager = dialogue.AddComponent<DialogueManager>();
            BuildReflect.SetObj(manager, "dialogueCanvasGroup", dialogue.GetComponent<CanvasGroup>());
            BuildReflect.SetObj(manager, "speakerTextTMP", speaker);
            BuildReflect.SetObj(manager, "contentTextTMP", line);

            var init = new GameObject("[CH01] ObjectiveOnEnter").AddComponent<ChapterObjectiveOnEnter>();
            init.Configure(objective);
        }

        private static TMP_Text AddText(Transform parent, string name, TMP_FontAsset font, string text, float size, Vector2 pos, Vector2 dimensions)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = dimensions;
            TMP_Text tmp = go.GetComponent<TMP_Text>();
            if (font != null) tmp.font = font;
            tmp.text = text; tmp.fontSize = size; tmp.color = new Color(0.92f, 0.89f, 0.84f);
            tmp.alignment = TextAlignmentOptions.Center; tmp.raycastTarget = false;
            return tmp;
        }

        public static void AddExit(Transform root, Vector3 pos, string target, string checkpoint, string objectiveId)
        {
            var exit = new GameObject("Exit_To_" + target);
            exit.transform.SetParent(root, false);
            exit.transform.position = pos;
            var col = exit.AddComponent<BoxCollider>(); col.size = new Vector3(3f, 2f, 2.5f);
            var interact = exit.AddComponent<ChapterSceneExitInteractable>();
            interact.Configure(target, checkpoint, objectiveId);
        }

        private static void AddEvidence(Transform root, string id, Vector3 pos, Material material,
            ObjectiveDefinitionSO objective, string flag)
        {
            var target = Spawn(root, id, pos, new Vector3(0.7f, 0.6f, 0.16f), material);
            target.AddComponent<EvidenceTarget>().Configure(id, completeObj: objective, flag: flag, focusSec: 0.65f, maxDist: 24f);
        }

        private static GameObject SpawnCharacter(GameObject prefab, Transform parent, string name, Vector3 position, Vector3 forward)
        {
            GameObject go;
            if (prefab != null)
            {
                go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            }
            else
            {
                go = new GameObject(name);
                CharacterVisualSpec spec = CharacterStyleKit.GetPreset("Neighbor");
                CharacterRigHierarchy rig = CharacterStyleKit.BuildRiggedHierarchy(go.transform, "Visual", spec);
                CharacterStyleKit.AttachControllerAndAnchor(go, rig, spec, "speaker.neighbor", "VECINO", allowHeadLook: true);
                CapsuleCollider cap = go.AddComponent<CapsuleCollider>();
                cap.center = new Vector3(0f, spec.HeightMeters * 0.5f, 0f);
                cap.radius = 0.28f;
                cap.height = spec.HeightMeters;
            }
            go.name = name; go.transform.SetParent(parent, false); go.transform.position = position;
            if (forward.sqrMagnitude > 0.01f) go.transform.rotation = Quaternion.LookRotation(forward.normalized);
            foreach (Collider c in go.GetComponentsInChildren<Collider>()) if (c != null && !c.isTrigger) c.enabled = true;
            return go;
        }

        public static void PlacePlayer(GameObject player, Vector3 position, Vector3 forward, string spawnName)
        {
            player.transform.position = position;
            if (forward.sqrMagnitude > 0.01f) player.transform.rotation = Quaternion.LookRotation(forward.normalized);
            SpawnPoint spawn = Object.FindAnyObjectByType<SpawnPoint>();
            if (spawn != null)
            {
                spawn.name = spawnName; spawn.transform.SetPositionAndRotation(position, player.transform.rotation);
            }
        }

        public static void ApplyOutdoorLighting(string profileName, Color sunColor)
        {
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.19f, 0.16f, 0.13f);
            RenderSettings.ambientEquatorColor = new Color(0.12f, 0.10f, 0.08f);
            RenderSettings.ambientGroundColor = new Color(0.06f, 0.05f, 0.04f);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.32f, 0.25f, 0.19f); RenderSettings.fogDensity = 0.006f;
            var light = new GameObject("Sun_" + profileName).AddComponent<Light>();
            light.type = LightType.Directional; light.color = sunColor; light.intensity = 2.1f;
            light.shadows = LightShadows.Soft;
            light.transform.rotation = Quaternion.Euler(28f, 125f, 0f);
            RenderSettings.sun = light;
        }

        private static void LabelBlock(Transform parent, string name, Vector3 pos, Material mat)
        {
            Box(parent, name, pos, new Vector3(2.2f, 0.55f, 0.15f), mat);
        }

        public static GameObject Spawn(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name; go.transform.SetParent(parent, false); go.transform.position = pos; go.transform.localScale = scale;
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        public static GameObject Box(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, bool trigger = false)
        {
            GameObject go = Spawn(parent, name, pos, scale, mat);
            if (trigger)
            {
                BoxCollider box = go.GetComponent<BoxCollider>(); if (box != null) box.isTrigger = true;
                if (mat == null)
                {
                    Renderer mr = go.GetComponent<Renderer>();
                    if (mr != null) Object.DestroyImmediate(mr);
                    MeshFilter mf = go.GetComponent<MeshFilter>();
                    if (mf != null) Object.DestroyImmediate(mf);
                }
            }
            return go;
        }
    }
}
#endif
