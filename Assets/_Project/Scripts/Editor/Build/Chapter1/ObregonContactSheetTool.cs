#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Genera 8 capturas de CH01_04_Obregon a altura de ojos de Gustavo adulto (1.65 m, FOV 70°)
    /// más hoja de contacto 4×2 en Assets/_Project/Docs/captures/obregon/CH01_04_Obregon_ContactSheet.png.
    /// </summary>
    public static class ObregonContactSheetTool
    {
        public const string OutputDir = "Assets/_Project/Docs/captures/obregon";
        private const int ShotW = 640;
        private const int ShotH = 360;

        [MenuItem("MUUKIA/Build/Capturar Contact Sheet CH01_04_Obregon", priority = 25)]
        public static void CaptureObregonContactSheetBatch()
        {
            BuildReflect.EnsureDir(OutputDir);
            EditorSceneManager.OpenScene(ObregonSceneBuilder.ScenePath, OpenSceneMode.Single);
            CaptureAerialShot($"{OutputDir}/Obregon_Aerial_After.png");
            CaptureEyeFromCarShot($"{OutputDir}/Obregon_EyeFromCar.png");
            RenderContactSheet();
        }

        public static void CaptureObregonAerialBeforeBatch()
        {
            BuildReflect.EnsureDir(OutputDir);
            EditorSceneManager.OpenScene(ObregonSceneBuilder.ScenePath, OpenSceneMode.Single);
            CaptureAerialShot($"{OutputDir}/Obregon_Aerial_Before.png");
            AssetDatabase.Refresh();
        }

        private static void CaptureAerialShot(string filePath)
        {
            var camGo = new GameObject("[TMP] AerialCam", typeof(Camera));
            var cam = camGo.GetComponent<Camera>();
            cam.nearClipPlane = 0.2f; cam.farClipPlane = 450f; cam.fieldOfView = 58f;
            cam.transform.SetPositionAndRotation(new Vector3(-12f, 92f, -38f), Quaternion.Euler(52f, 18f, 0f));
            RenderSingleToPng(cam, 1280, 720, filePath);
            Object.DestroyImmediate(camGo);
        }

        private static void CaptureEyeFromCarShot(string filePath)
        {
            var camGo = new GameObject("[TMP] EyeCarCam", typeof(Camera));
            var cam = camGo.GetComponent<Camera>();
            cam.nearClipPlane = 0.05f; cam.farClipPlane = 300f; cam.fieldOfView = 70f;
            // Altura de ojos de Gustavo adulto (1.65 m) junto al sedán mirando hacia el castillo WSW
            cam.transform.SetPositionAndRotation(new Vector3(-19.5f, 1.65f, -3.4f), Quaternion.Euler(-8f, -118f, 0f));
            RenderSingleToPng(cam, 1280, 720, filePath);
            Object.DestroyImmediate(camGo);
        }

        private static void RenderSingleToPng(Camera cam, int w, int h, string filePath)
        {
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            File.WriteAllBytes(filePath, tex.EncodeToPNG());
            cam.targetTexture = null;
            rt.Release();
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }

        private static void RenderContactSheet()
        {

            var camGo = new GameObject("[TMP] ObregonCaptureCam", typeof(Camera));
            var cam = camGo.GetComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 280f;

            var rt = new RenderTexture(ShotW, ShotH, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;
            CanvasGroup distortCg = GameObject.Find("Panel_SafeDistortion")?.GetComponent<CanvasGroup>();

            (string label, Vector3 pos, Vector3 euler, float fov, bool dist)[] shots =
            {
                ("1_Arribo", new Vector3(-19.5f, 1.65f, -3.4f), new Vector3(-6f, -104f, 0f), 70f, false),
                ("2_Perimetro", new Vector3(0.0f, 1.65f, 2.2f), new Vector3(8f, 0f, 0f), 70f, false),
                ("3_Patrullas", new Vector3(-11.0f, 1.65f, -2.5f), new Vector3(6f, 52f, 0f), 70f, false),
                ("4_CastilloDesdePOI5", new Vector3(8.5f, 1.65f, 4.0f), new Vector3(-11f, -105f, 0f), 68f, false),
                ("5_VisorLimpio", new Vector3(-12.0f, 1.65f, -2.0f), new Vector3(-14f, -104f, 0f), 32f, false),
                ("6_VisorDistorsion", new Vector3(-12.0f, 1.65f, -2.0f), new Vector3(-14f, -104f, 0f), 26f, true),
                ("7_Vecino", new Vector3(7.2f, 1.65f, -2.6f), new Vector3(6f, 130f, 0f), 70f, false),
                ("8_Auto", new Vector3(-17.2f, 1.65f, -0.5f), new Vector3(8f, -118f, 0f), 70f, false)
            };

            var sheet = new Texture2D(ShotW * 4, ShotH * 2, TextureFormat.RGB24, false);
            try
            {
                for (int i = 0; i < shots.Length; i++)
                {
                    if (distortCg != null) distortCg.alpha = shots[i].dist ? 0.32f : 0f;
                    cam.fieldOfView = shots[i].fov;
                    cam.transform.SetPositionAndRotation(shots[i].pos, Quaternion.Euler(shots[i].euler));
                    cam.Render();

                    RenderTexture prev = RenderTexture.active;
                    RenderTexture.active = rt;
                    var tex = new Texture2D(ShotW, ShotH, TextureFormat.RGB24, false);
                    tex.ReadPixels(new Rect(0, 0, ShotW, ShotH), 0, 0);
                    tex.Apply();
                    RenderTexture.active = prev;

                    File.WriteAllBytes($"{OutputDir}/{shots[i].label}.png", tex.EncodeToPNG());
                    int col = i % 4;
                    int row = 1 - (i / 4);
                    sheet.SetPixels(col * ShotW, row * ShotH, ShotW, ShotH, tex.GetPixels());
                    Object.DestroyImmediate(tex);
                }

                sheet.Apply();
                File.WriteAllBytes($"{OutputDir}/CH01_04_Obregon_ContactSheet.png", sheet.EncodeToPNG());
            }
            finally
            {
                if (distortCg != null) distortCg.alpha = 0f;
                cam.targetTexture = null;
                rt.Release();
                Object.DestroyImmediate(rt);
                Object.DestroyImmediate(sheet);
                Object.DestroyImmediate(camGo);
            }

            AssetDatabase.Refresh();
            Debug.Log("[ObregonContactSheetTool] 8 capturas y hoja de contacto guardadas en " + OutputDir);
        }
    }
}
#endif
