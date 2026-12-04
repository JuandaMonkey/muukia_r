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

        public static void BuildCrash(MaterialFactory.MaterialLibrary mats, CharacterFactory.CharacterLibrary chars,
            AudioFactory.AudioLibrary audio, ScriptableObjectFactory.SoLibrary so, InputActionAsset actions, Chapter1S4SoFactory.SoSet data)
        {
            BuildReflect.EnsureDir(CrashDir);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Transform env = Root("[CH01_05_Crash] Carretera y gasolinera", mats, new Vector3(-16f, 0f, -10f));
            CH01OutdoorSceneBuilder.Box(env, "Crash_Roadbed", new Vector3(0f, -0.18f, 8f), new Vector3(28f, 0.35f, 64f), mats.ConcreteBlock);
            CH01OutdoorSceneBuilder.Box(env, "Shoulder_West", new Vector3(-17f, -0.12f, 8f), new Vector3(6f, 0.25f, 64f), mats.PatioDirt);
            CH01OutdoorSceneBuilder.Box(env, "GasStation_Remnant", new Vector3(-17f, 1.8f, 6f), new Vector3(9f, 3.6f, 12f), mats.PlasterOchre);
            CH01OutdoorSceneBuilder.Box(env, "Statue_Pedestal_Restored", new Vector3(4.2f, 0.60f, 16.0f), new Vector3(2f, 1.2f, 2f), mats.ConcreteBlock);
            Transform pivot = new GameObject("Statue_Pivot_Restored").transform;
            pivot.SetParent(env, false); pivot.position = new Vector3(3.8f, 1.2f, 16.0f);
            Material stone = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Materials/Dev/Prologue/M_PR_Statue.mat");
            Transform statue = new GameObject("Statue_Visual_PrologueAsset").transform;
            statue.SetParent(pivot, false); statue.localPosition = new Vector3(0.4f, 0f, 0f);
            if (PrologueArtPassUtil.LoadStyleAndMaterials(out _, out PrologueMaterialLibrarySO pMats) && pMats != null)
                PrologueYaquiDancerVisualBuilder.BuildStatueVisual(statue, 6.5f, pMats);
            else
                PrologueBlockoutUtil.BuildYaquiDancerSilhouette(statue, 6.5f, stone != null ? stone : mats.ConcreteBlock, null, false, false);
            foreach (Collider childCollider in statue.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(childCollider);
            CapsuleCollider statueCollider = pivot.gameObject.AddComponent<CapsuleCollider>();
            statueCollider.center = new Vector3(0.4f, 3.3f, 0f); statueCollider.height = 6.6f; statueCollider.radius = 0.55f;
            GameObject visual = statue.gameObject;
            var trigger = CH01OutdoorSceneBuilder.Box(env, "Trigger_StatueFall", new Vector3(0f, 1.2f, 7f), new Vector3(24f, 3f, 8f), null, true);
            var fallSeq = trigger.AddComponent<StatueFallSequence>();
            fallSeq.Configure(
                AssetDatabase.LoadAssetAtPath<StatuePresentStateSO>("Assets/_Project/ScriptableObjects/Narrative/SO_StatuePresentState.asset"), pivot, visual);
            AddKinematicTriggerBody(trigger);
            CH01OutdoorSceneBuilder.ApplyOutdoorLighting("Crash_Dusk", new Color(1f, 0.56f, 0.37f));

            // Sedán de Gustavo con asientos interiores y faros encendidos circulando hacia la estatua
            var sedanGo = new GameObject("Veh_Gustavo_Crash_Sedan");
            sedanGo.transform.SetParent(env, false);
            sedanGo.transform.SetPositionAndRotation(new Vector3(0f, 0.02f, -18f), Quaternion.identity);
            var sedanVis = new GameObject("Visual").transform;
            sedanVis.SetParent(sedanGo.transform, false);
            VehicleStyleKit.BuildDetailedSedanVisual(sedanVis, mats.CarPaint, mats.CarRubber, mats.CarGlass, mats.CarChrome, false, false);
            foreach (float hx in new[] { -0.62f, 0.62f })
            {
                var hl = new GameObject($"Crash_Headlight_{hx:F1}").AddComponent<Light>();
                hl.transform.SetParent(sedanGo.transform, false);
                hl.transform.localPosition = new Vector3(hx, 0.65f, 2.24f);
                hl.type = LightType.Spot; hl.range = 34f; hl.spotAngle = 58f; hl.intensity = 7.5f;
                hl.color = new Color(1f, 0.94f, 0.80f); hl.shadows = LightShadows.None;
            }

            GameObject player = CH01ClinicSceneBuilder.BuildPlayerForScene(audio, chars, so, actions, out Camera crashCam);
            CH01OutdoorSceneBuilder.PlacePlayer(player, new Vector3(-12f, 0.05f, -13f), Vector3.forward, "SpawnPoint_Crash");
            player.transform.SetParent(sedanGo.transform, false);
            player.transform.localPosition = new Vector3(-0.38f, -0.44f, 0.06f);
            player.transform.localRotation = Quaternion.identity;

            Canvas blackCanvas = UIBuilderUtil.CreateOverlayCanvas("Canvas_Crash_Blackout", 80);
            var blackPanel = new GameObject("Panel_CrashBlackout", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            blackPanel.transform.SetParent(blackCanvas.transform, false);
            RectTransform brt = blackPanel.GetComponent<RectTransform>();
            brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one; brt.offsetMin = Vector2.zero; brt.offsetMax = Vector2.zero;
            blackPanel.GetComponent<Image>().color = Color.black;
            var blackCg = blackPanel.GetComponent<CanvasGroup>();
            blackCg.alpha = 0f;

            BuildReflect.EnsureDir(CrashDir + "/Audio");
            AudioClip crashClip = ObregonDataAndAudioBuilder.EnsureClip(CrashDir + "/Audio/AUD_Crash_StatueImpact.wav", 1.5f, false, 505, false, (t, r) =>
            {
                float boom = Mathf.Sin(t * 2f * Mathf.PI * 52f * Mathf.Exp(-t * 4.5f)) * Mathf.Exp(-t * 3.8f) * 0.72f;
                float crunch = ((float)r.NextDouble() * 2f - 1f) * Mathf.Exp(-t * 6.5f) * 0.58f;
                float ring = t > 0.15f ? Mathf.Sin(t * 2f * Mathf.PI * 1950f) * Mathf.Exp(-(t - 0.15f) * 1.9f) * 0.14f : 0f;
                return Mathf.Clamp(boom + crunch + ring, -0.95f, 0.95f);
            });
            var engSrc = sedanGo.AddComponent<AudioSource>(); engSrc.playOnAwake = false; engSrc.spatialBlend = 0f;
            var sfxSrc = sedanGo.AddComponent<AudioSource>(); sfxSrc.playOnAwake = false; sfxSrc.spatialBlend = 0f;
            fallSeq.ConfigureCarCrash(sedanGo.transform, player.transform, player.GetComponent<PlayerMovement>(),
                player.GetComponent<PlayerLook>(), crashCam, blackCg, engSrc, sfxSrc, audio.CarEngineIdle, crashClip);

            CH01OutdoorSceneBuilder.BuildGameplayUI(so.TextTableMaster as TextTableSO, data.CrashObjective);
            CH01OutdoorSceneBuilder.AddExit(env, new Vector3(11f, 0.9f, 22f), SceneTransitionManager.SCENE_CH01_PURSUIT,
                "ch01_s5_crash_exit", data.CrashObjective.ObjectiveId);
            CH01V2RoadAndS4ArtPass.ApplyCrash(env, mats, null);
            SaveScene(scene, CrashPath);
        }

        public static void BuildPursuit(MaterialFactory.MaterialLibrary mats, AudioFactory.AudioLibrary audio,
            CharacterFactory.CharacterLibrary chars, ScriptableObjectFactory.SoLibrary so, InputActionAsset actions, Chapter1S4SoFactory.SoSet data)
        {
            PursuitSceneBuilder.BuildPursuitScene(mats, audio, chars, so, actions);
        }

        public static void BuildCrypts(MaterialFactory.MaterialLibrary mats, AudioFactory.AudioLibrary audio,
            CharacterFactory.CharacterLibrary chars, ScriptableObjectFactory.SoLibrary so, InputActionAsset actions, Chapter1S4SoFactory.SoSet data)
        {
            CryptsSceneBuilder.BuildCryptsScene(mats, audio, chars, so, actions, data);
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
