#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye el lugar del crimen (sin cuerpo ni sangre: casa de 1 piso, portón 3 m, cinta, conos,
    /// marcadores numerados, 2 patrullas genéricas, camioneta de prensa) y "El Castillo" privado
    /// de 3 niveles + torreón (19–21 m) sobre terraplén a ~88 m con ventanas ojivales (1.2×2.2 m)
    /// y silueta ambigua tenue para Estado 4.
    /// </summary>
    public static class ObregonCrimeSiteAndCastleBuilder
    {
        public struct CrimeAndCastleRefs
        {
            public EvidenceTarget[] RoutinePOIs; // 1..5
            public EvidenceTarget CastlePOI;
            public Renderer AmbiguousShadowRenderer;
            public Transform CastleAudioSourceAnchor;
            public Transform CastleFocusAnchor;
        }

        public static CrimeAndCastleRefs BuildCrimeSiteAndCastle(
            Transform parent,
            ObregonMeshAndMaterialKit.ObregonMatSet mats,
            ObregonNameTableSO names)
        {
            var crimeRoot = new GameObject("Obregon_CrimeScene_Site").transform;
            crimeRoot.SetParent(parent, false);

            // Casa del lugar (1 piso, fachada Z=14.2, portón metálico 3.0 m en Z=9.2, patio frontal Z=6..14)
            ObregonMeshAndMaterialKit.SpawnBox(crimeRoot, "CrimeHouse_Main", "MESH_Obr_CHouse", new Vector3(0f, 1.75f, 14.8f), Vector3.zero, new Vector3(11.5f, 3.5f, 7.6f), 0.03f, 1.75f, mats.PlasterWarm);
            ObregonMeshAndMaterialKit.SpawnBox(crimeRoot, "CrimeHouse_Parapet", "MESH_Obr_CHPara", new Vector3(0f, 3.65f, 14.8f), Vector3.zero, new Vector3(11.8f, 0.36f, 7.8f), 0.02f, 1.5f, mats.BrickHouse, true, false);
            ObregonMeshAndMaterialKit.SpawnBox(crimeRoot, "CrimeHouse_Door", "MESH_Obr_CHDoor", new Vector3(-2.4f, 1.05f, 10.98f), Vector3.zero, new Vector3(0.90f, 2.10f, 0.08f), 0.01f, 1f, mats.WoodWorn, true, false);
            ObregonMeshAndMaterialKit.SpawnBox(crimeRoot, "CrimeHouse_Win", "MESH_Obr_CHWin", new Vector3(2.2f, 1.55f, 10.98f), Vector3.zero, new Vector3(1.80f, 1.20f, 0.08f), 0.01f, 1f, mats.WindowGlass, true, false);
            ObregonMeshAndMaterialKit.SpawnBox(crimeRoot, "CrimeYard_WallW", "MESH_Obr_CYW", new Vector3(-4.6f, 0.85f, 9.2f), Vector3.zero, new Vector3(6.2f, 1.70f, 0.22f), 0.02f, 1.5f, mats.ConcreteBlock);
            ObregonMeshAndMaterialKit.SpawnBox(crimeRoot, "CrimeYard_WallE", "MESH_Obr_CYE", new Vector3(4.6f, 0.85f, 9.2f), Vector3.zero, new Vector3(6.2f, 1.70f, 0.22f), 0.02f, 1.5f, mats.ConcreteBlock);
            ObregonMeshAndMaterialKit.SpawnBox(crimeRoot, "CrimeYard_Gate3m", "MESH_Obr_CGate", new Vector3(0f, 0.95f, 9.2f), new Vector3(0f, -24f, 0f), new Vector3(3.0f, 1.90f, 0.06f), 0.01f, 1f, mats.RustMetal);

            // Perímetro de cinta de acordonamiento genérica (alto 1.08 m en banqueta/lote Z=5.8, sin sangre ni cuerpo)
            for (int p = -3; p <= 3; p++)
                ObregonMeshAndMaterialKit.SpawnBox(crimeRoot, $"TapePost_{p + 3}", "MESH_Obr_TPost", new Vector3(p * 2.5f, 0.56f, 5.8f), Vector3.zero, new Vector3(0.06f, 1.12f, 0.06f), 0.008f, 1f, mats.ConeOrange);
            ObregonMeshAndMaterialKit.SpawnBox(crimeRoot, "PoliceTape_Front", "MESH_Obr_TapeF", new Vector3(0f, 1.06f, 5.8f), Vector3.zero, new Vector3(15.2f, 0.08f, 0.03f), 0.002f, 1f, mats.TapeHazard, true, false);
            ObregonMeshAndMaterialKit.SpawnBox(crimeRoot, "PoliceTape_W", "MESH_Obr_TapeW", new Vector3(-7.5f, 1.06f, 7.6f), Vector3.zero, new Vector3(0.03f, 0.08f, 3.6f), 0.002f, 1f, mats.TapeHazard, true, false);
            ObregonMeshAndMaterialKit.SpawnBox(crimeRoot, "PoliceTape_E", "MESH_Obr_TapeE", new Vector3(7.5f, 1.06f, 7.6f), Vector3.zero, new Vector3(0.03f, 0.08f, 3.6f), 0.002f, 1f, mats.TapeHazard, true, false);

            // Conos, marcadores numerados 1..4 y maletín/lámpara forense (cero gore)
            for (int m = 0; m < 4; m++)
            {
                float mx = -2.2f + m * 1.45f;
                float mz = 6.9f + (m % 2) * 1.15f;
                ObregonMeshAndMaterialKit.SpawnBox(crimeRoot, $"EvidenceMarker_{m + 1}", "MESH_Obr_EvMk", new Vector3(mx, 0.14f, mz), new Vector3(0f, m * 18f, 0f), new Vector3(0.16f, 0.18f, 0.16f), 0.01f, 1f, mats.MarkerYellow, true, false);
                ClinicBuildingBuilder.AddWorldLabel(crimeRoot, $"Txt_Marker_{m + 1}", new Vector3(mx, 0.25f, mz), (m + 1).ToString(), 0.48f, Color.black, false);
                ObregonMeshAndMaterialKit.SpawnBox(crimeRoot, $"CrimeCone_{m}", "MESH_Obr_Cone", new Vector3(-4.0f + m * 2.6f, 0.25f, 5.1f), Vector3.zero, new Vector3(0.28f, 0.50f, 0.28f), 0.02f, 1f, mats.ConeOrange);
            }
            ObregonMeshAndMaterialKit.SpawnBox(crimeRoot, "Forensic_Case", "MESH_Obr_Case", new Vector3(-2.6f, 0.20f, 7.2f), new Vector3(0f, 22f, 0f), new Vector3(0.52f, 0.18f, 0.38f), 0.02f, 1f, mats.CastleDarkTrim, true, false);
            var pressNoteGo = ObregonMeshAndMaterialKit.SpawnBox(crimeRoot, "INT_Obregon_PressNote", "MESH_Obr_PNote", new Vector3(-2.6f, 0.31f, 7.2f), new Vector3(0f, 22f, 0f), new Vector3(0.24f, 0.015f, 0.32f), 0.002f, 1f, mats.TapeHazard, true, false);
            pressNoteGo.AddComponent<InteractableOutline>();
            var pressClueComp = pressNoteGo.AddComponent<ClueInteractable>();
            var pressClueSo = UnityEditor.AssetDatabase.LoadAssetAtPath<ClueDefinitionSO>(ObregonDataAndAudioBuilder.DataDir + "/SO_Clue_CH01_04_PressNote.asset");
            if (pressClueSo != null)
            {
                BuildReflect.SetObj(pressClueComp, "clueDefinition", pressClueSo);
                BuildReflect.SetBool(pressClueComp, "interactOnce", false);
                BuildReflect.SetBool(pressClueComp, "openInDocumentViewer", true);
            }

            // 2 patrullas genéricas sin emblemas + 1 camioneta de prensa genérica
            SpawnGenericPatrol(crimeRoot, "Patrol_Unit_1", new Vector3(-6.2f, 0.02f, 1.7f), 84f, mats);
            SpawnGenericPatrol(crimeRoot, "Patrol_Unit_2", new Vector3(8.5f, 0.02f, -1.7f), -98f, mats);
            SpawnPressVan(crimeRoot, new Vector3(-14.2f, 0.02f, 1.8f), 88f, mats);

            // El Castillo privado de 3 niveles + torreón (22 m) en lote baldío oeste-suroeste junto al fin de la calle (~47 m del perímetro, <= 13 m de la calle)
            var castleRoot = new GameObject("Obregon_ElCastillo_PrivateMansion").transform;
            castleRoot.SetParent(parent, false);
            castleRoot.SetPositionAndRotation(new Vector3(-45.0f, 0f, -10.0f), Quaternion.Euler(0f, -106f, 0f));

            Renderer shadowRend = BuildCastleArchitecture(castleRoot, mats, names, out Transform castleWinCenter);

            // Puntos de evidencia POI 1..5 (rutina) + POI 6 (ventanas del castillo)
            EvidenceTarget[] routine =
            {
                CreatePoi(crimeRoot, "POI_1_FacadeGate", new Vector3(0f, 1.85f, 10.2f), new Vector3(4.5f, 3.0f, 3.0f), "ch01_obr_poi_1", "CH01_Obregon_Evidencia_1", 2.0f, 28f),
                CreatePoi(crimeRoot, "POI_2_CordonMarkers", new Vector3(0.2f, 0.85f, 6.6f), new Vector3(5.0f, 2.0f, 2.5f), "ch01_obr_poi_2", "CH01_Obregon_Evidencia_2", 2.0f, 24f),
                CreatePoi(crimeRoot, "POI_3_PatrolForensics", new Vector3(-6.0f, 1.10f, 2.0f), new Vector3(5.2f, 2.2f, 3.2f), "ch01_obr_poi_3", "CH01_Obregon_Evidencia_3", 2.0f, 28f),
                CreatePoi(crimeRoot, "POI_4_Onlookers", new Vector3(11.5f, 1.35f, -3.4f), new Vector3(4.6f, 2.2f, 2.8f), "ch01_obr_poi_4", "CH01_Obregon_Evidencia_4", 2.0f, 32f),
                CreatePoi(crimeRoot, "POI_5_BarrioCastleView", new Vector3(8.5f, 2.00f, 4.0f), new Vector3(6.0f, 3.4f, 4.0f), "ch01_obr_poi_5", "CH01_Obregon_Evidencia_5", 2.0f, 45f)
            };

            EvidenceTarget castlePoi = CreatePoi(castleRoot, "POI_6_CastleWindows", new Vector3(-1.5f, 12.2f, -6.8f), new Vector3(9.0f, 7.5f, 4.5f),
                "ch01_obr_poi_castle", "CH01_Obregon_CastilloGrabado", 3.0f, 95f);
            castlePoi.gameObject.SetActive(false); // activado únicamente en Estado 4

            var audioAnchor = new GameObject("AudioAnchor_Tenabaris_Castle").transform;
            audioAnchor.SetParent(castleRoot, false); audioAnchor.localPosition = new Vector3(-2.5f, 10f, -6f);

            return new CrimeAndCastleRefs
            {
                RoutinePOIs = routine,
                CastlePOI = castlePoi,
                AmbiguousShadowRenderer = shadowRend,
                CastleAudioSourceAnchor = audioAnchor,
                CastleFocusAnchor = castleWinCenter
            };
        }

        private static Renderer BuildCastleArchitecture(
            Transform cRoot, ObregonMeshAndMaterialKit.ObregonMatSet mats, ObregonNameTableSO names, out Transform focusAnchor)
        {
            // Terraplén elevado (H=3.2 m, asentado en suelo Y=0) + barda perimetral y reja orientada hacia la calle
            ObregonMeshAndMaterialKit.SpawnBox(cRoot, "Castle_Embankment", "MESH_Obr_Emb", new Vector3(0f, 1.5f, 0f), Vector3.zero, new Vector3(26f, 3.2f, 24f), 0.35f, 4f, mats.YardDirtGravel);
            ObregonMeshAndMaterialKit.SpawnBox(cRoot, "Castle_RetainingWall_S", "MESH_Obr_RetW", new Vector3(0f, 1.8f, -12.1f), Vector3.zero, new Vector3(26f, 3.6f, 0.5f), 0.04f, 2f, mats.CastleCantera);
            ObregonMeshAndMaterialKit.SpawnBox(cRoot, "Castle_IronGate", "MESH_Obr_CGate2", new Vector3(0f, 4.3f, -11.8f), Vector3.zero, new Vector3(3.4f, 2.2f, 0.1f), 0.01f, 1f, mats.RustMetal);

            // Bloque principal 3 niveles (18×14 m, Y=4.0..18.5 m) + corona de almenas
            ObregonMeshAndMaterialKit.SpawnBox(cRoot, "Castle_MainKeep", "MESH_Obr_Keep", new Vector3(1.5f, 11.2f, 0f), Vector3.zero, new Vector3(16.5f, 14.4f, 12.8f), 0.08f, 2.5f, mats.CastleBrick);
            ObregonMeshAndMaterialKit.SpawnBox(cRoot, "Castle_BasePlinth", "MESH_Obr_CPlinth", new Vector3(1.5f, 5.2f, 0f), Vector3.zero, new Vector3(17.1f, 2.4f, 13.4f), 0.06f, 2f, mats.CastleCantera);
            for (float ax = -6.0f; ax <= 9.0f; ax += 2.5f)
                ObregonMeshAndMaterialKit.SpawnBox(cRoot, $"Castle_Merlon_S_{ax:F1}", "MESH_Obr_Merl", new Vector3(ax, 19.0f, -6.2f), Vector3.zero, new Vector3(1.1f, 1.2f, 0.55f), 0.03f, 1f, mats.CastleCantera, true, false);

            // Torreón esquinero suroeste (sube a 21.5 m sobre la base -> ~17.5 m sobre terraplén / 21.5 m totales)
            ObregonMeshAndMaterialKit.SpawnBox(cRoot, "Castle_SW_Turret", "MESH_Obr_Turret", new Vector3(-7.2f, 12.8f, -5.8f), Vector3.zero, new Vector3(4.8f, 17.6f, 4.8f), 0.18f, 2.0f, mats.CastleBrick);
            ObregonMeshAndMaterialKit.SpawnBox(cRoot, "Castle_TurretCrown", "MESH_Obr_TCrown", new Vector3(-7.2f, 21.8f, -5.8f), Vector3.zero, new Vector3(5.3f, 0.9f, 5.3f), 0.06f, 1.5f, mats.CastleCantera, true, false);

            // Ventanas ojivales angostas (1.2 × 2.2 m a 8–15 m de altura) en fachada sur y oeste iluminada
            Renderer keyShadow = null;
            focusAnchor = new GameObject("Castle_WindowFocus").transform;
            focusAnchor.SetParent(cRoot, false); focusAnchor.localPosition = new Vector3(-1.5f, 14.2f, -6.6f);

            foreach (float wy in new[] { 9.5f, 14.2f })
            foreach (float wx in new[] { -2.8f, 0.8f, 4.4f })
            {
                ObregonMeshAndMaterialKit.SpawnBox(cRoot, $"ArchWin_Frame_{wx:F0}_{wy:F0}", "MESH_Obr_AWin", new Vector3(wx, wy, -6.48f), Vector3.zero, new Vector3(1.36f, 2.38f, 0.16f), 0.02f, 1f, mats.CastleCantera, true, false);
                ObregonMeshAndMaterialKit.SpawnBox(cRoot, $"ArchWin_Glass_{wx:F0}_{wy:F0}", "MESH_Obr_AWGl", new Vector3(wx, wy, -6.54f), Vector3.zero, new Vector3(1.16f, 2.16f, 0.04f), 0.005f, 1f, mats.WindowGlass, true, false);
                ObregonMeshAndMaterialKit.SpawnBox(cRoot, $"ArchWin_PointTop_{wx:F0}_{wy:F0}", "MESH_Obr_AWTop", new Vector3(wx, wy + 1.18f, -6.48f), new Vector3(0f, 0f, 45f), new Vector3(0.92f, 0.92f, 0.15f), 0.015f, 1f, mats.CastleCantera, true, false);
            }
            // Ventanas oeste recibiendo luz cálida de la tarde
            foreach (float wz in new[] { -2.5f, 2.5f })
                ObregonMeshAndMaterialKit.SpawnBox(cRoot, $"WestWin_{wz:F0}", "MESH_Obr_AWGl", new Vector3(-6.85f, 13.8f, wz), Vector3.zero, new Vector3(0.05f, 2.18f, 1.18f), 0.005f, 1f, mats.WindowGlass, true, false);

            // Sombra ambigua casi imperceptible dentro del vano central superior (sin rasgos faciales ni jumpscare)
            var shad = ObregonMeshAndMaterialKit.SpawnBox(cRoot, "Castle_AmbiguousWindowShadow", "MESH_Obr_Shadow",
                new Vector3(-2.8f, 13.9f, -6.36f), Vector3.zero, new Vector3(0.58f, 1.38f, 0.04f), 0.02f, 1f, mats.ShadowAmbiguous, false, false);
            keyShadow = shad.GetComponent<Renderer>();

            // Vegetación descuidada en el lote elevado
            foreach (Vector3 sh in new[] { new Vector3(-11f, 4.3f, -10f), new Vector3(10f, 4.3f, -11f), new Vector3(-3f, 4.3f, -12f) })
            {
                var bush = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                bush.name = "NeglectedScrub"; bush.transform.SetParent(cRoot, false); bush.transform.localPosition = sh;
                bush.transform.localScale = new Vector3(2.2f, 1.3f, 2.0f);
                Object.DestroyImmediate(bush.GetComponent<Collider>()); bush.GetComponent<Renderer>().sharedMaterial = mats.YardDirtGravel;
            }
            return keyShadow;
        }

        private static void SpawnGenericPatrol(Transform root, string name, Vector3 pos, float yaw, ObregonMeshAndMaterialKit.ObregonMatSet mats)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false); go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));
            VehicleStyleKit.BuildDetailedSedanVisual(go.transform, mats.CastleDarkTrim, mats.AsphaltWorn, mats.WindowGlass, mats.RustMetal, isPolicePatrol: true, isStatic: true);
            go.AddComponent<BoxCollider>().size = new Vector3(1.88f, 1.50f, 4.50f);

            var lightGo = new GameObject("Patrol_RoofGlow");
            lightGo.transform.SetParent(go.transform, false); lightGo.transform.localPosition = new Vector3(0f, 1.62f, -0.15f);
            var l = lightGo.AddComponent<Light>();
            l.type = LightType.Point; l.range = 6.5f; l.intensity = 1.25f; l.color = new Color(0.95f, 0.35f, 0.25f); l.shadows = LightShadows.None;
        }

        private static void SpawnPressVan(Transform root, Vector3 pos, float yaw, ObregonMeshAndMaterialKit.ObregonMatSet mats)
        {
            var v = new GameObject("PressVan_Generic").transform;
            v.SetParent(root, false); v.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));
            ObregonMeshAndMaterialKit.SpawnBox(v, "VanBody", "MESH_Obr_VanB", new Vector3(0f, 1.15f, 0f), Vector3.zero, new Vector3(2.05f, 1.85f, 4.85f), 0.08f, 1.5f, mats.PressVanPaint);
            ObregonMeshAndMaterialKit.SpawnBox(v, "VanDish", "MESH_Obr_VanD", new Vector3(0f, 2.25f, -0.5f), new Vector3(-25f, 0f, 0f), new Vector3(0.65f, 0.14f, 0.65f), 0.03f, 1f, mats.RustMetal, true, false);
        }

        private static EvidenceTarget CreatePoi(Transform p, string name, Vector3 pos, Vector3 size, string id, string flag, float sec, float maxDist)
        {
            var go = new GameObject(name);
            go.transform.SetParent(p, false); go.transform.localPosition = pos;
            var bc = go.AddComponent<BoxCollider>();
            bc.isTrigger = true; bc.size = size;
            var et = go.AddComponent<EvidenceTarget>();
            et.Configure(id, null, null, null, flag, sec, maxDist, needsNightVision: false);
            return et;
        }
    }
}
#endif
