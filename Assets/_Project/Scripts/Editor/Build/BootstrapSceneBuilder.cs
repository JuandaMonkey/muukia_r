#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye Assets/_Project/Scenes/Bootstrap.unity: inicializa servicios persistentes,
    /// registra SO_TextTable_Master, garantiza EventSystem / SceneTransitionManager / Canvas de fade
    /// y salta limpiamente a MainMenu.
    /// </summary>
    public static class BootstrapSceneBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Bootstrap/Bootstrap.unity";

        public static void BuildBootstrapScene(ScriptableObjectFactory.SoLibrary so)
        {
            BuildReflect.EnsureDir("Assets/_Project/Scenes/Bootstrap");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            so = ScriptableObjectFactory.LoadExistingLibrary();

            GameObject camGo = new GameObject("Main Camera", typeof(Camera));
            camGo.tag = "MainCamera";
            Camera cam = camGo.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.orthographic = true;

            GameObject audioGo = new GameObject("[MUUKIA] AudioSettingsService");
            BuildReflect.AddComp(audioGo, "MUUKIA.AudioSettingsService");

            GameObject transitionGo = new GameObject("[MUUKIA] SceneTransitionManager");
            var tm = BuildReflect.AddComp(transitionGo, "MUUKIA.SceneTransitionManager");
            var fadeCanvas = new GameObject("FadeCanvas", typeof(Canvas), typeof(CanvasGroup));
            fadeCanvas.transform.SetParent(transitionGo.transform, false);
            fadeCanvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            fadeCanvas.GetComponent<Canvas>().sortingOrder = 999;
            var imgGo = new GameObject("FadeOverlay", typeof(Image));
            imgGo.transform.SetParent(fadeCanvas.transform, false);
            var img = imgGo.GetComponent<Image>();
            img.color = Color.black;
            img.raycastTarget = false;
            var rt = imgGo.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero;
            BuildReflect.SetObj(tm, "fadeCanvasGroup", fadeCanvas.GetComponent<CanvasGroup>());

            GameObject ctrlGo = new GameObject("[MUUKIA] BootstrapController");
            var ctrl = BuildReflect.AddComp(ctrlGo, "MUUKIA.BootstrapSceneController");
            BuildReflect.SetObj(ctrl, "masterTextTable", so.TextTableMaster);
            BuildReflect.SetStr(ctrl, "nextSceneName", "MainMenu");
            BuildReflect.SetFloat(ctrl, "fadeDuration", 0.65f);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
        }
    }
}
#endif
