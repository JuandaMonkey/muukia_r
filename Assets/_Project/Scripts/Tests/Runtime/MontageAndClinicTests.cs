using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MUUKIA.Tests.PlayMode
{
    /// <summary>
    /// Pruebas PlayMode de Sprint 2 para MONTAGE_01 y CH01_02_Clinic.
    /// </summary>
    public sealed class MontageAndClinicTests
    {
        [UnityTest]
        public IEnumerator Montage01_HasValidTimelineDurationAndTransitionsToHome()
        {
            Assert.IsTrue(Application.CanStreamedLevelBeLoaded(SceneTransitionManager.SCENE_MONTAGE_01));
            CheckpointSystem.EnsureInstance().ResetAllProgress();

            AsyncOperation op = SceneManager.LoadSceneAsync(SceneTransitionManager.SCENE_MONTAGE_01, LoadSceneMode.Single);
            while (!op.isDone) yield return null;
            yield return null;

            MontageDirector director = Object.FindAnyObjectByType<MontageDirector>();
            Assert.NotNull(director, "Falta MontageDirector en MONTAGE_01.");
            Assert.GreaterOrEqual(director.TimelineDuration, 80f);
            Assert.LessOrEqual(director.TimelineDuration, 120f);

            director.CompleteMontageImmediately();

            float deadline = Time.realtimeSinceStartup + 8f;
            while (SceneManager.GetActiveScene().name != SceneTransitionManager.SCENE_CH01_HOME
                   && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.AreEqual(SceneTransitionManager.SCENE_CH01_HOME, SceneManager.GetActiveScene().name);
        }

        [UnityTest]
        public IEnumerator Montage01_PlaysEndToEndWithoutStallingIntoHome()
        {
            Assert.IsTrue(Application.CanStreamedLevelBeLoaded(SceneTransitionManager.SCENE_MONTAGE_01));
            CheckpointSystem.EnsureInstance().ResetAllProgress();
            InventoryFlags.SetFlag(MontageDirector.FlagMontageSeen, false);
            InventoryFlags.SetFlag(MontageDirector.FlagVisitedSofiRoom, false);
            InventoryFlags.SetFlag(MontageDirector.FlagMirrorNeverFound, false);
            PlayerPrefs.DeleteKey("MUUKIA_MontageSeen");

            AsyncOperation op = SceneManager.LoadSceneAsync(SceneTransitionManager.SCENE_MONTAGE_01, LoadSceneMode.Single);
            while (!op.isDone) yield return null;
            yield return null;
            yield return null;

            MontageDirector director = Object.FindAnyObjectByType<MontageDirector>();
            Assert.NotNull(director, "Falta MontageDirector en MONTAGE_01.");
            Assert.NotNull(director.ShotList, "Falta SO_Montage_ShotList asignado en MontageDirector.");
            Assert.AreEqual(12, director.ShotList.shots.Count, "SO_Montage_ShotList debe contener los 12 planos.");
            Assert.AreEqual(85f, director.TimelineDuration, 0.5f, "La duración objetivo del montaje debe ser 85 s.");

            float prevTimeScale = Time.timeScale;
            try
            {
                // Aceleramos Time.timeScale tras Start() para recorrer todo el montaje en ~8.5 s reales sin saltar tarjetas.
                Time.timeScale = 12f;
                string firstShot = director.CurrentShotId;
                int observedTransitions = 0;
                string lastShot = firstShot;

                float deadline = Time.realtimeSinceStartup + 22f;
                while (SceneManager.GetActiveScene().name != SceneTransitionManager.SCENE_CH01_HOME
                       && Time.realtimeSinceStartup < deadline)
                {
                    if (director != null && director.CurrentShotId != lastShot)
                    {
                        lastShot = director.CurrentShotId;
                        observedTransitions++;
                    }
                    yield return null;
                }

                Assert.GreaterOrEqual(observedTransitions, 8, "El montaje debe avanzar por múltiples planos sin congelarse en la primera tarjeta.");
                Assert.AreEqual(SceneTransitionManager.SCENE_CH01_HOME, SceneManager.GetActiveScene().name,
                    "El montaje debe completar P1..P12 y cargar CH01_01_Home.");
                Assert.IsTrue(InventoryFlags.HasFlag(MontageDirector.FlagMontageSeen));
                Assert.IsTrue(InventoryFlags.HasFlag(MontageDirector.FlagVisitedSofiRoom));
                Assert.IsTrue(InventoryFlags.HasFlag(MontageDirector.FlagMirrorNeverFound));
            }
            finally
            {
                Time.timeScale = prevTimeScale > 0.01f ? prevTimeScale : 1f;
            }
        }

        [UnityTest]
        public IEnumerator Clinic02_CompanionPhoneMessageAndCarExitFlowWork()
        {
            Assert.IsTrue(Application.CanStreamedLevelBeLoaded(SceneTransitionManager.SCENE_CH01_CLINIC));
            CheckpointSystem.EnsureInstance().ResetAllProgress();

            AsyncOperation op = SceneManager.LoadSceneAsync(SceneTransitionManager.SCENE_CH01_CLINIC, LoadSceneMode.Single);
            while (!op.isDone) yield return null;
            yield return new WaitForSecondsRealtime(1.3f);

            CH01ClinicDirector director = Object.FindAnyObjectByType<CH01ClinicDirector>();
            Assert.NotNull(director, "Falta CH01ClinicDirector en CH01_02_Clinic.");
            Assert.NotNull(Object.FindAnyObjectByType<PhoneMessageUI>(), "Falta PhoneMessageUI.");

            ClinicSequenceDirector seq = Object.FindAnyObjectByType<ClinicSequenceDirector>();
            if (seq != null) seq.SkipArrivalImmediately();

            ClinicEntranceTrigger entrance = Object.FindAnyObjectByType<ClinicEntranceTrigger>();
            Assert.NotNull(entrance, "Falta ClinicEntranceTrigger.");
            entrance.TriggerEntrance();

            float deadline = Time.realtimeSinceStartup + 20f;
            while (!director.CanBoardCar && Time.realtimeSinceStartup < deadline)
            {
                if (seq != null && seq.CurrentState == ClinicState.PhoneBuzz)
                {
                    seq.NotifyPhoneInspected();
                }
                if (PhoneMessageUI.Instance != null && PhoneMessageUI.Instance.IsShowing)
                {
                    PhoneMessageUI.Instance.DismissImmediate();
                }
                yield return null;
            }

            Assert.IsTrue(director.CanBoardCar, "Tras entrar Mamá y leer mensaje de Ramírez debe habilitarse el sedán.");
            Assert.IsTrue(NarrativeFlags.Instance != null && NarrativeFlags.Instance.HasFlag("ch01_s2_ramirez_message_read"));
        }
    }
}
