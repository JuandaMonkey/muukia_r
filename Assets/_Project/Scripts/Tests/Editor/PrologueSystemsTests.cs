using NUnit.Framework;
using UnityEngine;
using MUUKIA;

namespace MUUKIA.Tests.EditMode
{
    /// <summary>
    /// Pruebas EditMode para validar métricas unificadas, integración de velocidad en PR02_Autobus,
    /// pose física tras impacto hacia -X, InventoryFlags y transiciones lineales de GameFlowManager.
    /// </summary>
    public sealed class PrologueSystemsTests
    {
        private GameObject testNarrativeFlagsObject;

        [TearDown]
        public void TearDown()
        {
            if (testNarrativeFlagsObject != null) Object.DestroyImmediate(testNarrativeFlagsObject);
            if (NarrativeFlags.Instance != null) Object.DestroyImmediate(NarrativeFlags.Instance.gameObject);
        }

        [Test]
        public void BusMotionCurve_IntegratesToImpactAt23p5Seconds()
        {
            AnimationCurve curve = PrologueBusMotionMath.CreateDefaultSpeedCurve();
            float dur = PrologueBusMotionMath.GetCurveDuration(curve);
            float distToImpact = PrologueBusMotionMath.IntegrateDistance(curve, 0f, PrologueBusMotionMath.ImpactTime, 800);
            float initialZ = PrologueBusMotionMath.ComputeInitialBusZ(curve);

            Assert.AreEqual(23.50f, dur, 0.02f);
            Assert.AreEqual(290.75f, distToImpact, 0.15f);
            Assert.AreEqual(6.75f, initialZ, 0.15f);
            Assert.AreEqual(PrologueBusMotionMath.ImpactBusCenterZ, initialZ + distToImpact, 0.20f);
        }

        [Test]
        public void PrologueMetrics_UnifiedCrawlAndWreckPoseAreConsistent()
        {
            Assert.LessOrEqual(PrologueMetrics.GustavoRadius, 0.28f);
            Assert.AreEqual(0.64f, PrologueMetrics.GustavoCrawlHeight, 0.005f);
            Assert.Less(PrologueMetrics.GustavoCrawlHeight, PrologueMetrics.CrawlGapHeight);
            Assert.Less(2f * (PrologueMetrics.GustavoRadius + PrologueMetrics.GustavoSkinWidth), PrologueMetrics.BusAisleWidth);

            // Holgura vertical real PhysX bajo BusWreck_Root inclinado (7.5°, 3.5°) con 2 * skinWidth
            float ny = Mathf.Cos(PrologueMetrics.WreckBusEuler.x * Mathf.Deg2Rad)
                     * Mathf.Cos(PrologueMetrics.WreckBusEuler.z * Mathf.Deg2Rad);
            float availVertical = PrologueMetrics.CrawlGapHeight / ny;
            float rEff = PrologueMetrics.GustavoRadius + PrologueMetrics.GustavoSkinWidth;
            float segLen = PrologueMetrics.GustavoCrawlHeight - 2f * PrologueMetrics.GustavoRadius;
            float reqVerticalCrawl = segLen + 2f * (rEff / ny);
            float reqVerticalCrouch = (PrologueMetrics.GustavoCrouchHeight - 2f * PrologueMetrics.GustavoRadius) + 2f * (rEff / ny);
            Assert.Greater(availVertical, reqVerticalCrawl + 0.04f);
            Assert.Less(availVertical, reqVerticalCrouch - 0.05f);

            Assert.GreaterOrEqual(PrologueMetrics.WreckBusPosition.x, 1.0f);
            Assert.LessOrEqual(PrologueMetrics.WreckBusPosition.x, 1.4f);
            Assert.Less(PrologueMetrics.WreckBusEuler.y, -5f);
        }

        [Test]
        public void GameFlowManager_EnforcesLinearTransitionsAndMirrorFlags()
        {
            var go = new GameObject("Test_GameFlow");
            var flow = go.AddComponent<GameFlowManager>();

            testNarrativeFlagsObject = new GameObject("Test_NarrativeFlags");
            NarrativeFlags narrativeFlags = testNarrativeFlagsObject.AddComponent<NarrativeFlags>();
            narrativeFlags.SetFlag(PrologueMetrics.FlagHasMirror, false);
            narrativeFlags.SetFlag(PrologueMetrics.FlagMirrorGivenToSofi, false);
            flow.SetState(PrologueState.Scene1_PrepareMirror);

            // No debe permitir saltar directo al autobús sin cumplir pasos previos
            Assert.IsFalse(flow.TryAdvanceState(PrologueState.Scene1_MotherFarewell, PrologueState.Scene1_BoardBus));
            Assert.IsTrue(flow.TryAdvanceState(PrologueState.Scene1_PrepareMirror, PrologueState.Scene1_TalkToMother));

            narrativeFlags.SetFlag(PrologueMetrics.FlagHasMirror, true);
            Assert.IsTrue(narrativeFlags.HasFlag(PrologueMetrics.FlagHasMirror));
            Assert.IsFalse(narrativeFlags.HasFlag(PrologueMetrics.FlagMirrorGivenToSofi));

            narrativeFlags.SetFlag(PrologueMetrics.FlagMirrorGivenToSofi, true);
            Assert.IsTrue(narrativeFlags.HasFlag(PrologueMetrics.FlagHasMirror));
            Assert.IsTrue(narrativeFlags.HasFlag(PrologueMetrics.FlagMirrorGivenToSofi));

            Object.DestroyImmediate(go);
        }
    }
}
