using System.Collections;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace MUUKIA.Tests.PlayMode
{
    /// <summary>
    /// Verifica en PlayMode (arrancando cada escena directo sin Bootstrap) que ObjectiveHUD y diálogos
    /// muestren texto real en español y nunca claves crudas (ej. "obj.ch01.s7.explore.desc").
    /// </summary>
    public sealed class LocalizationUiPlayModeTests
    {
        private static readonly Regex RawKeyRegex = new Regex(@"^[a-z0-9_]+(\.[a-z0-9_]+)+$", RegexOptions.Compiled);

        [UnityTest]
        public IEnumerator CH01_04_To_07_RenderSpanishObjectiveAndDialogueText_WithoutRawKeys()
        {
            string[] scenes =
            {
                SceneTransitionManager.SCENE_CH01_OBREGON,
                SceneTransitionManager.SCENE_CH01_CRASH,
                SceneTransitionManager.SCENE_CH01_PURSUIT,
                SceneTransitionManager.SCENE_CH01_CRYPTS
            };

            for (int s = 0; s < scenes.Length; s++)
            {
                string sceneName = scenes[s];
                Assert.IsTrue(Application.CanStreamedLevelBeLoaded(sceneName), $"Escena {sceneName} no está en BuildSettings.");
                CheckpointSystem.EnsureInstance().ResetAllProgress();

                AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
                while (!op.isDone) yield return null;

                float elapsed = 0f;
                ObjectiveHUD hud = null;
                string foundObjectiveText = string.Empty;
                while (elapsed < 4.5f)
                {
                    hud = Object.FindAnyObjectByType<ObjectiveHUD>();
                    if (hud != null)
                    {
                        foundObjectiveText = CollectVisibleText(hud.gameObject);
                        if (!string.IsNullOrWhiteSpace(foundObjectiveText)) break;
                    }
                    elapsed += Time.unscaledDeltaTime;
                    yield return null;
                }

                Assert.NotNull(hud, $"Falta ObjectiveHUD en {sceneName}.");
                Assert.IsFalse(string.IsNullOrWhiteSpace(foundObjectiveText), $"ObjectiveHUD vacío en {sceneName}.");
                AssertNoRawKeysInHierarchy(hud.gameObject, sceneName, "ObjectiveHUD");

                Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include);
                for (int c = 0; c < canvases.Length; c++)
                {
                    AssertNoRawKeysInHierarchy(canvases[c].gameObject, sceneName, canvases[c].name);
                }

                // Probar diálogo en español con caracteres acentuados / ñ
                if (DialogueManager.Instance != null)
                {
                    bool done = false;
                    var lines = new System.Collections.Generic.List<DialogueLine>
                    {
                        new DialogueLine
                        {
                            speakerName = "GUSTAVO",
                            text = "¿Qué pasa aquí? Esta señalización está en español."
                        }
                    };
                    DialogueManager.Instance.PlayDialogueSequence(lines, () => done = true, null);
                    yield return null;

                    for (int c = 0; c < canvases.Length; c++)
                    {
                        AssertNoRawKeysInHierarchy(canvases[c].gameObject, sceneName, canvases[c].name);
                    }

                    float waitDlg = 0f;
                    while (!done && waitDlg < 0.25f)
                    {
                        waitDlg += Time.unscaledDeltaTime;
                        yield return null;
                    }
                }
            }
        }

        private static string CollectVisibleText(GameObject root)
        {
            TMP_Text[] tmps = root.GetComponentsInChildren<TMP_Text>(false);
            for (int i = 0; i < tmps.Length; i++)
            {
                string t = tmps[i].text != null ? tmps[i].text.Trim() : string.Empty;
                if (t.Length > 3 && !t.Equals("OBJETIVO", System.StringComparison.OrdinalIgnoreCase))
                    return t;
            }

            Text[] uis = root.GetComponentsInChildren<Text>(false);
            for (int i = 0; i < uis.Length; i++)
            {
                string t = uis[i].text != null ? uis[i].text.Trim() : string.Empty;
                if (t.Length > 3 && !t.Equals("OBJETIVO", System.StringComparison.OrdinalIgnoreCase))
                    return t;
            }
            return string.Empty;
        }

        private static void AssertNoRawKeysInHierarchy(GameObject root, string sceneName, string label)
        {
            TMP_Text[] tmps = root.GetComponentsInChildren<TMP_Text>(false);
            for (int i = 0; i < tmps.Length; i++)
            {
                string t = tmps[i].text != null ? tmps[i].text.Trim() : string.Empty;
                if (string.IsNullOrEmpty(t)) continue;
                Assert.IsFalse(RawKeyRegex.IsMatch(t), $"[{sceneName}/{label}] Texto TMP muestra clave cruda: '{t}'");
                Assert.AreNotEqual(TextLookup.MissingTextPlaceholder, t, $"[{sceneName}/{label}] Texto TMP faltante.");
            }

            Text[] uis = root.GetComponentsInChildren<Text>(false);
            for (int i = 0; i < uis.Length; i++)
            {
                string t = uis[i].text != null ? uis[i].text.Trim() : string.Empty;
                if (string.IsNullOrEmpty(t)) continue;
                Assert.IsFalse(RawKeyRegex.IsMatch(t), $"[{sceneName}/{label}] Texto UI muestra clave cruda: '{t}'");
                Assert.AreNotEqual(TextLookup.MissingTextPlaceholder, t, $"[{sceneName}/{label}] Texto UI faltante.");
            }
        }
    }
}
