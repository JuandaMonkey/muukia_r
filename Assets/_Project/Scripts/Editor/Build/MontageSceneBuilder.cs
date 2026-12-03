#if UNITY_EDITOR
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye MONTAGE_01 (Assets/_Project/Scenes/Montage/MONTAGE_01/MONTAGE_01.unity):
    /// 1 sola escena mixta con TimelineAsset de 85 s (beats 25 / 25 / 35 s, editable hasta 120 s),
    /// prefab reutilizable PF_Montage_SofiRoom.prefab y textos literales de §3.
    /// </summary>
    public static class MontageSceneBuilder
    {
        public const string SceneDir = "Assets/_Project/Scenes/Montage/MONTAGE_01";
        public const string ScenePath = SceneDir + "/MONTAGE_01.unity";
        public const string TimelinePath = SceneDir + "/TL_MONTAGE_01.playable";
        public const string SofiRoomPrefabPath = SceneDir + "/PF_Montage_SofiRoom.prefab";

        public static void BuildMontageScene(
            TextureFactory.TextureLibrary tex,
            MaterialFactory.MaterialLibrary mats,
            AudioFactory.AudioLibrary audio,
            PrefabFactory_House.HousePrefabLibrary house,
            PrefabFactory_Props.PropsPrefabLibrary props,
            CharacterFactory.CharacterLibrary chars,
            ScriptableObjectFactory.SoLibrary so)
        {
            BuildReflect.EnsureDir(SceneDir);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Project/Settings/Input/InputSystem_Actions.inputactions");
            UIBuilderUtil.EnsureInputSystemEventSystem(actions);

            ApplyMontageLighting(mats);

            var envRoot = new GameObject("[MONTAGE_01] Sets").transform;
            SceneMigrationUtil.CreateMetricReferenceGauges(envRoot, new Vector3(-25f, 0f, -25f), mats.ConcreteBlock);

            GameObject beat1Set = BuildBeat1Set(envRoot, mats, house);
            GameObject beat2Set = BuildBeat2Set(envRoot, mats);
            GameObject sofiRoomPrefab = EnsureSofiRoomPrefab(mats, house, props);
            GameObject beat3Set = BuildBeat3Set(envRoot, mats, house, chars, sofiRoomPrefab);

            var camGo = new GameObject("MontageCamera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.fieldOfView = 46f;
            cam.nearClipPlane = 0.08f;
            var urp = camGo.AddComponent<UniversalAdditionalCameraData>();
            urp.renderPostProcessing = true;

            Transform pose1 = MakePose(envRoot, "Pose_Beat1_Tragedy", new Vector3(0f, 1.8f, -8.5f), new Vector3(4f, 0f, 0f));
            Transform pose2 = MakePose(envRoot, "Pose_Beat2_Disappearance", new Vector3(0f, 1.65f, 17.2f), new Vector3(2f, 0f, 0f));
            Transform pose3 = MakePose(envRoot, "Pose_Beat3_Consequences", new Vector3(0f, 1.65f, 41.0f), new Vector3(3f, 0f, 0f));
            camGo.transform.SetPositionAndRotation(pose1.position, pose1.rotation);

            TimelineAsset timeline = BuildTimelineAsset(beat1Set, beat2Set, beat3Set);
            var tlHost = new GameObject("[MONTAGE_01] TimelineDirector");
            var pd = tlHost.AddComponent<PlayableDirector>();
            pd.playableAsset = timeline;
            pd.playOnAwake = false;
            pd.extrapolationMode = DirectorWrapMode.Hold;
            BindTimelineTracks(pd, timeline, beat1Set, beat2Set, beat3Set);

            var musicSrc = tlHost.AddComponent<AudioSource>();
            musicSrc.clip = audio.MenuWindDrone;
            musicSrc.loop = true;
            musicSrc.playOnAwake = true;
            musicSrc.volume = 0.35f;
            var musicCh = BuildReflect.AddComp(tlHost, "MUUKIA.AudioChannel");
            BuildReflect.SetEnum(musicCh, "channel", 0); // Music

            var ambGo = new GameObject("AMB_Montage_RoomTone");
            var ambSrc = ambGo.AddComponent<AudioSource>();
            ambSrc.clip = audio.RoomTone;
            ambSrc.loop = true;
            ambSrc.playOnAwake = true;
            ambSrc.volume = 0.25f;
            var ambCh = BuildReflect.AddComp(ambGo, "MUUKIA.AudioChannel");
            BuildReflect.SetEnum(ambCh, "channel", 2); // Ambience

            BuildMontageUIAndDirector(tex, audio, so, pd, cam, pose1, pose2, pose3, beat1Set, beat2Set, beat3Set, musicSrc, ambSrc);
            CH01V2ClinicAndMontageArtPass.ApplyMontage(envRoot, mats, props);

            BuildReflect.AssignSceneAudioMixerGroups();
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
        }

        private static GameObject BuildBeat1Set(Transform parent, MaterialFactory.MaterialLibrary mats, PrefabFactory_House.HousePrefabLibrary house)
        {
            var root = new GameObject("Set_Beat1_LaTragedia");
            root.transform.SetParent(parent, false);

            CreatePrim(root.transform, "Road_Asphalt", PrimitiveType.Cube, new Vector3(0f, -0.05f, 4f), Vector3.zero, new Vector3(9f, 0.1f, 34f), mats.ConcretePatio);
            CreatePrim(root.transform, "Ground_Desert", PrimitiveType.Cube, new Vector3(0f, -0.10f, 4f), Vector3.zero, new Vector3(40f, 0.1f, 40f), mats.PatioDirt);

            // Ambulancia alejándose + siluetas de búsqueda sin gore
            var amb = new GameObject("Visual_Ambulance_Distant").transform;
            amb.SetParent(root.transform, false);
            amb.position = new Vector3(-1.2f, 0f, 10f);
            CreatePrim(amb, "Body", PrimitiveType.Cube, new Vector3(0f, 1.15f, 0f), Vector3.zero, new Vector3(2.1f, 1.9f, 4.8f), mats.PlasterOchre);
            CreatePrim(amb, "Beacon_Red", PrimitiveType.Sphere, new Vector3(0f, 2.2f, 1.8f), Vector3.zero, new Vector3(0.28f, 0.18f, 0.28f), mats.EmissiveRedLED);

            // Banca de hospital para Gustavo niño
            var bench = new GameObject("Visual_HospitalBench").transform;
            bench.SetParent(root.transform, false);
            bench.position = new Vector3(2.2f, 0f, -3.5f);
            CreatePrim(bench, "Seat", PrimitiveType.Cube, new Vector3(0f, 0.45f, 0f), Vector3.zero, new Vector3(1.5f, 0.08f, 0.55f), mats.WoodDark);
            CreatePrim(bench, "YoungGustavo_Silhouette", PrimitiveType.Capsule, new Vector3(0f, 0.95f, 0f), Vector3.zero, new Vector3(0.42f, 0.52f, 0.35f), mats.ConcreteBlock);

            return root;
        }

        private static GameObject BuildBeat2Set(Transform parent, MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("Set_Beat2_LaDesaparicion");
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(0f, 0f, 22f);

            CreatePrim(root.transform, "Ground_Roadside", PrimitiveType.Cube, new Vector3(0f, -0.05f, 0f), Vector3.zero, new Vector3(24f, 0.1f, 20f), mats.PatioDirt);
            CreatePrim(root.transform, "UtilityPole", PrimitiveType.Cylinder, new Vector3(-0.8f, 2.2f, 0.4f), Vector3.zero, new Vector3(0.22f, 2.2f, 0.22f), mats.MesquiteBark);
            CreatePrim(root.transform, "Poster_Sofi_OnPole", PrimitiveType.Cube, new Vector3(-0.8f, 1.65f, 0.26f), Vector3.zero, new Vector3(0.38f, 0.50f, 0.02f), mats.PlasterOchre);

            CreatePrim(root.transform, "MissingChildren_Board", PrimitiveType.Cube, new Vector3(0.95f, 1.45f, 0.6f), Vector3.zero, new Vector3(1.8f, 1.3f, 0.10f), mats.WoodDark);
            for (int i = 0; i < 4; i++)
            {
                float x = 0.35f + (i % 2) * 0.62f;
                float y = 1.72f - (i / 2) * 0.56f;
                CreatePrim(root.transform, "SearchFlyer_" + i, PrimitiveType.Cube, new Vector3(x, y, 0.54f), Vector3.zero, new Vector3(0.36f, 0.44f, 0.02f), mats.PlasterOchre);
            }

            return root;
        }

        private static GameObject EnsureSofiRoomPrefab(
            MaterialFactory.MaterialLibrary mats,
            PrefabFactory_House.HousePrefabLibrary house,
            PrefabFactory_Props.PropsPrefabLibrary props)
        {
            if (File.Exists(SofiRoomPrefabPath))
            {
                GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(SofiRoomPrefabPath);
                if (existing != null) return existing;
            }

            var root = new GameObject("PF_Montage_SofiRoom");
            CreatePrim(root.transform, "Floor", PrimitiveType.Cube, new Vector3(0f, -0.05f, 0f), Vector3.zero, new Vector3(4.2f, 0.1f, 4.2f), mats.TileFloor);
            CreatePrim(root.transform, "Wall_North", PrimitiveType.Cube, new Vector3(0f, 1.35f, 2.0f), Vector3.zero, new Vector3(4.2f, 2.7f, 0.15f), mats.PlasterOchre);
            CreatePrim(root.transform, "Wall_West", PrimitiveType.Cube, new Vector3(-2.0f, 1.35f, 0f), Vector3.zero, new Vector3(0.15f, 2.7f, 4.2f), mats.PlasterOchre);
            CreatePrim(root.transform, "Wall_East", PrimitiveType.Cube, new Vector3(2.0f, 1.35f, 0f), Vector3.zero, new Vector3(0.15f, 2.7f, 4.2f), mats.PlasterOchre);

            if (house.BedSingle != null)
            {
                var bed = (GameObject)PrefabUtility.InstantiatePrefab(house.BedSingle);
                bed.transform.SetParent(root.transform, false);
                bed.transform.localPosition = new Vector3(-0.95f, 0f, 0.85f);
            }
            if (house.Nightstand != null)
            {
                var stand = (GameObject)PrefabUtility.InstantiatePrefab(house.Nightstand);
                stand.transform.SetParent(root.transform, false);
                stand.transform.localPosition = new Vector3(0.85f, 0f, 1.45f);
            }
            // Espacio vacío donde nunca volvió el pequeño espejo portátil
            CreatePrim(root.transform, "EmptyMirrorSpot_DustOutline", PrimitiveType.Cube, new Vector3(0.85f, 0.565f, 1.45f), Vector3.zero, new Vector3(0.22f, 0.01f, 0.16f), mats.ConcreteBlock);

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, SofiRoomPrefabPath);
            Object.DestroyImmediate(root);
            return saved;
        }

        private static GameObject BuildBeat3Set(
            Transform parent,
            MaterialFactory.MaterialLibrary mats,
            PrefabFactory_House.HousePrefabLibrary house,
            CharacterFactory.CharacterLibrary chars,
            GameObject sofiRoomPrefab)
        {
            var root = new GameObject("Set_Beat3_LasConsecuencias");
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(0f, 0f, 46f);

            if (sofiRoomPrefab != null)
            {
                var room = (GameObject)PrefabUtility.InstantiatePrefab(sofiRoomPrefab);
                room.transform.SetParent(root.transform, false);
            }

            if (chars.Mother != null)
            {
                var mom = (GameObject)PrefabUtility.InstantiatePrefab(chars.Mother);
                mom.name = "Mother_Mourning";
                mom.transform.SetParent(root.transform, false);
                mom.transform.localPosition = new Vector3(0.1f, 0f, 0.4f);
                mom.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
            }

            return root;
        }

        private static TimelineAsset BuildTimelineAsset(GameObject beat1, GameObject beat2, GameObject beat3)
        {
            TimelineAsset asset = AssetDatabase.LoadAssetAtPath<TimelineAsset>(TimelinePath);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<TimelineAsset>();
                AssetDatabase.CreateAsset(asset, TimelinePath);
            }
            else
            {
                foreach (TrackAsset t in asset.GetOutputTracks())
                {
                    asset.DeleteTrack(t);
                }
            }

            asset.editorSettings.frameRate = 30.0;
            AddActivationClip(asset, "Beat1_LaTragedia_25s", 0.0, 25.0);
            AddActivationClip(asset, "Beat2_LaDesaparicion_25s", 25.0, 25.0);
            AddActivationClip(asset, "Beat3_LasConsecuencias_35s", 50.0, 35.0);

            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            return asset;
        }

        private static void AddActivationClip(TimelineAsset asset, string trackName, double start, double duration)
        {
            var track = asset.CreateTrack<ActivationTrack>(null, trackName);
            TimelineClip clip = track.CreateDefaultClip();
            clip.start = start;
            clip.duration = duration;
        }

        private static void BindTimelineTracks(PlayableDirector pd, TimelineAsset asset, GameObject beat1, GameObject beat2, GameObject beat3)
        {
            GameObject[] targets = { beat1, beat2, beat3 };
            int idx = 0;
            foreach (TrackAsset track in asset.GetOutputTracks())
            {
                if (idx < targets.Length)
                {
                    pd.SetGenericBinding(track, targets[idx]);
                }
                idx++;
            }
        }

        private static void BuildMontageUIAndDirector(
            TextureFactory.TextureLibrary tex,
            AudioFactory.AudioLibrary audio,
            ScriptableObjectFactory.SoLibrary so,
            PlayableDirector pd,
            Camera cam,
            Transform pose1, Transform pose2, Transform pose3,
            GameObject beat1Set, GameObject beat2Set, GameObject beat3Set,
            AudioSource musicSrc, AudioSource ambSrc)
        {
            TMP_FontAsset titleFont = UIBuilderUtil.LoadTitleFont();
            TMP_FontAsset bodyFont = UIBuilderUtil.LoadBodyFont();
            Canvas canvas = UIBuilderUtil.CreateOverlayCanvas("Canvas_Montage", 30);

            var capGo = new GameObject("Panel_Caption", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            capGo.transform.SetParent(canvas.transform, false);
            var crt = capGo.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.10f, 0f); crt.anchorMax = new Vector2(0.90f, 0f);
            crt.pivot = new Vector2(0.5f, 0f); crt.anchoredPosition = new Vector2(0f, 36f); crt.sizeDelta = new Vector2(0f, 110f);
            capGo.GetComponent<Image>().color = new Color(0.02f, 0.02f, 0.02f, 0.72f);
            var capTmp = AddTmp(capGo.transform, "Txt_Caption", bodyFont, "", 20f, new Color(0.94f, 0.90f, 0.84f), Vector2.zero, new Vector2(920f, 92f));

            var prmGo = new GameObject("Panel_TransitionPrompt", typeof(RectTransform), typeof(CanvasGroup));
            prmGo.transform.SetParent(canvas.transform, false);
            prmGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -210f);
            prmGo.GetComponent<RectTransform>().sizeDelta = new Vector2(360f, 40f);
            var prmTmp = AddTmp(prmGo.transform, "Txt_Prompt", bodyFont, "[E] Continuar", 18f, new Color(0.95f, 0.74f, 0.36f), Vector2.zero, new Vector2(340f, 36f));

            var fadeGo = new GameObject("Panel_FadeOverlay", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            fadeGo.transform.SetParent(canvas.transform, false);
            var frt = fadeGo.GetComponent<RectTransform>(); frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one; frt.sizeDelta = Vector2.zero;
            fadeGo.GetComponent<Image>().color = Color.black;
            fadeGo.GetComponent<Image>().raycastTarget = false;

            BuildPauseOverlay(canvas.transform, bodyFont, tex.RoundedFrameSprite, audio.UiSelect);

            var dirGo = new GameObject("[MUUKIA] MontageDirector");
            var dir = dirGo.AddComponent<MontageDirector>();
            var beats = new[]
            {
                new MontageBeatCue { beatId = "beat1_tragedy", triggerTimeSeconds = 0f, holdDurationSeconds = 25f, textKey = "montage.beat1.caption", requirePlayerAdvance = false, cameraPose = pose1, activeSetRoot = beat1Set },
                new MontageBeatCue { beatId = "beat2_disappearance", triggerTimeSeconds = 25f, holdDurationSeconds = 25f, textKey = "montage.beat2.caption", requirePlayerAdvance = true, cameraPose = pose2, activeSetRoot = beat2Set },
                new MontageBeatCue { beatId = "beat3_missing", triggerTimeSeconds = 50f, holdDurationSeconds = 8f, textKey = "montage.beat3.missing", requirePlayerAdvance = true, cameraPose = pose3, activeSetRoot = beat3Set },
                new MontageBeatCue { beatId = "beat3_mother", triggerTimeSeconds = 58f, holdDurationSeconds = 12f, textKey = "montage.beat3.mother", requirePlayerAdvance = false, cameraPose = pose3, activeSetRoot = beat3Set },
                new MontageBeatCue { beatId = "beat3_grows", triggerTimeSeconds = 70f, holdDurationSeconds = 5f, textKey = "montage.beat3.grows", requirePlayerAdvance = false, cameraPose = pose3, activeSetRoot = beat3Set },
                new MontageBeatCue { beatId = "beat3_guilt", triggerTimeSeconds = 75f, holdDurationSeconds = 5f, textKey = "montage.beat3.guilt", requirePlayerAdvance = false, cameraPose = pose3, activeSetRoot = beat3Set },
                new MontageBeatCue { beatId = "beat3_chapter", triggerTimeSeconds = 80f, holdDurationSeconds = 5f, textKey = "montage.beat3.chapter", requirePlayerAdvance = false, cameraPose = pose3, activeSetRoot = beat3Set }
            };

            dir.Configure(
                pd,
                so.TextTableMaster as TextTableSO,
                cam,
                fadeGo.GetComponent<CanvasGroup>(),
                capGo.GetComponent<CanvasGroup>(),
                capTmp,
                prmGo.GetComponent<CanvasGroup>(),
                prmTmp,
                musicSrc,
                ambSrc,
                beats);

            if (titleFont == null) Debug.LogError("[MUUKIA Montage] Falta fuente título.");
        }

        private static void BuildPauseOverlay(Transform canvasRoot, TMP_FontAsset font, Sprite frame, AudioClip click)
        {
            var pauseRoot = new GameObject("Panel_Pause", typeof(RectTransform), typeof(Image));
            pauseRoot.transform.SetParent(canvasRoot, false);
            var prt = pauseRoot.GetComponent<RectTransform>(); prt.anchorMin = Vector2.zero; prt.anchorMax = Vector2.one; prt.sizeDelta = Vector2.zero;
            pauseRoot.GetComponent<Image>().color = new Color(0.01f, 0.01f, 0.01f, 0.78f);

            var pauseBtns = new GameObject("PauseButtons", typeof(RectTransform));
            pauseBtns.transform.SetParent(pauseRoot.transform, false);
            pauseBtns.GetComponent<RectTransform>().sizeDelta = new Vector2(320f, 240f);
            var bRes = UIBuilderUtil.CreateMenuButton(pauseBtns.transform, "Btn_Resume", "Reanudar", font, frame, 22f, new Vector2(280f, 42f), TextAlignmentOptions.Center);
            bRes.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 64f);
            var bOpt = UIBuilderUtil.CreateMenuButton(pauseBtns.transform, "Btn_PauseOptions", "Opciones", font, frame, 22f, new Vector2(280f, 42f), TextAlignmentOptions.Center);
            bOpt.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 6f);
            var bMenu = UIBuilderUtil.CreateMenuButton(pauseBtns.transform, "Btn_MainMenu", "Menú principal", font, frame, 22f, new Vector2(280f, 42f), TextAlignmentOptions.Center);
            bMenu.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -52f);

            UIBuilderUtil.BuildOptionsPanel(pauseRoot.transform, font, frame, click, pauseBtns, out Component pauseOptCtrl);
            var pauseCtrl = BuildReflect.AddComp(canvasRoot.gameObject, "MUUKIA.PauseMenuController");
            BuildReflect.SetObj(pauseCtrl, "pauseRootPanel", pauseRoot);
            BuildReflect.SetObj(pauseCtrl, "pauseButtonsContainer", pauseBtns);
            BuildReflect.SetObj(pauseCtrl, "optionsMenu", pauseOptCtrl);
            BuildReflect.SetObj(pauseCtrl, "resumeButton", bRes);
            BuildReflect.SetObj(pauseCtrl, "optionsButton", bOpt);
            BuildReflect.SetObj(pauseCtrl, "mainMenuButton", bMenu);
            pauseRoot.SetActive(false);
        }

        private static void ApplyMontageLighting(MaterialFactory.MaterialLibrary mats)
        {
            Material skyMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Materials/M_Sky_SonoraMorning.mat");
            if (skyMat != null) RenderSettings.skybox = skyMat;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.07f, 0.08f, 0.10f);
            RenderSettings.ambientEquatorColor = new Color(0.05f, 0.045f, 0.040f);
            RenderSettings.ambientGroundColor = new Color(0.025f, 0.020f, 0.018f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.20f, 0.18f, 0.16f);
            RenderSettings.fogDensity = 0.018f;

            var sunGo = new GameObject("Sun_Montage_Dusk");
            sunGo.transform.rotation = Quaternion.Euler(18f, 165f, 0f);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(0.95f, 0.72f, 0.50f);
            sun.intensity = 1.65f;
            sun.shadows = LightShadows.Soft;
            RenderSettings.sun = sun;
        }

        private static TMP_Text AddTmp(Transform p, string name, TMP_FontAsset font, string txt, float sz, Color col, Vector2 pos, Vector2 size)
        {
            var g = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            g.transform.SetParent(p, false);
            g.GetComponent<RectTransform>().anchoredPosition = pos;
            g.GetComponent<RectTransform>().sizeDelta = size;
            var t = g.GetComponent<TextMeshProUGUI>();
            if (font != null) t.font = font;
            t.text = txt; t.fontSize = sz; t.color = col; t.alignment = TextAlignmentOptions.Center; t.raycastTarget = false;
            return t;
        }

        private static Transform MakePose(Transform parent, string name, Vector3 pos, Vector3 euler)
        {
            var g = new GameObject(name).transform;
            g.SetParent(parent, false);
            g.SetPositionAndRotation(pos, Quaternion.Euler(euler));
            return g;
        }

        private static GameObject CreatePrim(Transform parent, string name, PrimitiveType type, Vector3 localPos, Vector3 euler, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localEulerAngles = euler;
            go.transform.localScale = scale;
            Collider c = go.GetComponent<Collider>();
            if (c != null) Object.DestroyImmediate(c);
            Renderer r = go.GetComponent<Renderer>();
            if (r != null && mat != null) r.sharedMaterial = mat;
            return go;
        }
    }
}
#endif
