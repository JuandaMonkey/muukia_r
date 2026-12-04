#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye la población de personajes unificados (Mamá ~1.58 m encorvada, personal, señora esperando,
    /// guardia cordial sin armas, familia, jardinero), fauna (palomas/tórtolas, gata en barda), vida ambiental,
    /// teléfono en primera persona e iluminación solar ESE (~110°, elevación ~35°) con probes y post-proceso.
    /// </summary>
    public static class ClinicCharactersAndLifeBuilder
    {
        public struct ActorsAndEnvRefs
        {
            public ClinicCompanionFollower MamaFollower;
            public ClinicAmbientAgents AmbientAgents;
            public Transform ArrivalCamTransform;
            public Camera ArrivalCamera;
            public Transform[] ArrivalPathPoints;
            public Transform StandingSpawnPoint;
            public Transform FPPhoneRoot;
            public AudioSource AmbienceMain;
            public AudioSource TrafficWind;
        }

        public static ActorsAndEnvRefs BuildCharactersAndLighting(
            Transform parent,
            GameObject playerRoot,
            Camera playerCam,
            CharacterFactory.CharacterLibrary chars,
            ClinicBuildingBuilder.ClinicBuildingRefs bldgRefs,
            ClinicMeshAndMaterialKit.ClinicMaterialSet mats,
            ClinicAmbientAgents.TrafficCarEntry[] trafficCars,
            Transform[] heatHazeQuads,
            ClinicDataAndAudioBuilder.ClinicAudioBundle audio)
        {
            var root = new GameObject("Clinic_Characters_And_Life").transform;
            root.SetParent(parent, false);

            // Spawn de Gustavo de pie junto a puerta del conductor (ya cerrada), mirando edificio y Mamá (Z=-12, X=-1.45)
            var spGo = new GameObject("SpawnPoint_Clinic");
            spGo.transform.SetParent(root, false);
            spGo.transform.SetPositionAndRotation(new Vector3(-1.45f, 0.05f, -12.0f), Quaternion.Euler(0f, 18f, 0f));
            spGo.AddComponent<SpawnPoint>();

            // Ruta de Mamá (~30 m desde copiloto -> paso peatonal -> banqueta -> rampa ADA -> descanso)
            var wpRoot = new GameObject("Clinic_Mother_Path").transform;
            wpRoot.SetParent(root, false);
            ClinicCompanionFollower.PathWaypoint[] path =
            {
                MakeWp(wpRoot, "WP0_PassSide", new Vector3(1.35f, 0.05f, -12.0f), 1.00f, false, false),
                MakeWp(wpRoot, "WP1_Lane", new Vector3(0.65f, 0.05f, -2.5f), 1.00f, false, false),
                MakeWp(wpRoot, "WP2_Crosswalk", new Vector3(0.35f, 0.05f, 5.6f), 0.72f, true, false),
                MakeWp(wpRoot, "WP3_Sidewalk", new Vector3(-2.2f, 0.08f, 11.0f), 0.98f, false, false),
                MakeWp(wpRoot, "WP4_RampEntry", new Vector3(-9.7f, 0.08f, 14.9f), 0.90f, false, true),
                MakeWp(wpRoot, "WP5_RampTop", new Vector3(-2.0f, 0.60f, 15.0f), 0.78f, false, true),
                MakeWp(wpRoot, "WP6_DoorLanding", bldgRefs.EntranceWaitAnchor.position, 0.80f, false, false)
            };

            // Mamá envejecida (~1.58 m, estilo unificado CharacterStyleKit vía chars.Mother)
            GameObject momGo = (GameObject)PrefabUtility.InstantiatePrefab(chars.Mother);
            momGo.name = "NPC_Mama_Clinic";
            momGo.transform.SetParent(root, false);
            momGo.transform.SetPositionAndRotation(new Vector3(1.35f, 0.05f, -12.0f), Quaternion.Euler(0f, -6f, 0f));
            var momOldNpc = momGo.GetComponent<MotherNPC>();
            if (momOldNpc != null) momOldNpc.enabled = false;
            var momOldLook = momGo.GetComponent<MotherLookAtController>();
            if (momOldLook != null) momOldLook.SetSeated(false);
            var follower = momGo.AddComponent<ClinicCompanionFollower>();
            follower.Configure(path, playerRoot.transform, bldgRefs.LobbyInsideTarget, momGo.GetComponentInChildren<Animator>(), momGo.GetComponent<CharacterRigController>());

            // Personal, figurantes, fauna y vida ambiental
            ClinicAmbientAgents agents = BuildLifeAndFauna(root, bldgRefs, mats);

            // Cámara e itinerario cinemático breve de Arrival (~5.5 s, entrada desde calle sur al cajón hero)
            var arrPathRoot = new GameObject("Clinic_ArrivalCar_Path").transform;
            arrPathRoot.SetParent(root, false);
            Transform[] arrPts =
            {
                MakeDummy(arrPathRoot, "Arr0_Street", new Vector3(-7.5f, 0.02f, -24.0f), new Vector3(0f, 32f, 0f)),
                MakeDummy(arrPathRoot, "Arr1_Gate", new Vector3(-4.2f, 0.02f, -18.0f), new Vector3(0f, 24f, 0f)),
                MakeDummy(arrPathRoot, "Arr2_Turn", new Vector3(-0.6f, 0.02f, -14.2f), new Vector3(0f, 6f, 0f)),
                MakeDummy(arrPathRoot, "Arr3_Park", new Vector3(0f, 0.02f, -12.0f), new Vector3(0f, 0f, 0f))
            };
            var arrCamGo = new GameObject("Cam_Clinic_Arrival", typeof(Camera));
            arrCamGo.transform.SetParent(root, false);
            arrCamGo.transform.SetPositionAndRotation(new Vector3(4.6f, 1.95f, -7.2f), Quaternion.Euler(7f, -150f, 0f));
            var arrCam = arrCamGo.GetComponent<Camera>();
            arrCam.fieldOfView = 46f;
            arrCam.nearClipPlane = 0.08f;
            arrCam.gameObject.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
            arrCam.enabled = false;

            // Rig simple de teléfono en primera persona adjunto a PlayerCamera (sin marcas)
            Transform fpPhone = BuildFirstPersonPhone(playerCam.transform, mats);

            // Iluminación de mañana en Hermosillo (sol ESE azimut ~110°, elevación ~35°, sombras duras, post-proceso cálido luminoso)
            ApplyMorningSonoraAtmosphere(root, out AudioSource ambMain, out AudioSource trafficWind, audio);

            agents.Configure(
                trafficCars,
                CollectPatrols(agents),
                null,
                CollectBirds(root),
                root.Find("Cat_PerimeterWall/Tail"),
                heatHazeQuads);

            return new ActorsAndEnvRefs
            {
                MamaFollower = follower,
                AmbientAgents = agents,
                ArrivalCamTransform = arrCamGo.transform,
                ArrivalCamera = arrCam,
                ArrivalPathPoints = arrPts,
                StandingSpawnPoint = spGo.transform,
                FPPhoneRoot = fpPhone,
                AmbienceMain = ambMain,
                TrafficWind = trafficWind
            };
        }

        private static ClinicAmbientAgents BuildLifeAndFauna(Transform root, ClinicBuildingBuilder.ClinicBuildingRefs bldgRefs, ClinicMeshAndMaterialKit.ClinicMaterialSet mats)
        {
            // Recepcionista interior (observada tras puerta de vidrio)
            SpawnActor(root, "NPC_ReceptionStaff", "ClinicStaff", bldgRefs.StaffDeskAnchor.position, 180f, CharacterPoseId.Standing);
            // Guardia de seguridad cordial en caseta sur (sin armas visibles)
            SpawnActor(root, "NPC_SecurityGuard", "SecurityGuard", new Vector3(-3.8f, 0.04f, -18.8f), 195f, CharacterPoseId.Standing);
            // Señora tranquila esperando en banca del jardín este
            SpawnActor(root, "NPC_WaitingLady", "WaitingWoman", new Vector3(7.6f, 0.08f, 12.2f), 185f, CharacterPoseId.SeatedChair);
            // Jardinero cuidando la jardinera este
            SpawnActor(root, "NPC_Gardener", "Gardener", new Vector3(13.8f, 0.08f, 13.8f), 15f, CharacterPoseId.Standing);

            // Personal caminando por banqueta este + familia que se retira tranquila
            GameObject wNurse = SpawnActor(root, "NPC_WalkingStaff", "ClinicStaff", new Vector3(4.2f, 0.08f, 13.8f), 90f, CharacterPoseId.Walking);
            GameObject wParent = SpawnActor(root, "NPC_DepartingParent", "DepartingParent", new Vector3(-13.5f, 0.08f, 11.4f), -90f, CharacterPoseId.Walking);
            SpawnActor(wParent.transform, "NPC_DepartingChild", "Alexito", new Vector3(0.55f, 0f, -0.35f), 0f, CharacterPoseId.Walking);

            // Palomas / tórtolas en plaza + gata en barda sur-oeste
            for (int i = 0; i < 4; i++)
            {
                Vector3 bp = new Vector3(-6.2f + i * 0.65f, 0.10f, 11.8f + (i % 2) * 0.45f);
                var bird = new GameObject("Bird_" + i);
                bird.transform.SetParent(root, false); bird.transform.localPosition = bp;
                ClinicMeshAndMaterialKit.SpawnWorldBox(bird.transform, "Body", "MESH_BirdB", Vector3.zero, new Vector3(-15f, 0f, 0f), new Vector3(0.10f, 0.10f, 0.22f), 0.02f, 1f, mats.ConcreteSidewalk, false, false);
                ClinicMeshAndMaterialKit.SpawnWorldBox(bird.transform, "Head", "MESH_BirdH", new Vector3(0f, 0.08f, 0.11f), Vector3.zero, new Vector3(0.06f, 0.07f, 0.08f), 0.015f, 1f, mats.PlinthDark, false, false);
            }
            var cat = new GameObject("Cat_PerimeterWall");
            cat.transform.SetParent(root, false);
            cat.transform.SetPositionAndRotation(new Vector3(-16.5f, 1.32f, -21.5f), Quaternion.Euler(0f, 35f, 0f));
            ClinicMeshAndMaterialKit.SpawnWorldBox(cat.transform, "Body", "MESH_CatB", new Vector3(0f, 0.12f, 0f), Vector3.zero, new Vector3(0.16f, 0.18f, 0.36f), 0.03f, 1f, mats.AmberAccent, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cat.transform, "Head", "MESH_CatH", new Vector3(0f, 0.24f, 0.19f), Vector3.zero, new Vector3(0.13f, 0.13f, 0.13f), 0.025f, 1f, mats.AmberAccent, false, false);
            var tail = ClinicMeshAndMaterialKit.SpawnWorldBox(cat.transform, "Tail", "MESH_CatT", new Vector3(0f, 0.16f, -0.20f), new Vector3(24f, 0f, 0f), new Vector3(0.03f, 0.03f, 0.26f), 0.008f, 1f, mats.AmberAccent, false, false);
            tail.name = "Tail";

            var agents = root.gameObject.AddComponent<ClinicAmbientAgents>();
            wNurse.tag = "Untagged";
            return agents;
        }

        private static GameObject SpawnActor(Transform parent, string name, string presetKey, Vector3 pos, float yaw, CharacterPoseId pose)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));
            var spec = CharacterStyleKit.GetPreset(presetKey);
            var rig = CharacterStyleKit.BuildRiggedHierarchy(go.transform, "Visual", spec);
            CharacterStyleKit.AttachControllerAndAnchor(go, rig, spec, allowHeadLook: true);
            CharacterPoseLibrary.ApplyPose(in rig, pose, spec.SeatHeight, 0f, spec.Hunched);
            return go;
        }

        private static Transform BuildFirstPersonPhone(Transform camTr, ClinicMeshAndMaterialKit.ClinicMaterialSet mats)
        {
            var phone = new GameObject("FP_PhoneRig").transform;
            phone.SetParent(camTr, false);
            phone.localPosition = new Vector3(0.16f, -0.45f, 0.32f);
            phone.localEulerAngles = new Vector3(-22f, -14f, 4f);
            ClinicMeshAndMaterialKit.SpawnWorldBox(phone, "PhoneChassis", "MESH_FP_Phone", Vector3.zero, Vector3.zero, new Vector3(0.074f, 0.148f, 0.009f), 0.002f, 1f, mats.Asphalt, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(phone, "PhoneScreen", "MESH_FP_Screen", new Vector3(0f, 0f, -0.005f), Vector3.zero, new Vector3(0.066f, 0.132f, 0.002f), 0.001f, 1f, mats.StuccoWarmWhite, false, false);
            phone.gameObject.SetActive(false);
            return phone;
        }

        private static void ApplyMorningSonoraAtmosphere(Transform root, out AudioSource ambMain, out AudioSource trafficWind, ClinicDataAndAudioBuilder.ClinicAudioBundle audio)
        {
            // Sol mañana Hermosillo: azimut ESE (~110°) -> rot Y ≈ 110° (o iluminando desde +X/-Z hacia -X/+Z), elevación ~35°
            CH01V2EnvHelper.ApplyDaylightAtmosphere(
                LightingSetup.VolumeDir + "/VP_CH01_Clinic.asset",
                "Sun_Hermosillo_Morning",
                pitch: 35f, yaw: -70f,
                fogColor: new Color(0.56f, 0.49f, 0.40f), fogDensity: 0.0032f,
                sunIntensity: 3.35f, exposure: 0.18f, contrast: 15f, saturation: -11f,
                grain: 0.24f, vignette: 0.30f);

            // Haz de luz y polvo bajo marquesina de entrada
            GameObject shaft = CH01V2EnvHelper.LoadSharedSunShaft();
            GameObject dust = CH01V2EnvHelper.LoadSharedPixelDust();
            if (shaft != null)
                PrologueArtPassUtil.SpawnVisualPrefab(shaft, root, "VFX_Portico_SunShaft", new Vector3(-1.4f, 3.2f, 15.8f), new Vector3(38f, 108f, 0f), Vector3.one * 0.95f, true, false);
            if (dust != null)
                PrologueArtPassUtil.SpawnVisualPrefab(dust, root, "VFX_Portico_Dust", new Vector3(0f, 1.8f, 16.5f), Vector3.zero, Vector3.one, false, false);

            var rpGo = new GameObject("Probe_Clinic_Parking");
            rpGo.transform.SetParent(root, false); rpGo.transform.position = new Vector3(0f, 2.2f, 4f);
            var rp = rpGo.AddComponent<ReflectionProbe>();
            rp.mode = ReflectionProbeMode.Realtime; rp.refreshMode = ReflectionProbeRefreshMode.OnAwake;
            rp.size = new Vector3(60f, 14f, 52f); rp.intensity = 0.65f; rp.boxProjection = true;

            var lpGo = new GameObject("LightProbeGroup_Clinic");
            lpGo.transform.SetParent(root, false);
            var lpg = lpGo.AddComponent<LightProbeGroup>();
            lpg.probePositions = new[]
            {
                new Vector3(0f, 1.4f, -12f), new Vector3(0f, 1.4f, 5f), new Vector3(-5f, 1.4f, 14f),
                new Vector3(0f, 1.8f, 16.8f), new Vector3(0f, 1.8f, 21f), new Vector3(-12f, 1.5f, 10f), new Vector3(12f, 1.5f, 10f)
            };

            ambMain = CreateAmbAudio(root, "AMB_Clinic_Morning", audio.MorningAmbience, 0.22f);
            trafficWind = CreateAmbAudio(root, "AMB_Clinic_TrafficWind", audio.DistantTrafficWind, 0.14f);
        }

        private static AudioSource CreateAmbAudio(Transform parent, string name, AudioClip clip, float vol)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var s = go.AddComponent<AudioSource>();
            s.clip = clip; s.loop = true; s.playOnAwake = true; s.volume = vol; s.spatialBlend = 0f;
            var ch = BuildReflect.AddComp(go, "MUUKIA.AudioChannel");
            BuildReflect.SetEnum(ch, "channel", 2);
            return s;
        }

        private static ClinicAmbientAgents.PatrollingWalkerEntry[] CollectPatrols(ClinicAmbientAgents a)
        {
            Transform staff = a.transform.Find("NPC_WalkingStaff");
            Transform family = a.transform.Find("NPC_DepartingParent");
            return new[]
            {
                new ClinicAmbientAgents.PatrollingWalkerEntry { target = staff, animator = staff != null ? staff.GetComponentInChildren<Animator>() : null, pointA = new Vector3(4.2f, 0.08f, 13.8f), pointB = new Vector3(17.5f, 0.08f, 13.8f), speed = 1.05f, pauseAtEnds = 3.5f },
                new ClinicAmbientAgents.PatrollingWalkerEntry { target = family, animator = family != null ? family.GetComponentInChildren<Animator>() : null, pointA = new Vector3(-10.5f, 0.08f, 11.4f), pointB = new Vector3(-22.5f, 0.08f, -10.5f), speed = 0.88f, pauseAtEnds = 4.0f }
            };
        }

        private static ClinicAmbientAgents.BirdEntry[] CollectBirds(Transform root)
        {
            var list = new ClinicAmbientAgents.BirdEntry[4];
            for (int i = 0; i < 4; i++)
            {
                Transform b = root.Find("Bird_" + i);
                list[i] = new ClinicAmbientAgents.BirdEntry { target = b, homePos = b != null ? b.localPosition : Vector3.zero, phase = i * 1.4f };
            }
            return list;
        }

        private static ClinicCompanionFollower.PathWaypoint MakeWp(Transform parent, string name, Vector3 pos, float mult, bool cross, bool ramp)
        {
            var g = new GameObject(name).transform; g.SetParent(parent, false); g.position = pos;
            return new ClinicCompanionFollower.PathWaypoint { point = g, speedMultiplier = mult, isCrosswalk = cross, isRamp = ramp };
        }

        private static Transform MakeDummy(Transform parent, string name, Vector3 pos, Vector3 rot)
        {
            var g = new GameObject(name).transform; g.SetParent(parent, false);
            g.localPosition = pos; g.localEulerAngles = rot;
            return g;
        }
    }
}
#endif
