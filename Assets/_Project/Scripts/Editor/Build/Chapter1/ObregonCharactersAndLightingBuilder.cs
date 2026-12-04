#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye la población de CH01_04_Obregon (Vecino ~1.68 m con silla/escoba, 2 peritos con maletines/linternas,
    /// oficial, curiosos, otro reportero, perro, niños y vendedor lejanos), sedán de Gustavo para entrada y salida (~25 m)
    /// e iluminación dorada de tarde WSW (azimut ~245°, elevación ~33°) con polvo cuadrado y post-proceso.
    /// </summary>
    public static class ObregonCharactersAndLightingBuilder
    {
        public struct ObregonActorsRefs
        {
            public NeighborNPC NeighborNpc;
            public Transform NeighborSpeakerPoint;
            public Transform ArrivalSedanRoot;
            public ClinicCarDoorInteractable CarDoorInteractable;
            public Transform SpawnPointStand;
            public AudioSource AmbienceMain;
            public AudioSource RadioTraffic;
            public AudioSource CrowdMurmur;
        }

        public static ObregonActorsRefs BuildActorsSedanAndLighting(
            Transform parent,
            GameObject playerRoot,
            ObregonMeshAndMaterialKit.ObregonMatSet mats,
            ClinicMeshAndMaterialKit.ClinicMaterialSet clinicMats,
            ObregonDataAndAudioBuilder.ObregonDataBundle data,
            ObregonDataAndAudioBuilder.ObregonAudioBundle audio)
        {
            var root = new GameObject("Obregon_Actors_And_Lighting").transform;
            root.SetParent(parent, false);

            // Sedán de Gustavo estacionado a ~25 m al oeste del perímetro (-22, 0.02, -2.0) mirando al este (+90°)
            ClinicVehicleBuilder.SedanRigRefs sedan = ClinicVehicleBuilder.SpawnGustavoSedan(root, new Vector3(-22.0f, 0.02f, -2.0f), 90f, clinicMats, data.MaderosDiary != null ? null : null);
            sedan.Root.name = "Veh_Gustavo_Obregon_Sedan";

            var spGo = new GameObject("SpawnPoint_Obregon");
            spGo.transform.SetParent(root, false);
            spGo.transform.SetPositionAndRotation(new Vector3(-19.5f, 0.05f, -3.4f), Quaternion.Euler(0f, -104f, 0f));
            spGo.AddComponent<SpawnPoint>();

            // Vecino (~60 años, ~1.68 m) junto a la banqueta sur cerca del lugar (9.5, 0.08, -4.4) con silla y escoba
            GameObject neighborGo = SpawnUnifiedActor(root, "NPC_Vecino_Obregon", "Neighbor", new Vector3(9.5f, 0.08f, -4.4f), -25f, CharacterPoseId.Standing);
            var nCol = neighborGo.GetComponent<CapsuleCollider>();
            if (nCol == null)
            {
                nCol = neighborGo.AddComponent<CapsuleCollider>();
                nCol.center = new Vector3(0f, 0.90f, 0f);
                nCol.radius = 0.45f;
                nCol.height = 1.80f;
            }
            if (neighborGo.GetComponent<InteractableOutline>() == null) neighborGo.AddComponent<InteractableOutline>();
            var nNpc = neighborGo.AddComponent<NeighborNPC>();
            nNpc.Configure(data.NeighborDialogue, null);
            ObregonMeshAndMaterialKit.SpawnBox(root, "Vecino_PorchChairSeat", "MESH_Obr_Chair", new Vector3(10.35f, 0.48f, -4.85f), new Vector3(0f, -18f, 0f), new Vector3(0.45f, 0.08f, 0.45f), 0.01f, 1f, mats.WoodWorn, true, false);
            ObregonMeshAndMaterialKit.SpawnBox(root, "Vecino_PorchChairBack", "MESH_Obr_ChairB", new Vector3(10.42f, 0.78f, -5.04f), new Vector3(0f, -18f, 0f), new Vector3(0.44f, 0.56f, 0.06f), 0.01f, 1f, mats.WoodWorn, true, false);
            ObregonMeshAndMaterialKit.SpawnBox(root, "Vecino_BroomStick", "MESH_Obr_Broom", new Vector3(9.95f, 0.72f, -4.55f), new Vector3(12f, 0f, -10f), new Vector3(0.035f, 1.32f, 0.035f), 0.004f, 1f, mats.WoodWorn, true, false);

            Transform speakerFocus = neighborGo.transform.Find("Visual") ?? neighborGo.transform;

            // Peritos con maletines/linternas dentro del perímetro + oficial calmo + curiosos en banquetas + reportero lejano
            SpawnForensic(root, "NPC_Forensic_1", new Vector3(-2.0f, 0.05f, 7.6f), 140f, mats);
            SpawnForensic(root, "NPC_Forensic_2", new Vector3(2.8f, 0.05f, 8.2f), -125f, mats);
            SpawnUnifiedActor(root, "NPC_Officer_Guard", "SecurityGuard", new Vector3(-5.0f, 0.08f, 4.9f), 175f, CharacterPoseId.Standing);
            SpawnUnifiedActor(root, "NPC_Onlooker_1", "WaitingWoman", new Vector3(11.6f, 0.08f, -3.9f), -32f, CharacterPoseId.Standing);
            SpawnUnifiedActor(root, "NPC_Onlooker_2", "DepartingParent", new Vector3(12.8f, 0.08f, -4.1f), -42f, CharacterPoseId.Standing);
            SpawnUnifiedActor(root, "NPC_RivalReporter", "GustavoAdult", new Vector3(-13.2f, 0.08f, 4.7f), 68f, CharacterPoseId.Standing);

            // Niños y vendedor ambulante a gran distancia (no se acercan al perímetro)
            SpawnUnifiedActor(root, "NPC_DistantChild_A", "Alexito", new Vector3(-29.5f, 0.08f, -4.2f), 90f, CharacterPoseId.Standing);
            SpawnUnifiedActor(root, "NPC_DistantChild_B", "Kike", new Vector3(-28.4f, 0.08f, -4.6f), -65f, CharacterPoseId.Standing);
            SpawnUnifiedActor(root, "NPC_DistantVendor", "Gardener", new Vector3(27.5f, 0.08f, -4.3f), -90f, CharacterPoseId.Standing);

            // Perro descansando en sombra de banqueta sur
            var dog = new GameObject("Dog_Barrio_Resting").transform;
            dog.SetParent(root, false); dog.SetPositionAndRotation(new Vector3(-7.2f, 0.08f, -5.0f), Quaternion.Euler(0f, 45f, 0f));
            ObregonMeshAndMaterialKit.SpawnBox(dog, "DogBody", "MESH_Obr_DogB", new Vector3(0f, 0.22f, 0f), Vector3.zero, new Vector3(0.24f, 0.24f, 0.56f), 0.04f, 1f, mats.WoodWorn, true, false);
            ObregonMeshAndMaterialKit.SpawnBox(dog, "DogHead", "MESH_Obr_DogH", new Vector3(0f, 0.34f, 0.30f), Vector3.zero, new Vector3(0.18f, 0.18f, 0.20f), 0.03f, 1f, mats.WoodWorn, true, false);

            // Luz dorada/anaranjada de tarde WSW (~245° azimut, ~33° elevación -> sombras largas hacia ENE) + polvo y probes
            CH01V2EnvHelper.ApplyMoodAtmosphere(
                LightingSetup.VolumeDir + "/VP_CH01_Obregon.asset",
                "Sun_Obregon_GoldenAfternoon",
                pitch: 33f, yaw: 65f,
                skyAmb: new Color(0.54f, 0.44f, 0.35f), eqAmb: new Color(0.42f, 0.32f, 0.24f), gndAmb: new Color(0.24f, 0.19f, 0.14f),
                fogColor: new Color(0.58f, 0.43f, 0.29f), fogDensity: 0.0042f,
                sunColor: new Color(1.00f, 0.72f, 0.42f), sunIntensity: 3.45f, shadowStrength: 0.86f, sunEnabled: true,
                exposure: 0.14f, contrast: 17f, saturation: -12f, colorFilter: new Color(1.00f, 0.94f, 0.85f),
                grain: 0.28f, vignette: 0.34f, bloom: 0.28f, chromatic: 0.03f);

            GameObject dust = CH01V2EnvHelper.LoadSharedPixelDust();
            if (dust != null)
                PrologueArtPassUtil.SpawnVisualPrefab(dust, root, "VFX_Afternoon_Dust", new Vector3(0f, 1.8f, 3f), Vector3.zero, Vector3.one * 1.4f, false, false);

            var rpGo = new GameObject("Probe_Obregon_Street");
            rpGo.transform.SetParent(root, false); rpGo.transform.position = new Vector3(0f, 2.5f, 2f);
            var rp = rpGo.AddComponent<ReflectionProbe>();
            rp.mode = ReflectionProbeMode.Realtime; rp.refreshMode = ReflectionProbeRefreshMode.OnAwake;
            rp.size = new Vector3(90f, 24f, 90f); rp.intensity = 0.65f; rp.boxProjection = true;

            var lpGo = new GameObject("LightProbeGroup_Obregon");
            lpGo.transform.SetParent(root, false);
            lpGo.AddComponent<LightProbeGroup>().probePositions = new[]
            {
                new Vector3(-18f, 1.5f, -2f), new Vector3(-4f, 1.5f, 0f), new Vector3(8f, 1.5f, -2f),
                new Vector3(0f, 1.6f, 6f), new Vector3(12f, 2.5f, 25f), new Vector3(24f, 8.0f, 70f)
            };

            AudioSource ambMain = AddAmbAudio(root, "AMB_Obregon_Afternoon", audio.AfternoonAmbience, 0.24f, true);
            AudioSource radio = AddAmbAudio(root, "AMB_Obregon_PatrolRadio", audio.PatrolRadioDistant, 0.14f, true);
            AudioSource murmur = AddAmbAudio(root, "AMB_Obregon_CrowdMurmur", audio.CrowdMurmur, 0.12f, true);

            return new ObregonActorsRefs
            {
                NeighborNpc = nNpc,
                NeighborSpeakerPoint = speakerFocus,
                ArrivalSedanRoot = sedan.Root.transform,
                CarDoorInteractable = sedan.DoorInteractable,
                SpawnPointStand = spGo.transform,
                AmbienceMain = ambMain,
                RadioTraffic = radio,
                CrowdMurmur = murmur
            };
        }

        private static GameObject SpawnUnifiedActor(Transform parent, string name, string presetKey, Vector3 pos, float yaw, CharacterPoseId pose)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false); go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));
            var spec = CharacterStyleKit.GetPreset(presetKey);
            if (name == "NPC_Vecino_Obregon") spec.HeightMeters = 1.68f;
            var rig = CharacterStyleKit.BuildRiggedHierarchy(go.transform, "Visual", spec);
            CharacterStyleKit.AttachControllerAndAnchor(go, rig, spec, allowHeadLook: true);
            CharacterPoseLibrary.ApplyPose(in rig, pose, spec.SeatHeight, 0f, spec.Hunched);
            return go;
        }

        private static void SpawnForensic(Transform root, string name, Vector3 pos, float yaw, ObregonMeshAndMaterialKit.ObregonMatSet mats)
        {
            GameObject f = SpawnUnifiedActor(root, name, "ClinicStaff", pos, yaw, CharacterPoseId.Crouching);
            ObregonMeshAndMaterialKit.SpawnBox(f.transform, "Flashlight", "MESH_Obr_Flash", new Vector3(0.25f, 0.72f, 0.25f), Vector3.zero, new Vector3(0.06f, 0.06f, 0.24f), 0.01f, 1f, mats.CastleDarkTrim, false, false);
        }

        private static AudioSource AddAmbAudio(Transform parent, string name, AudioClip clip, float vol, bool playAwake)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var s = go.AddComponent<AudioSource>();
            s.clip = clip; s.loop = true; s.playOnAwake = playAwake; s.volume = vol; s.spatialBlend = 0f;
            BuildReflect.SetEnum(BuildReflect.AddComp(go, "MUUKIA.AudioChannel"), "channel", 2);
            return s;
        }
    }
}
#endif
