using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MUUKIA.Tests.PlayMode
{
    /// <summary>
    /// Prueba de humo PlayMode integral para CH01_02_Clinic:
    /// recorre todos los estados (Arrival -> WalkToEntrance -> MamaEntering -> WaitBeat -> PhoneBuzz ->
    /// ReadingMessage -> ReturnToCar -> InCar -> EngineStart -> CutToBlack) y valida objetivos, flags,
    /// cámara libre/clamp y transición de salida sin excepciones.
    /// </summary>
    public sealed class ClinicFullSequenceSmokeTests
    {
        [UnityTest]
        public IEnumerator Clinic02_FullSequenceTransitionsCleanlyThroughAllStates()
        {
            Assert.IsTrue(Application.CanStreamedLevelBeLoaded(SceneTransitionManager.SCENE_CH01_CLINIC));
            CheckpointSystem.EnsureInstance().ResetAllProgress();

            AsyncOperation op = SceneManager.LoadSceneAsync(SceneTransitionManager.SCENE_CH01_CLINIC, LoadSceneMode.Single);
            while (!op.isDone) yield return null;
            yield return null;

            ClinicSequenceDirector dir = Object.FindAnyObjectByType<ClinicSequenceDirector>();
            Assert.NotNull(dir, "Falta ClinicSequenceDirector en CH01_02_Clinic.");
            Assert.AreEqual(ClinicState.Arrival, dir.CurrentState);

            dir.SkipArrivalImmediately();
            yield return WaitUntilState(dir, ClinicState.WalkToEntrance, 4f);

            PlayerLook look = Object.FindAnyObjectByType<PlayerLook>();
            Assert.NotNull(look, "Falta PlayerLook en Player_Gustavo.");
            Assert.IsFalse(look.IsLookLocked, "La cámara debe quedar libre en WalkToEntrance.");

            ClinicCompanionFollower follower = Object.FindAnyObjectByType<ClinicCompanionFollower>();
            Assert.NotNull(follower, "Falta ClinicCompanionFollower en Mamá.");
            follower.ForceReachLandingForTest();
            dir.NotifyEntranceTriggered();

            yield return WaitUntilState(dir, ClinicState.MamaEntering, 3f);
            yield return WaitUntilState(dir, ClinicState.PhoneBuzz, 10f);

            Assert.IsTrue(NarrativeFlags.Instance != null && NarrativeFlags.Instance.HasFlag("CH01_Clinic_MamaEntered"));
            DoorLock doorLock = Object.FindAnyObjectByType<DoorLock>();
            Assert.NotNull(doorLock);
            Assert.IsTrue(doorLock.IsLocked, "La puerta doble de la clínica debe quedar cerrada tras entrar Mamá.");

            dir.NotifyPhoneInspected();
            yield return WaitUntilState(dir, ClinicState.ReadingMessage, 3f);

            PhoneMessageUI phoneUi = PhoneMessageUI.Instance;
            Assert.NotNull(phoneUi);
            float msgWait = Time.realtimeSinceStartup + 3f;
            while (!phoneUi.IsShowing && Time.realtimeSinceStartup < msgWait) yield return null;
            Assert.IsTrue(phoneUi.IsShowing, "PhoneMessageUI debe mostrar el mensaje de RAMÍREZ.");
            phoneUi.DismissImmediate();

            yield return WaitUntilState(dir, ClinicState.ReturnToCar, 4f);
            Assert.IsTrue(NarrativeFlags.Instance.HasFlag("CH01_Clinic_MessageRead"));

            ClinicCarDoorInteractable doorInter = Object.FindAnyObjectByType<ClinicCarDoorInteractable>();
            Assert.NotNull(doorInter, "Falta ClinicCarDoorInteractable en el sedán.");
            doorInter.Interact(look.gameObject);

            yield return WaitUntilState(dir, ClinicState.EngineStart, 4f);
            ClinicIgnitionInteractable ignInter = Object.FindAnyObjectByType<ClinicIgnitionInteractable>();
            Assert.NotNull(ignInter, "Falta ClinicIgnitionInteractable en la cabina.");
            ignInter.OnHoldCompleted(look.gameObject);

            yield return WaitUntilState(dir, ClinicState.CutToBlack, 6f);
            Assert.IsTrue(NarrativeFlags.Instance.HasFlag("CH01_Clinic_EngineStarted"));

            float exitDeadline = Time.realtimeSinceStartup + 6f;
            while (SceneManager.GetActiveScene().name == SceneTransitionManager.SCENE_CH01_CLINIC
                   && Time.realtimeSinceStartup < exitDeadline)
            {
                yield return null;
            }
            Assert.AreNotEqual(SceneTransitionManager.SCENE_CH01_CLINIC, SceneManager.GetActiveScene().name,
                "CutToBlack debe cargar CH01_03_Road o la compuerta provisional al menú.");
        }

        private static IEnumerator WaitUntilState(ClinicSequenceDirector dir, ClinicState target, float timeoutSec)
        {
            float deadline = Time.realtimeSinceStartup + timeoutSec;
            while (dir != null && dir.CurrentState != target && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }
            Assert.AreEqual(target, dir != null ? dir.CurrentState : (ClinicState)(-1), $"Se esperaba estado {target}.");
        }
    }
}
