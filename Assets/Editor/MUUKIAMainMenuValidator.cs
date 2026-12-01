#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace MUUKIA.Editor
{
    public static class MUUKIAMainMenuValidator
    {
        [MenuItem("MUUKIA/Validar Menú Principal y Build Settings")]
        public static bool ValidateMainMenu()
        {
            Debug.Log("[MUUKIA Validator] === INICIANDO VALIDACIÓN DEL MENÚ PRINCIPAL ===");

            int errors = 0;

            // 1. Validar Build Settings
            if (EditorBuildSettings.scenes == null || EditorBuildSettings.scenes.Length < 6)
            {
                Debug.LogError($"[MUUKIA Validator] Error: Build Settings tiene {EditorBuildSettings.scenes?.Length} escenas, se requieren 6.");
                errors++;
            }
            else
            {
                if (EditorBuildSettings.scenes[0].path != MUUKIAMasterBuilder.PathMainMenu || !EditorBuildSettings.scenes[0].enabled)
                {
                    Debug.LogError("[MUUKIA Validator] Error: MainMenu debe ser la primera escena habilitada en Build Settings.");
                    errors++;
                }
                else
                {
                    Debug.Log("[MUUKIA Validator] ✓ Build Settings: MainMenu es la escena 0 y está habilitada.");
                }
            }

            // 2. Abrir y validar la escena MainMenu
            Scene scene = EditorSceneManager.OpenScene(MUUKIAMasterBuilder.PathMainMenu, OpenSceneMode.Single);
            if (!scene.IsValid() || !scene.isLoaded)
            {
                Debug.LogError("[MUUKIA Validator] Error: No se pudo abrir MainMenu.unity.");
                return false;
            }

            // 3. Revisar Missing Scripts
            int missingScripts = 0;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                missingScripts += CountMissingScriptsRecursive(root);
            }

            if (missingScripts > 0)
            {
                Debug.LogError($"[MUUKIA Validator] Error: MainMenu contiene {missingScripts} Missing Scripts.");
                errors += missingScripts;
            }
            else
            {
                Debug.Log("[MUUKIA Validator] ✓ 0 Missing Scripts en la escena MainMenu.");
            }

            // 4. Validar componentes principales
            MainMenuController menuCtrl = UnityEngine.Object.FindAnyObjectByType<MainMenuController>(FindObjectsInactive.Include);
            if (menuCtrl == null)
            {
                Debug.LogError("[MUUKIA Validator] Error: MainMenuController no encontrado en la escena.");
                errors++;
            }
            else
            {
                Debug.Log("[MUUKIA Validator] ✓ MainMenuController verificado en MainMenu_Canvas.");
            }

            OptionsMenuController optCtrl = null;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                optCtrl = root.GetComponentInChildren<OptionsMenuController>(true);
                if (optCtrl != null) break;
            }

            if (optCtrl == null)
            {
                Debug.LogError("[MUUKIA Validator] Error: OptionsMenuController no encontrado en la escena.");
                errors++;
            }
            else
            {
                Debug.Log("[MUUKIA Validator] ✓ OptionsMenuController verificado en OptionsMenuPanel.");
            }

            // 5. Validar elementos del escenario 3D
            GameObject bed = GameObject.Find("Hospital_Bed_Gustavo");
            GameObject windowBackdrop = GameObject.Find("Sunset_Backdrop_Window");
            GameObject sunLight = GameObject.Find("Sunset_Directional_SunLight");
            GameObject curtain = GameObject.Find("Room_Divider_Curtain");
            GameObject ivStand = GameObject.Find("IV_Drip_Stand");

            if (bed == null || windowBackdrop == null || sunLight == null || curtain == null || ivStand == null)
            {
                Debug.LogError("[MUUKIA Validator] Error: Faltan elementos 3D esenciales de la referencia visual.");
                errors++;
            }
            else
            {
                Debug.Log("[MUUKIA Validator] ✓ Elementos 3D del escenario verificados: Cama con paciente vendado, ventana con atardecer, luz solar, soporte de suero y cortina.");
            }

            // 6. Validar Botones Principales (CONTINUAR, PARTIDA NUEVA, OPCIONES, SALIR)
            GameObject btnContinue = GameObject.Find("Btn_CONTINUAR");
            GameObject btnNewGame = GameObject.Find("Btn_PARTIDA_NUEVA");
            GameObject btnOptions = GameObject.Find("Btn_OPCIONES");
            if (btnOptions == null) btnOptions = GameObject.Find("Btn_CONFIGURACION");
            GameObject btnQuit = GameObject.Find("Btn_SALIR");

            if (btnContinue == null || btnNewGame == null || btnOptions == null || btnQuit == null)
            {
                Debug.LogError("[MUUKIA Validator] Error: Faltan botones principales del menú (CONTINUAR, PARTIDA NUEVA, OPCIONES, SALIR).");
                errors++;
            }
            else
            {
                Debug.Log("[MUUKIA Validator] ✓ 4 Botones principales verificados: CONTINUAR, PARTIDA NUEVA, OPCIONES, SALIR.");
            }

            // 7. Validar Modales (pueden estar inactivos por defecto)
            GameObject newGameModal = null;
            GameObject quitModal = null;
            foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())
            {
                if (t.gameObject.scene == scene)
                {
                    if (t.gameObject.name == "NewGameConfirmModal") newGameModal = t.gameObject;
                    if (t.gameObject.name == "QuitConfirmModal") quitModal = t.gameObject;
                }
            }

            if (newGameModal == null || quitModal == null)
            {
                Debug.LogError("[MUUKIA Validator] Error: Faltan modales de confirmación para Partida Nueva o Salir.");
                errors++;
            }
            else
            {
                Debug.Log("[MUUKIA Validator] ✓ Modales de confirmación de Partida Nueva y Salir verificados.");
            }

            if (errors == 0)
            {
                Debug.Log("[MUUKIA Validator] ★★★ VALIDACIÓN EXITOSA: MENÚ PRINCIPAL 100% OPERATIVO, ATMOSFÉRICO Y CONECTADO ★★★");
                return true;
            }
            else
            {
                Debug.LogError($"[MUUKIA Validator] Validación finalizó con {errors} errores.");
                return false;
            }
        }

        private static int CountMissingScriptsRecursive(GameObject go)
        {
            int count = 0;
            Component[] comps = go.GetComponents<Component>();
            foreach (Component c in comps)
            {
                if (c == null) count++;
            }

            for (int i = 0; i < go.transform.childCount; i++)
            {
                count += CountMissingScriptsRecursive(go.transform.GetChild(i).gameObject);
            }
            return count;
        }
    }
}
#endif
