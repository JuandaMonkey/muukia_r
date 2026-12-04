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

            var camGo = new GameObject("[TMP] ObregonCaptureCam", typeof(Camera));
            var cam = camGo.GetComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 280f;

            var rt = new RenderTexture(ShotW, ShotH, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;
            CanvasGroup distortCg = GameObject.Find("Panel_SafeDistortion")?.GetComponent<CanvasGroup>();

            (string label, Vector3 pos, Vector3 euler, float fov, bool dist)[] shots =
            {
                ("1_Arribo", new Vector3(-20.0f, 1.65f, -3.5f), new Vector3(4f, 80f, 0f), 70f, false),
                ("2_Perimetro", new Vector3(0.0f, 1.65f, 2.2f), new Vector3(8f, 0f, 0f), 70f, false),
                ("3_Patrullas", new Vector3(-11.0f, 1.65f, -2.5f), new Vector3(6f, 52f, 0f), 70f, false),
                ("4_CastilloDesdePOI5", new Vector3(9.5f, 1.65f, 8.2f), new Vector3(-6f, 13f, 0f), 70f, false),
                ("5_VisorLimpio", new Vector3(9.5f, 1.65f, 8.2f), new Vector3(-7f, 13f, 0f), 32f, false),
                ("6_VisorDistorsion", new Vector3(9.5f, 1.65f, 8.2f), new Vector3(-7.5f, 13.8f, 0f), 28f, true),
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
