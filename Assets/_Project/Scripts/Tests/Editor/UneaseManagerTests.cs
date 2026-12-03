using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace MUUKIA.Art.Tests.Editor
{
    /// <summary>
    /// Tests EditMode para UneaseManager: ventana de Decay, chequeo requirePlayerNotLooking,
    /// cancelación de fade si el jugador vuelve a mirar, y techo de Decay por Stage.
    /// </summary>
    public class UneaseManagerTests
    {
        private readonly List<Object> createdObjects = new List<Object>();
        private Camera testCam;
        private UneaseManager manager;
        private GlobalDecayController decayController;

        [SetUp]
        public void SetUp()
        {
            GameObject camGO = new GameObject("Test_PlayerCamera");
            testCam = camGO.AddComponent<Camera>();
            testCam.transform.position = Vector3.zero;
            testCam.transform.rotation = Quaternion.identity; // Mira hacia +Z
            testCam.fieldOfView = 60f;
            createdObjects.Add(camGO);

            GameObject decayGO = new GameObject("Test_GlobalDecay");
            decayController = decayGO.AddComponent<GlobalDecayController>();
            decayController.SetTargetDecay(0f, immediate: true);
            createdObjects.Add(decayGO);

            GameObject mgrGO = new GameObject("Test_UneaseManager");
            manager = mgrGO.AddComponent<UneaseManager>();
            manager.InitializeForTest(testCam, ~0);
            createdObjects.Add(mgrGO);
        }

        [TearDown]
        public void TearDown()
        {
            GlobalDecayController.ResetShaderGlobals();
            for (int i = createdObjects.Count - 1; i >= 0; i--)
            {
                if (createdObjects[i] != null)
                {
                    Object.DestroyImmediate(createdObjects[i]);
                }
            }
            createdObjects.Clear();
        }

        [Test]
        public void DecayWindow_RejectsEventsOutsideMinMaxRange()
        {
            decayController.SetTargetDecay(0.05f, immediate: true);

            UneaseEventSO midGameEvent = ScriptableObject.CreateInstance<UneaseEventSO>();
            midGameEvent.ConfigureForTest(
                id: "UE_MidGame",
                minDecay: 0.35f,
                maxDecay: 0.80f,
                notLooking: false,
                duration: 0.2f,
                cancelOnLook: false,
                decayDelta: 0.05f,
                entries: new UneaseActionEntry[0]);
            createdObjects.Add(midGameEvent);

            Assert.IsFalse(manager.CanEvaluateEvent(midGameEvent), "No debe permitir eventos por encima del Decay actual.");
            Assert.IsFalse(manager.QueueEvent(midGameEvent));

            decayController.SetTargetDecay(0.50f, immediate: true);
            Assert.IsTrue(manager.CanEvaluateEvent(midGameEvent), "Debe permitir el evento dentro de la ventana [0.35, 0.80].");
            Assert.IsTrue(manager.QueueEvent(midGameEvent));
        }

        [Test]
        public void RequirePlayerNotLooking_WaitsWhileInFrontAndRunsWhenTurnedAway()
        {
            GameObject propGO = GameObject.CreatePrimitive(PrimitiveType.Cube);
            propGO.transform.position = new Vector3(0f, 0f, 5f); // Directamente frente a la cámara (+Z)
            createdObjects.Add(propGO);

            GameObject displacedPoseGO = new GameObject("DisplacedPose");
            displacedPoseGO.transform.position = new Vector3(1.2f, 0f, 5f);
            createdObjects.Add(displacedPoseGO);

            UneaseAnchor anchor = propGO.AddComponent<UneaseAnchor>();
            anchor.SetAnchorId("Anchor_Chair");
            anchor.ConfigureDisplacedPoseForTest(displacedPoseGO.transform);
            manager.RegisterAnchor(anchor);

            UneaseEventSO evt = ScriptableObject.CreateInstance<UneaseEventSO>();
            evt.ConfigureForTest(
                id: "UE_ChairMove",
                minDecay: 0f,
                maxDecay: 1f,
                notLooking: true,
                duration: 0.5f,
                cancelOnLook: true,
                decayDelta: 0.02f,
                entries: new[]
                {
                    new UneaseActionEntry
                    {
                        targetAnchorId = "Anchor_Chair",
                        actionType = UneaseActionType.DisplacePose,
                        floatParameter = 0f
                    }
                });
            createdObjects.Add(evt);

            Assert.IsTrue(manager.QueueEvent(evt));

            // Cámara mirando directamente al cubo -> no debe iniciar transición
            manager.EvaluateStepNow(0.25f);
            Assert.AreEqual(1, manager.PendingQueueCount, "Debe seguir pendiente mientras el jugador mira al anchor.");
            Assert.AreEqual(0, manager.ActiveTransitionCount);

            // El jugador gira 180 grados (-Z) -> ahora inicia transición gradual (fade/lerp)
            testCam.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            manager.EvaluateStepNow(0.25f);
            Assert.AreEqual(0, manager.PendingQueueCount);
            Assert.AreEqual(1, manager.ActiveTransitionCount, "Debe iniciar transición gradual al apartar la vista.");

            // Completar transición fuera de vista
            manager.EvaluateStepNow(0.35f);
            Assert.AreEqual(0, manager.ActiveTransitionCount);
            Assert.Less(Vector3.Distance(propGO.transform.position, displacedPoseGO.transform.position), 0.01f);
        }

        [Test]
        public void TransitionCancelsAndReverts_IfPlayerLooksBackMidFade()
        {
            GameObject propGO = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Vector3 initialPos = new Vector3(0f, 0f, 5f);
            propGO.transform.position = initialPos;
            createdObjects.Add(propGO);

            GameObject displacedPoseGO = new GameObject("DisplacedPose");
            displacedPoseGO.transform.position = new Vector3(2f, 0f, 5f);
            createdObjects.Add(displacedPoseGO);

            UneaseAnchor anchor = propGO.AddComponent<UneaseAnchor>();
            anchor.SetAnchorId("Anchor_Frame");
            anchor.ConfigureDisplacedPoseForTest(displacedPoseGO.transform);
            manager.RegisterAnchor(anchor);

            UneaseEventSO evt = ScriptableObject.CreateInstance<UneaseEventSO>();
            evt.ConfigureForTest(
                id: "UE_FrameCancel",
                minDecay: 0f,
                maxDecay: 1f,
                notLooking: true,
                duration: 1.0f,
                cancelOnLook: true,
                decayDelta: 0.05f,
                entries: new[]
                {
                    new UneaseActionEntry
                    {
                        targetAnchorId = "Anchor_Frame",
                        actionType = UneaseActionType.DisplacePose
                    }
                });
            createdObjects.Add(evt);

            bool cancelled = false;
            manager.OnUneaseEventCancelled += _ => cancelled = true;

            // Mirando hacia atrás para iniciar la transición
            testCam.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            manager.QueueEvent(evt);
            manager.EvaluateStepNow(0.4f); // 40% de progreso
            Assert.AreEqual(1, manager.ActiveTransitionCount);
            Assert.Greater(Vector3.Distance(propGO.transform.position, initialPos), 0.05f);

            // El jugador vuelve a mirar antes de que termine el fade -> debe cancelar y revertir
            testCam.transform.rotation = Quaternion.identity;
            manager.EvaluateStepNow(0.1f);

            Assert.IsTrue(cancelled, "Debe disparar OnUneaseEventCancelled al volver a mirar.");
            Assert.AreEqual(0, manager.ActiveTransitionCount);
            Assert.Less(Vector3.Distance(propGO.transform.position, initialPos), 0.001f, "Debe revertir a su posición original.");
            Assert.AreEqual(0f, decayController.TargetDecayLevel, 0.0001f, "No debe aplicar delta de Decay si se canceló.");
        }

        [Test]
        public void StageCeiling_ClampsScene1HouseDecayBelowMaxAllowed()
        {
            DecayProfileSO houseClean = ScriptableObject.CreateInstance<DecayProfileSO>();
            createdObjects.Add(houseClean);

            manager.SetStageMappings(new[]
            {
                new StageDecayMapping
                {
                    stageIndex = 0,
                    stageName = "Scene1_House_Hermosillo",
                    decayProfile = houseClean,
                    snapImmediately = true,
                    maxAllowedDecayInStage = 0.08f
                },
                new StageDecayMapping
                {
                    stageIndex = 1,
                    stageName = "Scene2_PsychiatricClinic",
                    decayProfile = houseClean,
                    snapImmediately = true,
                    maxAllowedDecayInStage = 0.75f
                }
            });

            manager.NotifyStageChanged(0, "Scene1_House_Hermosillo");
            Assert.AreEqual(0.08f, manager.CurrentStageMaxDecay, 0.0001f);

            UneaseEventSO bigDeltaEvent = ScriptableObject.CreateInstance<UneaseEventSO>();
            bigDeltaEvent.ConfigureForTest(
                id: "UE_TooBigForHouse",
                minDecay: 0f,
                maxDecay: 1f,
                notLooking: false,
                duration: 0.05f,
                cancelOnLook: false,
                decayDelta: 0.40f,
                entries: new UneaseActionEntry[0]);
            createdObjects.Add(bigDeltaEvent);

            manager.QueueEvent(bigDeltaEvent);
            manager.EvaluateStepNow(0.1f);

            Assert.LessOrEqual(decayController.TargetDecayLevel, 0.0801f, "Escena 1 debe quedar capeada en el techo de 0.08.");

            manager.NotifyStageChanged(1, "Scene2_PsychiatricClinic");
            Assert.AreEqual(0.75f, manager.CurrentStageMaxDecay, 0.0001f);
        }
    }
}
