#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Builder maestro de CH01_04_Obregon (Assets/_Project/Scenes/Chapter1/CH01_04_Obregon/CH01_04_Obregon.unity).
    /// Conecta barrio, lugar del asesinato sin gore, El Castillo (~88 m), Vecino provisional con NameTable,
    /// sedán de Gustavo (~25 m), periodista Camcorder + distorsión segura y secuencia completa.
    /// </summary>
    public static class ObregonSceneBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Chapter1/CH01_04_Obregon/CH01_04_Obregon.unity";

        [MenuItem("MUUKIA/Build/Construir CH01_04_Obregon", priority = 24)]
        public static void BuildObregonStandaloneMenu()
        {
            BuildObregonStandaloneInternal(interactive: !Application.isBatchMode);
        }

        public static void BuildObregonStandaloneBatch()
        {
            bool ok = BuildObregonStandaloneInternal(interactive: false);
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        private static bool BuildObregonStandaloneInternal(bool interactive)
        {
            var audio = AudioFactory.BuildAllAudio();
            var tex = TextureFactory.BuildAllTextures();
            var mats = MaterialFactory.BuildAllMaterials(tex);
            var meshes = MeshFactory.BuildAllMeshes();
            var so = ScriptableObjectFactory.BuildAllScriptableObjects(audio);
            var chars = CharacterFactory.BuildAllCharacters(mats, meshes);
            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Project/Settings/Input/InputSystem_Actions.inputactions");
            BuildObregonScene(mats, audio, chars, so, actions);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return Validator.Run(out _, showDialog: interactive);
        }

        public static void BuildObregonScene(
            MaterialFactory.MaterialLibrary mats,
            AudioFactory.AudioLibrary audio,
            CharacterFactory.CharacterLibrary chars,
            ScriptableObjectFactory.SoLibrary so,
            InputActionAsset actions)
        {
            BuildReflect.EnsureDir("Assets/_Project/Scenes/Chapter1/CH01_04_Obregon");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            UIBuilderUtil.EnsureInputSystemEventSystem(actions);

            ObregonDataAndAudioBuilder.ObregonDataBundle data = ObregonDataAndAudioBuilder.BuildData(so.TextTableMaster as TextTableSO);
            ObregonDataAndAudioBuilder.ObregonAudioBundle obrAudio = ObregonDataAndAudioBuilder.BuildAllAudio();
            ClinicMeshAndMaterialKit.ClinicMaterialSet clinicMats = ClinicMeshAndMaterialKit.BuildMaterials();
            ObregonMeshAndMaterialKit.ObregonMatSet oMats = ObregonMeshAndMaterialKit.BuildMaterials(data.NameTable);

            var env = new GameObject("Obregon_Scene_Root").transform;
            SceneMigrationUtil.CreateMetricReferenceGauges(env, new Vector3(-26f, 0f, -8f), mats.ConcreteBlock);

            ObregonNeighborhoodBuilder.BuildNeighborhood(env, oMats, data.NameTable);
            ObregonCrimeSiteAndCastleBuilder.CrimeAndCastleRefs crimeAndCastle = ObregonCrimeSiteAndCastleBuilder.BuildCrimeSiteAndCastle(env, oMats, data.NameTable);

            GameObject player = CH01ClinicSceneBuilder.BuildPlayerForScene(audio, chars, so, actions, out Camera mainCam);
            var oldSp = GameObject.Find("SpawnPoint_Clinic");
            if (oldSp != null) Object.DestroyImmediate(oldSp);

            ObregonCharactersAndLightingBuilder.ObregonActorsRefs actors =
                ObregonCharactersAndLightingBuilder.BuildActorsSedanAndLighting(env, player, oMats, clinicMats, data, obrAudio);

            player.transform.SetPositionAndRotation(actors.SpawnPointStand.position, actors.SpawnPointStand.rotation);

            FootstepAudioController foot = player.GetComponent<FootstepAudioController>();
            if (foot != null)
            {
                BuildReflect.SetObj(foot, "asphaltStepClip", obrAudio.StepAsphalt);
                BuildReflect.SetObj(foot, "concreteStepClip", obrAudio.StepConcrete);
                BuildReflect.SetObj(foot, "gravelStepClip", obrAudio.StepGravel);
            }

            // Enlazar interacción específica de Vecino y puerta del sedán en Obregón
            if (actors.NeighborNpc != null)
            {
                actors.NeighborNpc.gameObject.AddComponent<ObregonNeighborInteractable>()
                    .Configure(so.TextTableMaster as TextTableSO, data.NeighborDialogue, data.NameTable);
            }

            Transform doorTr = actors.ArrivalSedanRoot != null ? actors.ArrivalSedanRoot.Find("Trigger_CarDriverDoor") : null;
            if (doorTr != null)
            {
                var cDoor = doorTr.GetComponent<ClinicCarDoorInteractable>();
                if (cDoor != null) Object.DestroyImmediate(cDoor);
                var cCompat = doorTr.GetComponent<ClinicCarInteractable>();
                if (cCompat != null) Object.DestroyImmediate(cCompat);
                doorTr.gameObject.AddComponent<ObregonCarDoorInteractable>().Configure(so.TextTableMaster as TextTableSO);
            }

            BuildObregonUIAndDirector(audio, obrAudio, so, data, crimeAndCastle, actors, player, mainCam);
            BuildReflect.AssignSceneAudioMixerGroups();
            EditorSceneManager.SaveScene(scene, ScenePath);

            if (!ObregonReachabilityAndSightAuditor.RunAudit(out string auditMsg))
            {
                Debug.LogError("[ObregonSceneBuilder] Falló auditoría de alcanzabilidad/raycast:\n" + auditMsg);
            }
            AssetDatabase.Refresh();
        }

        private static void BuildObregonUIAndDirector(
            AudioFactory.AudioLibrary audio,
            ObregonDataAndAudioBuilder.ObregonAudioBundle obrAudio,
            ScriptableObjectFactory.SoLibrary so,
            ObregonDataAndAudioBuilder.ObregonDataBundle data,
            ObregonCrimeSiteAndCastleBuilder.CrimeAndCastleRefs crimeCastle,
            ObregonCharactersAndLightingBuilder.ObregonActorsRefs actors,
            GameObject player,
            Camera mainCam)
        {
            TMP_FontAsset bodyFont = UIBuilderUtil.LoadBodyFont();
            TMP_FontAsset serifFont = UIBuilderUtil.LoadTitleFont();
            Canvas hudCanvas = UIBuilderUtil.CreateOverlayCanvas("Canvas_HUD", 20);
            hudCanvas.gameObject.AddComponent<PlayerHUD>();

            var objGo = new GameObject("Panel_Objective", typeof(RectTransform), typeof(CanvasGroup));
            objGo.transform.SetParent(hudCanvas.transform, false);
            var ort = objGo.GetComponent<RectTransform>();
            ort.anchorMin = new Vector2(0f, 1f); ort.anchorMax = new Vector2(0f, 1f);
            ort.pivot = new Vector2(0f, 1f); ort.anchoredPosition = new Vector2(36f, -32f); ort.sizeDelta = new Vector2(440f, 70f);
            var objHud = objGo.AddComponent<ObjectiveHUD>();
            var objHead = AddTmp(objGo.transform, "Header", bodyFont, "OBJETIVO", 12f, new Color(0.75f, 0.70f, 0.62f, 0.85f), new Vector2(0f, 18f), new Vector2(420f, 20f), TextAlignmentOptions.Left);
            var objDesc = AddTmp(objGo.transform, "Desc", bodyFont, "", 18f, new Color(0.92f, 0.89f, 0.84f), new Vector2(0f, -8f), new Vector2(420f, 34f), TextAlignmentOptions.Left);
            BuildReflect.SetObj(objHud, "canvasGroup", objGo.GetComponent<CanvasGroup>());
            BuildReflect.SetObj(objHud, "headerText", objHead);
            BuildReflect.SetObj(objHud, "descriptionText", objDesc);

            // Anillo de grabación POI + aviso "Grabado" + pista visor + overlay de distorsión segura y viñeta alteración
            var ringGo = new GameObject("Panel_EvidenceRing", typeof(RectTransform), typeof(CanvasGroup));
            ringGo.transform.SetParent(hudCanvas.transform, false);
            ringGo.GetComponent<RectTransform>().sizeDelta = new Vector2(64f, 64f);
            var ringFill = ringGo.AddComponent<Image>();
            ringFill.type = Image.Type.Filled; ringFill.fillMethod = Image.FillMethod.Radial360;
            ringFill.color = new Color(0.95f, 0.74f, 0.36f, 0.88f);

            var toastTmp = AddTmp(hudCanvas.transform, "Txt_EvidenceSaved", bodyFont, "", 16f, new Color(0.95f, 0.78f, 0.40f), new Vector2(0f, -56f), new Vector2(280f, 28f), TextAlignmentOptions.Center);
            var hintTmp = AddTmp(hudCanvas.transform, "Txt_CamHint", bodyFont, "[Clic der. / C] Levantar cámara · [Clic izq.] Grabar", 14f, new Color(0.86f, 0.84f, 0.78f, 0.8f), new Vector2(0f, -310f), new Vector2(560f, 24f), TextAlignmentOptions.Center);

            var distGo = new GameObject("Panel_SafeDistortion", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            distGo.transform.SetParent(hudCanvas.transform, false);
            var drt = distGo.GetComponent<RectTransform>(); drt.anchorMin = Vector2.zero; drt.anchorMax = Vector2.one; drt.sizeDelta = Vector2.zero;
            distGo.GetComponent<Image>().color = new Color(0.10f, 0.08f, 0.09f, 0.65f); distGo.GetComponent<Image>().raycastTarget = false;

            var shockGo = new GameObject("Panel_ShockVignette", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            shockGo.transform.SetParent(hudCanvas.transform, false);
            var srt = shockGo.GetComponent<RectTransform>(); srt.anchorMin = Vector2.zero; srt.anchorMax = Vector2.one; srt.sizeDelta = Vector2.zero;
            shockGo.GetComponent<Image>().color = new Color(0.02f, 0.01f, 0.01f, 0.75f); shockGo.GetComponent<Image>().raycastTarget = false;

            var fadeGo = new GameObject("Panel_FadeOverlay", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            fadeGo.transform.SetParent(hudCanvas.transform, false);
            var frt = fadeGo.GetComponent<RectTransform>(); frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one; frt.sizeDelta = Vector2.zero;
            fadeGo.GetComponent<Image>().color = Color.black; fadeGo.GetComponent<Image>().raycastTarget = false;

            var banGo = new GameObject("Panel_LocationBanner", typeof(RectTransform), typeof(CanvasGroup));
            banGo.transform.SetParent(hudCanvas.transform, false);
            banGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 150f);
            banGo.GetComponent<RectTransform>().sizeDelta = new Vector2(780f, 64f);
            var banTmp = AddTmp(banGo.transform, "Txt_Banner", serifFont, "", 24f, new Color(0.92f, 0.89f, 0.84f), Vector2.zero, new Vector2(760f, 48f), TextAlignmentOptions.Center);

            var dlgGo = new GameObject("Panel_Subtitles", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            dlgGo.transform.SetParent(hudCanvas.transform, false);
            dlgGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -250f);
            dlgGo.GetComponent<RectTransform>().sizeDelta = new Vector2(780f, 90f);
            dlgGo.GetComponent<Image>().color = new Color(0.02f, 0.02f, 0.02f, 0.70f);
            var spkTmp = AddTmp(dlgGo.transform, "Txt_Speaker", bodyFont, "", 13f, new Color(0.75f, 0.72f, 0.64f), new Vector2(0f, 24f), new Vector2(740f, 22f), TextAlignmentOptions.Center);
            var txtTmp = AddTmp(dlgGo.transform, "Txt_Content", bodyFont, "", 20f, new Color(0.95f, 0.93f, 0.88f), new Vector2(0f, -10f), new Vector2(740f, 54f), TextAlignmentOptions.Center);
            var dmg = dlgGo.AddComponent<DialogueManager>();
            var dlgSrc = dlgGo.AddComponent<AudioSource>(); dlgSrc.playOnAwake = false;
            BuildReflect.SetEnum(BuildReflect.AddComp(dlgGo, "MUUKIA.AudioChannel"), "channel", 3);
            BuildReflect.SetObj(dmg, "dialogueCanvasGroup", dlgGo.GetComponent<CanvasGroup>());
            BuildReflect.SetObj(dmg, "speakerTextTMP", spkTmp); BuildReflect.SetObj(dmg, "contentTextTMP", txtTmp);
            BuildReflect.SetObj(dmg, "dialogueAudioSource", dlgSrc); BuildReflect.SetObj(dmg, "defaultTypewriterBlip", audio.UiTypewriterBlip);

            Sprite frameSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/Textures/UI/TEX_UI_RoundedFrame.png");
            CH01ClinicSceneBuilder.BuildPauseOverlay(hudCanvas.transform, bodyFont, frameSprite, audio.UiSelect);

            // Reporter camcorder bridge
            var repSrc = player.AddComponent<AudioSource>(); repSrc.playOnAwake = false; repSrc.spatialBlend = 0f;
            BuildReflect.SetEnum(BuildReflect.AddComp(player, "MUUKIA.AudioChannel"), "channel", 1);
            var reporter = player.AddComponent<ObregonCamcorderReporter>();
            reporter.Configure(
                player.GetComponent<VideoCameraRig>(), mainCam, repSrc, obrAudio.EvidenceSavedChime, obrAudio.CameraDistortHum,
                ringGo.GetComponent<CanvasGroup>(), ringFill, toastTmp, distGo.GetComponent<CanvasGroup>(), hintTmp);

            // Director secuencial de Obregón
            var dirGo = new GameObject("[MUUKIA] ObregonSequenceDirector");
            var reactSrc = dirGo.AddComponent<AudioSource>(); reactSrc.playOnAwake = false; reactSrc.spatialBlend = 0f;
            BuildReflect.SetEnum(BuildReflect.AddComp(dirGo, "MUUKIA.AudioChannel"), "channel", 1);

            var tenSrc = crimeCastle.CastleAudioSourceAnchor.gameObject.AddComponent<AudioSource>();
            tenSrc.playOnAwake = false; tenSrc.spatialBlend = 0.85f; tenSrc.minDistance = 8f; tenSrc.maxDistance = 120f;
            BuildReflect.SetEnum(BuildReflect.AddComp(tenSrc.gameObject, "MUUKIA.AudioChannel"), "channel", 1);

            Transform seatAnc = actors.ArrivalSedanRoot != null ? actors.ArrivalSedanRoot.Find("Sedan_Cabin_Visual/CarSeat_EyeAnchor") : null;
            var dir = dirGo.AddComponent<ObregonSequenceDirector>();
            dir.Configure(
                so.TextTableMaster as TextTableSO, data.NameTable,
                data.ObjRoutine, data.ObjLookCastle, data.ObjFinishReport, data.ObjNeighbor, data.ObjLeave, data.MaderosDiary,
                reporter, crimeCastle.RoutinePOIs, crimeCastle.CastlePOI, crimeCastle.AmbiguousShadowRenderer,
                crimeCastle.CastleFocusAnchor, crimeCastle.CastleAudioSourceAnchor, seatAnc, actors.SpawnPointStand,
                actors.AmbienceMain, actors.RadioTraffic, actors.CrowdMurmur, tenSrc, reactSrc,
                obrAudio.TenabarisPulse, obrAudio.HeartbeatAlter, audio.CarDoorSlam,
                objHud, fadeGo.GetComponent<CanvasGroup>(), banGo.GetComponent<CanvasGroup>(), banTmp, shockGo.GetComponent<CanvasGroup>());
        }

        private static TMP_Text AddTmp(Transform p, string name, TMP_FontAsset font, string txt, float sz, Color col, Vector2 pos, Vector2 size, TextAlignmentOptions align)
        {
            var g = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            g.transform.SetParent(p, false);
            g.GetComponent<RectTransform>().anchoredPosition = pos;
            g.GetComponent<RectTransform>().sizeDelta = size;
            var t = g.GetComponent<TextMeshProUGUI>(); if (font != null) t.font = font;
            t.text = txt; t.fontSize = sz; t.color = col; t.alignment = align; t.raycastTarget = false;
            return t;
        }
    }
}
#endif
