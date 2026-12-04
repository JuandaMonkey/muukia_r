using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MUUKIA
{
    public enum ObregonState
    {
        Arrival = 0,
        RecordRoutine = 1,
        Tenabaris = 2,
        CastleRecording = 3,
        FinishReport = 4,
        NeighborTalk = 5,
        Leave = 6,
        Exiting = 7
    }

    /// <summary>
    /// Máquina de estados lineal de CH01_04_Obregon:
    /// Arribo SoftCut -> Rutina POI 1..3 -> Tenábaris posicionales -> Grabación/Distorsión del Castillo ->
    /// Rutina POI 4..5 -> Diálogo PROVISIONAL con Vecino + nota diario + reacción -> Salida QuickCut al auto.
    /// </summary>
    public sealed class ObregonSequenceDirector : MonoBehaviour
    {
        public static ObregonSequenceDirector Instance { get; private set; }
        public event Action<ObregonState, ObregonState> OnStateChanged;

        [Header("Datos y Config")]
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private ObregonNameTableSO nameTable;
        [SerializeField] private ObjectiveDefinitionSO objRoutine;
        [SerializeField] private ObjectiveDefinitionSO objCastle;
        [SerializeField] private ObjectiveDefinitionSO objFinishReport;
        [SerializeField] private ObjectiveDefinitionSO objNeighbor;
        [SerializeField] private ObjectiveDefinitionSO objLeave;
        [SerializeField] private DiaryEntrySO maderosDiaryEntry;

        [Header("Escena y Actores")]
        [SerializeField] private ObregonCamcorderReporter camcorderReporter;
        [SerializeField] private EvidenceTarget[] routinePois;
        [SerializeField] private EvidenceTarget castlePoi;
        [SerializeField] private Renderer ambiguousShadowRenderer;
        [SerializeField] private Transform castleFocusAnchor;
        [SerializeField] private Transform tenabarisAudioAnchor;
        [SerializeField] private Transform carSeatCameraAnchor;
        [SerializeField] private Transform spawnPointObregon;

        [Header("Audio")]
        [SerializeField] private AudioSource ambienceMain;
        [SerializeField] private AudioSource patrolRadioSource;
        [SerializeField] private AudioSource murmurSource;
        [SerializeField] private AudioSource positionalTenabarisSource;
        [SerializeField] private AudioSource playerReactionSource;
        [SerializeField] private AudioClip tenabarisPulseClip;
        [SerializeField] private AudioClip heartbeatAlterClip;
        [SerializeField] private AudioClip carDoorCloseClip;

        [Header("UI")]
        [SerializeField] private ObjectiveHUD objectiveHud;
        [SerializeField] private CanvasGroup fadeOverlay;
        [SerializeField] private CanvasGroup bannerGroup;
        [SerializeField] private TMP_Text bannerText;
        [SerializeField] private CanvasGroup shockVignette;

        private ObregonState currentState = ObregonState.Arrival;
        private int routineCount;
        private bool castleRecorded;
        private bool neighborDone;
        private bool exitBoarded;
        private bool castleLookedAt;

        public ObregonState CurrentState => currentState;

        public void Configure(
            TextTableSO table, ObregonNameTableSO names,
            ObjectiveDefinitionSO oRout, ObjectiveDefinitionSO oCast, ObjectiveDefinitionSO oFin,
            ObjectiveDefinitionSO oNb, ObjectiveDefinitionSO oLv, DiaryEntrySO diary,
            ObregonCamcorderReporter reporter, EvidenceTarget[] rPois, EvidenceTarget cPoi,
            Renderer shadowRend, Transform cFocus, Transform tAudioAnc, Transform seatAnc, Transform standSp,
            AudioSource amb, AudioSource radio, AudioSource mur, AudioSource tenSrc, AudioSource reactSrc,
            AudioClip tenClip, AudioClip hbClip, AudioClip doorClip,
            ObjectiveHUD oHud, CanvasGroup fade, CanvasGroup banCg, TMP_Text banTmp, CanvasGroup vigCg)
        {
            textTable = table; nameTable = names;
            objRoutine = oRout; objCastle = oCast; objFinishReport = oFin; objNeighbor = oNb; objLeave = oLv;
            maderosDiaryEntry = diary;
            camcorderReporter = reporter; routinePois = rPois; castlePoi = cPoi;
            ambiguousShadowRenderer = shadowRend; castleFocusAnchor = cFocus; tenabarisAudioAnchor = tAudioAnc;
            carSeatCameraAnchor = seatAnc; spawnPointObregon = standSp;
            ambienceMain = amb; patrolRadioSource = radio; murmurSource = mur;
            positionalTenabarisSource = tenSrc; playerReactionSource = reactSrc;
            tenabarisPulseClip = tenClip; heartbeatAlterClip = hbClip; carDoorCloseClip = doorClip;
            objectiveHud = oHud; fadeOverlay = fade; bannerGroup = banCg; bannerText = banTmp; shockVignette = vigCg;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            if (textTable != null) TextLookup.RegisterTable(textTable);
        }

        private void OnEnable()
        {
            if (camcorderReporter != null) camcorderReporter.OnPoiCaptured += HandlePoiCaptured;
        }

        private void OnDisable()
        {
            if (camcorderReporter != null) camcorderReporter.OnPoiCaptured -= HandlePoiCaptured;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            if (AudioSettingsService.Instance != null)
            {
                AudioSettingsService.Instance.ApplyVolumes();
                AudioSettingsService.Instance.RouteSceneAudioSources();
            }
            if (shockVignette != null) shockVignette.alpha = 0f;
            if (ambiguousShadowRenderer != null)
            {
                Color c = ambiguousShadowRenderer.material.color; c.a = 0f; ambiguousShadowRenderer.material.color = c;
            }
            StartCoroutine(RunObregonFlow());
        }

        public void NotifyNeighborDialogueCompleted() => neighborDone = true;
        public void NotifyBoardedCarForExit() => exitBoarded = true;
        public void NotifyCastleAimedForTest() => castleLookedAt = true;

        private void HandlePoiCaptured(EvidenceTarget target)
        {
            if (target == null) return;
            if (target == castlePoi || target.EvidenceId == "ch01_obr_poi_castle")
            {
                castleRecorded = true;
                NarrativeFlags.EnsureInstance().SetFlag("CH01_Obregon_CastilloGrabado", true);
                return;
            }

            routineCount++;
            if (objectiveHud != null)
            {
                string title = currentState <= ObregonState.RecordRoutine ? $"Graba la escena ({Mathf.Min(3, routineCount)}/5)" : $"Termina el reportaje ({Mathf.Min(5, routineCount)}/5)";
                objectiveHud.SetCustomProgressText("OBJETIVO", title);
            }
        }

        private IEnumerator RunObregonFlow()
        {
            yield return RunArrivalState();
            yield return RunRoutineFirstHalf();
            yield return RunTenabarisAndCastleState();
            yield return RunFinishReportState();
            yield return RunNeighborState();
            yield return RunLeaveState();
        }

        private IEnumerator RunArrivalState()
        {
            SetState(ObregonState.Arrival);
            GustavoController g = GustavoController.Instance;
            if (g != null)
            {
                if (spawnPointObregon != null) g.TeleportTo(spawnPointObregon.position, spawnPointObregon.rotation);
                g.LockPlayerForCutscene(false, hideHUD: false);
                var look = g.GetComponent<PlayerLook>();
                if (look != null) { look.ReleaseAllLookLocks(); look.SetSeatedLookLimits(false); }
            }
            if (fadeOverlay != null) fadeOverlay.alpha = 1f;
            StartCoroutine(ClinicSceneHelpers.FadeCanvas(fadeOverlay, 0f, 1.1f));
            StartCoroutine(ClinicSceneHelpers.ShowBanner(bannerGroup, bannerText, TextLookup.Resolve("ch01.s4.location", textTable, "EXT. CIUDAD OBREGÓN — TARDE"), 3.2f));
            SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_OBREGON, "SpawnPoint_Obregon");
            yield return new WaitForSeconds(0.4f);
        }

        private IEnumerator RunRoutineFirstHalf()
        {
            SetState(ObregonState.RecordRoutine);
            ObjectiveSystem obj = ObjectiveSystem.EnsureInstance();
            if (objRoutine != null) obj.ActivateObjective(objRoutine, setAsPrimary: true);

            while (routineCount < 3) yield return null;
            if (objRoutine != null) obj.CompleteObjective(objRoutine, autoActivateNext: false);
        }

        private IEnumerator RunTenabarisAndCastleState()
        {
            SetState(ObregonState.Tenabaris);
            ObjectiveSystem obj = ObjectiveSystem.EnsureInstance();
            if (objCastle != null) obj.ActivateObjective(objCastle, setAsPrimary: true);
            NarrativeFlags.EnsureInstance().SetFlag("CH01_Obregon_TenabarisOidos", true);

            float prevAmb = ambienceMain != null ? ambienceMain.volume : 0.24f;
            if (ambienceMain != null) ambienceMain.volume = prevAmb * 0.55f;
            if (castlePoi != null) castlePoi.gameObject.SetActive(true);

            var focus = GustavoController.Instance != null ? GustavoController.Instance.GetComponent<SpeakerFocusController>() : null;
            if (focus != null && castleFocusAnchor != null) focus.NudgeTowardTarget(castleFocusAnchor, 2.2f);

            // Reproducir pulsos de tenábaris posicionales desde el castillo mientras el jugador gira la mirada
            float pulseTimer = 0f;
            float fallbackWait = 4.2f;
            Transform camT = Camera.main != null ? Camera.main.transform : null;
            while (!castleLookedAt && fallbackWait > 0f)
            {
                fallbackWait -= Time.deltaTime;
                if (pulseTimer <= 0f)
                {
                    if (positionalTenabarisSource != null && tenabarisPulseClip != null)
                        positionalTenabarisSource.PlayOneShot(tenabarisPulseClip, 0.75f);
                    pulseTimer = 3.2f;
                }
                pulseTimer -= Time.deltaTime;
                if (camT != null && castleFocusAnchor != null && Vector3.Angle(camT.forward, (castleFocusAnchor.position - camT.position).normalized) < 28f)
                    castleLookedAt = true;
                yield return null;
            }

            SetState(ObregonState.CastleRecording);
            while (!castleRecorded)
            {
                if (pulseTimer <= 0f && positionalTenabarisSource != null && tenabarisPulseClip != null)
                {
                    positionalTenabarisSource.PlayOneShot(tenabarisPulseClip, 0.85f);
                    pulseTimer = 3.6f;
                }
                pulseTimer -= Time.deltaTime;
                yield return null;
            }

            if (camcorderReporter != null)
                yield return camcorderReporter.PlaySafeCastleDistortionRoutine(ambiguousShadowRenderer, 6.5f);

            // Gustavo ignora el incidente: breve pausa y respiración sin diálogo
            if (ambienceMain != null) ambienceMain.volume = prevAmb;
            if (objCastle != null) obj.CompleteObjective(objCastle, autoActivateNext: false);
            SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_OBREGON, "SpawnPoint_Obregon");
            yield return new WaitForSeconds(0.9f);
        }

        private IEnumerator RunFinishReportState()
        {
            SetState(ObregonState.FinishReport);
            ObjectiveSystem obj = ObjectiveSystem.EnsureInstance();
            if (objFinishReport != null) obj.ActivateObjective(objFinishReport, setAsPrimary: true);
            while (routineCount < 5) yield return null;
            if (objFinishReport != null) obj.CompleteObjective(objFinishReport, autoActivateNext: false);
        }

        private IEnumerator RunNeighborState()
        {
            SetState(ObregonState.NeighborTalk);
            ObjectiveSystem obj = ObjectiveSystem.EnsureInstance();
            if (objNeighbor != null) obj.ActivateObjective(objNeighbor, setAsPrimary: true);

            while (!neighborDone) yield return null;

            // Reacción física de Gustavo sin diálogo: respiración agitada, latido, viñeta, paso atrás
            GustavoController g = GustavoController.Instance;
            if (g != null) g.SetAgitatedBreathing(true);
            if (playerReactionSource != null && heartbeatAlterClip != null) playerReactionSource.PlayOneShot(heartbeatAlterClip, 0.80f);
            float prevAmb = ambienceMain != null ? ambienceMain.volume : 0.24f;
            if (ambienceMain != null) ambienceMain.volume = prevAmb * 0.35f;
            if (shockVignette != null) yield return ClinicSceneHelpers.FadeCanvas(shockVignette, GameSettings.ReduceCameraEffects ? 0.22f : 0.55f, 0.35f);

            if (g != null && g.TryGetComponent<CharacterController>(out var cc) && cc.enabled)
                cc.Move(-g.transform.forward * 0.45f);

            yield return new WaitForSeconds(1.35f);
            if (shockVignette != null) yield return ClinicSceneHelpers.FadeCanvas(shockVignette, 0f, 0.7f);
            if (ambienceMain != null) ambienceMain.volume = prevAmb;
            if (g != null) g.SetAgitatedBreathing(false);

            NarrativeFlags.EnsureInstance().SetFlag("CH01_Obregon_VecinoHablado", true);
            NarrativeFlags.EnsureInstance().SetFlag("CH01_Obregon_MaderosConocido", true);
            if (maderosDiaryEntry != null) DiarySystem.EnsureInstance().UnlockEntry(maderosDiaryEntry);
            if (objNeighbor != null) obj.CompleteObjective(objNeighbor, autoActivateNext: false);
            SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_OBREGON, "SpawnPoint_Obregon");
        }

        private IEnumerator RunLeaveState()
        {
            SetState(ObregonState.Leave);
            ObjectiveSystem obj = ObjectiveSystem.EnsureInstance();
            if (objLeave != null) obj.ActivateObjective(objLeave, setAsPrimary: true);

            while (!exitBoarded) yield return null;

            SetState(ObregonState.Exiting);
            if (objLeave != null) { obj.CompleteObjective(objLeave, autoActivateNext: false); obj.HidePrimaryObjective(); }
            NarrativeFlags.EnsureInstance().SetFlag("CH01_Obregon_Salida", true);

            if (GustavoController.Instance != null)
            {
                if (carSeatCameraAnchor != null) GustavoController.Instance.transform.SetPositionAndRotation(carSeatCameraAnchor.position - new Vector3(0f, 1.65f, 0f), carSeatCameraAnchor.rotation);
                GustavoController.Instance.LockPlayerForCutscene(true, hideHUD: true);
            }
            if (playerReactionSource != null && carDoorCloseClip != null) playerReactionSource.PlayOneShot(carDoorCloseClip, 0.85f);
            yield return new WaitForSeconds(0.25f);

            // QuickCut a negro ("CORTE")
            if (fadeOverlay != null) fadeOverlay.alpha = 1f;
            yield return new WaitForSeconds(0.40f);
            SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_OBREGON, "SpawnPoint_Obregon");

            string nextScene = SceneTransitionManager.Instance != null
                ? SceneTransitionManager.Instance.GetNextSceneName(SceneTransitionManager.SCENE_CH01_OBREGON)
                : SceneTransitionManager.SCENE_CH01_CRASH;

            if (Application.CanStreamedLevelBeLoaded(nextScene))
            {
                if (SceneTransitionManager.Instance != null) SceneTransitionManager.Instance.TransitionToScene(nextScene, 0.35f);
                else SceneManager.LoadScene(nextScene);
            }
            else
            {
                Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
                SceneManager.LoadScene(SceneTransitionManager.SCENE_MAIN_MENU);
            }
        }

        private void SetState(ObregonState next)
        {
            ObregonState prev = currentState;
            currentState = next;
            OnStateChanged?.Invoke(prev, next);
        }
    }
}
