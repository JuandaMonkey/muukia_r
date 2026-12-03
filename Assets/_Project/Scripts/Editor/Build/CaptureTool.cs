#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Herramienta de captura por escena (1.65 m altura de ojos de Gustavo adulto, FOV 70°)
    /// en 6-10 puntos por escena + MainMenu y PR01/PR03 como referencia.
    /// Ejecutar en batchmode SIN -nographics para renderizar post-proceso URP real.
    /// </summary>
    public static class CaptureTool
    {
        private const int Width = 1280;
        private const int Height = 720;
        private const float AdultEyeY = 1.65f;
        private const float CaptureFov = 70f;

        private readonly struct ShotSpec
        {
            public readonly string Name;
            public readonly Vector3 Pos;
            public readonly Vector3 LookAt;
            public readonly float Fov;

            public ShotSpec(string name, Vector3 pos, Vector3 lookAt, float fov = CaptureFov)
            {
                Name = name; Pos = pos; LookAt = lookAt; Fov = fov;
            }
        }

        [MenuItem("MUUKIA/QA/Capturar Escenas y QA")]
        public static void RunFromMenu()
        {
            RunInternal(tag: DateTime.Now.ToString("yyyy-MM-dd"));
        }

        public static void RunBatch()
        {
            string tag = Environment.GetEnvironmentVariable("MUUKIA_CAPTURE_TAG");
            if (string.IsNullOrWhiteSpace(tag)) tag = DateTime.Now.ToString("yyyy-MM-dd");
            bool ok = RunInternal(tag);
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        public static bool RunInternal(string tag)
        {
            string outRoot = $"Assets/_Project/Docs/captures/{tag}";
            BuildReflect.EnsureDir(outRoot);

            var allShots = new List<ShotMetrics>();
            var perfStats = new Dictionary<string, (int tris, int renderers, int shadowLights)>(StringComparer.Ordinal);
            string prevScene = SceneManager.GetActiveScene().path;

            try
            {
                CaptureScene("MainMenu", "Assets/_Project/Scenes/MainMenu/MainMenu.unity", GetMainMenuShots(), outRoot, allShots, perfStats);
                CaptureScene("PR01_Casa", PrologueScene1BlockoutBuilder.ScenePath, GetPR01Shots(), outRoot, allShots, perfStats);
                CaptureScene("PR03_Restos", PrologueScene3BlockoutBuilder.ScenePath, GetPR03Shots(), outRoot, allShots, perfStats);
                CaptureScene("MONTAGE_01", MontageSceneBuilder.ScenePath, GetMontageShots(), outRoot, allShots, perfStats);
                CaptureScene("CH01_01_Home", CH01CasaSceneBuilder.ScenePath, GetHomeShots(), outRoot, allShots, perfStats);
                CaptureScene("CH01_02_Clinic", CH01ClinicSceneBuilder.ScenePath, GetClinicShots(), outRoot, allShots, perfStats);
                CaptureScene("CH01_03_Road", CH01OutdoorSceneBuilder.RoadPath, GetRoadShots(), outRoot, allShots, perfStats);
                CaptureScene("CH01_04_Obregon", CH01OutdoorSceneBuilder.ObregonPath, GetObregonShots(), outRoot, allShots, perfStats);
                CaptureScene("CH01_05_Crash", CH01S4SceneBuilder.CrashPath, GetCrashShots(), outRoot, allShots, perfStats);
                CaptureScene("CH01_06_Pursuit", CH01S4SceneBuilder.PursuitPath, GetPursuitShots(), outRoot, allShots, perfStats);
                CaptureScene("CH01_07_Crypts", CH01S4SceneBuilder.CryptsPath, GetCryptsShots(), outRoot, allShots, perfStats);
                CaptureScene("CH01_End", CH01S4SceneBuilder.EndPath, GetEndShots(), outRoot, allShots, perfStats);
            }
            finally
            {
                if (!string.IsNullOrEmpty(prevScene) && File.Exists(prevScene))
                {
                    EditorSceneManager.OpenScene(prevScene, OpenSceneMode.Single);
                }
            }

            List<SceneQaSummary> summaries = ScreenshotQA.EvaluateAndWriteReport(allShots, perfStats, $"{outRoot}/SCREENSHOT_QA.md");
            ScreenshotQA.EvaluateAndWriteReport(allShots, perfStats, "Assets/_Project/Docs/SCREENSHOT_QA.md");
            foreach (var s in summaries)
            {
                Debug.Log($"[MUUKIA CaptureQA] {s.SceneName}: {s.Verdict} ({s.Flags}) | tris={s.TriangleCount:N0}, renderers={s.RendererCount}, lum={s.AvgLuminance:F3}, contrast={s.AvgContrast:F3}, flat={s.AvgFlatRatio * 100f:F1}%");
            }
            return true;
        }

        private static void CaptureScene(
            string sceneName, string scenePath, ShotSpec[] shots, string outRoot,
            List<ShotMetrics> metricsOut, Dictionary<string, (int tris, int renderers, int shadowLights)> perfStats)
        {
            if (!File.Exists(scenePath))
            {
                Debug.LogWarning($"[MUUKIA Capture] Escena ausente: {scenePath}");
                return;
            }

            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            Physics.SyncTransforms();
            perfStats[sceneName] = MeasureScenePerf();

            string sceneDir = $"{outRoot}/{sceneName}";
            BuildReflect.EnsureDir(sceneDir);

            // Deshabilitar cámaras existentes para usar la cámara controlada de captura con post-proceso URP
            Camera[] sceneCams = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include);
            for (int i = 0; i < sceneCams.Length; i++) sceneCams[i].enabled = false;

            var capGo = new GameObject("__CaptureTool_Cam", typeof(Camera));
            Camera cam = capGo.GetComponent<Camera>();
            cam.nearClipPlane = 0.08f;
            cam.farClipPlane = 600f;
            var urp = capGo.AddComponent<UniversalAdditionalCameraData>();
            urp.renderPostProcessing = true;

            var rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
            var tex = new Texture2D(Width, Height, TextureFormat.RGB24, false);

            try
            {
                cam.targetTexture = rt;
                RenderTexture prevActive = RenderTexture.active;
                for (int i = 0; i < shots.Length; i++)
                {
                    ShotSpec shot = shots[i];
                    cam.fieldOfView = shot.Fov;
                    cam.transform.position = shot.Pos;
                    cam.transform.LookAt(shot.LookAt);
                    cam.Render();

                    RenderTexture.active = rt;
                    tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                    tex.Apply(false, false);

                    string filePath = $"{sceneDir}/{i + 1:00}_{shot.Name}.png";
                    File.WriteAllBytes(filePath, tex.EncodeToPNG());
                    metricsOut.Add(ScreenshotQA.AnalyzeTexture(sceneName, shot.Name, filePath, tex));
                }
                RenderTexture.active = prevActive;
            }
            finally
            {
                cam.targetTexture = null;
                UnityEngine.Object.DestroyImmediate(capGo);
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
                UnityEngine.Object.DestroyImmediate(tex);
            }
        }

        private static (int tris, int renderers, int shadowLights) MeasureScenePerf()
        {
            int tris = 0;
            int renderers = 0;
            MeshRenderer[] mrs = UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude);
            for (int i = 0; i < mrs.Length; i++)
            {
                if (!mrs[i].enabled) continue;
                renderers++;
                MeshFilter mf = mrs[i].GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null) tris += mf.sharedMesh.triangles.Length / 3;
            }
            SkinnedMeshRenderer[] smrs = UnityEngine.Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsInactive.Exclude);
            for (int i = 0; i < smrs.Length; i++)
            {
                if (!smrs[i].enabled) continue;
                renderers++;
                if (smrs[i].sharedMesh != null) tris += smrs[i].sharedMesh.triangles.Length / 3;
            }
            Light[] lights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude);
            int shadows = 0;
            for (int i = 0; i < lights.Length; i++)
                if (lights[i].enabled && lights[i].shadows != LightShadows.None) shadows++;
            return (tris, renderers, shadows);
        }

        private static ShotSpec[] GetMainMenuShots() => new[]
        {
            new ShotSpec("Hero_Cinematic", new Vector3(1.15f, 1.38f, 0.75f), new Vector3(2.75f, 1.05f, 2.75f), 44f),
            new ShotSpec("Corner_Door", new Vector3(0.55f, AdultEyeY, 0.70f), new Vector3(3.10f, 1.35f, 3.85f)),
            new ShotSpec("Window_Shaft", new Vector3(4.20f, AdultEyeY, 1.10f), new Vector3(2.80f, 1.10f, 3.60f)),
            new ShotSpec("Table_Close", new Vector3(1.80f, AdultEyeY, 1.60f), new Vector3(2.90f, 0.85f, 2.75f)),
            new ShotSpec("Exterior_Window", new Vector3(3.10f, AdultEyeY, 2.70f), new Vector3(3.10f, 1.50f, 6.00f)),
            new ShotSpec("South_Corner", new Vector3(4.30f, AdultEyeY, 3.30f), new Vector3(0.80f, 1.10f, 1.20f))
        };

        private static ShotSpec[] GetPR01Shots() => new[]
        {
            new ShotSpec("Bedroom_Spawn", new Vector3(1.80f, 1.71f, 6.00f), new Vector3(2.80f, 1.25f, 7.10f)),
            new ShotSpec("Hallway_View", new Vector3(2.20f, 1.71f, 4.00f), new Vector3(5.60f, 1.35f, 2.50f)),
            new ShotSpec("Kitchen_Mother", new Vector3(4.20f, 1.71f, 3.10f), new Vector3(5.70f, 1.35f, 2.20f)),
            new ShotSpec("Living_Sofi", new Vector3(3.50f, 1.71f, 2.60f), new Vector3(1.40f, 1.15f, 1.80f)),
            new ShotSpec("Porch_Exterior", new Vector3(3.75f, 1.71f, -0.60f), new Vector3(3.75f, 1.15f, -8.50f)),
            new ShotSpec("Bus_Stop", new Vector3(1.10f, 1.65f, -6.20f), new Vector3(5.20f, 1.40f, -9.80f))
        };

        private static ShotSpec[] GetPR03Shots() => new[]
        {
            new ShotSpec("Bus_Interior_A", new Vector3(2.13f, 2.20f, 297.52f), new Vector3(0.40f, 1.10f, 302.50f)),
            new ShotSpec("Bus_Exit_Ramp", new Vector3(-0.85f, 1.65f, 305.40f), new Vector3(2.00f, 1.20f, 301.00f)),
            new ShotSpec("Pedestal_Dent", new Vector3(-1.10f, 1.65f, 306.80f), new Vector3(7.20f, 1.10f, 300.00f)),
            new ShotSpec("GasStation_View", new Vector3(-0.50f, 1.65f, 307.50f), new Vector3(14.00f, 2.20f, 315.00f)),
            new ShotSpec("PuntoC_Dancer", new Vector3(0.80f, 1.65f, 314.00f), new Vector3(6.80f, 1.90f, 354.00f)),
            new ShotSpec("Highway_Back", new Vector3(1.50f, 1.65f, 316.00f), new Vector3(1.20f, 1.20f, 300.00f))
        };

        private static ShotSpec[] GetMontageShots() => new[]
        {
            new ShotSpec("Beat1_Overview", new Vector3(0f, 1.80f, -8.50f), new Vector3(0f, 1.20f, 4.00f)),
            new ShotSpec("Beat1_Bench", new Vector3(0.50f, AdultEyeY, -5.80f), new Vector3(2.20f, 0.90f, -3.50f)),
            new ShotSpec("Beat2_Posters", new Vector3(0f, AdultEyeY, 17.20f), new Vector3(0.20f, 1.45f, 22.50f)),
            new ShotSpec("Beat3_SofiRoom", new Vector3(0f, AdultEyeY, 41.00f), new Vector3(0f, 1.10f, 46.80f)),
            new ShotSpec("Beat3_CloseRoom", new Vector3(1.20f, AdultEyeY, 44.20f), new Vector3(-0.60f, 0.90f, 47.00f)),
            new ShotSpec("Beat3_Mother", new Vector3(-1.20f, AdultEyeY, 44.40f), new Vector3(0.20f, 1.20f, 46.40f))
        };

        private static ShotSpec[] GetHomeShots() => new[]
        {
            new ShotSpec("Bedroom_Gustavo", new Vector3(1.80f, AdultEyeY, 6.80f), new Vector3(2.60f, 0.95f, 8.05f)),
            new ShotSpec("Bathroom", new Vector3(4.90f, AdultEyeY, 5.90f), new Vector3(4.90f, 0.90f, 8.20f)),
            new ShotSpec("Bedroom_Mama", new Vector3(7.60f, AdultEyeY, 5.90f), new Vector3(7.50f, 0.95f, 7.80f)),
            new ShotSpec("Hallway_WestToEast", new Vector3(1.50f, AdultEyeY, 4.80f), new Vector3(10.80f, 1.35f, 4.80f)),
            new ShotSpec("LivingRoom", new Vector3(3.80f, AdultEyeY, 3.60f), new Vector3(1.30f, 0.95f, 1.50f)),
            new ShotSpec("Dining_Mother", new Vector3(4.60f, AdultEyeY, 3.60f), new Vector3(6.00f, 1.05f, 1.75f)),
            new ShotSpec("Kitchen", new Vector3(7.80f, AdultEyeY, 3.40f), new Vector3(9.60f, 1.15f, 0.80f)),
            new ShotSpec("Patio_Sedan", new Vector3(11.60f, AdultEyeY, 4.60f), new Vector3(15.50f, 1.15f, 3.00f)),
            new ShotSpec("Exterior_Front", new Vector3(6.00f, AdultEyeY, -5.50f), new Vector3(5.50f, 1.50f, 0.00f)),
            new ShotSpec("Exterior_Horizon", new Vector3(14.50f, AdultEyeY, 7.20f), new Vector3(22.00f, 1.40f, 12.00f))
        };

        private static ShotSpec[] GetClinicShots() => new[]
        {
            new ShotSpec("Spawn_Sedan", new Vector3(-0.30f, AdultEyeY, 1.80f), new Vector3(4.50f, 1.50f, 7.80f)),
            new ShotSpec("Sidewalk_Approach", new Vector3(1.80f, AdultEyeY, 4.20f), new Vector3(5.00f, 1.45f, 8.20f)),
            new ShotSpec("Clinic_Facade", new Vector3(5.00f, AdultEyeY, 2.20f), new Vector3(5.00f, 1.80f, 8.20f)),
            new ShotSpec("Lobby_Interior", new Vector3(5.00f, AdultEyeY, 8.60f), new Vector3(6.50f, 1.20f, 11.40f)),
            new ShotSpec("Lobby_Corner", new Vector3(1.20f, AdultEyeY, 9.20f), new Vector3(7.40f, 1.10f, 11.40f)),
            new ShotSpec("Parking_Back", new Vector3(8.50f, AdultEyeY, 4.50f), new Vector3(-2.60f, 1.00f, 1.80f))
        };

        private static ShotSpec[] GetRoadShots() => new[]
        {
            new ShotSpec("Road_Spawn", new Vector3(0f, AdultEyeY, -28f), new Vector3(0f, 1.40f, 20f)),
            new ShotSpec("Road_MidRoute", new Vector3(-1.8f, AdultEyeY, -4f), new Vector3(1.5f, 1.40f, 45f)),
            new ShotSpec("Road_ShoulderW", new Vector3(-7.5f, AdultEyeY, 12f), new Vector3(0f, 1.30f, 40f)),
            new ShotSpec("Road_SignView", new Vector3(0f, AdultEyeY, 35f), new Vector3(3.0f, 1.60f, 58f)),
            new ShotSpec("Road_Exit", new Vector3(0f, AdultEyeY, 50f), new Vector3(0f, 1.20f, 64f)),
            new ShotSpec("Road_LookBack", new Vector3(2.2f, AdultEyeY, 25f), new Vector3(-2.0f, 1.40f, -15f))
        };

        private static ShotSpec[] GetObregonShots() => new[]
        {
            new ShotSpec("Street_Arrival", new Vector3(-13f, AdultEyeY, -14f), new Vector3(-2f, 1.30f, 2f)),
            new ShotSpec("Police_Perimeter", new Vector3(-4f, AdultEyeY, 11f), new Vector3(1f, 0.90f, 2f)),
            new ShotSpec("Crime_Site_Core", new Vector3(-3f, AdultEyeY, -3f), new Vector3(3f, 0.90f, 2f)),
            new ShotSpec("Neighbor_Spot", new Vector3(-7.5f, AdultEyeY, 0.5f), new Vector3(-3.5f, 1.35f, 1.2f)),
            new ShotSpec("Castillo_Placeholder", new Vector3(2f, AdultEyeY, -4f), new Vector3(13f, 2.80f, 5f)),
            new ShotSpec("Street_Exit", new Vector3(11f, AdultEyeY, 11f), new Vector3(19f, 1.20f, 17f))
        };

        private static ShotSpec[] GetCrashShots() => new[]
        {
            new ShotSpec("Crash_Spawn", new Vector3(-12f, AdultEyeY, -13f), new Vector3(2f, 2.20f, 8f)),
            new ShotSpec("Crash_RoadCenter", new Vector3(-1f, AdultEyeY, -2f), new Vector3(5f, 3.00f, 9f)),
            new ShotSpec("Statue_Close", new Vector3(0.5f, AdultEyeY, 4.5f), new Vector3(5f, 3.50f, 9f)),
            new ShotSpec("GasStation", new Vector3(-4f, AdultEyeY, 5f), new Vector3(-17f, 1.80f, 6f)),
            new ShotSpec("Crash_ExitView", new Vector3(4f, AdultEyeY, 14f), new Vector3(11f, 1.20f, 22f)),
            new ShotSpec("Crash_LookBack", new Vector3(7f, AdultEyeY, 18f), new Vector3(-4f, 1.60f, 2f))
        };

        private static ShotSpec[] GetPursuitShots() => new[]
        {
            new ShotSpec("Pursuit_Start", new Vector3(0f, AdultEyeY, -17f), new Vector3(0f, 1.40f, 2f)),
            new ShotSpec("Pursuit_Mid1", new Vector3(-2.5f, AdultEyeY, 0f), new Vector3(0.5f, 1.50f, 22f)),
            new ShotSpec("Pursuit_Mid2", new Vector3(2.5f, AdultEyeY, 16f), new Vector3(0f, 1.40f, 36f)),
            new ShotSpec("Pursuit_EndGate", new Vector3(0f, AdultEyeY, 31f), new Vector3(0f, 1.30f, 42f)),
            new ShotSpec("Pursuit_WallW", new Vector3(-4.5f, AdultEyeY, 8f), new Vector3(-9.5f, 2.00f, 14f)),
            new ShotSpec("Pursuit_LookBack", new Vector3(0f, AdultEyeY, 26f), new Vector3(0f, 1.50f, -8f))
        };

        private static ShotSpec[] GetCryptsShots() => new[]
        {
            new ShotSpec("Crypts_Entry", new Vector3(0f, AdultEyeY, -15f), new Vector3(0f, 1.40f, 4f)),
            new ShotSpec("Crypts_Corridor1", new Vector3(-1.5f, AdultEyeY, -4f), new Vector3(0.5f, 1.40f, 16f)),
            new ShotSpec("Crypts_Niches", new Vector3(1.8f, AdultEyeY, 8f), new Vector3(-3.5f, 1.40f, 10f)),
            new ShotSpec("Crypts_Corridor2", new Vector3(0f, AdultEyeY, 18f), new Vector3(0f, 1.30f, 34f)),
            new ShotSpec("Crypts_Exit", new Vector3(-1.5f, AdultEyeY, 26f), new Vector3(0f, 1.20f, 35f)),
            new ShotSpec("Crypts_LookBack", new Vector3(0f, AdultEyeY, 24f), new Vector3(0f, 1.50f, -10f))
        };

        private static ShotSpec[] GetEndShots() => new[]
        {
            new ShotSpec("End_Spawn", new Vector3(0f, AdultEyeY, -6f), new Vector3(0f, 1.50f, 6f)),
            new ShotSpec("End_Threshold", new Vector3(0f, AdultEyeY, 0f), new Vector3(0f, 1.50f, 10f)),
            new ShotSpec("End_LeftWall", new Vector3(2.5f, AdultEyeY, -2f), new Vector3(-5.5f, 1.60f, 4f)),
            new ShotSpec("End_RightWall", new Vector3(-2.5f, AdultEyeY, -2f), new Vector3(5.5f, 1.60f, 4f)),
            new ShotSpec("End_Deep", new Vector3(0f, AdultEyeY, 6f), new Vector3(0f, 1.40f, 12f)),
            new ShotSpec("End_LookBack", new Vector3(0f, AdultEyeY, 6f), new Vector3(0f, 1.50f, -6f))
        };
    }
}
#endif
