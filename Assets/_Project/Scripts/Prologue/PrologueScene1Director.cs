using System.Collections;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Director lineal de Escena 1 del Prólogo (PR01_Casa — Mañana):
    /// Recámara (HasMirror) -> Mamá ("No te me separes...") -> Sofi (MirrorGivenToSofi y sale corriendo)
    /// -> Despedida Mamá -> Desbloqueo de puerta principal -> Abordar autobús (PR02_Autobus).
    /// </summary>
    public sealed class PrologueScene1Director : MonoBehaviour
    {
        [Header("Datos Narrativos")]
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private DialogueSequenceSO dlgMomIntro;
        [SerializeField] private DialogueSequenceSO dlgSofiMirror;
        [SerializeField] private DialogueSequenceSO dlgMomFarewell;

        [Header("Objetivos")]
        [SerializeField] private ObjectiveDefinitionSO objMirror;
        [SerializeField] private ObjectiveDefinitionSO objMom;
        [SerializeField] private ObjectiveDefinitionSO objSofi;
        [SerializeField] private ObjectiveDefinitionSO objFarewell;
        [SerializeField] private ObjectiveDefinitionSO objBoardBus;

        [Header("Actores y Puntos")]
        [SerializeField] private Transform motherTransform;
        [SerializeField] private Vector3 motherFarewellPos = new Vector3(4.30f, 0.35f, 1.35f);
        [SerializeField] private float motherFarewellYaw = -155f;
        [SerializeField] private GameObject sofiInsideObj;
        [SerializeField] private GameObject sofiBusStopObj;
        [SerializeField] private InteractiveDoor frontExitDoor;
        [SerializeField] private DoorLock exteriorDoorLock;
        [SerializeField] private bool enforcePhase3DoorLock = false;
        [SerializeField] private Light subtleGuideLight;

        [Header("Puntos de Guía Luminosa Sutil (sin flechas UI)")]
        [SerializeField] private Vector3 guideMirrorPos = new Vector3(3.00f, 2.25f, 7.30f);
        [SerializeField] private Vector3 guideMomPos = new Vector3(5.60f, 2.35f, 2.40f);
        [SerializeField] private Vector3 guideSofiPos = new Vector3(2.65f, 2.25f, 1.75f);
        [SerializeField] private Vector3 guideDoorPos = new Vector3(3.75f, 2.35f, 0.45f);
        [SerializeField] private Vector3 guideBusPos = new Vector3(2.30f, 2.10f, -8.35f);

        private bool dialogueBusy;
        private bool transitioningOut;

        public void Configure(
            TextTableSO table,
            DialogueSequenceSO momIntro, DialogueSequenceSO sofiMirror, DialogueSequenceSO momFarewell,
            ObjectiveDefinitionSO oMirror, ObjectiveDefinitionSO oMom, ObjectiveDefinitionSO oSofi,
            ObjectiveDefinitionSO oFarewell, ObjectiveDefinitionSO oBus,
            Transform momT, GameObject sofiIn, GameObject sofiStop, InteractiveDoor door, Light guide,
            DoorLock doorLock = null)
        {
            textTable = table;
            dlgMomIntro = momIntro;
            dlgSofiMirror = sofiMirror;
            dlgMomFarewell = momFarewell;
            objMirror = oMirror;
            objMom = oMom;
            objSofi = oSofi;
            objFarewell = oFarewell;
            objBoardBus = oBus;
            motherTransform = momT;
            sofiInsideObj = sofiIn;
            sofiBusStopObj = sofiStop;
            frontExitDoor = door;
            exteriorDoorLock = doorLock;
            subtleGuideLight = guide;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            if (textTable != null) TextLookup.RegisterTable(textTable);
            if (sofiBusStopObj != null) sofiBusStopObj.SetActive(false);

            // HOOK FASE 3: En Fase 2 (enforcePhase3DoorLock=false) el bloqueador queda desactivado.
            // En Fase 3 se activará al inicio y se desbloqueará tras HasMirror + MirrorGivenToSofi + despedida.
            if (exteriorDoorLock != null)
            {
                if (enforcePhase3DoorLock) exteriorDoorLock.Lock();
                else if (exteriorDoorLock.DebugUnlockInBlockout || !exteriorDoorLock.StartsLocked) exteriorDoorLock.Unlock();
            }

            SpawnPoint sp = FindAnyObjectByType<SpawnPoint>();
            GameFlowManager flow = GameFlowManager.EnsureInstance();
            flow.BeginSceneFlow(SceneTransitionManager.SCENE_PR01_CASA, PrologueState.Scene1_PrepareMirror, sp != null ? sp.transform : null);

            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.OnBeatCueTriggered += HandleBeatCue;
            }

            ObjectiveSystem.EnsureInstance().ClearAll();
            ActivateObjectiveSafe(objMirror);
            MoveGuideLight(guideMirrorPos);
        }

        private void OnDestroy()
        {
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.OnBeatCueTriggered -= HandleBeatCue;
            }
        }

        public void NotifyMirrorCollected()
        {
            if (GameFlowManager.Instance == null) return;
            if (!GameFlowManager.Instance.TryAdvanceState(PrologueState.Scene1_PrepareMirror, PrologueState.Scene1_TalkToMother))
                return;

            CompleteObjectiveSafe(objMirror);
            ActivateObjectiveSafe(objMom);
            MoveGuideLight(guideMomPos);
        }

        public void OnMotherInteracted()
        {
            if (dialogueBusy || GameFlowManager.Instance == null) return;
            PrologueState state = GameFlowManager.Instance.CurrentState;

            if (state == PrologueState.Scene1_TalkToMother)
            {
                dialogueBusy = true;
                PlaySequenceSafe(dlgMomIntro, () =>
                {
                    dialogueBusy = false;
                    InventoryFlags.SetFlag(PrologueMetrics.FlagMomInitialTalked, true);
                    GameFlowManager.Instance.TryAdvanceState(PrologueState.Scene1_TalkToMother, PrologueState.Scene1_GiveMirrorToSofi);
                    CompleteObjectiveSafe(objMom);
                    ActivateObjectiveSafe(objSofi);
                    MoveGuideLight(guideSofiPos);
                });
            }
            else if (state == PrologueState.Scene1_MotherFarewell)
            {
                dialogueBusy = true;
                PlaySequenceSafe(dlgMomFarewell, () =>
                {
                    dialogueBusy = false;
                    InventoryFlags.SetFlag(PrologueMetrics.FlagMomFarewellDone, true);
                    InventoryFlags.SetFlag(PrologueMetrics.FlagFrontDoorUnlocked, true);
                    if (exteriorDoorLock != null && InventoryFlags.HasMirror && InventoryFlags.MirrorGivenToSofi)
                    {
                        exteriorDoorLock.Unlock();
                    }
                    if (frontExitDoor != null)
                    {
                        frontExitDoor.Unlock();
                        if (!frontExitDoor.IsOpen) frontExitDoor.SetDoorState(true);
                    }
                    GameFlowManager.Instance.TryAdvanceState(PrologueState.Scene1_MotherFarewell, PrologueState.Scene1_BoardBus);
                    CompleteObjectiveSafe(objFarewell);
                    ActivateObjectiveSafe(objBoardBus);
                    MoveGuideLight(guideBusPos);
                    GameFlowManager.Instance.SaveSceneCheckpoint("SpawnPoint_Prologue");
                });
            }
        }

        public void OnSofiInteracted()
        {
            if (dialogueBusy || GameFlowManager.Instance == null) return;
            if (GameFlowManager.Instance.CurrentState != PrologueState.Scene1_GiveMirrorToSofi) return;

            dialogueBusy = true;
            PlaySequenceSafe(dlgSofiMirror, () =>
            {
                dialogueBusy = false;
                SendSofiOutsideAndMoveMom();
                GameFlowManager.Instance.TryAdvanceState(PrologueState.Scene1_GiveMirrorToSofi, PrologueState.Scene1_MotherFarewell);
                CompleteObjectiveSafe(objSofi);
                ActivateObjectiveSafe(objFarewell);
                MoveGuideLight(guideDoorPos);
            });
        }

        public void TryBoardBusExit()
        {
            if (transitioningOut || GameFlowManager.Instance == null) return;
            if (GameFlowManager.Instance.CurrentState != PrologueState.Scene1_BoardBus) return;

            transitioningOut = true;
            GameFlowManager.Instance.TryAdvanceState(PrologueState.Scene1_BoardBus, PrologueState.Scene2_BusRide);
            GameFlowManager.Instance.SaveSceneCheckpoint();

            if (SceneTransitionManager.Instance != null)
            {
                SceneTransitionManager.Instance.TransitionToScene(SceneTransitionManager.SCENE_PR02_AUTOBUS, 0.9f);
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(SceneTransitionManager.SCENE_PR02_AUTOBUS);
            }
        }

        public void ShowExitBlockedNotice()
        {
            var hud = FindAnyObjectByType<PlayerHUD>();
            if (hud != null)
            {
                hud.ShowDirectNotification(TextLookup.Resolve("pr.s1.blocked_bus", textTable, "Primero prepárate y despídete en casa."));
            }
        }

        private void HandleBeatCue(string cueId)
        {
            if (cueId == "sofi_receive_mirror")
            {
                InventoryFlags.SetMirrorGivenToSofi();
            }
            else if (cueId == "sofi_run_out")
            {
                SendSofiOutsideAndMoveMom();
            }
        }

        private void SendSofiOutsideAndMoveMom()
        {
            InventoryFlags.SetMirrorGivenToSofi();
            if (sofiInsideObj != null) sofiInsideObj.SetActive(false);
            if (sofiBusStopObj != null) sofiBusStopObj.SetActive(true);
            if (motherTransform != null)
            {
                motherTransform.position = motherFarewellPos;
                motherTransform.rotation = Quaternion.Euler(0f, motherFarewellYaw, 0f);
            }
        }

        private void MoveGuideLight(Vector3 worldPos)
        {
            if (subtleGuideLight != null)
            {
                subtleGuideLight.transform.position = worldPos;
            }
        }

        private static void ActivateObjectiveSafe(ObjectiveDefinitionSO def)
        {
            if (def != null) ObjectiveSystem.EnsureInstance().ActivateObjective(def, setAsPrimary: true);
        }

        private static void CompleteObjectiveSafe(ObjectiveDefinitionSO def)
        {
            if (def != null) ObjectiveSystem.EnsureInstance().CompleteObjective(def, autoActivateNext: false);
        }
        private static void PlaySequenceSafe(DialogueSequenceSO seq, System.Action onComplete)
        {
            if (DialogueManager.Instance != null && seq != null)
            {
                DialogueManager.Instance.PlaySequence(seq, onComplete);
            }
            else
            {
                onComplete?.Invoke();
            }
        }
    }
}
