#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MUUKIA.Art.Editor
{
    /// <summary>
    /// Fase C.5: Reconstruye la Sala y el Comedor dentro de CH01_Prologo_Casa.unity (sin tocar el Showcase),
    /// reemplazando la geometría y props antiguos por el kit modular 1m PBR y manteniendo intactos los
    /// puntos de interacción narrativos (Mamá, Maleta/Mochila, Medicinas, Videocámara y Puerta de Pasillo).
    /// </summary>
    public static class PhaseC5HouseRebuilder
    {
        private const string CasaScenePath = "Assets/Scenes/Chapter1/Scenes/CH01_Prologo_Casa.unity";
        private const string PrefabArchDir = "Assets/Art/Prefabs/Architecture";
        private const string PrefabCleanDir = "Assets/Art/Prefabs/Props/Clean";
        private const string PrefabDegradedDir = "Assets/Art/Prefabs/Props/Degraded";
        private const string PrefabDecalsDir = "Assets/Art/Prefabs/Decals";
        private const string UneaseSODir = "Assets/Art/ScriptableObjects/Unease";

        private static readonly StaticEditorFlags BakeStaticFlags =
            StaticEditorFlags.ContributeGI |
            StaticEditorFlags.OccluderStatic |
            StaticEditorFlags.OccludeeStatic |
            StaticEditorFlags.BatchingStatic |
            StaticEditorFlags.ReflectionProbeStatic;

        [MenuItem("MUUKIA/Art/Fase C.5: Reconstruir Sala-Comedor PBR en CH01_Prologo_Casa")]
        public static void RebuildLivingDiningInPrologoCasa()
        {
            if (!File.Exists(CasaScenePath))
            {
                Debug.LogError($"[Fase C.5] No se encontró {CasaScenePath}");
                return;
            }

            GameObject pfWall2m = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabArchDir + "/PF_Arch_Wall_2m.prefab");
            GameObject pfWallDoor = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabArchDir + "/PF_Arch_WallDoor_2m.prefab");
            GameObject pfWallWin = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabArchDir + "/PF_Arch_WallWindow_2m.prefab");
            GameObject pfFloor2m = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabArchDir + "/PF_Arch_Floor_2m.prefab");
            GameObject pfCeiling2m = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabArchDir + "/PF_Arch_Ceiling_2m.prefab");
            GameObject pfBaseboard = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabArchDir + "/PF_Arch_Baseboard_2m.prefab");
            GameObject pfDoor = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabArchDir + "/PF_Arch_DoorHinged.prefab");

            GameObject pfSuitcaseClean = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabCleanDir + "/PF_Art_Suitcase_Clean.prefab");
            GameObject pfSuitcaseDegraded = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDegradedDir + "/PFV_Art_Suitcase_Degraded.prefab");
            GameObject pfCamcorder = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabCleanDir + "/PF_Art_Camcorder_Hero.prefab");
            GameObject pfMedClean = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabCleanDir + "/PF_Art_Medicine_Clean.prefab");
            GameObject pfMedDeg = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDegradedDir + "/PFV_Art_Medicine_Degraded.prefab");
            GameObject pfSofa = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabCleanDir + "/PF_Art_Sofa_Clean.prefab");
            GameObject pfDiningTable = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabCleanDir + "/PF_Art_DiningTable_Clean.prefab");
            GameObject pfChair = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabCleanDir + "/PF_Art_DiningChair_Clean.prefab");
            GameObject pfCoffeeTable = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabCleanDir + "/PF_Art_CoffeeTable_Clean.prefab");
            GameObject pfPhoto = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabCleanDir + "/PF_Art_PhotoFrame_Clean.prefab");
            GameObject pfTvStand = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabCleanDir + "/PF_Art_TVStand_Clean.prefab");
            GameObject pfTvCrt = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabCleanDir + "/PF_Art_CRT_TV_Clean.prefab");
            GameObject pfDecalWater = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDecalsDir + "/PF_Decal_WaterMold.prefab");

            if (pfWall2m == null || pfSuitcaseClean == null || pfMedClean == null || pfCamcorder == null)
            {
                Debug.LogError("[Fase C.5] Ejecuta primero 'MUUKIA → Art → Fase C: Construir Kit Casa + Props + Lookdev'.");
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(CasaScenePath, OpenSceneMode.Single);

            // 1. Capturar referencias existentes antes de limpiar la geometría vieja
            GameObject mirrorProp = GameObject.Find("Espejo_Portatil_Mochila");
            GameObject motherNPC = GameObject.Find("Mama_NPC");

            // Eliminar reemplazos previos de Fase C.5 si se re-ejecuta el builder
            DestroyIfExists("PhaseC5_LivingDining_PBR");

            // 2. Remover geometría/props viejos SOLO de Sala/Comedor (preservar exterior, vecinos, Sofi, Puerta Principal, Cocina)
            RemoveOldLivingDiningGeometry();

            GameObject root = new GameObject("PhaseC5_LivingDining_PBR");
            GameObject archRoot = new GameObject("01_Architecture_1m_Static");
            archRoot.transform.SetParent(root.transform, false);

            // Zona Sala/Comedor 10m x 8m (X: -5..5, Z: -5..3), techo a 2.8m
            for (int x = -4; x < 4; x += 2)
            {
                for (int z = -4; z < 4; z += 2)
                {
                    PlaceStatic(pfFloor2m, archRoot.transform, new Vector3(x, 0f, z), Quaternion.identity);
                    PlaceStatic(pfCeiling2m, archRoot.transform, new Vector3(x, 2.8f, z), Quaternion.identity);
                }

                // Muro divisorio Norte (Z = 3.0) con vano al pasillo en X = -2..0
                GameObject nWall = (x == -2) ? pfWallDoor : pfWall2m;
                PlaceStatic(nWall, archRoot.transform, new Vector3(x, 0f, 3f), Quaternion.identity);
                PlaceStatic(pfBaseboard, archRoot.transform, new Vector3(x, 0f, 2.97f), Quaternion.identity);
            }

            // Muros Este (X = 4.0 con ventana comedor) y Oeste (X = -4.2)
            for (int z = -4; z < 4; z += 2)
            {
                GameObject eWall = (z == -2) ? pfWallWin : pfWall2m;
                PlaceStatic(eWall, archRoot.transform, new Vector3(4f, 0f, z + 2f), Quaternion.Euler(0f, 90f, 0f));
                PlaceStatic(pfWall2m, archRoot.transform, new Vector3(-4.2f, 0f, z + 2f), Quaternion.Euler(0f, 90f, 0f));
            }

            // Puerta interactiva del pasillo (dinámica, no ContributeGI)
            GameObject hallDoor = Place(pfDoor, root.transform, new Vector3(-1.45f, 0f, 3.08f), Quaternion.identity);
            hallDoor.name = "Pasillo_PuertaCuarto_PBR";
            Transform hallLeaf = hallDoor.transform.Find("DoorLeaf_Hinge");
            if (hallLeaf != null)
            {
                Component clue = CopyOrCreateClue(hallLeaf.gameObject,
                    "Cuarto de Gustavo", "Presiona [E] para revisar tu cuarto", "GUSTAVO",
                    new[] { "Ya saqué todo de mi cuarto, el camión pasa en unos minutos." });
                if (clue != null)
                {
                    SerializedObject cso = new SerializedObject(clue);
                    SerializedProperty hingeProp = cso.FindProperty("optionalHingeDoorPivot");
                    if (hingeProp != null) hingeProp.objectReferenceValue = hallLeaf;
                    SerializedProperty swingProp = cso.FindProperty("optionalDoorSwingAngle");
                    if (swingProp != null) swingProp.floatValue = -22f;
                    cso.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            // 3. Mobiliario estático (GI baked) + Silla #2 dinámica (UneaseAnchor)
            GameObject furnRoot = new GameObject("02_Furniture_PBR");
            furnRoot.transform.SetParent(root.transform, false);

            PlaceStatic(pfSofa, furnRoot.transform, new Vector3(-3.0f, 0f, -1.6f), Quaternion.Euler(0f, 90f, 0f));
            PlaceStatic(pfCoffeeTable, furnRoot.transform, new Vector3(-1.75f, 0f, -1.6f), Quaternion.identity);
            PlaceStatic(pfTvStand, furnRoot.transform, new Vector3(-2.3f, 0f, -3.6f), Quaternion.identity);
            PlaceStatic(pfTvCrt, furnRoot.transform, new Vector3(-2.3f, 0.56f, -3.6f), Quaternion.identity);

            PlaceStatic(pfDiningTable, furnRoot.transform, new Vector3(2.0f, 0f, 0.6f), Quaternion.identity);
            PlaceStatic(pfChair, furnRoot.transform, new Vector3(2.0f, 0f, -0.05f), Quaternion.identity);
            PlaceStatic(pfChair, furnRoot.transform, new Vector3(1.05f, 0f, 0.6f), Quaternion.Euler(0f, 90f, 0f));
            PlaceStatic(pfChair, furnRoot.transform, new Vector3(2.95f, 0f, 0.6f), Quaternion.Euler(0f, -90f, 0f));

            // Silla 2 dinámica (fuera de Static para no dejar sombra bakeada al desplazarse)
            GameObject chair2 = Place(pfChair, furnRoot.transform, new Vector3(2.0f, 0f, 1.25f), Quaternion.Euler(0f, 180f, 0f));
            GameObject chair2Displaced = new GameObject("Chair2_DisplacedPose");
            chair2Displaced.transform.SetParent(furnRoot.transform, false);
            chair2Displaced.transform.SetPositionAndRotation(new Vector3(1.6f, 0f, 1.55f), Quaternion.Euler(0f, -65f, 0f));
            UneaseAnchor chairAnchor = chair2.AddComponent<UneaseAnchor>();
            chairAnchor.SetAnchorId("Anchor_DiningChair_02");
            chairAnchor.ConfigureDisplacedPoseForTest(chair2Displaced.transform);

            // 4. Props Narrativos Clave (Maleta, Videocámara, Medicinas, Foto Familiar, Mamá)
            GameObject propsRoot = new GameObject("03_NarrativeProps_PBR");
            propsRoot.transform.SetParent(root.transform, false);

            // A) Maleta de Gustavo (conserva interacción de mochila + espejo portátil)
            GameObject suitcasePair = new GameObject("Mochila_Maleta_Gustavo_PBR");
            suitcasePair.transform.SetParent(propsRoot.transform, false);
            suitcasePair.transform.position = new Vector3(-1.75f, 0.44f, -1.6f);

            GameObject scClean = Place(pfSuitcaseClean, suitcasePair.transform, suitcasePair.transform.position, Quaternion.Euler(0f, 25f, 0f));
            GameObject scDeg = Place(pfSuitcaseDegraded, suitcasePair.transform, suitcasePair.transform.position, Quaternion.Euler(0f, 25f, 0f));
            scDeg.SetActive(false);

            Component bagClue = CopyOrCreateClue(scClean, "Maleta de Gustavo", "Presiona [E] para revisar tu maleta", "", null);
            UneaseAnchor suitcaseAnchor = suitcasePair.AddComponent<UneaseAnchor>();
            suitcaseAnchor.SetAnchorId("Anchor_Suitcase");
            SerializedObject saso = new SerializedObject(suitcaseAnchor);
            saso.FindProperty("cleanVariantRoot").objectReferenceValue = scClean;
            saso.FindProperty("degradedVariantRoot").objectReferenceValue = scDeg;
            saso.ApplyModifiedPropertiesWithoutUndo();

            if (mirrorProp != null)
            {
                mirrorProp.transform.SetParent(scClean.transform, true);
                mirrorProp.transform.position = scClean.transform.position + new Vector3(0.12f, 0.24f, 0.04f);
            }

            // B) Videocámara de Gustavo sobre mesa de centro
            Place(pfCamcorder, propsRoot.transform, new Vector3(-1.42f, 0.44f, -1.52f), Quaternion.Euler(0f, -38f, 0f));

            // C) Medicinas de Mamá sobre mesa de comedor
            GameObject medPair = new GameObject("Medicinas_Mama_PBR");
            medPair.transform.SetParent(propsRoot.transform, false);
            medPair.transform.position = new Vector3(2.15f, 0.78f, 0.55f);
            GameObject mClean = Place(pfMedClean, medPair.transform, medPair.transform.position, Quaternion.identity);
            GameObject mDeg = Place(pfMedDeg, medPair.transform, medPair.transform.position, Quaternion.identity);
            mDeg.SetActive(false);

            UneaseAnchor medAnchor = medPair.AddComponent<UneaseAnchor>();
            medAnchor.SetAnchorId("Anchor_MedicineTable");
            SerializedObject maso = new SerializedObject(medAnchor);
            maso.FindProperty("cleanVariantRoot").objectReferenceValue = mClean;
            maso.FindProperty("degradedVariantRoot").objectReferenceValue = mDeg;
            maso.ApplyModifiedPropertiesWithoutUndo();

            // D) Foto familiar con DisplacePose
            GameObject photo = Place(pfPhoto, propsRoot.transform, new Vector3(-2.65f, 0.56f, -3.55f), Quaternion.Euler(0f, 18f, 0f));
            GameObject photoTilt = new GameObject("Photo_DisplacedPose");
            photoTilt.transform.SetParent(propsRoot.transform, false);
            photoTilt.transform.SetPositionAndRotation(photo.transform.position, Quaternion.Euler(0f, 18f, 14f));
            UneaseAnchor photoAnchor = photo.AddComponent<UneaseAnchor>();
            photoAnchor.SetAnchorId("Anchor_FamilyPhoto");
            photoAnchor.ConfigureDisplacedPoseForTest(photoTilt.transform);

            // E) Mamá repositioned cleanly en el comedor junto a las medicinas
            if (motherNPC != null)
            {
                motherNPC.transform.position = new Vector3(2.15f, 0f, 1.95f);
                motherNPC.transform.rotation = Quaternion.Euler(0f, -145f, 0f);
            }

            // F) Decal DBuffer + DecayZone bajo ventana comedor
            if (pfDecalWater != null)
            {
                Place(pfDecalWater, propsRoot.transform, new Vector3(3.85f, 0.65f, -1.0f), Quaternion.Euler(0f, -90f, 0f));
            }
            GameObject dzGO = new GameObject("DecayZone_Window");
            dzGO.transform.SetParent(root.transform, false);
            dzGO.transform.position = new Vector3(3.8f, 0.9f, -1.0f);
            dzGO.AddComponent<DecayZone>().SetZoneParameters(0.05f, 0.6f, 0.1f, 0.12f);

            // 5. Re-enlazar PrologueHouseController.backpackInteractable hacia la nueva maleta PBR
            RebindPrologueHouseController(bagClue, mirrorProp);

            // 6. Enlazar eventos Unease en UneaseManager si ya existe en la escena
            WireUneaseEventsInScene();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, CasaScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[MUUKIA Fase C.5] Sala/Comedor PBR reconstruidos en CH01_Prologo_Casa.unity manteniendo interacciones de Mamá, Maleta, Medicinas y Videocámara.");
        }

        private static void RemoveOldLivingDiningGeometry()
        {
            string[] exactNames =
            {
                "Floor_House", "Ceiling_House", "Sala_Sofa", "Sala_MesaCentro", "Sala_Alfombra",
                "Sala_MuebleTV", "Sala_Televisor", "Comedor_Mesa", "Fotografia_Familiar",
                "Mochila_Gustavo", "Pasillo_PuertaCuarto", "Ventana_Sala_Marco", "Ventana_Comedor_Marco"
            };
            foreach (string name in exactNames)
            {
                DestroyIfExists(name);
            }

            // Prefijos antiguos dentro de la escena
            GameObject[] allObjects = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
            foreach (GameObject go in allObjects)
            {
                if (go == null) continue;
                string n = go.name;
                if (n.StartsWith("Viga_") || n.StartsWith("Zocalo_") || n.StartsWith("Comedor_Silla_") ||
                    n.StartsWith("Wall_Interior_") || n.StartsWith("Wall_Back_") || n.StartsWith("Wall_Left_") || n.StartsWith("Wall_Right_"))
                {
                    UnityEngine.Object.DestroyImmediate(go);
                }
            }
        }

        private static void DestroyIfExists(string name)
        {
            GameObject go = GameObject.Find(name);
            if (go != null) UnityEngine.Object.DestroyImmediate(go);
        }

        private static GameObject Place(GameObject prefab, Transform parent, Vector3 pos, Quaternion rot)
        {
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.transform.SetPositionAndRotation(pos, rot);
            return go;
        }

        private static GameObject PlaceStatic(GameObject prefab, Transform parent, Vector3 pos, Quaternion rot)
        {
            GameObject go = Place(prefab, parent, pos, rot);
            SetStaticFlagsRecursive(go, BakeStaticFlags);
            return go;
        }

        private static void SetStaticFlagsRecursive(GameObject root, StaticEditorFlags flags)
        {
            if (root == null) return;
            GameObjectUtility.SetStaticEditorFlags(root, flags);
            foreach (Transform child in root.transform)
            {
                SetStaticFlagsRecursive(child.gameObject, flags);
            }
        }

        private static Component CopyOrCreateClue(GameObject target, string clueTitle, string prompt, string speaker, string[] dialogueLines)
        {
            Type clueType = Type.GetType("MUUKIA.Chapter1.PrologueInteractableClue, Assembly-CSharp");
            if (clueType == null) return null;

            Component clue = target.GetComponent(clueType) ?? target.AddComponent(clueType);
            SerializedObject so = new SerializedObject(clue);
            SetStr(so, "clueTitle", clueTitle);
            SetStr(so, "promptMessage", prompt);
            SetStr(so, "speakerName", speaker);
            if (dialogueLines != null)
            {
                SerializedProperty linesProp = so.FindProperty("dialogueLines");
                if (linesProp != null)
                {
                    linesProp.arraySize = dialogueLines.Length;
                    for (int i = 0; i < dialogueLines.Length; i++)
                    {
                        linesProp.GetArrayElementAtIndex(i).stringValue = dialogueLines[i];
                    }
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            return clue;
        }

        private static void RebindPrologueHouseController(Component newBackpackClue, GameObject mirrorProp)
        {
            Type houseCtrlType = Type.GetType("MUUKIA.Chapter1.PrologueHouseController, Assembly-CSharp");
            if (houseCtrlType == null) return;

            UnityEngine.Object houseCtrl = UnityEngine.Object.FindAnyObjectByType(houseCtrlType, FindObjectsInactive.Include);
            if (houseCtrl == null) return;

            SerializedObject hso = new SerializedObject(houseCtrl);
            if (newBackpackClue != null)
            {
                SerializedProperty bp = hso.FindProperty("backpackInteractable");
                if (bp != null) bp.objectReferenceValue = newBackpackClue;
            }
            if (mirrorProp != null)
            {
                SerializedProperty mp = hso.FindProperty("backpackMirrorProp");
                if (mp != null) mp.objectReferenceValue = mirrorProp;
            }
            hso.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WireUneaseEventsInScene()
        {
            UneaseManager um = UnityEngine.Object.FindAnyObjectByType<UneaseManager>(FindObjectsInactive.Include);
            if (um == null) return;

            string[] eventNames =
            {
                "SO_UE_House_ChairShift.asset",
                "SO_UE_House_PhotoTilt.asset",
                "SO_UE_House_MedicineSpill.asset",
                "SO_UE_House_HallDoorAjar.asset"
            };
            var loaded = new List<UneaseEventSO>();
            foreach (string fn in eventNames)
            {
                UneaseEventSO evt = AssetDatabase.LoadAssetAtPath<UneaseEventSO>($"{UneaseSODir}/{fn}");
                if (evt != null) loaded.Add(evt);
            }
            if (loaded.Count > 0)
            {
                SerializedObject uso = new SerializedObject(um);
                SerializedProperty list = uso.FindProperty("scheduledEvents");
                if (list != null)
                {
                    list.arraySize = loaded.Count;
                    for (int i = 0; i < loaded.Count; i++)
                    {
                        list.GetArrayElementAtIndex(i).objectReferenceValue = loaded[i];
                    }
                    uso.ApplyModifiedPropertiesWithoutUndo();
                }
            }
        }

        private static void SetStr(SerializedObject so, string prop, string val)
        {
            SerializedProperty p = so.FindProperty(prop);
            if (p != null) p.stringValue = val;
        }
    }
}
#endif
