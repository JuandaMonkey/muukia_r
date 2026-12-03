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

            ClinicEntranceTrigger entrance = Object.FindAnyObjectByType<ClinicEntranceTrigger>();
            Assert.NotNull(entrance, "Falta ClinicEntranceTrigger.");
            entrance.TriggerEntrance();

            float deadline = Time.realtimeSinceStartup + 20f;
            while (!director.CanBoardCar && Time.realtimeSinceStartup < deadline)
            {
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
