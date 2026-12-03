using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MUUKIA
{
    /// <summary>
    /// Estados lineales estrictos del Prólogo (sin ramificaciones).
    /// </summary>
    public enum PrologueState
    {
        None = 0,
        Scene1_PrepareMirror = 10,
        Scene1_TalkToMother = 11,
        Scene1_GiveMirrorToSofi = 12,
        Scene1_MotherFarewell = 13,
        Scene1_BoardBus = 14,
        Scene2_BusRide = 20,
        Scene2_StatueFallAndCrash = 21,
        Scene3_WakeUpInWreck = 30,
        Scene3_NavigateWreck = 31,
        Scene3_ExitAndFaint = 32,
        PrologueCompleted = 40
    }

    /// <summary>
    /// Gestor maestro del flujo lineal del Prólogo, checkpoints por escena y recuperación anti-softlock.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameFlowManager : MonoBehaviour
    {
        public static GameFlowManager Instance { get; private set; }

        [Header("Seguridad Anti-Softlock")]
        [SerializeField] private float softlockMinY = -6.0f;
        [SerializeField] private bool allowManualUnstuckKey = true;

        public PrologueState CurrentState { get; private set; } = PrologueState.None;

        public event Action<PrologueState, PrologueState> OnStateChanged;
        public event Action<string> OnCheckpointSaved;
        public event Action OnPlayerRespawned;

        private Vector3 safePosition;
        private Quaternion safeRotation = Quaternion.identity;
        private bool hasSafeCheckpoint;
        private string activeSpawnId = "SpawnPoint_Prologue";

        public static GameFlowManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            GameObject go = new GameObject("[MUUKIA] GameFlowManager");
            DontDestroyOnLoad(go);
            return go.AddComponent<GameFlowManager>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                if (transform.parent == null && gameObject.name.Contains("GameFlowManager"))
                {
                    Destroy(gameObject);
                }
                else
                {
                    Destroy(this);
                }
                return;
            }

            Instance = this;
            if (transform.parent == null)
            {
                DontDestroyOnLoad(gameObject);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (!hasSafeCheckpoint || Time.timeScale == 0f) return;

            if (allowManualUnstuckKey && MUUKIAInput.WasUnstuckRespawnPressedThisFrame())
            {
                RespawnAtLastCheckpoint();
                return;
            }

            if (GustavoController.Instance != null && !GustavoController.Instance.IsCutsceneLocked)
            {
                if (GustavoController.Instance.transform.position.y < softlockMinY)
                {
                    Debug.LogWarning("[MUUKIA GameFlow] Jugador fuera de límites; regresando al último checkpoint.");
                    RespawnAtLastCheckpoint();
                }
            }
        }

        /// <summary>
        /// Inicializa el estado de escena y guarda el checkpoint de arranque sin permitir retrocesos o saltos.
        /// </summary>
        public void BeginSceneFlow(string sceneName, PrologueState entryState, Transform defaultSpawn = null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Transform playerT = player != null ? player.transform : null;

            CheckpointSystem.EnsureInstance().ApplyPendingRestoreIfMatches(sceneName, playerT);

            if (defaultSpawn != null)
            {
                RegisterSafeCheckpoint(defaultSpawn.position, defaultSpawn.rotation, defaultSpawn.name);
            }
            else if (playerT != null)
            {
                RegisterSafeCheckpoint(playerT.position, playerT.rotation, "SpawnPoint_Prologue");
            }

            SetState(entryState);
            SaveSceneCheckpoint(activeSpawnId);
        }

        public void SetState(PrologueState nextState)
        {
            if (CurrentState == nextState) return;
            PrologueState prev = CurrentState;
            CurrentState = nextState;
            OnStateChanged?.Invoke(prev, nextState);
        }

        /// <summary>
        /// Avanza únicamente si el estado actual coincide con el paso lineal esperado.
        /// </summary>
        public bool TryAdvanceState(PrologueState expectedCurrent, PrologueState nextState)
        {
            if (CurrentState != expectedCurrent) return false;
            SetState(nextState);
            return true;
        }

        public void RegisterSafeCheckpoint(Vector3 position, Quaternion rotation, string spawnId = "SpawnPoint_Prologue")
        {
            safePosition = position;
            safeRotation = rotation;
            activeSpawnId = string.IsNullOrEmpty(spawnId) ? "SpawnPoint_Prologue" : spawnId;
            hasSafeCheckpoint = true;
        }

        public void SaveSceneCheckpoint(string spawnPointId = "")
        {
            string sceneName = SceneManager.GetActiveScene().name;
            string sid = string.IsNullOrEmpty(spawnPointId) ? activeSpawnId : spawnPointId;
            CheckpointSystem.EnsureInstance().SaveCheckpoint(sid);
            OnCheckpointSaved?.Invoke(sceneName);
        }

        public void RespawnAtLastCheckpoint()
        {
            if (!hasSafeCheckpoint) return;

            if (GustavoController.Instance != null)
            {
                GustavoController.Instance.TeleportTo(safePosition, safeRotation);
                var crouch = GustavoController.Instance.GetComponent<PlayerCrouch>();
                if (crouch != null) crouch.SetPostureImmediate(false, false);
            }
            else
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    player.transform.SetPositionAndRotation(safePosition, safeRotation);
                }
            }

            OnPlayerRespawned?.Invoke();
        }
    }
}
