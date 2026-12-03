#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Utilidades de migración canónica de escenas (preservando GUIDs con AssetDatabase.MoveAsset)
    /// y creación estándar de medidores métricos (REF_Cube_1m / REF_Mannequin_1p50m).
    /// </summary>
    public static class SceneMigrationUtil
    {
        public const string LegacyCH01CasaPath = "Assets/_Project/Scenes/Chapter1/CH01_Casa.unity";
        public const string CanonCH01HomeDir = "Assets/_Project/Scenes/Chapter1/CH01_01_Home";
        public const string CanonCH01HomePath = CanonCH01HomeDir + "/CH01_01_Home.unity";

        public static void EnsureCanonicalSceneLocations()
        {
            const string chapterDir = "Assets/_Project/Scenes/Chapter1";
            if (!AssetDatabase.IsValidFolder(CanonCH01HomeDir))
            {
                if (!AssetDatabase.IsValidFolder(chapterDir))
                {
                    Debug.LogError($"[MUUKIA Migration] No existe la carpeta padre {chapterDir}.");
                    return;
                }
                AssetDatabase.CreateFolder(chapterDir, "CH01_01_Home");
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            }
            if (File.Exists(LegacyCH01CasaPath) && !File.Exists(CanonCH01HomePath))
            {
                string err = AssetDatabase.MoveAsset(LegacyCH01CasaPath, CanonCH01HomePath);
                if (!string.IsNullOrEmpty(err))
                {
                    Debug.LogError($"[MUUKIA Migration] No se pudo mover {LegacyCH01CasaPath} -> {CanonCH01HomePath}: {err}");
                }
                else
                {
                    Debug.Log($"[MUUKIA Migration] Escena migrada conservando GUID: {LegacyCH01CasaPath} -> {CanonCH01HomePath}");
                }
            }
        }

        public static void CreateMetricReferenceGauges(Transform parent, Vector3 position, Material refMaterial)
        {
            if (GameObject.Find("REF_Cube_1m") != null && GameObject.Find("REF_Mannequin_1p50m") != null)
            {
                return;
            }

            var root = new GameObject("[ScaleRef] Gauges");
            if (parent != null) root.transform.SetParent(parent, false);
            root.transform.position = position;

            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "REF_Cube_1m";
            cube.transform.SetParent(root.transform, false);
            cube.transform.localPosition = new Vector3(0f, 0.5f, 0f);
            cube.transform.localScale = Vector3.one;
            Collider cubeCol = cube.GetComponent<Collider>();
            if (cubeCol != null) Object.DestroyImmediate(cubeCol);
            Renderer cubeRend = cube.GetComponent<Renderer>();
            if (cubeRend != null && refMaterial != null) cubeRend.sharedMaterial = refMaterial;

            var man = new GameObject("REF_Mannequin_1p50m");
            man.transform.SetParent(root.transform, false);
            man.transform.localPosition = new Vector3(1.5f, 0f, 0f);

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Visual_MannequinBody";
            body.transform.SetParent(man.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.75f, 0f);
            body.transform.localScale = new Vector3(0.45f, 0.75f, 0.45f);
            Collider bodyCol = body.GetComponent<Collider>();
            if (bodyCol != null) Object.DestroyImmediate(bodyCol);
            Renderer bodyRend = body.GetComponent<Renderer>();
            if (bodyRend != null && refMaterial != null) bodyRend.sharedMaterial = refMaterial;
        }
    }
}
#endif
