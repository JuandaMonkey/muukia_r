#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Genera 8 capturas de CH01_02_Clinic a altura de ojos de Gustavo adulto (1.65 m, FOV 70°)
    /// más una hoja de contacto 4×2 en Assets/_Project/Docs/captures/clinic/CH01_02_Clinic_ContactSheet.png.
    /// </summary>
    public static class ClinicContactSheetTool
    {
        public const string OutputDir = "Assets/_Project/Docs/captures/clinic";
        private const int ShotW = 640;
        private const int ShotH = 360;

        [MenuItem("MUUKIA/Build/Capturar Contact Sheet CH01_02_Clinic", priority = 23)]
        public static void CaptureClinicContactSheetBatch()
        {
            BuildReflect.EnsureDir(OutputDir);
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Chapter1/CH01_02_Clinic/CH01_02_Clinic.unity", OpenSceneMode.Single);

            var camGo = new GameObject("[TMP] ClinicCaptureCam", typeof(Camera));
            var cam = camGo.GetComponent<Camera>();
            cam.fieldOfView = 70f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 260f;

            var rt = new RenderTexture(ShotW, ShotH, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;

            (string label, Vector3 pos, Vector3 euler, float fov)[] shots =
            {
                ("1_Auto", new Vector3(-2.8f, 1.65f, -15.2f), new Vector3(12f, 26f, 0f), 70f),
                ("2_Camino", new Vector3(0.0f, 1.65f, 0.5f), new Vector3(6f, 0f, 0f), 70f),
                ("3_Rampa", new Vector3(-9.8f, 1.73f, 14.9f), new Vector3(8f, 88f, 0f), 70f),
                ("4_Puerta", new Vector3(0.0f, 2.25f, 13.8f), new Vector3(4f, 0f, 0f), 70f),
                ("5_Jardin", new Vector3(6.0f, 1.65f, 11.4f), new Vector3(6f, 52f, 0f), 70f),
                ("6_Estacionamiento", new Vector3(-17.5f, 1.65f, -16.0f), new Vector3(8f, 44f, 0f), 70f),
                ("7_InteriorAuto", new Vector3(-0.36f, 1.18f, -12.04f), new Vector3(3f, 8f, 0f), 68f),
                ("8_Tablero", new Vector3(-0.36f, 1.12f, -12.10f), new Vector3(24f, 6f, 0f), 62f)
            };

            var sheet = new Texture2D(ShotW * 4, ShotH * 2, TextureFormat.RGB24, false);
            try
            {
                for (int i = 0; i < shots.Length; i++)
                {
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
                File.WriteAllBytes($"{OutputDir}/CH01_02_Clinic_ContactSheet.png", sheet.EncodeToPNG());
            }
            finally
            {
                cam.targetTexture = null;
                rt.Release();
                Object.DestroyImmediate(rt);
                Object.DestroyImmediate(sheet);
                Object.DestroyImmediate(camGo);
            }

            AssetDatabase.Refresh();
            Debug.Log("[ClinicContactSheetTool] 8 capturas y hoja de contacto guardadas en " + OutputDir);
        }
    }
}
#endif
