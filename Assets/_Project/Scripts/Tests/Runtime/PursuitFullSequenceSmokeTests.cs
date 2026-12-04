using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MUUKIA.Tests.PlayMode
{
    /// <summary>
    /// Prueba de humo PlayMode integral de CH01_06_Pursuit: recorre los corredores subterráneos
    /// y desvíos sin salida, activa todas las voces posicionales, espera el encuentro final con
    /// el danzante y el apagón eléctrico, abre la puerta metálica con [E] y valida la transición a CH01_07_Crypts.
    /// </summary>
    public sealed class PursuitFullSequenceSmokeTests
    {
        [UnityTest]
        public IEnumerator Pursuit06_FullSubterraneanLabyrinthTransitionsToCrypts()
        {
            Assert.IsTrue(Application.CanStreamedLevelBeLoaded(SceneTransitionManager.SCENE_CH01_PURSUIT));
            Assert.IsTrue(Application.CanStreamedLevelBeLoaded(SceneTransitionManager.SCENE_CH01_CRYPTS));
            CheckpointSystem.EnsureInstance().ResetAllProgress();

            AsyncOperation loadOp = SceneManager.LoadSceneAsync(SceneTransitionManager.SCENE_CH01_PURSUIT, LoadSceneMode.Single);
            while (!loadOp.isDone) yield return null;
            yield return null;
            yield return null;

            var dir = Object.FindAnyObjectByType<PursuitSequenceDirector>();
            Assert.NotNull(dir, "Falta PursuitSequenceDirector en CH01_06_Pursuit.");
            var gustavo = GustavoController.Instance ?? Object.FindAnyObjectByType<GustavoController>();
            Assert.NotNull(gustavo, "Falta GustavoController en CH01_06_Pursuit.");
            var door = Object.FindAnyObjectByType<PursuitExitDoorInteractable>();
            Assert.NotNull(door, "Falta PursuitExitDoorInteractable.");

            Assert.AreEqual(PursuitState.EnterCorridor, dir.CurrentState);
            Assert.AreEqual("ch01_06_follow_dancer", ObjectiveSystem.EnsureInstance().PrimaryObjectiveId);

            // 1. Avanzar por túnel 0 hasta Trigger_01_Friends
            gustavo.TeleportTo(new Vector3(0f, 0.05f, 6.0f), Quaternion.identity);
            yield return null;
            gustavo.TeleportTo(new Vector3(0f, 0.05f, 20.5f), Quaternion.identity);
            yield return WaitUntilState(dir, PursuitState.FriendsVoices, 4f);

            // Esperar breve pausa de Kike/Carlitos/Gustavo hasta desbloqueo de objetivo de voces
            float objDeadline = Time.realtimeSinceStartup + 9f;
            while (ObjectiveSystem.EnsureInstance().PrimaryObjectiveId != "ch01_06_follow_voices"
                   && Time.realtimeSinceStartup < objDeadline)
            {
                yield return null;
            }
            Assert.AreEqual("ch01_06_follow_voices", ObjectiveSystem.EnsureInstance().PrimaryObjectiveId);

            // 2. Sala de pilares (Alexito/Juanda + cambio dinámico de pasillos)
            gustavo.TeleportTo(new Vector3(0f, 0.05f, 38.5f), Quaternion.identity);
            yield return WaitUntilState(dir, PursuitState.PillarMazeAndVoices, 4f);
            yield return new WaitForSeconds(0.5f);

            // 3. Voz de Sofi + desvío sin salida este
            gustavo.TeleportTo(new Vector3(0f, 0.05f, 65.5f), Quaternion.identity);
            yield return WaitUntilState(dir, PursuitState.SofiCall, 4f);
            gustavo.TeleportTo(new Vector3(8.5f, 0.05f, 72.0f), Quaternion.identity);
            yield return null;

            // 4. Transformación de voces
            gustavo.TeleportTo(new Vector3(3.5f, 0.05f, 79.0f), Quaternion.identity);
            yield return WaitUntilState(dir, PursuitState.VoicesMorph, 4f);

            // 5. Danzante final con ojos rojos + SHK... SHK... SHK... + apagón eléctrico
            gustavo.TeleportTo(new Vector3(3.5f, 0.05f, 89.0f), Quaternion.identity);
            yield return WaitUntilState(dir, PursuitState.FinalDancerAndBlackout, 4f);

            // Avanzar hacia el fondo mientras concluye el apagón
            gustavo.TeleportTo(new Vector3(3.5f, 0.05f, 102.0f), Quaternion.identity);
            yield return WaitUntilState(dir, PursuitState.NearExitDoor, 12f);

            Assert.IsTrue(dir.IsDoorInteractable, "La puerta metálica debería estar interactuable tras el apagón.");
            Assert.AreEqual("ch01_06_reach_exit", ObjectiveSystem.EnsureInstance().PrimaryObjectiveId);

            // 6. Abrir puerta metálica -> transición a CH01_07_Crypts
            door.Interact(gustavo.gameObject);
            float sceneDeadline = Time.realtimeSinceStartup + 12f;
            while (SceneManager.GetActiveScene().name != SceneTransitionManager.SCENE_CH01_CRYPTS
                   && Time.realtimeSinceStartup < sceneDeadline)
            {
                yield return null;
            }
            Assert.AreEqual(SceneTransitionManager.SCENE_CH01_CRYPTS, SceneManager.GetActiveScene().name);
        }

        private static IEnumerator WaitUntilState(PursuitSequenceDirector dir, PursuitState expected, float timeoutSec)
        {
            float deadline = Time.realtimeSinceStartup + timeoutSec;
            while (dir.CurrentState < expected && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.GreaterOrEqual((int)dir.CurrentState, (int)expected,
                $"Se esperaba alcanzar {expected} pero quedó en {dir.CurrentState}.");
        }
    }
}
