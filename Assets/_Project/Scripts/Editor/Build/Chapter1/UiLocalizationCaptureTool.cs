#if UNITY_EDITOR
using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Captura screenshots de HUD (Objetivo + Diálogo) en español a 1920x1080 y 1280x720
    /// para CH01_04_Obregon y CH01_07_Crypts en Assets/_Project/Docs/captures/ui/.
    /// </summary>
    public static class UiLocalizationCaptureTool
    {
        public const string OutputDir = "Assets/_Project/Docs/captures/ui";

        [MenuItem("MUUKIA/Build/Capturas UI Localización (Obregón + Criptas)")]
        public static void CaptureAllUiMenu()
        {
            CaptureAllUiBatch();
        }

        public static void CaptureAllUiBatch()
        {
            BuildReflect.EnsureDir(OutputDir);
            TextTableSO master = AssetDatabase.LoadAssetAtPath<TextTableSO>(
                ScriptableObjectFactory.TextDir + "/SO_TextTable_Master.asset");

            CaptureSceneUi(
                "Assets/_Project/Scenes/Chapter1/CH01_04_Obregon/CH01_04_Obregon.unity",
                "UI_Obregon",
                TextLookup.Resolve("obj.ch01.s4.routine.title", master),
                TextLookup.Resolve("obj.ch01.s4.routine.desc", master),
                "VECINO",
                "¿Ese castillo? Lo mandó construir el doctor Miguel Maderos, el del Seguro.",
                master);

            CaptureSceneUi(
                "Assets/_Project/Scenes/Chapter1/CH01_07_Crypts/CH01_07_Crypts.unity",
                "UI_Crypts",
                TextLookup.Resolve("obj.ch01.s7.explore.title", master),
                TextLookup.Resolve("obj.ch01.s7.explore.desc", master),
                "SOFI (V.O.)",
                "Gus… ¿por qué tardaste tanto en venir por mí?",
                master);

            Debug.Log("[UiLocalizationCaptureTool] Capturas UI completadas en " + OutputDir);
        }

        private static void CaptureSceneUi(
            string scenePath,
            string prefix,
            string objTitle,
            string objDesc,
            string speaker,
            string dialogueLine,
            TextTableSO master)
        {
            if (!File.Exists(scenePath))
            {
                Debug.LogError("[UiLocalizationCaptureTool] No existe escena: " + scenePath);
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            Camera cam = Camera.main;
            if (cam == null)
            {
                cam = UnityEngine.Object.FindAnyObjectByType<Camera>();
            }
            if (cam == null)
            {
                Debug.LogError("[UiLocalizationCaptureTool] No hay cámara en " + scene.name);
                return;
            }

            ObjectiveHUD hud = UnityEngine.Object.FindAnyObjectByType<ObjectiveHUD>();
            if (hud != null)
            {
                hud.gameObject.SetActive(true);
                CanvasGroup hudCg = hud.GetComponent<CanvasGroup>();
                if (hudCg != null) hudCg.alpha = 1f;
                hud.SetCustomProgressText(objTitle, objDesc);
            }

            // Ocultar overlays de fade negros en EditMode para que se vea la escena 3D detrás del HUD
            foreach (var img in UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Image>(FindObjectsInactive.Include))
            {
                if (img.name.IndexOf("Fade", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    img.enabled = false;
                }
            }

            DialogueManager dmg = UnityEngine.Object.FindAnyObjectByType<DialogueManager>();
            if (dmg != null)
            {
                var so = new SerializedObject(dmg);
                var cgProp = so.FindProperty("dialogueCanvasGroup");
                var spkProp = so.FindProperty("speakerTextTMP");
                var cntProp = so.FindProperty("contentTextTMP");
                if (cgProp != null && cgProp.objectReferenceValue is CanvasGroup cg)
                {
                    cg.gameObject.SetActive(true);
                    cg.alpha = 1f;
                }
                if (spkProp != null && spkProp.objectReferenceValue is TMP_Text spkTmp)
                {
                    spkTmp.text = speaker;
                }
                if (cntProp != null && cntProp.objectReferenceValue is TMP_Text cntTmp)
                {
                    cntTmp.text = dialogueLine;
                }
            }

            Canvas[] canvases = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include);
            var origModes = new RenderMode[canvases.Length];
            var origCams = new Camera[canvases.Length];
            var origDist = new float[canvases.Length];

            for (int i = 0; i < canvases.Length; i++)
            {
                origModes[i] = canvases[i].renderMode;
                origCams[i] = canvases[i].worldCamera;
                origDist[i] = canvases[i].planeDistance;
                canvases[i].renderMode = RenderMode.ScreenSpaceCamera;
                canvases[i].worldCamera = cam;
                canvases[i].planeDistance = 0.65f;
            }

            Canvas.ForceUpdateCanvases();

            RenderToPng(cam, 1920, 1080, $"{OutputDir}/{prefix}_1920x1080.png");
            RenderToPng(cam, 1280, 720, $"{OutputDir}/{prefix}_1280x720.png");

            for (int i = 0; i < canvases.Length; i++)
            {
                canvases[i].renderMode = origModes[i];
                canvases[i].worldCamera = origCams[i];
                canvases[i].planeDistance = origDist[i];
            }
        }

        private static void RenderToPng(Camera cam, int width, int height, string outPath)
        {
            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            var prevTarget = cam.targetTexture;
            var prevActive = RenderTexture.active;

            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;

            var tex = new Texture2D(width, height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            tex.Apply();

            byte[] png = tex.EncodeToPNG();
            File.WriteAllBytes(outPath, png);

            cam.targetTexture = prevTarget;
            RenderTexture.active = prevActive;
            UnityEngine.Object.DestroyImmediate(tex);
            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);
        }
    }
}
#endif
