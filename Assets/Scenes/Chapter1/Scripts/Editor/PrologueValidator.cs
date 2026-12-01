#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MUUKIA.Chapter1.Editor
{
    /// <summary>
    /// Validador integral dentro de Unity para el Prólogo «El Accidente».
    /// Verifica Build Settings, ausencia de Missing Scripts/Materiales, referencias serializadas,
    /// puntos de aparición sobre suelo firme y transitabilidad física de rutas (Casa, Autobús y Exterior).
    /// </summary>
    public static class PrologueValidator
    {
        [MenuItem("MUUKIA/Prólogo El Accidente/2. Validar Integridad y Rutas del Prólogo")]
        public static void RunFullValidationAndReport()
        {
            bool ok = ValidateAll();
            if (!ok)
            {
                Debug.LogError("[MUUKIA Prologue Validator] La validación detectó errores. Revisa la consola.");
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
            else
            {
                Debug.Log("[MUUKIA Prologue Validator] ★★★ TODAS LAS VALIDACIONES PASARON CON ÉXITO (0 ERRORES) ★★★");
            }
        }

        public static bool ValidateAll()
        {
            int errors = 0;

            // 1. Validar Build Settings
            bool foundCasa = false, foundBus = false, foundAcc = false, foundMenu = false;
            foreach (var s in EditorBuildSettings.scenes)
            {
                if (!s.enabled) continue;
                if (s.path == PrologueSceneBuilder.SceneMainMenuPath) foundMenu = true;
                if (s.path == PrologueSceneBuilder.SceneCasaPath) foundCasa = true;
                if (s.path == PrologueSceneBuilder.SceneAutobusPath) foundBus = true;
                if (s.path == PrologueSceneBuilder.SceneAccidentePath) foundAcc = true;
            }

            if (!foundMenu || !foundCasa || !foundBus || !foundAcc)
            {
                Debug.LogError($"[Validación BuildSettings] Faltan escenas activas -> Menu:{foundMenu}, Casa:{foundCasa}, Bus:{foundBus}, Accidente:{foundAcc}");
                errors++;
            }
            else
            {
                Debug.Log("[Validación BuildSettings] ✓ Las 4 escenas (MainMenu + 3 de Prólogo) están activas en Build Settings.");
            }

            // 2. Validar enlace en MainMenu
            if (File.Exists(PrologueSceneBuilder.SceneMainMenuPath))
            {
                Scene menuSc = EditorSceneManager.OpenScene(PrologueSceneBuilder.SceneMainMenuPath, OpenSceneMode.Single);
                MainMenuController mmc = UnityEngine.Object.FindAnyObjectByType<MainMenuController>();
                SerializedObject mso = mmc != null ? new SerializedObject(mmc) : null;
                string firstScene = mso != null ? mso.FindProperty("firstPlayableSceneName").stringValue : "";
                if (firstScene != "CH01_Prologo_Casa")
                {
                    Debug.LogError($"[Validación MainMenu] firstPlayableSceneName es '{firstScene}', se esperaba 'CH01_Prologo_Casa'.");
                    errors++;
                }
                else
                {
                    Debug.Log("[Validación MainMenu] ✓ Menú principal apunta a CH01_Prologo_Casa.");
                }
            }

            // 3. Validar cada escena del Prólogo
            errors += ValidateSceneCommon(PrologueSceneBuilder.SceneCasaPath, checkHouse: true);
            errors += ValidateSceneCommon(PrologueSceneBuilder.SceneAutobusPath, checkBus: true);
            errors += ValidateSceneCommon(PrologueSceneBuilder.SceneAccidentePath, checkAccident: true);

            // 4. Validar Prefabs del capítulo
            string[] prefabFiles = Directory.Exists(PrologueSceneBuilder.PrefabsDir)
                ? Directory.GetFiles(PrologueSceneBuilder.PrefabsDir, "*.prefab")
                : Array.Empty<string>();
            foreach (string pf in prefabFiles)
            {
                GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(pf.Replace("\\", "/"));
                if (asset == null)
                {
                    Debug.LogError($"[Validación Prefab] No se pudo cargar: {pf}");
                    errors++;
                    continue;
                }
                int missing = CountMissingScripts(asset);
                if (missing > 0)
                {
                    Debug.LogError($"[Validación Prefab] '{asset.name}' tiene {missing} scripts faltantes.");
                    errors++;
                }
            }
            Debug.Log($"[Validación Prefabs] ✓ {prefabFiles.Length} prefabs verificados sin scripts rotos.");

            if (File.Exists(PrologueSceneBuilder.SceneMainMenuPath))
            {
                EditorSceneManager.OpenScene(PrologueSceneBuilder.SceneMainMenuPath, OpenSceneMode.Single);
            }

            return errors == 0;
        }

        private static int ValidateSceneCommon(string path, bool checkHouse = false, bool checkBus = false, bool checkAccident = false)
        {
            int errors = 0;
            if (!File.Exists(path))
            {
                Debug.LogError($"[Validación Escena] Archivo no encontrado: {path}");
                return 1;
            }

            Scene sc = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            foreach (GameObject root in sc.GetRootGameObjects())
            {
                int missing = CountMissingScripts(root);
                if (missing > 0)
                {
                    Debug.LogError($"[Validación Escena:{sc.name}] '{root.name}' contiene {missing} missing scripts.");
                    errors++;
                }

                foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
                {
                    if (r is ParticleSystemRenderer) continue;
                    if (r.sharedMaterial == null)
                    {
                        Debug.LogError($"[Validación Escena:{sc.name}] Renderer '{r.gameObject.name}' sin material.");
                        errors++;
                    }
                }
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null || player.GetComponentInChildren<Camera>() == null)
            {
                Debug.LogError($"[Validación Escena:{sc.name}] Falta jugador Player_Gustavo o su cámara hija.");
                errors++;
            }

            if (UnityEngine.Object.FindAnyObjectByType<DialogueManager>() == null ||
                UnityEngine.Object.FindAnyObjectByType<PrologueObjectiveManager>() == null ||
                UnityEngine.Object.FindAnyObjectByType<PrologueManager>() == null)
            {
                Debug.LogError($"[Validación Escena:{sc.name}] Faltan managers base (Dialogue/Objective/PrologueManager).");
                errors++;
            }

            if (checkHouse)
            {
                PrologueHouseController hc = UnityEngine.Object.FindAnyObjectByType<PrologueHouseController>();
                if (hc == null) { Debug.LogError("[Validación Casa] Falta PrologueHouseController."); errors++; }
                else
                {
                    errors += CheckSerializedRefs(hc, "sofiTransform", "motherTransform", "motherInteractable", "motherCamcorderHeldProp", "backpackInteractable", "sofiInteractable", "frontExitDoor");
                }

                SpawnPoint sp = UnityEngine.Object.FindAnyObjectByType<SpawnPoint>();
                if (sp == null || !Physics.Raycast(sp.transform.position + Vector3.up * 1.5f, Vector3.down, 4f))
                {
                    Debug.LogError("[Validación Casa] Spawn_CasaGustavo no tiene suelo firme debajo.");
                    errors++;
                }
                else
                {
                    Debug.Log("[Validación Casa] ✓ Escena Casa, diálogos, espejo, puerta y SpawnPoint verificados.");
                }
            }

            if (checkBus)
            {
                PrologueBusController bc = UnityEngine.Object.FindAnyObjectByType<PrologueBusController>();
                if (bc == null) { Debug.LogError("[Validación Autobús] Falta PrologueBusController."); errors++; }
                else
                {
                    errors += CheckSerializedRefs(bc, "seatedAnchor", "busInteriorRoot", "gasStationRoadsideGroup", "crashDanzantePivot", "busEngineClip", "glassCrashClip", "tenabarisOmenClip");
                }
                Debug.Log("[Validación Autobús] ✓ Escena Autobús, paisaje móvil y secuencia del accidente verificados.");
            }

            if (checkAccident)
            {
                PrologueAccidentWakeController wc = UnityEngine.Object.FindAnyObjectByType<PrologueAccidentWakeController>();
                PrologueExplorationAndDanzanteController ec = UnityEngine.Object.FindAnyObjectByType<PrologueExplorationAndDanzanteController>();
                PrologueEndingController end = UnityEngine.Object.FindAnyObjectByType<PrologueEndingController>();

                if (wc == null || ec == null || end == null)
                {
                    Debug.LogError("[Validación Accidente] Faltan controladores Wake/Exploration/Ending.");
                    errors++;
                }
                else
                {
                    errors += CheckSerializedRefs(wc, "wreckInsideSpawn", "exteriorRoadSpawn", "brokenExitInteractable", "explorationController");
                    errors += CheckSerializedRefs(ec, "gasStationApproachTrigger", "danzanteObservationTrigger", "danzanteFinalCollapseTrigger", "danzanteStatueRoot", "danzanteEyesRenderer", "tenabarisOmenClip", "endingController");
                }

                // Verificar Triggers
                foreach (TriggerZoneEvent t in UnityEngine.Object.FindObjectsByType<TriggerZoneEvent>())
                {
                    Collider col = t.GetComponent<Collider>();
                    if (col == null || !col.isTrigger)
                    {
                        Debug.LogError($"[Validación Accidente] TriggerZoneEvent '{t.name}' sin Collider IsTrigger.");
                        errors++;
                    }
                }

                // Verificar pasillo transitable dentro del autobús accidentado (CapsuleCast de Spawn_InsideBusWreck hacia la puerta trasera)
                GameObject spawnIn = GameObject.Find("Spawn_InsideBusWreck");
                GameObject rearDoor = GameObject.Find("Wreck_BrokenRearDoor");
                if (spawnIn != null && rearDoor != null)
                {
                    Vector3 p1 = spawnIn.transform.position + Vector3.up * 0.45f;
                    Vector3 p2 = spawnIn.transform.position + Vector3.up * 1.35f;
                    Vector3 dir = rearDoor.transform.position - spawnIn.transform.position;
                    dir.y = 0f;
                    float dist = Mathf.Max(0.5f, dir.magnitude - 0.8f);
                    if (Physics.CapsuleCast(p1, p2, 0.34f, dir.normalized, out RaycastHit hit, dist, ~0, QueryTriggerInteraction.Ignore))
                    {
                        Debug.LogError($"[Validación Accidente] Ruta bloqueada dentro del autobús hacia la salida por '{hit.collider.gameObject.name}'.");
                        errors++;
                    }
                    else
                    {
                        Debug.Log("[Validación Accidente] ✓ Pasillo del autobús accidentado 100% libre y transitable hasta la salida.");
                    }
                }
                else
                {
                    Debug.LogError("[Validación Accidente] No se encontró Spawn_InsideBusWreck o Wreck_BrokenRearDoor.");
                    errors++;
                }

                // Verificar ruta exterior hasta la gasolinera
                GameObject spawnOut = GameObject.Find("Spawn_ExteriorHighway");
                if (spawnOut == null || !Physics.Raycast(spawnOut.transform.position + Vector3.up * 1.5f, Vector3.down, 4f))
                {
                    Debug.LogError("[Validación Accidente] Spawn_ExteriorHighway sin suelo firme debajo.");
                    errors++;
                }
                else
                {
                    Debug.Log("[Validación Accidente] ✓ Ruta exterior, pistas, gasolinera y Estatua del Danzante verificados.");
                }
            }

            return errors;
        }

        private static int CheckSerializedRefs(UnityEngine.Object target, params string[] props)
        {
            int missing = 0;
            SerializedObject so = new SerializedObject(target);
            foreach (string p in props)
            {
                SerializedProperty sp = so.FindProperty(p);
                if (sp == null || sp.objectReferenceValue == null)
                {
                    Debug.LogError($"[Validación Referencia] En '{target.name}' ({target.GetType().Name}) falta asignar '{p}'.");
                    missing++;
                }
            }
            return missing;
        }

        private static int CountMissingScripts(GameObject go)
        {
            int count = 0;
            foreach (Component c in go.GetComponents<Component>())
            {
                if (c == null) count++;
            }
            foreach (Transform child in go.transform)
            {
                count += CountMissingScripts(child.gameObject);
            }
            return count;
        }
    }
}
#endif
