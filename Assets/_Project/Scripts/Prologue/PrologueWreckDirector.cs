using System.Collections;
using TMPro;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Director de Escena 3 del Prólogo (PR03_Restos):
    /// despertar borroso ("¡Sofi!"), exploración lineal por restos (gateo 0.64 m y obstáculo apartable),
    /// salida por rampa de parabrisas y encuentro en Punto C (ojos rojos + tenábaris + desmayo -> CH01_01_Home / MONTAGE_01 según FlowConfigSO).
    /// </summary>
    public sealed class PrologueWreckDirector : MonoBehaviour
    {
        [Header("Datos y Efectos")]
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private ObjectiveDefinitionSO objFindSofi;
        [SerializeField] private PrologueEffectsController effects;
        [SerializeField] private Transform frontCabinSafeCheckpoint;
        [SerializeField] private FlowConfigSO flowConfig;
        [SerializeField] private TMP_FontAsset bridgeTitleFont;

        [Header("Danzante Yaqui (Punto C)")]
        [SerializeField] private GameObject dancerEyeLeft;
        [SerializeField] private GameObject dancerEyeRight;
        [SerializeField] private Transform dancerFocusTarget;
        [SerializeField] private AudioSource tenabarisSource;
        [SerializeField] private float wakeBlurDuration = 3.0f;
        [SerializeField] private float faintCollapseDuration = 3.8f;

        private bool encounterStarted;

        public void Configure(
            TextTableSO table, ObjectiveDefinitionSO findSofiObj, PrologueEffectsController fx,
            Transform safeCabinPoint, GameObject eyeL, GameObject eyeR, Transform focusTarget, AudioSource tenabaris)
        {
            textTable = table;
            objFindSofi = findSofiObj;
            effects = fx;
            frontCabinSafeCheckpoint = safeCabinPoint;
            dancerEyeLeft = eyeL;
            dancerEyeRight = eyeR;
            dancerFocusTarget = focusTarget;
            tenabarisSource = tenabaris;
        }

        public void SetBridgeConfig(FlowConfigSO cfg, TMP_FontAsset titleFont)
        {
            flowConfig = cfg;
            bridgeTitleFont = titleFont;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            if (textTable != null) TextLookup.RegisterTable(textTable);
            if (dancerEyeLeft != null) dancerEyeLeft.SetActive(false);
            if (dancerEyeRight != null) dancerEyeRight.SetActive(false);

            if (AudioSettingsService.Instance != null)
            {
                AudioSettingsService.Instance.ApplyVolumes();
                AudioSettingsService.Instance.RouteSceneAudioSources();
            }

            SpawnPoint sp = FindAnyObjectByType<SpawnPoint>();
            GameFlowManager.EnsureInstance().BeginSceneFlow(SceneTransitionManager.SCENE_PR03_RESTOS, PrologueState.Scene3_WakeUpInWreck, sp != null ? sp.transform : null);

            StartCoroutine(WakeUpSequenceRoutine());
        }

        private IEnumerator WakeUpSequenceRoutine()
        {
            if (GustavoController.Instance != null)
            {
                GustavoController.Instance.LockPlayerForCutscene(true, hideHUD: false);
            }

            DialogueManager.Instance?.ShowThoughtByKey("pr.s3.wake_sofi", textTable, 2.8f);

            bool blurCleared = false;
            if (effects != null)
            {
                effects.PlayWakeUpBlurClear(wakeBlurDuration, () => blurCleared = true);
            }
            else
            {
                blurCleared = true;
            }

            while (!blurCleared) yield return null;

            if (GustavoController.Instance != null)
            {
                GustavoController.Instance.LockPlayerForCutscene(false, hideHUD: false);
            }

            GameFlowManager.Instance?.TryAdvanceState(PrologueState.Scene3_WakeUpInWreck, PrologueState.Scene3_NavigateWreck);
            if (objFindSofi != null)
            {
                ObjectiveSystem.EnsureInstance().ActivateObjective(objFindSofi, setAsPrimary: true);
            }
        }

        public void NotifyObstacle2Cleared()
        {
            if (frontCabinSafeCheckpoint != null && GameFlowManager.Instance != null)
            {
                GameFlowManager.Instance.RegisterSafeCheckpoint(frontCabinSafeCheckpoint.position, frontCabinSafeCheckpoint.rotation, "Waypoint_PuntoB");
                GameFlowManager.Instance.SaveSceneCheckpoint("SpawnPoint_Prologue");
            }
        }

        public void TriggerDancerEncounter()
        {
            if (encounterStarted) return;
            if (GameFlowManager.Instance != null && GameFlowManager.Instance.CurrentState != PrologueState.Scene3_NavigateWreck)
                return;

            encounterStarted = true;
            GameFlowManager.Instance?.TryAdvanceState(PrologueState.Scene3_NavigateWreck, PrologueState.Scene3_ExitAndFaint);

            if (GustavoController.Instance != null)
            {
                GustavoController.Instance.LockPlayerForCutscene(true, hideHUD: true);
                var crouch = GustavoController.Instance.GetComponent<PlayerCrouch>();
                if (crouch != null) crouch.enabled = false;
                var bob = GustavoController.Instance.GetComponent<PrologueHeadBob>();
                if (bob != null) bob.enabled = false;
            }

            if (dancerEyeLeft != null) dancerEyeLeft.SetActive(true);
            if (dancerEyeRight != null) dancerEyeRight.SetActive(true);
            if (tenabarisSource != null) tenabarisSource.Play();

            if (effects != null)
            {
                effects.PlayFaintCollapse(dancerFocusTarget, faintCollapseDuration, HandleFaintBlackout);
            }
            else
            {
                HandleFaintBlackout();
            }
        }

        private void HandleFaintBlackout()
        {
            if (objFindSofi != null)
            {
                ObjectiveSystem.EnsureInstance().CompleteObjective(objFindSofi, autoActivateNext: false);
                ObjectiveSystem.EnsureInstance().HidePrimaryObjective();
            }

            GameFlowManager.Instance?.SetState(PrologueState.PrologueCompleted);
            InventoryFlags.SetFlag(PrologueMetrics.FlagPrologueCompleted, true);
            InventoryFlags.SetFlag(PrologueMetrics.FlagObstacle2Cleared, false);
            // HasMirror y MirrorGivenToSofi permanecen persistidos en NarrativeFlags para el resto del juego
            FlowConfigSO cfg = flowConfig != null ? flowConfig : FlowConfigSO.LoadActive();
            if (cfg != null && cfg.MontageEnabled)
            {
                SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_MONTAGE_01, "SpawnPoint_Montage");
                if (SceneTransitionManager.Instance != null)
                {
                    SceneTransitionManager.Instance.TransitionToScene(SceneTransitionManager.SCENE_MONTAGE_01, 0.3f);
                }
                else
                {
                    UnityEngine.SceneManagement.SceneManager.LoadScene(SceneTransitionManager.SCENE_MONTAGE_01);
                }
                return;
            }

            ChapterBridgeSequence.RunBridgeAndLoadHome(this, cfg, textTable, bridgeTitleFont);
        }
    }
}
