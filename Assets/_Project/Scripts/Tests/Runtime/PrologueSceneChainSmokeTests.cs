using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using MUUKIA;

namespace MUUKIA.Tests.PlayMode
{
    /// <summary>
    /// Integración básica del recorrido lineal en el orden de Build Settings:
    /// Menú, tres escenas del Prólogo, Montaje y entrega a CH01_01_Home.
    /// </summary>
    public sealed class PrologueSceneChainSmokeTests
    {
        [UnityTest]
        public IEnumerator MainMenuToPrologueAndChapter1_ScenesLoadWithTheirDirectors()
        {
            FlowConfigSO flowCfg = FlowConfigSO.LoadActive();
            bool expectMontage = flowCfg != null && flowCfg.MontageEnabled;
            string expectedPostWreck = expectMontage ? SceneTransitionManager.SCENE_MONTAGE_01 : SceneTransitionManager.SCENE_CH01_HOME;

            var scenes = new System.Collections.Generic.List<string> { "MainMenu", "PR01_Casa", "PR02_Autobus", "PR03_Restos" };
            if (expectMontage) scenes.Add(SceneTransitionManager.SCENE_MONTAGE_01);
            scenes.Add(SceneTransitionManager.SCENE_CH01_HOME);

            foreach (string sceneName in scenes)
            {
                Assert.IsTrue(Application.CanStreamedLevelBeLoaded(sceneName),
                    $"{sceneName} debe existir y estar habilitada en Build Settings.");
                if (SceneManager.GetActiveScene().name != sceneName)
                {
                    AsyncOperation load = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
                    while (!load.isDone) yield return null;
                    yield return null;
                }
                Assert.AreEqual(sceneName, SceneManager.GetActiveScene().name);

                switch (sceneName)
                {
                    case "PR01_Casa":
                        PrologueScene1Director director = Object.FindAnyObjectByType<PrologueScene1Director>();
                        Assert.NotNull(director, "Falta el director de PR01.");
                        Assert.NotNull(GameFlowManager.Instance, "PR01 debe iniciar GameFlowManager.");
                        Assert.AreEqual(PrologueState.Scene1_PrepareMirror, GameFlowManager.Instance.CurrentState);
                        DoorLock exitLock = Object.FindAnyObjectByType<DoorLock>();
                        Assert.NotNull(exitLock, "PR01 debe tener el bloqueador de salida.");
                        Assert.IsTrue(exitLock.IsLocked, "La puerta debe seguir bloqueada hasta completar los beats de espejo y despedida.");
                        GameObject player = GameObject.FindGameObjectWithTag("Player");
                        Assert.NotNull(player);

                        PrologueMirrorInteractable mirror = Object.FindAnyObjectByType<PrologueMirrorInteractable>();
                        Assert.NotNull(mirror, "Falta el espejo interactuable de PR01.");
                        mirror.Interact(player);
                        Assert.IsTrue(InventoryFlags.HasMirror);
                        yield return InteractPromptedNpc(player);
                        yield return AdvancePrologueUntil(PrologueState.Scene1_GiveMirrorToSofi);
                        yield return InteractPromptedNpc(player);
                        yield return AdvancePrologueUntil(PrologueState.Scene1_MotherFarewell);
                        yield return InteractPromptedNpc(player);
                        yield return AdvancePrologueUntil(PrologueState.Scene1_BoardBus);
                        Assert.IsTrue(InventoryFlags.MirrorGivenToSofi);
                        Assert.IsFalse(exitLock.IsLocked, "La puerta debe desbloquearse al concluir la despedida con los flags requeridos.");

                        director.TryBoardBusExit();
                        float transitionDeadline = Time.realtimeSinceStartup + 5f;
                        while (SceneManager.GetActiveScene().name != "PR02_Autobus" && Time.realtimeSinceStartup < transitionDeadline)
                            yield return null;
                        Assert.AreEqual("PR02_Autobus", SceneManager.GetActiveScene().name,
                            "Completar el gate de PR01 debe llevar a la secuencia del autobús.");
                        break;
                    case "PR02_Autobus":
                        Assert.NotNull(Object.FindAnyObjectByType<PrologueBusSequenceController>(), "Falta la secuencia del autobús.");
                        Assert.AreEqual(PrologueState.Scene2_BusRide, GameFlowManager.Instance.CurrentState);
                        float busDeadline = Time.realtimeSinceStartup + 35f;
                        while (SceneManager.GetActiveScene().name != "PR03_Restos" && Time.realtimeSinceStartup < busDeadline)
                            yield return null;
                        Assert.AreEqual("PR03_Restos", SceneManager.GetActiveScene().name,
                            "La secuencia completa del autobús debe entregar a PR03.");
                        break;
                    case "PR03_Restos":
                        PrologueWreckDirector wreck = Object.FindAnyObjectByType<PrologueWreckDirector>();
                        Assert.NotNull(wreck, "Falta el director de los restos.");
                        Assert.AreEqual(PrologueState.Scene3_WakeUpInWreck, GameFlowManager.Instance.CurrentState);
                        float wakeDeadline = Time.realtimeSinceStartup + 8f;
                        while (GameFlowManager.Instance.CurrentState != PrologueState.Scene3_NavigateWreck
                               && Time.realtimeSinceStartup < wakeDeadline)
                            yield return null;
                        Assert.AreEqual(PrologueState.Scene3_NavigateWreck, GameFlowManager.Instance.CurrentState);
                        wreck.NotifyObstacle2Cleared();
                        wreck.TriggerDancerEncounter();
                        float endDeadline = Time.realtimeSinceStartup + 22f;
                        while (SceneManager.GetActiveScene().name != expectedPostWreck && Time.realtimeSinceStartup < endDeadline)
                            yield return null;
                        Assert.AreEqual(expectedPostWreck, SceneManager.GetActiveScene().name,
                            $"El encuentro final de PR03 debe cerrar el Prólogo y entregar a '{expectedPostWreck}'.");
                        Assert.IsTrue(InventoryFlags.HasFlag(PrologueMetrics.FlagPrologueCompleted));
                        Assert.IsTrue(InventoryFlags.HasMirror);
                        Assert.IsTrue(InventoryFlags.MirrorGivenToSofi);
                        break;
                    case SceneTransitionManager.SCENE_CH01_HOME:
                        yield return new WaitForSecondsRealtime(1.6f);
                        PlayerMovement pm = Object.FindAnyObjectByType<PlayerMovement>();
                        PlayerLook look = Object.FindAnyObjectByType<PlayerLook>();
                        Assert.NotNull(pm, "Falta Gustavo adulto en CH01_01_Home.");
                        Assert.NotNull(look, "Falta PlayerLook en CH01_01_Home.");
                        CharacterController cc = pm.GetComponent<CharacterController>();
                        Assert.NotNull(cc);
                        Assert.AreEqual(1.80f, cc.height, 0.03f, "CH01_01_Home debe usar perfil Gustavo ADULTO (1.80 m).");
                        Assert.AreEqual(0.30f, cc.radius, 0.03f, "CH01_01_Home debe usar radio ADULTO (0.30 m).");
                        Assert.IsFalse(look.IsLookLocked, "La cámara al iniciar CH01_01_Home debe estar libre.");
                        Assert.IsTrue(pm.enabled && look.enabled, "Gustavo debe poder caminar y mover la cámara al iniciar CH01_01_Home.");
                        Vector3 p = pm.transform.position;
                        Assert.IsTrue(p.x > 0f && p.x < 12f && p.z > 0f && p.z < 9f && p.y >= 0f && p.y < 1.5f,
                            $"Gustavo adulto apareció fuera del interior de la casa: {p}");
                        break;
                }
            }
        }

        private static IEnumerator InteractPromptedNpc(GameObject player)
        {
            PrologueNpcInteractable[] npcs = Object.FindObjectsByType<PrologueNpcInteractable>(FindObjectsInactive.Include);
            for (int i = 0; i < npcs.Length; i++)
            {
                if (string.IsNullOrEmpty(npcs[i].GetInteractionPrompt())) continue;
                npcs[i].Interact(player);
                yield break;
            }
            Assert.Fail("PR01 no presenta una interacción de Mamá o Sofi para el estado narrativo actual.");
        }

        private static IEnumerator AdvancePrologueUntil(PrologueState target)
        {
            float deadline = Time.realtimeSinceStartup + 10f;
            while (GameFlowManager.Instance != null && GameFlowManager.Instance.CurrentState != target
                   && Time.realtimeSinceStartup < deadline)
            {
                DialogueManager.Instance?.RequestSkipOrAdvance();
                yield return null;
            }
            Assert.NotNull(GameFlowManager.Instance);
            Assert.AreEqual(target, GameFlowManager.Instance.CurrentState,
                $"El Prólogo debe alcanzar el estado {target} siguiendo su diálogo.");
        }
    }
}
