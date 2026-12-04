#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Genera 8 capturas del laberinto subterráneo CH01_06_Pursuit usando la cámara real del jugador
    /// (con linterna en mano) y ensambla la hoja de contacto 4×2 en
    /// Assets/_Project/Docs/captures/pursuit/CH01_06_Pursuit_ContactSheet.png.
    /// </summary>
    public static class PursuitContactSheetTool
    {
        public const string OutputDir = "Assets/_Project/Docs/captures/pursuit";
        private const int ShotW = 640;
        private const int ShotH = 360;

        [MenuItem("MUUKIA/Build/Capturar Contact Sheet CH01_06_Pursuit", priority = 26)]
        public static void CapturePursuitContactSheetBatch()
        {
            BuildReflect.EnsureDir(OutputDir);
            EditorSceneManager.OpenScene(PursuitSceneBuilder.ScenePath, OpenSceneMode.Single);

            Camera playerCam = Camera.main ?? Object.FindAnyObjectByType<Camera>();
            var rt = new RenderTexture(ShotW, ShotH, 24, RenderTextureFormat.ARGB32);
            RenderTexture origTarget = playerCam.targetTexture;
            float origFov = playerCam.fieldOfView;
            Vector3 origPos = playerCam.transform.position;
            Quaternion origRot = playerCam.transform.rotation;

            GameObject finalDancer = GameObject.Find("Pursuit_Dancer_FinalStare");
            GameObject entryDancer = GameObject.Find("Pursuit_Dancer_EntrySilhouette");
            Transform doorPivot = GameObject.Find("Pursuit_ExitMetalDoorPivot")?.transform;
            Light cryptAmber = GameObject.Find("Crypt_Threshold_AmberLight")?.GetComponent<Light>();

            playerCam.targetTexture = rt;
            playerCam.nearClipPlane = 0.05f;
            playerCam.farClipPlane = 180f;

            (string label, Vector3 pos, Vector3 euler, float fov, bool showEntry, bool showFinal, bool ajarDoor)[] shots =
            {
                ("1_EntradaTunelLinterna", new Vector3(0.0f, 1.65f, 1.0f), new Vector3(3f, 0f, 0f), 72f, true, false, false),
                ("2_CruceAmigosReja", new Vector3(0.0f, 1.65f, 20.5f), new Vector3(4f, -48f, 0f), 74f, false, false, false),
                ("3_SalaPilaresRef3", new Vector3(0.0f, 1.65f, 38.0f), new Vector3(2f, 0f, 0f), 68f, false, false, false),
                ("4_SalaPilaresLateral", new Vector3(-2.9f, 1.65f, 43.0f), new Vector3(3f, 22f, 0f), 70f, false, false, false),
                ("5_PasilloSinuosoYEste", new Vector3(0.0f, 1.65f, 71.8f), new Vector3(3f, 82f, 0f), 74f, false, false, false),
                ("6_DanzanteOjosRojos", new Vector3(3.5f, 1.65f, 92.5f), new Vector3(2f, 0f, 0f), 62f, false, true, false),
                ("7_PuertaEntreabierta", new Vector3(3.5f, 1.65f, 100.5f), new Vector3(4f, 0f, 0f), 66f, false, false, true),
                ("8_UmbralCriptasAmbar", new Vector3(3.4f, 1.60f, 106.4f), new Vector3(6f, 8f, 0f), 68f, false, false, true)
            };

            var sheet = new Texture2D(ShotW * 4, ShotH * 2, TextureFormat.RGB24, false);
            try
            {
                for (int i = 0; i < shots.Length; i++)
                {
                    if (entryDancer != null) entryDancer.SetActive(shots[i].showEntry);
                    if (finalDancer != null) finalDancer.SetActive(shots[i].showFinal);
                    if (doorPivot != null) doorPivot.localEulerAngles = new Vector3(0f, shots[i].ajarDoor ? (i == 7 ? -52f : -26f) : 0f, 0f);
                    if (cryptAmber != null) cryptAmber.enabled = shots[i].ajarDoor;

                    playerCam.fieldOfView = shots[i].fov;
                    playerCam.transform.SetPositionAndRotation(shots[i].pos, Quaternion.Euler(shots[i].euler));
                    playerCam.Render();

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
                File.WriteAllBytes($"{OutputDir}/CH01_06_Pursuit_ContactSheet.png", sheet.EncodeToPNG());
            }
            finally
            {
                if (entryDancer != null) entryDancer.SetActive(true);
                if (finalDancer != null) finalDancer.SetActive(false);
                if (doorPivot != null) doorPivot.localEulerAngles = Vector3.zero;
                if (cryptAmber != null) cryptAmber.enabled = false;
                playerCam.targetTexture = origTarget;
                playerCam.fieldOfView = origFov;
                playerCam.transform.SetPositionAndRotation(origPos, origRot);
                rt.Release();
                Object.DestroyImmediate(rt);
                Object.DestroyImmediate(sheet);
            }

            AssetDatabase.Refresh();
            Debug.Log("[PursuitContactSheetTool] 8 capturas y hoja de contacto guardadas en " + OutputDir);
        }
    }
}
#endif
