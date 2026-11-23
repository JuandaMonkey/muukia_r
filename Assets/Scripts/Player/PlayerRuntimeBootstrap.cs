using UnityEngine;
using UnityEngine.SceneManagement;

namespace MUUKIA
{
    /// <summary>
    /// Red de seguridad en tiempo de ejecución para las escenas jugables.
    /// Si una escena se cargó sin un jugador funcional (por ejemplo, cuando el constructor automático
    /// no pudo instanciar el prefab Player_Gustavo y dejó un cubo de reemplazo sin cámara),
    /// construye a Gustavo completo con CharacterController, controles, cámara y HUD,
    /// lo posiciona en el SpawnPoint y evita el mensaje "No cameras rendering".
    /// </summary>
    public static class PlayerRuntimeBootstrap
    {
        private const string PlayerName = "Player_Gustavo";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Additive) return;
            if (scene.name == SceneTransitionManager.SCENE_MAIN_MENU) return;

            EnsurePlayableScene();
        }

        /// <summary>
        /// Verifica que la escena tenga un jugador controlable y al menos una cámara activa.
        /// </summary>
        public static void EnsurePlayableScene()
        {
            bool isGameplayScene =
                Object.FindAnyObjectByType<Chapter1GameDirector>() != null ||
                Object.FindAnyObjectByType<SpawnPoint>() != null ||
                GameObject.Find(PlayerName) != null;

            if (isGameplayScene && Object.FindAnyObjectByType<PlayerMovement>() == null)
            {
                GameObject player = BuildRuntimePlayer();
                if (player != null)
                {
                    Debug.LogWarning("[MUUKIA] La escena no tenía un jugador funcional. Se construyó Player_Gustavo en tiempo de ejecución. " +
                                     "Usa 'MUUKIA > Reconstruir Proyecto Completo' para regenerar las escenas.");

                    PlayerHUD hud = Object.FindAnyObjectByType<PlayerHUD>();
                    if (hud != null) hud.RebindPlayer();
                }
            }

            EnsureAnyCamera();
        }

        private static GameObject BuildRuntimePlayer()
        {
            SpawnPoint spawn = Object.FindAnyObjectByType<SpawnPoint>();
            GameObject placeholder = GameObject.Find(PlayerName);

            Vector3 position = Vector3.up * 0.1f;
            Quaternion rotation = Quaternion.identity;

            if (placeholder != null)
            {
                position = placeholder.transform.position;
                rotation = placeholder.transform.rotation;

                // Retirar el cubo de reemplazo (sin componentes de jugador) antes de calcular el suelo
                placeholder.name = PlayerName + "_Placeholder";
                placeholder.SetActive(false);
                Object.Destroy(placeholder);
            }

            if (spawn != null)
            {
                position = spawn.transform.position;
                rotation = spawn.transform.rotation;
            }

            // Construir inactivo para que todos los Awake encuentren la cámara hija al activarse
            GameObject playerGO = new GameObject(PlayerName);
            playerGO.SetActive(false);
            playerGO.tag = "Player";
            playerGO.transform.SetPositionAndRotation(position, rotation);

            CharacterController cc = playerGO.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.stepOffset = 0.35f;

            GameObject camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            camGO.transform.SetParent(playerGO.transform, false);
            camGO.transform.localPosition = new Vector3(0f, 1.62f, 0f);
            Camera cam = camGO.AddComponent<Camera>();
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 400f;
            cam.fieldOfView = 60f;
            cam.clearFlags = CameraClearFlags.Skybox;
            camGO.AddComponent<AudioListener>();

            // Eliminar cualquier otro AudioListener para evitar advertencias duplicadas
            foreach (AudioListener listener in Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None))
            {
                if (listener != null && listener.gameObject != camGO) Object.Destroy(listener);
            }

            playerGO.AddComponent<PlayerStamina>();
            playerGO.AddComponent<PlayerHealth>();
            playerGO.AddComponent<PlayerCrouch>();
            playerGO.AddComponent<PlayerMovement>();
            playerGO.AddComponent<PlayerLook>();
            playerGO.AddComponent<PlayerPickup>();
            playerGO.AddComponent<PlayerInteraction>();
            playerGO.AddComponent<PlayerInventory>();
            playerGO.AddComponent<VideoCameraRig>();
            playerGO.AddComponent<GustavoController>();

            AudioSource breath = playerGO.AddComponent<AudioSource>();
            breath.playOnAwake = false;

            playerGO.SetActive(true);

            ResolveSpawnInsideSolidColliders(playerGO);

            if (spawn != null) spawn.Spawn(playerGO.transform);

            return playerGO;
        }

        /// <summary>
        /// Si el jugador aparece dentro de un BoxCollider sólido que envuelve un edificio completo
        /// (por ejemplo la casa de Hermosillo), sustituye ese bloque por colisionadores de malla
        /// para que el interior sea transitable.
        /// </summary>
        private static void ResolveSpawnInsideSolidColliders(GameObject player)
        {
            Vector3 probe = player.transform.position + Vector3.up * 1.0f;
            Collider[] hits = Physics.OverlapSphere(probe, 0.3f, ~0, QueryTriggerInteraction.Ignore);

            foreach (Collider col in hits)
            {
                if (col == null || col.gameObject == player) continue;
                if (!(col is BoxCollider box)) continue;
                if (!box.bounds.Contains(probe)) continue;

                // Ignorar suelos y objetos pequeños: solo envolventes grandes
                Vector3 size = box.bounds.size;
                if (size.y < 2.5f || size.x < 3f || size.z < 3f) continue;

                MeshFilter[] filters = box.GetComponentsInChildren<MeshFilter>();
                foreach (MeshFilter mf in filters)
                {
                    if (mf.sharedMesh == null) continue;
                    if (mf.GetComponent<MeshCollider>() != null) continue;
                    MeshCollider mc = mf.gameObject.AddComponent<MeshCollider>();
                    mc.sharedMesh = mf.sharedMesh;
                }

                box.enabled = false;
                Debug.LogWarning($"[MUUKIA] El jugador aparecía dentro del colisionador sólido de '{box.name}'. Se reemplazó por colisionadores de malla.");
            }
        }

        private static void EnsureAnyCamera()
        {
            foreach (Camera c in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
            {
                if (c != null && c.isActiveAndEnabled) return;
            }

            GameObject camGO = new GameObject("Fallback Camera");
            camGO.tag = "MainCamera";
            camGO.transform.position = new Vector3(0f, 1.7f, -5f);
            Camera cam = camGO.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;

            if (Object.FindAnyObjectByType<AudioListener>() == null)
            {
                camGO.AddComponent<AudioListener>();
            }

            Debug.LogWarning("[MUUKIA] No había ninguna cámara activa en la escena. Se creó una cámara de respaldo.");
        }
    }
}
