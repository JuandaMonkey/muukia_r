using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.Tests.EditMode
{
    /// <summary>
    /// Pruebas EditMode de Sprint 2:
    /// integridad del flujo de escenas contra EditorBuildSettings, ausencia de alias legacy,
    /// BatterySystem, DiarySystem y StatuePresentStateSO.
    /// </summary>
    public sealed class FlowValidationTests
    {
        [Test]
        public void BuildSettingsAndFlow_PointOnlyToExistingEnabledScenes()
        {
            EditorBuildSettingsScene[] buildScenes = EditorBuildSettings.scenes;
            Assert.NotNull(buildScenes);
            Assert.GreaterOrEqual(buildScenes.Length, 8, "Debe incluir Bootstrap..CH01_02_Clinic.");

            var enabledNames = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < buildScenes.Length; i++)
            {
                EditorBuildSettingsScene s = buildScenes[i];
                Assert.IsTrue(File.Exists(s.path), $"La escena '{s.path}' en BuildSettings no existe en disco.");
                string name = Path.GetFileNameWithoutExtension(s.path);
                bool optionalOff = (!FlowConfigSO.IsMontageEnabledActive() && name == SceneTransitionManager.SCENE_MONTAGE_01)
                                || (!FlowConfigSO.IsRoadEnabledActive() && name == SceneTransitionManager.SCENE_CH01_ROAD);
                if (!optionalOff)
                {
                    Assert.IsTrue(s.enabled, $"La escena '{s.path}' en BuildSettings debe estar activa.");
                }
                if (s.enabled) enabledNames.Add(name);

                Assert.AreNotEqual("CH01_Casa", name);
                Assert.AreNotEqual("CH01_Clinica", name);
                Assert.AreNotEqual("CH01_Carretera", name);
                Assert.AreNotEqual("CH01_Criptas", name);
            }

            var go = new GameObject("Test_SceneTransitionManager");
            var stm = go.AddComponent<SceneTransitionManager>();
            try
            {
                string[] activeChain =
                {
                    SceneTransitionManager.SCENE_MAIN_MENU,
                    SceneTransitionManager.SCENE_PR01_CASA,
                    SceneTransitionManager.SCENE_PR02_AUTOBUS,
                    SceneTransitionManager.SCENE_PR03_RESTOS,
                    SceneTransitionManager.SCENE_MONTAGE_01,
                    SceneTransitionManager.SCENE_CH01_HOME,
                    SceneTransitionManager.SCENE_CH01_CLINIC,
                    SceneTransitionManager.SCENE_CH01_ROAD,
                    SceneTransitionManager.SCENE_CH01_OBREGON,
                    SceneTransitionManager.SCENE_CH01_CRASH,
                    SceneTransitionManager.SCENE_CH01_PURSUIT,
                    SceneTransitionManager.SCENE_CH01_CRYPTS,
                    SceneTransitionManager.SCENE_CH01_END
                };

                var cfgDefault = ScriptableObject.CreateInstance<FlowConfigSO>();
                for (int i = 0; i < activeChain.Length; i++)
                {
                    if (activeChain[i] == SceneTransitionManager.SCENE_MONTAGE_01) continue;
                    if (activeChain[i] == SceneTransitionManager.SCENE_CH01_ROAD) continue;
                    string next = stm.GetNextSceneName(activeChain[i], cfgDefault);
                    Assert.IsTrue(enabledNames.Contains(next),
                        $"El flujo directo desde '{activeChain[i]}' apunta a '{next}', que no existe o no está activa en BuildSettings.");
                }
                Assert.AreEqual(SceneTransitionManager.SCENE_CH01_HOME, stm.GetNextSceneName(SceneTransitionManager.SCENE_PR03_RESTOS, cfgDefault));
                Assert.AreEqual(SceneTransitionManager.SCENE_CH01_OBREGON, stm.GetNextSceneName(SceneTransitionManager.SCENE_CH01_CLINIC, cfgDefault));
                ScriptableObject.DestroyImmediate(cfgDefault);

                var flowAsset = AssetDatabase.LoadAssetAtPath<FlowConfigSO>("Assets/_Project/Resources/SO_FlowConfig.asset");
                Assert.NotNull(flowAsset, "Debe existir Assets/_Project/Resources/SO_FlowConfig.asset.");
                Assert.IsFalse(flowAsset.MontageEnabled, "MontageEnabled debe iniciar false por defecto.");
                Assert.IsFalse(flowAsset.BridgeCardsEnabled, "BridgeCardsEnabled debe iniciar false por defecto.");
                Assert.IsFalse(flowAsset.RoadEnabled, "RoadEnabled debe iniciar false por defecto (Clinic -> Obregón).");
                Assert.AreEqual(SceneTransitionManager.SCENE_CH01_HOME, SaveSystem.NormalizeLegacySceneName(SceneTransitionManager.SCENE_MONTAGE_01));
                Assert.AreEqual(SceneTransitionManager.SCENE_CH01_OBREGON, SaveSystem.NormalizeLegacySceneName(SceneTransitionManager.SCENE_CH01_ROAD));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void BatterySystem_ConsumesAndReloadsFromReserve()
        {
            var go = new GameObject("Test_Battery");
            var battery = go.AddComponent<BatterySystem>();
            battery.Configure(0.50f, 1);

            battery.Consume(0.35f);
            Assert.AreEqual(0.15f, battery.CurrentCharge, 0.01f);
            Assert.IsTrue(battery.IsLowBattery);

            bool reloaded = battery.TryReloadFromReserve();
            Assert.IsTrue(reloaded);
            Assert.AreEqual(0, battery.ReserveBatteries);
            Assert.AreEqual(1.0f, battery.CurrentCharge, 0.01f);
            Assert.IsFalse(battery.TryReloadFromReserve());

            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public void DiarySystem_UnlocksAndExportsRestoresEntries()
        {
            var go = new GameObject("Test_Diary");
            var diary = go.AddComponent<DiarySystem>();
            var entry = ScriptableObject.CreateInstance<DiaryEntrySO>();
            var so = new SerializedObject(entry);
            so.FindProperty("entryId").stringValue = "diary_test_1";
            so.ApplyModifiedPropertiesWithoutUndo();

            Assert.IsTrue(diary.UnlockEntry(entry));
            Assert.IsTrue(diary.HasEntry("diary_test_1"));
            string[] exported = diary.ExportEntryIds();
            Assert.AreEqual(1, exported.Length);

            diary.ClearAll();
            Assert.IsFalse(diary.HasEntry("diary_test_1"));
            diary.ImportEntryIds(exported);
            Assert.IsTrue(diary.HasEntry("diary_test_1"));

            ScriptableObject.DestroyImmediate(entry);
            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public void StatuePresentState_AssetExistsWithDefaultRestoredMode()
        {
            var state = AssetDatabase.LoadAssetAtPath<StatuePresentStateSO>(
                "Assets/_Project/ScriptableObjects/Narrative/SO_StatuePresentState.asset");
            Assert.NotNull(state, "Falta SO_StatuePresentState.asset configurable.");
            Assert.AreEqual(StatuePresentMode.RestoredNewStatue, state.Mode);
            Assert.IsTrue(state.FallsDuringCrashScene);
        }
    }
}
