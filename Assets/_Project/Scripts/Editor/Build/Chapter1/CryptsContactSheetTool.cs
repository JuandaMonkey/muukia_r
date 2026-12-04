#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Genera 8 capturas de CH01_07_Crypts cubriendo portones de hierro forjado y veladoras (Ref. 1),
    /// nave antigua con pilares/antorchas/ánforas (Ref. 2), mesa de documentos de Miguel Maderos,
    /// corredor de marcas extrañas y sombra de reja (Ref. 3) y abertura final con escalera descendente.
    /// </summary>
    public static class CryptsContactSheetTool
    {
        public const string OutputDir = "Assets/_Project/Docs/captures/crypts";
        private const int ShotW = 640;
        private const int ShotH = 360;

        [MenuItem("MUUKIA/Build/Capturar Contact Sheet CH01_07_Crypts", priority = 28)]
        public static void CaptureCryptsContactSheetBatch()
        {
            BuildReflect.EnsureDir(OutputDir);
            EditorSceneManager.OpenScene(CryptsSceneBuilder.ScenePath, OpenSceneMode.Single);

            Camera cam = new GameObject("[TMP] CryptsCaptureCam", typeof(Camera)).GetComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 180f;
            var rt = new RenderTexture(ShotW, ShotH, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;

            (string label, Vector3 pos, Vector3 euler, float fov)[] shots =
            {
                ("1_PortonesHierroRef1", new Vector3(0.0f, 1.65f, -0.5f), new Vector3(3f, 0f, 0f), 72f),
                ("2_CorredorVeladoras", new Vector3(0.0f, 1.60f, 8.0f), new Vector3(5f, 0f, 0f), 70f),
                ("3_NavePilaresRef2", new Vector3(0.0f, 1.85f, 24.5f), new Vector3(4f, 0f, 0f), 74f),
                ("4_MesaMiguelMaderos", new Vector3(0.6f, 1.65f, 33.0f), new Vector3(22f, 52f, 0f), 64f),
                ("5_HerramientasNichos", new Vector3(-1.4f, 1.50f, 39.0f), new Vector3(12f, -64f, 0f), 68f),
                ("6_MarcasYSombraRef3", new Vector3(0.0f, 1.65f, 51.5f), new Vector3(4f, 0f, 0f), 68f),
                ("7_PortalPozoEscalera", new Vector3(0.0f, 1.75f, 70.5f), new Vector3(16f, 0f, 0f), 72f),
                ("8_AbismoEscalera", new Vector3(0.0f, 1.55f, 75.1f), new Vector3(54f, 0f, 0f), 74f)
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
                    sheet.SetPixels((i % 4) * ShotW, (1 - (i / 4)) * ShotH, ShotW, ShotH, tex.GetPixels());
                    Object.DestroyImmediate(tex);
                }

                sheet.Apply();
                File.WriteAllBytes($"{OutputDir}/CH01_07_Crypts_ContactSheet.png", sheet.EncodeToPNG());
            }
            finally
            {
                cam.targetTexture = null;
                rt.Release();
                Object.DestroyImmediate(rt);
                Object.DestroyImmediate(sheet);
                Object.DestroyImmediate(cam.gameObject);
            }

            AssetDatabase.Refresh();
            Debug.Log("[CryptsContactSheetTool] 8 capturas y hoja de contacto guardadas en " + OutputDir);
        }
    }
}
#endif
