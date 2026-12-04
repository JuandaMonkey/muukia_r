using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MUUKIA.Tests.PlayMode
{
    /// <summary>
    /// Prueba de humo PlayMode integral de CH01_07_Crypts: inspecciona los documentos/fotografías de
    /// Miguel Maderos ([E] -> diario), dispara los tenábaris lejanos sin voces de amigos, alcanza el borde
    /// del pozo con escalera descendente, valida interferencia, voz de Sofi y corte a negro -> CH01_End.
    /// </summary>
    public sealed class CryptsFullSequenceSmokeTests
    {
        [UnityTest]
        public IEnumerator Crypts07_FullExplorationMaderosAndPitCutTransitionToEnd()
        {
            Assert.IsTrue(Application.CanStreamedLevelBeLoaded(SceneTransitionManager.SCENE_CH01_CRYPTS));
            Assert.IsTrue(Application.CanStreamedLevelBeLoaded(SceneTransitionManager.SCENE_CH01_END));
            CheckpointSystem.EnsureInstance().ResetAllProgress();

            AsyncOperation loadOp = SceneManager.LoadSceneAsync(SceneTransitionManager.SCENE_CH01_CRYPTS, LoadSceneMode.Single);
            while (!loadOp.isDone) yield return null;
            yield return null;
            yield return null;

            var dir = Object.FindAnyObjectByType<CryptsSequenceDirector>();
            Assert.NotNull(dir, "Falta CryptsSequenceDirector en CH01_07_Crypts.");
            var gustavo = GustavoController.Instance ?? Object.FindAnyObjectByType<GustavoController>();
            Assert.NotNull(gustavo, "Falta GustavoController.");
            var docs = Object.FindAnyObjectByType<CryptsMaderosEvidenceInteractable>();
            Assert.NotNull(docs, "Falta mesa interactuable de Miguel Maderos.");

            Assert.AreEqual(CryptsState.ExploringCrypts, dir.CurrentState);
            Assert.AreEqual("ch01_07_explore_crypts", ObjectiveSystem.EnsureInstance().PrimaryObjectiveId);

            // 1. Examinar documentos de Miguel Maderos
            gustavo.TeleportTo(new Vector3(1.1f, 0.05f, 34.5f), Quaternion.Euler(0f, 65f, 0f));
            yield return null;
            docs.Interact(gustavo.gameObject);
            yield return WaitUntilState(dir, CryptsState.MaderosInspected, 3f);

            Assert.IsTrue(docs.IsInspected);
            Assert.IsTrue(DiarySystem.EnsureInstance().HasEntry("ch01_07_diary_maderos"), "Debe desbloquearse la entrada de diario de Miguel Maderos.");
            Assert.AreEqual("ch01_07_investigate_abyss", ObjectiveSystem.EnsureInstance().PrimaryObjectiveId);

            // 2. Avanzar al corredor de marcas extrañas -> tenábaris lejanos
            gustavo.TeleportTo(new Vector3(0f, 0.05f, 52.0f), Quaternion.identity);
            yield return WaitUntilState(dir, CryptsState.HeardDistantTenabaris, 3f);

            // 3. Aproximarse a la abertura en el suelo con escalera descendente
            gustavo.TeleportTo(new Vector3(0f, 0.05f, 74.6f), Quaternion.identity);
            yield return WaitUntilState(dir, CryptsState.PitCamcorderEncounter, 3f);
            yield return WaitUntilState(dir, CryptsState.SteppingBackAndSilence, 8f);
            yield return WaitUntilState(dir, CryptsState.FoundYouDistortion, 8f);
            yield return WaitUntilState(dir, CryptsState.CutToBlackEnd, 6f);

            // 4. Transición automática a CH01_End tras CORTE A NEGRO
            float endDeadline = Time.realtimeSinceStartup + 12f;
            while (SceneManager.GetActiveScene().name != SceneTransitionManager.SCENE_CH01_END
                   && Time.realtimeSinceStartup < endDeadline)
            {
                yield return null;
            }
            Assert.AreEqual(SceneTransitionManager.SCENE_CH01_END, SceneManager.GetActiveScene().name);
        }

        private static IEnumerator WaitUntilState(CryptsSequenceDirector dir, CryptsState expected, float timeoutSec)
        {
            float deadline = Time.realtimeSinceStartup + timeoutSec;
            while (dir.CurrentState < expected && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.GreaterOrEqual((int)dir.CurrentState, (int)expected,
                $"Se esperaba alcanzar {expected} pero quedó en {dir.CurrentState}.");
        }
    }
}
