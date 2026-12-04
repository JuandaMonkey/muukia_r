#if UNITY_EDITOR
using System.Collections.Generic;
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
    /// 9 sets aislados por plano, personajes riggeados estilizados, vehículos genéricos,
    /// cámara cinematográfica propia (CinematicCameraRig), transiciones seguras y MontageWatchdog.
    /// </summary>
    public static class MontageSceneBuilder
    {
        public const string SceneDir = "Assets/_Project/Scenes/Montage/MONTAGE_01";
        public const string ScenePath = SceneDir + "/MONTAGE_01.unity";
        public const string TimelinePath = SceneDir + "/TL_MONTAGE_01.playable";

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

            PrologueArtPassUtil.LoadStyleAndMaterials(out _, out PrologueMaterialLibrarySO pMats);
            MontageArtAssets.Bundle art = MontageArtAssets.BuildOrLoad(mats);
            MontageShotListSO shotList = MontageShotListBuilder.BuildOrUpdate(out VolumeProfile vp1, out _, out _);

            Light sun = ConfigureAtmosphereAndSun(vp1, out Volume globalVol);

            var envRoot = new GameObject("[MONTAGE_01] Sets").transform;
            SceneMigrationUtil.CreateMetricReferenceGauges(envRoot, new Vector3(-35f, 0f, -35f), mats.ConcreteBlock);

            MontageSetsAResult resA = MontageSetsA.Build(envRoot, mats, pMats, art);
            MontageSetsBResult resB = MontageSetsB.Build(envRoot, mats, pMats, art);

            var allSets = new GameObject[9];
            for (int i = 0; i < 4; i++) allSets[i] = resA.Sets[i];
            for (int i = 0; i < 5; i++) allSets[4 + i] = resB.Sets[i];

            // Cámara y rig cinematográfico propio (sin Cinemachine)
            var camGo = new GameObject("MontageCamera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.fieldOfView = 44f;
            cam.nearClipPlane = 0.08f;
            cam.farClipPlane = 380f;
            var urp = camGo.AddComponent<UniversalAdditionalCameraData>();
            urp.renderPostProcessing = true;

            var rigHost = new GameObject("[MONTAGE_01] Directors");
            var camRig = rigHost.AddComponent<CinematicCameraRig>();
            camRig.Configure(cam, globalVol);

            // Animación procedural determinística por tiempo
            var procAnim = rigHost.AddComponent<MontageProceduralAnim>();
            procAnim.ConfigureVehicles(resA.Ambulance, resA.AmbulanceStart, resA.AmbulanceEnd,
                resA.Beacons.ToArray(), resA.EmergencyLights.ToArray(), resA.Flashlights.ToArray());
            var windList = new List<Transform>(resA.WindSway);
            windList.AddRange(resB.WindSway);
            procAnim.ConfigurePropsAndReflections(windList.ToArray(), resB.TapeReels.ToArray(),
                resB.NewspaperPages.ToArray(), resB.ChildReflectionObj, resB.AdultReflectionObj);
            var rigs = new List<MontageHumanRigRefs>(resA.Rigs);
            rigs.AddRange(resB.Rigs);
            procAnim.ConfigureCharacters(rigs.ToArray());

            // Audio minimalista + silencios intencionales
            MontageAudioDirector audioCtrl = SetupAudio(rigHost, audio);

            // Overlays y tarjetas serif no bloqueantes (~3 s)
            MontageTransitionController transCtrl = BuildTransitionOverlay(out Canvas uiCanvas);

            // TimelineAsset 85 s con ActivationTracks exclusivos para los 9 sets
            TimelineAsset timeline = BuildTimelineAsset(allSets, shotList);
            var pd = rigHost.AddComponent<PlayableDirector>();
            pd.playableAsset = timeline;
            pd.playOnAwake = false;
            pd.timeUpdateMode = DirectorUpdateMode.GameTime;
            pd.extrapolationMode = DirectorWrapMode.Hold;
            BindTimelineTracks(pd, timeline, allSets);

            var watchdog = rigHost.AddComponent<MontageWatchdog>();
            var director = rigHost.AddComponent<MontageDirector>();
            TextTableSO textTable = so != null ? so.TextTableMaster as TextTableSO : null;
            director.Configure(pd, shotList, textTable, camRig, transCtrl, audioCtrl, procAnim, watchdog, sun, allSets);

            // Estado inicial cuadro 0 listo para Play o captura directa
            director.EvaluateAtTimeForCapture(0f);

            BuildReflect.AssignSceneAudioMixerGroups();
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
        }

        private static Light ConfigureAtmosphereAndSun(VolumeProfile initialProfile, out Volume vol)
        {
            RenderSettings.skybox = LightingSetup.CreateDaylightSkyMat();
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.56f, 0.50f, 0.43f);
            RenderSettings.ambientEquatorColor = new Color(0.42f, 0.34f, 0.27f);
            RenderSettings.ambientGroundColor = new Color(0.18f, 0.14f, 0.12f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.32f, 0.26f, 0.20f);
            RenderSettings.fogDensity = 0.009f;

            var sunGo = new GameObject("DIR_Sun_Montage");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(16f, 158f, 0f);
            sun.color = new Color(1.0f, 0.79f, 0.54f);
            sun.intensity = 2.6f;
            sun.shadows = LightShadows.Soft;
            sun.shadowBias = 0.025f;
            sun.shadowNormalBias = 0.35f;

            var volGo = new GameObject("PP_GlobalVolume_Montage");
            vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.priority = 5f;
            vol.sharedProfile = initialProfile;
            return sun;
        }

        private static MontageAudioDirector SetupAudio(GameObject host, AudioFactory.AudioLibrary audio)
        {
            var musicSrc = host.AddComponent<AudioSource>();
            musicSrc.clip = audio.MenuWindDrone;
            musicSrc.loop = true;
            musicSrc.playOnAwake = false;
            var musicCh = BuildReflect.AddComp(host, "MUUKIA.AudioChannel");
            BuildReflect.SetEnum(musicCh, "channel", 0);

            var ambGo = new GameObject("AMB_Montage_RoomTone");
            ambGo.transform.SetParent(host.transform, false);
            var ambSrc = ambGo.AddComponent<AudioSource>();
            ambSrc.clip = audio.RoomTone;
            ambSrc.loop = true;
            ambSrc.playOnAwake = false;
            var ambCh = BuildReflect.AddComp(ambGo, "MUUKIA.AudioChannel");
            BuildReflect.SetEnum(ambCh, "channel", 2);

            var cueGo = new GameObject("SFX_Montage_Cue");
            cueGo.transform.SetParent(host.transform, false);
            var cueSrc = cueGo.AddComponent<AudioSource>();
            cueSrc.playOnAwake = false;
            var cueCh = BuildReflect.AddComp(cueGo, "MUUKIA.AudioChannel");
            BuildReflect.SetEnum(cueCh, "channel", 1);

            var slots = new[]
            {
                new MontageAudioCueSlot { cueId = "siren", clip = audio.DistantTraffic, volume = 0.38f, loop = true },
                new MontageAudioCueSlot { cueId = "clock", clip = audio.ClockTickLoop, volume = 0.34f, loop = true },
                new MontageAudioCueSlot { cueId = "radio", clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Project/Audio/SFX/vhs_static_hum.wav") ?? audio.RoomTone, volume = 0.30f, loop = true },
                new MontageAudioCueSlot { cueId = "wind", clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Project/Audio/Ambience/desert_wind.wav") ?? audio.MenuWindDrone, volume = 0.42f, loop = true },
                new MontageAudioCueSlot { cueId = "steps", clip = (audio.StepsTile != null && audio.StepsTile.Length > 0) ? audio.StepsTile[0] : audio.PickCloth, volume = 0.38f, loop = true },
                new MontageAudioCueSlot { cueId = "tenabaris", clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Project/Audio/Prologue/AMB_PR_Tenabaris_Loop.wav") ?? audio.RoomTone, volume = 0.28f, loop = true }
            };

            var dir = host.AddComponent<MontageAudioDirector>();
            dir.Configure(musicSrc, ambSrc, cueSrc, slots);
            return dir;
        }

        private static MontageTransitionController BuildTransitionOverlay(out Canvas canvas)
        {
            TMP_FontAsset titleFont = UIBuilderUtil.LoadTitleFont();
            TMP_FontAsset bodyFont = UIBuilderUtil.LoadBodyFont();

            canvas = UIBuilderUtil.CreateOverlayCanvas("Canvas_MontageOverlay", 60);
            var transCtrl = canvas.gameObject.AddComponent<MontageTransitionController>();

            // Cortina suave de transición
            var fadeGo = CreatePanel(canvas.transform, "FadeOverlay", Vector2.zero, Vector2.one, new Color(0.01f, 0.01f, 0.012f, 1f), out CanvasGroup fadeCg, out Image fadeImg);
            fadeImg.raycastTarget = false;
            fadeCg.alpha = 0f;

            // Barrido horizontal tipo cinta / papel
            var wipeGo = CreatePanel(canvas.transform, "WipeStrip", new Vector2(0f, 0f), new Vector2(1f, 1f), new Color(0.14f, 0.13f, 0.12f, 0.85f), out CanvasGroup wipeCg, out Image wipeImg);
            wipeImg.raycastTarget = false;
            wipeCg.alpha = 0f;

            // Subtítulo inferior serif limpio (sin tarjeta opaca gigante sobre la imagen)
            var capGo = new GameObject("CaptionLayer", typeof(RectTransform), typeof(CanvasGroup));
            capGo.transform.SetParent(canvas.transform, false);
            var capRt = capGo.GetComponent<RectTransform>();
            capRt.anchorMin = new Vector2(0.08f, 0.06f);
            capRt.anchorMax = new Vector2(0.92f, 0.26f);
            capRt.offsetMin = Vector2.zero; capRt.offsetMax = Vector2.zero;
            var capCg = capGo.GetComponent<CanvasGroup>();
            capCg.alpha = 0f;
            TMP_Text capTmp = CreateText(capGo.transform, "CaptionText", titleFont, 25f, new Color(0.95f, 0.91f, 0.84f), TextAlignmentOptions.Bottom);

            // Tarjeta tipográfica central (MainMenu serif) para apertura y "CAPÍTULO 1 — EL REGRESO"
            var ctrGo = new GameObject("CenterCardLayer", typeof(RectTransform), typeof(CanvasGroup));
            ctrGo.transform.SetParent(canvas.transform, false);
            var ctrRt = ctrGo.GetComponent<RectTransform>();
            ctrRt.anchorMin = new Vector2(0.10f, 0.34f);
            ctrRt.anchorMax = new Vector2(0.90f, 0.68f);
            ctrRt.offsetMin = Vector2.zero; ctrRt.offsetMax = Vector2.zero;
            var ctrCg = ctrGo.GetComponent<CanvasGroup>();
            ctrCg.alpha = 0f;
            TMP_Text ctrTmp = CreateText(ctrGo.transform, "CenterCardText", titleFont, 40f, new Color(0.96f, 0.92f, 0.85f), TextAlignmentOptions.Center);

            // Aviso discreto de salto cuando MontageSeen == true
            var skipGo = new GameObject("SkipPromptLayer", typeof(RectTransform), typeof(CanvasGroup));
            skipGo.transform.SetParent(canvas.transform, false);
            var skipRt = skipGo.GetComponent<RectTransform>();
            skipRt.anchorMin = new Vector2(0.68f, 0.90f);
            skipRt.anchorMax = new Vector2(0.96f, 0.96f);
            skipRt.offsetMin = Vector2.zero; skipRt.offsetMax = Vector2.zero;
            var skipCg = skipGo.GetComponent<CanvasGroup>();
            skipCg.alpha = 0f;
            TMP_Text skipTmp = CreateText(skipGo.transform, "SkipPromptText", bodyFont, 15f, new Color(0.84f, 0.80f, 0.72f), TextAlignmentOptions.Right);

            transCtrl.Configure(fadeCg, fadeImg, wipeCg, wipeGo.GetComponent<RectTransform>(), capCg, capTmp, ctrCg, ctrTmp, skipCg, skipTmp);
            return transCtrl;
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 min, Vector2 max, Color col, out CanvasGroup cg, out Image img)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            img = go.GetComponent<Image>(); img.color = col;
            cg = go.GetComponent<CanvasGroup>();
            return go;
        }

        private static TMP_Text CreateText(Transform parent, string name, TMP_FontAsset font, float size, Color col, TextAlignmentOptions align)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var t = go.GetComponent<TextMeshProUGUI>();
            t.font = font; t.fontSize = size; t.color = col; t.alignment = align;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.raycastTarget = false;
            return t;
        }

        private static TimelineAsset BuildTimelineAsset(GameObject[] sets, MontageShotListSO shotList)
        {
            TimelineAsset tl = AssetDatabase.LoadAssetAtPath<TimelineAsset>(TimelinePath);
            if (tl != null) AssetDatabase.DeleteAsset(TimelinePath);
            tl = ScriptableObject.CreateInstance<TimelineAsset>();
            tl.name = "TL_MONTAGE_01";
            tl.editorSettings.frameRate = 30.0;
            AssetDatabase.CreateAsset(tl, TimelinePath);

            // Track de activación por cada uno de los 9 sets guiado exactamente por SO_Montage_ShotList
            for (int s = 0; s < sets.Length; s++)
            {
                ActivationTrack tr = tl.CreateTrack<ActivationTrack>(null, $"Act_Set_{s + 1:00}");
                float cursor = 0f;
                for (int i = 0; i < shotList.shots.Count; i++)
                {
                    MontageShotData shot = shotList.shots[i];
                    float dur = Mathf.Max(0.1f, shot.durationSeconds);
                    if (shot.setIndex == s)
                    {
                        TimelineClip clip = tr.CreateDefaultClip();
                        clip.displayName = shot.shotId;
                        clip.start = cursor;
                        clip.duration = dur;
                    }
                    cursor += dur;
                }
            }

            tl.durationMode = TimelineAsset.DurationMode.FixedLength;
            tl.fixedDuration = shotList.TotalDuration;
            EditorUtility.SetDirty(tl);
            AssetDatabase.SaveAssets();
            return tl;
        }

        private static void BindTimelineTracks(PlayableDirector pd, TimelineAsset tl, GameObject[] sets)
        {
            foreach (TrackAsset tr in tl.GetOutputTracks())
            {
                for (int s = 0; s < sets.Length; s++)
                {
                    if (tr.name == $"Act_Set_{s + 1:00}" && sets[s] != null)
                    {
                        pd.SetGenericBinding(tr, sets[s]);
                    }
                }
            }
        }
    }
}
#endif
