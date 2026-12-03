#if UNITY_EDITOR
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MUUKIA.BuildTools
{
    /// <summary>Builders regenerables para accidente, persecución guiada, criptas y cierre.</summary>
    public static class CH01S4SceneBuilder
    {
        public const string CrashDir = "Assets/_Project/Scenes/Chapter1/CH01_05_Crash";
        public const string CrashPath = CrashDir + "/CH01_05_Crash.unity";
        public const string PursuitDir = "Assets/_Project/Scenes/Chapter1/CH01_06_Pursuit";
        public const string PursuitPath = PursuitDir + "/CH01_06_Pursuit.unity";
        public const string CryptsDir = "Assets/_Project/Scenes/Chapter1/CH01_07_Crypts";
        public const string CryptsPath = CryptsDir + "/CH01_07_Crypts.unity";
        public const string EndDir = "Assets/_Project/Scenes/Chapter1/CH01_End";
        public const string EndPath = EndDir + "/CH01_End.unity";
        private const string PursuitNavPath = PursuitDir + "/CH01_06_Pursuit_NavMesh.asset";

        public static void BuildCrash(MaterialFactory.MaterialLibrary mats, CharacterFactory.CharacterLibrary chars,
            AudioFactory.AudioLibrary audio, ScriptableObjectFactory.SoLibrary so, InputActionAsset actions, Chapter1S4SoFactory.SoSet data)
        {
            BuildReflect.EnsureDir(CrashDir);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Transform env = Root("[CH01_05_Crash] Carretera y gasolinera", mats, new Vector3(-16f, 0f, -10f));
            CH01OutdoorSceneBuilder.Box(env, "Crash_Roadbed", new Vector3(0f, -0.18f, 8f), new Vector3(28f, 0.35f, 64f), mats.ConcreteBlock);
            CH01OutdoorSceneBuilder.Box(env, "Shoulder_West", new Vector3(-17f, -0.12f, 8f), new Vector3(6f, 0.25f, 64f), mats.PatioDirt);
            CH01OutdoorSceneBuilder.Box(env, "GasStation_Remnant", new Vector3(-17f, 1.8f, 6f), new Vector3(9f, 3.6f, 12f), mats.PlasterOchre);
            CH01OutdoorSceneBuilder.Box(env, "Statue_Pedestal_Restored", new Vector3(5f, 0.60f, 9f), new Vector3(2f, 1.2f, 2f), mats.ConcreteBlock);
            Transform pivot = new GameObject("Statue_Pivot_Restored").transform;
            pivot.SetParent(env, false); pivot.position = new Vector3(4f, 1.2f, 9f);
            Material stone = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Materials/Dev/Prologue/M_PR_Statue.mat");
            Transform statue = new GameObject("Statue_Visual_PrologueAsset").transform;
            statue.SetParent(pivot, false); statue.localPosition = Vector3.right;
            PrologueBlockoutUtil.BuildYaquiDancerSilhouette(statue, 6.5f, stone != null ? stone : mats.ConcreteBlock, null, false, false);
            foreach (Collider childCollider in statue.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(childCollider);
            CapsuleCollider statueCollider = pivot.gameObject.AddComponent<CapsuleCollider>();
            statueCollider.center = new Vector3(1f, 3.3f, 0f); statueCollider.height = 6.6f; statueCollider.radius = 0.55f;
            GameObject visual = statue.gameObject;
            var trigger = CH01OutdoorSceneBuilder.Box(env, "Trigger_StatueFall", new Vector3(0f, 1.2f, 7f), new Vector3(24f, 3f, 8f), null, true);
            trigger.AddComponent<StatueFallSequence>().Configure(
                AssetDatabase.LoadAssetAtPath<StatuePresentStateSO>("Assets/_Project/ScriptableObjects/Narrative/SO_StatuePresentState.asset"), pivot, visual);
            AddKinematicTriggerBody(trigger);
            CH01OutdoorSceneBuilder.ApplyOutdoorLighting("Crash_Dusk", new Color(1f, 0.56f, 0.37f));
            GameObject player = CH01ClinicSceneBuilder.BuildPlayerForScene(audio, chars, so, actions, out _);
            CH01OutdoorSceneBuilder.PlacePlayer(player, new Vector3(-12f, 0.05f, -13f), Vector3.forward, "SpawnPoint_Crash");
            CH01OutdoorSceneBuilder.BuildGameplayUI(so.TextTableMaster as TextTableSO, data.CrashObjective);
            CH01OutdoorSceneBuilder.AddExit(env, new Vector3(11f, 0.9f, 22f), SceneTransitionManager.SCENE_CH01_PURSUIT,
                "ch01_s5_crash_exit", data.CrashObjective.ObjectiveId);
            CH01V2RoadAndS4ArtPass.ApplyCrash(env, mats, null);
            SaveScene(scene, CrashPath);
        }

        public static void BuildPursuit(MaterialFactory.MaterialLibrary mats, AudioFactory.AudioLibrary audio,
            CharacterFactory.CharacterLibrary chars, ScriptableObjectFactory.SoLibrary so, InputActionAsset actions, Chapter1S4SoFactory.SoSet data)
        {
            BuildReflect.EnsureDir(PursuitDir);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Transform env = Root("[CH01_06_Pursuit] Ruta guiada", mats, new Vector3(-11f, 0f, -15f));
            CH01OutdoorSceneBuilder.Box(env, "Pursuit_Path", new Vector3(0f, -0.18f, 11f), new Vector3(14f, 0.35f, 68f), mats.ConcreteBlock);
            CH01OutdoorSceneBuilder.Box(env, "Pursuit_Wall_W", new Vector3(-8.2f, 2.1f, 11f), new Vector3(1.2f, 4.2f, 68f), mats.DesertRidge);
            CH01OutdoorSceneBuilder.Box(env, "Pursuit_Wall_E", new Vector3(8.2f, 2.1f, 11f), new Vector3(1.2f, 4.2f, 68f), mats.DesertRidge);
            AddDesertSilhouettes(env, mats);
            CH01OutdoorSceneBuilder.ApplyOutdoorLighting("Pursuit_BlueHour", new Color(0.42f, 0.50f, 0.72f));
            var surface = env.gameObject.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.BuildNavMesh();
            PersistNavMesh(surface);

            GameObject player = CH01ClinicSceneBuilder.BuildPlayerForScene(audio, chars, so, actions, out _);
            CH01OutdoorSceneBuilder.PlacePlayer(player, new Vector3(0f, 0.05f, -17f), Vector3.forward, "SpawnPoint_Pursuit");
            CH01OutdoorSceneBuilder.BuildGameplayUI(so.TextTableMaster as TextTableSO, data.PursuitObjective);
            Transform enemy = CreatePursuer(mats, new Vector3(0f, 0.05f, -8f));
            Transform[] route = new Transform[5];
            float[] routeZ = { -1f, 9f, 19f, 29f, 38f };
            for (int i = 0; i < routeZ.Length; i++) route[i] = Waypoint(env, "Pursuit_WP_" + i, new Vector3(0f, 0.05f, routeZ[i]));
            ChaseDirector director = enemy.GetComponent<ChaseDirector>();
            director.Configure(data.ChaseProfile, route, data.PursuitObjective.ObjectiveId);
            var start = CH01OutdoorSceneBuilder.Box(env, "Trigger_PursuitStart", new Vector3(0f, 1f, -13f), new Vector3(12f, 2.5f, 1.2f), null, true);
            start.AddComponent<ChaseStartTrigger>().Configure(director);
            AddKinematicTriggerBody(start);
            var finish = CH01OutdoorSceneBuilder.Box(env, "Trigger_PursuitEscape", new Vector3(0f, 1f, 41f), new Vector3(12f, 2.5f, 2f), null, true);
            finish.AddComponent<ChaseFinishTrigger>().Configure(director);
            AddKinematicTriggerBody(finish);
            CH01V2RoadAndS4ArtPass.ApplyPursuit(env, mats, null);
            BuildReflect.AssignSceneAudioMixerGroups();
            SaveScene(scene, PursuitPath);
        }

        public static void BuildCrypts(MaterialFactory.MaterialLibrary mats, AudioFactory.AudioLibrary audio,
            CharacterFactory.CharacterLibrary chars, ScriptableObjectFactory.SoLibrary so, InputActionAsset actions, Chapter1S4SoFactory.SoSet data)
        {
            BuildReflect.EnsureDir(CryptsDir);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Transform env = Root("[CH01_07_Crypts] Criptas blockout", mats, new Vector3(-8f, 0f, -15f));
            CH01OutdoorSceneBuilder.Box(env, "Crypts_Floor", new Vector3(0f, -0.18f, 10f), new Vector3(10f, 0.35f, 58f), mats.ConcretePatio);
            CH01OutdoorSceneBuilder.Box(env, "Crypts_Wall_W", new Vector3(-5.8f, 2.2f, 10f), new Vector3(0.5f, 4.4f, 58f), mats.PlasterHallway);
            CH01OutdoorSceneBuilder.Box(env, "Crypts_Wall_E", new Vector3(5.8f, 2.2f, 10f), new Vector3(0.5f, 4.4f, 58f), mats.PlasterHallway);
            for (int i = 0; i < 5; i++)
            {
                float z = -12f + i * 11f;
                CH01OutdoorSceneBuilder.Box(env, "Crypt_Niche_W_" + i, new Vector3(-3.9f, 1.55f, z), new Vector3(1.5f, 3.1f, 2.4f), mats.ConcreteBlock);
                CH01OutdoorSceneBuilder.Box(env, "Crypt_Niche_E_" + i, new Vector3(3.9f, 1.55f, z + 5f), new Vector3(1.5f, 3.1f, 2.4f), mats.ConcreteBlock);
            }
            for (int i = 0; i < 6; i++)
                CH01OutdoorSceneBuilder.Box(env, "Crypts_Ceiling_" + i, new Vector3(0f, 5.05f, -12f + i * 9.4f), new Vector3(10f, 0.35f, 6f), mats.ConcreteBlock);
            CH01OutdoorSceneBuilder.ApplyOutdoorLighting("Crypts_AmberGuide", new Color(0.54f, 0.43f, 0.29f));
            GameObject player = CH01ClinicSceneBuilder.BuildPlayerForScene(audio, chars, so, actions, out _);
            CH01OutdoorSceneBuilder.PlacePlayer(player, new Vector3(0f, 0.05f, -15f), Vector3.forward, "SpawnPoint_Crypts");
            CH01OutdoorSceneBuilder.BuildGameplayUI(so.TextTableMaster as TextTableSO, data.CryptsObjective);
            Light[] routeLights = CreateRouteLights(env, mats, 6);
            var explorer = new GameObject("[CH01_07_Crypts] Explorer").AddComponent<CryptsExplorer>();
            explorer.Configure(data.CryptsLighting, routeLights);
            AddBatteryPickup(env, "BatteryPickup_Crypts_A", new Vector3(-2f, 0.7f, 1f), so, mats);
            AddBatteryPickup(env, "BatteryPickup_Crypts_B", new Vector3(2f, 0.7f, 23f), so, mats);
            CH01OutdoorSceneBuilder.AddExit(env, new Vector3(0f, 0.9f, 34f), SceneTransitionManager.SCENE_CH01_END,
                "ch01_s7_crypts_exit", data.CryptsObjective.ObjectiveId);
            CH01V2RoadAndS4ArtPass.ApplyCrypts(env, mats);
            SaveScene(scene, CryptsPath);
        }

        public static void BuildEnd(MaterialFactory.MaterialLibrary mats, AudioFactory.AudioLibrary audio,
            CharacterFactory.CharacterLibrary chars, ScriptableObjectFactory.SoLibrary so, InputActionAsset actions, Chapter1S4SoFactory.SoSet data)
        {
            BuildReflect.EnsureDir(EndDir);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Transform env = Root("[CH01_End] Umbral", mats, new Vector3(-8f, 0f, -8f));
            CH01OutdoorSceneBuilder.Box(env, "Crypts_Threshold", new Vector3(0f, -0.18f, 2f), new Vector3(12f, 0.35f, 20f), mats.ConcretePatio);
            CH01OutdoorSceneBuilder.Box(env, "Threshold_Wall_L", new Vector3(-6.2f, 2f, 3f), new Vector3(0.5f, 4f, 18f), mats.PlasterHallway);
            CH01OutdoorSceneBuilder.Box(env, "Threshold_Wall_R", new Vector3(6.2f, 2f, 3f), new Vector3(0.5f, 4f, 18f), mats.PlasterHallway);
            CH01OutdoorSceneBuilder.ApplyOutdoorLighting("ChapterEnd_Threshold", new Color(0.40f, 0.31f, 0.26f));
            GameObject player = CH01ClinicSceneBuilder.BuildPlayerForScene(audio, chars, so, actions, out _);
            CH01OutdoorSceneBuilder.PlacePlayer(player, new Vector3(0f, 0.05f, -6f), Vector3.forward, "SpawnPoint_ChapterEnd");
            BuildEndUI(out CanvasGroup black, out TMP_Text credits, so.TextTableMaster as TextTableSO);
            AudioSource sound = new GameObject("Audio_Tenabaris_Placeholder").AddComponent<AudioSource>();
            sound.loop = true; sound.playOnAwake = false;
            var end = new GameObject("[CH01_End] Sequence").AddComponent<ChapterEndSequence>();
            end.Configure(data.SofiVoice, sound, PrologueAudioFactory.BuildAll().TenabarisLoop, black, credits, so.TextTableMaster as TextTableSO);
            CH01V2RoadAndS4ArtPass.ApplyEnd(env, mats);
            BuildReflect.AssignSceneAudioMixerGroups();
            SaveScene(scene, EndPath);
        }

        private static Transform Root(string name, MaterialFactory.MaterialLibrary mats, Vector3 referencePosition)
        {
            Transform root = new GameObject(name).transform;
            SceneMigrationUtil.CreateMetricReferenceGauges(root, referencePosition, mats.ConcreteBlock);
            return root;
        }

        private static Transform Waypoint(Transform parent, string name, Vector3 pos)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false); go.transform.position = pos;
            go.hideFlags = HideFlags.HideInHierarchy;
            return go.transform;
        }

        private static Transform CreatePursuer(MaterialFactory.MaterialLibrary mats, Vector3 position)
        {
            GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            enemy.name = "Shadow_Pursuer_Abstract_NoCulturalInsignia"; enemy.transform.position = position; enemy.transform.localScale = new Vector3(0.72f, 0.95f, 0.72f);
            Renderer renderer = enemy.GetComponent<Renderer>(); if (renderer != null) renderer.sharedMaterial = mats.WoodDark;
            NavMeshAgent agent = enemy.AddComponent<NavMeshAgent>(); agent.radius = 0.34f; agent.height = 1.8f; agent.speed = 2.65f; agent.acceleration = 7f;
            enemy.AddComponent<ChaseDirector>();
            return enemy.transform;
        }

        private static void AddDesertSilhouettes(Transform env, MaterialFactory.MaterialLibrary mats)
        {
            for (int i = 0; i < 10; i++)
            {
                float z = -11f + i * 5.2f;
                CH01OutdoorSceneBuilder.Box(env, "Ridge_W_" + i, new Vector3(-12f - (i % 2) * 1.4f, 2f + (i % 3), z), new Vector3(6f, 5f + (i % 3), 8f), mats.DesertRidge);
                CH01OutdoorSceneBuilder.Box(env, "Ridge_E_" + i, new Vector3(12f + (i % 2), 2f + (i % 2), z + 2f), new Vector3(6f, 5f, 8f), mats.DesertRidge);
            }
        }

        private static Light[] CreateRouteLights(Transform env, MaterialFactory.MaterialLibrary mats, int count)
        {
            var lights = new Light[count];
            for (int i = 0; i < count; i++)
            {
                float z = -12f + i * 9.4f;
                GameObject lamp = new GameObject("Crypts_GuideLight_" + i); lamp.transform.SetParent(env, false); lamp.transform.position = new Vector3(0f, 2.7f, z);
                Light light = lamp.AddComponent<Light>(); light.type = LightType.Point; light.range = 9f; light.intensity = 1.15f; light.color = new Color(1f, 0.72f, 0.42f); light.shadows = LightShadows.None;
                lights[i] = light;
                CH01OutdoorSceneBuilder.Spawn(env, "Crypts_GuideMarker_" + i, new Vector3(0f, 0.05f, z), new Vector3(0.22f, 0.12f, 0.22f), mats.PillAmber);
                Collider markerCollider = env.Find("Crypts_GuideMarker_" + i)?.GetComponent<Collider>();
                if (markerCollider != null) markerCollider.isTrigger = true;
            }
            return lights;
        }

        private static void AddBatteryPickup(Transform root, string name, Vector3 pos, ScriptableObjectFactory.SoLibrary so, MaterialFactory.MaterialLibrary mats)
        {
            GameObject pickup = CH01OutdoorSceneBuilder.Spawn(root, name, pos, new Vector3(0.25f, 0.48f, 0.22f), mats.CamcorderBody);
            pickup.AddComponent<BatteryPickupInteractable>().Configure(so.TextTableMaster as TextTableSO, null, 1);
        }

        private static void BuildEndUI(out CanvasGroup group, out TMP_Text credits, TextTableSO table)
        {
            Canvas canvas = UIBuilderUtil.CreateOverlayCanvas("Canvas_CH01_End", 30);
            var subtitles = new GameObject("Panel_EndSubtitles", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            subtitles.transform.SetParent(canvas.transform, false);
            RectTransform subRect = subtitles.GetComponent<RectTransform>(); subRect.anchorMin = new Vector2(0.1f, 0.08f); subRect.anchorMax = new Vector2(0.9f, 0.28f); subRect.offsetMin = Vector2.zero; subRect.offsetMax = Vector2.zero;
            subtitles.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.72f);
            TMP_FontAsset font = UIBuilderUtil.LoadBodyFont();
            TMP_Text speaker = AddEndText(subtitles.transform, "Speaker", font, 14f, new Vector2(0f, 26f), new Vector2(900f, 28f));
            TMP_Text line = AddEndText(subtitles.transform, "Line", font, 20f, new Vector2(0f, -10f), new Vector2(1000f, 58f));
            DialogueManager dialogue = subtitles.AddComponent<DialogueManager>();
            BuildReflect.SetObj(dialogue, "dialogueCanvasGroup", subtitles.GetComponent<CanvasGroup>());
            BuildReflect.SetObj(dialogue, "speakerTextTMP", speaker);
            BuildReflect.SetObj(dialogue, "contentTextTMP", line);
            var black = new GameObject("BlackScreen", typeof(RectTransform), typeof(Image), typeof(CanvasGroup)); black.transform.SetParent(canvas.transform, false);
            RectTransform rect = black.GetComponent<RectTransform>(); rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
            black.GetComponent<Image>().color = Color.black; group = black.GetComponent<CanvasGroup>(); group.alpha = 0f; group.blocksRaycasts = true;
            var textGo = new GameObject("ChapterCredits", typeof(RectTransform), typeof(TextMeshProUGUI)); textGo.transform.SetParent(black.transform, false);
            RectTransform tr = textGo.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0.15f, 0.25f); tr.anchorMax = new Vector2(0.85f, 0.75f); tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            credits = textGo.GetComponent<TMP_Text>(); credits.font = UIBuilderUtil.LoadBodyFont(); credits.fontSize = 28f; credits.color = new Color(0.9f, 0.86f, 0.78f); credits.alignment = TextAlignmentOptions.Center; credits.text = string.Empty;
        }

        private static TMP_Text AddEndText(Transform parent, string name, TMP_FontAsset font, float size, Vector2 position, Vector2 dimensions)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI)); go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>(); rect.anchoredPosition = position; rect.sizeDelta = dimensions;
            TMP_Text text = go.GetComponent<TMP_Text>(); text.font = font; text.fontSize = size;
            text.color = new Color(0.92f, 0.88f, 0.81f); text.alignment = TextAlignmentOptions.Center; text.raycastTarget = false;
            return text;
        }

        private static void PersistNavMesh(NavMeshSurface surface)
        {
            NavMeshData generated = surface.navMeshData;
            if (generated == null) throw new System.InvalidOperationException("CH01_06_Pursuit: NavMeshSurface no generó NavMeshData.");
            NavMeshData existing = AssetDatabase.LoadAssetAtPath<NavMeshData>(PursuitNavPath);
            if (existing == null) AssetDatabase.CreateAsset(generated, PursuitNavPath);
            else
            {
                EditorUtility.CopySerialized(generated, existing);
                surface.RemoveData(); surface.navMeshData = existing; surface.AddData();
                Object.DestroyImmediate(generated);
            }
            EditorUtility.SetDirty(surface); AssetDatabase.SaveAssets();
        }

        private static void AddKinematicTriggerBody(GameObject trigger)
        {
            Rigidbody body = trigger.AddComponent<Rigidbody>(); body.isKinematic = true; body.useGravity = false;
        }

        private static void SaveScene(Scene scene, string path)
        {
            BuildReflect.AssignSceneAudioMixerGroups();
            EditorSceneManager.SaveScene(scene, path);
        }
    }
}
#endif
