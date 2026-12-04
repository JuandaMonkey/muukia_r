using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MUUKIA.Tests.PlayMode
{
    /// <summary>
    /// Prueba de humo PlayMode para CH01_04_Obregon y flujo Clinic -> Obregon (Road desactivada):
    /// recorre Arrival -> RecordRoutine (POI 1..3) -> Tenabaris -> CastleRecording ->
    /// FinishReport (POI 4..5) -> NeighborTalk -> Leave -> QuickCut de salida.
    /// </summary>
    public sealed class ObregonFullSequenceSmokeTests
    {
        [UnityTest]
        public IEnumerator Obregon04_FullSequenceAndClinicBypassFlowWork()
        {
            Assert.IsFalse(FlowConfigSO.IsRoadEnabledActive(), "CH01_03_Road debe iniciar desactivada por defecto.");
            Assert.IsTrue(Application.CanStreamedLevelBeLoaded(SceneTransitionManager.SCENE_CH01_OBREGON));
            CheckpointSystem.EnsureInstance().ResetAllProgress();

            AsyncOperation op = SceneManager.LoadSceneAsync(SceneTransitionManager.SCENE_CH01_OBREGON, LoadSceneMode.Single);
            while (!op.isDone) yield return null;
            yield return null;

            ObregonSequenceDirector dir = Object.FindAnyObjectByType<ObregonSequenceDirector>();
            Assert.NotNull(dir, "Falta ObregonSequenceDirector en CH01_04_Obregon.");
            ObregonCamcorderReporter rep = Object.FindAnyObjectByType<ObregonCamcorderReporter>();
            Assert.NotNull(rep, "Falta ObregonCamcorderReporter.");
            PlayerLook look = Object.FindAnyObjectByType<PlayerLook>();
            Assert.NotNull(look, "Falta PlayerLook en Player_Gustavo.");

            yield return WaitUntilState(dir, ObregonState.RecordRoutine, 4f);
            Assert.IsFalse(look.IsLookLocked, "La cámara debe mantenerse libre en RecordRoutine.");

            string[] routineIds = { "ch01_obr_poi_1", "ch01_obr_poi_2", "ch01_obr_poi_3", "ch01_obr_poi_4", "ch01_obr_poi_5" };
            EvidenceTarget[] targets = Object.FindObjectsByType<EvidenceTarget>(FindObjectsInactive.Include);
            EvidenceTarget FindPoi(string id)
            {
                for (int i = 0; i < targets.Length; i++) if (targets[i].EvidenceId == id) return targets[i];
                return null;
            }

            // Registrar primeros 3 POI de rutina
            for (int k = 0; k < 3; k++)
            {
                EvidenceTarget poi = FindPoi(routineIds[k]);
                Assert.NotNull(poi, $"Falta POI {routineIds[k]}.");
                rep.CapturePoi(poi);
                yield return null;
            }

            yield return WaitUntilState(dir, ObregonState.Tenabaris, 3f);
            Assert.IsTrue(NarrativeFlags.Instance.HasFlag("CH01_Obregon_TenabarisOidos"));

            dir.NotifyCastleAimedForTest();
            yield return WaitUntilState(dir, ObregonState.CastleRecording, 3f);

            EvidenceTarget castlePoi = FindPoi("ch01_obr_poi_castle");
            Assert.NotNull(castlePoi, "Falta POI_6_CastleWindows.");
            Assert.IsTrue(castlePoi.gameObject.activeInHierarchy, "POI_6 debe activarse durante CastleRecording.");
            rep.CapturePoi(castlePoi);

            // Esperar fin de distorsión segura (~6.5s) y paso a FinishReport
            yield return WaitUntilState(dir, ObregonState.FinishReport, 12f);
            Assert.IsTrue(NarrativeFlags.Instance.HasFlag("CH01_Obregon_CastilloGrabado"));
            Assert.IsFalse(look.IsLookLocked, "Cámara debe seguir libre tras distorsión.");

            for (int k = 3; k < 5; k++)
            {
                EvidenceTarget poi = FindPoi(routineIds[k]);
                Assert.NotNull(poi, $"Falta POI {routineIds[k]}.");
                rep.CapturePoi(poi);
                yield return null;
            }

            yield return WaitUntilState(dir, ObregonState.NeighborTalk, 3f);
            ObregonNeighborInteractable nb = Object.FindAnyObjectByType<ObregonNeighborInteractable>();
            Assert.NotNull(nb, "Falta ObregonNeighborInteractable.");
            nb.Interact(look.gameObject);

            float dlgDeadline = Time.realtimeSinceStartup + 10f;
            while (dir.CurrentState == ObregonState.NeighborTalk && Time.realtimeSinceStartup < dlgDeadline)
            {
                if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive)
                    DialogueManager.Instance.RequestSkipOrAdvance();
                yield return null;
            }

            yield return WaitUntilState(dir, ObregonState.Leave, 6f);
            Assert.IsTrue(NarrativeFlags.Instance.HasFlag("CH01_Obregon_VecinoHablado"));
            Assert.IsTrue(NarrativeFlags.Instance.HasFlag("CH01_Obregon_MaderosConocido"));
            Assert.IsTrue(DiarySystem.Instance != null && DiarySystem.Instance.HasEntry("diary_obregon_maderos"));

            ObregonCarDoorInteractable door = Object.FindAnyObjectByType<ObregonCarDoorInteractable>();
            Assert.NotNull(door, "Falta ObregonCarDoorInteractable.");
            door.Interact(look.gameObject);

            yield return WaitUntilState(dir, ObregonState.Exiting, 3f);
            Assert.IsTrue(NarrativeFlags.Instance.HasFlag("CH01_Obregon_Salida"));

            float exitDeadline = Time.realtimeSinceStartup + 6f;
            while (SceneManager.GetActiveScene().name == SceneTransitionManager.SCENE_CH01_OBREGON
                   && Time.realtimeSinceStartup < exitDeadline)
            {
                yield return null;
            }
            Assert.AreNotEqual(SceneTransitionManager.SCENE_CH01_OBREGON, SceneManager.GetActiveScene().name);
        }

        private static IEnumerator WaitUntilState(ObregonSequenceDirector dir, ObregonState target, float timeoutSec)
        {
            float deadline = Time.realtimeSinceStartup + timeoutSec;
            while (dir != null && dir.CurrentState != target && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.AreEqual(target, dir != null ? dir.CurrentState : (ObregonState)(-1), $"Se esperaba estado {target}.");
        }
    }
}
