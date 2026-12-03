#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Utilidades compartidas de Sub-fase 5C para vestir geométrica y materialmente
    /// las escenas del Prólogo con mallas "Visual_*" sin colliders, respetando rutas y auditorías.
    /// </summary>
    public static class PrologueArtPassUtil
    {
        public static bool LoadStyleAndMaterials(out MUUKIA_StyleProfile style, out PrologueMaterialLibrarySO mats)
        {
            style = AssetDatabase.LoadAssetAtPath<MUUKIA_StyleProfile>(PrologueArtStyleBuilder.StyleProfilePath);
            mats = AssetDatabase.LoadAssetAtPath<PrologueMaterialLibrarySO>(PrologueMaterialLibraryBuilder.LibAssetPath);
            if (mats == null)
            {
                mats = PrologueMaterialLibraryBuilder.BuildAll();
            }
            return mats != null;
        }

        public static Mesh LoadMesh(string path) => AssetDatabase.LoadAssetAtPath<Mesh>(path);
        public static Material LoadMat(string path, Material fallback = null)
        {
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            return m != null ? m : fallback;
        }
        public static GameObject LoadPrefab(string path) => AssetDatabase.LoadAssetAtPath<GameObject>(path);

        public static void ApplyMat(GameObject go, Material mat)
        {
            if (go == null || mat == null) return;
            if (go.GetComponent<TextMesh>() != null) return;
            Renderer r = go.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial = mat;
        }

        public static void ApplyMat(Transform root, string childPath, Material mat)
        {
            if (root == null || mat == null) return;
            Transform t = root.Find(childPath);
            if (t != null) ApplyMat(t.gameObject, mat);
        }

        public static void ApplyMatByPrefix(Transform root, string namePrefix, Material mat, bool recursive = true)
        {
            if (root == null || mat == null) return;
            foreach (Transform child in root)
            {
                if (child.name.StartsWith(namePrefix)) ApplyMat(child.gameObject, mat);
                if (recursive) ApplyMatByPrefix(child, namePrefix, mat, true);
            }
        }

        public static void HideRendererKeepCollider(GameObject go, Material fallbackMat = null)
        {
            if (go == null) return;
            Renderer r = go.GetComponent<Renderer>();
            if (r == null) return;
            if (fallbackMat != null && r.sharedMaterial == null) r.sharedMaterial = fallbackMat;
            r.enabled = false;
        }

        public static void HideDebugBlockoutVisuals(Transform sceneRoot)
        {
            if (sceneRoot == null) return;
            foreach (TextMesh tm in sceneRoot.GetComponentsInChildren<TextMesh>(true))
            {
                MeshRenderer mr = tm.GetComponent<MeshRenderer>();
                if (mr != null) mr.enabled = false;
            }

            string[] debugVisualNames =
            {
                "Trigger_BoardBus_ExitPR01",
                "Marker_CrashZone_Z297",
                "Trigger_PuntoC_Faint",
                "REF_Cube_1m"
            };
            for (int i = 0; i < debugVisualNames.Length; i++)
            {
                GameObject obj = GameObject.Find(debugVisualNames[i]);
                if (obj != null) HideRendererKeepCollider(obj);
            }

            GameObject man = GameObject.Find("REF_Mannequin_1p50m");
            if (man != null)
            {
                foreach (Renderer r in man.GetComponentsInChildren<Renderer>(true))
                {
                    if (r.GetComponent<TextMesh>() == null) r.enabled = false;
                }
            }
        }

        public static GameObject AddVisualPrim(
            Transform parent, string name, PrimitiveType type,
            Vector3 pos, Vector3 euler, Vector3 scale, Material mat, bool isStatic, bool castShadows = true)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            Collider col = go.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
            go.name = EnsureVisualPrefix(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = euler;
            go.transform.localScale = scale;
            SetStaticRecursive(go, isStatic);
            ConfigureRenderer(go.GetComponent<Renderer>(), mat, castShadows);
            return go;
        }

        public static GameObject AddVisualMesh(
            Transform parent, string name, Mesh mesh,
            Vector3 pos, Vector3 euler, Vector3 scale, Material mat, bool isStatic, bool castShadows = true)
        {
            if (mesh == null)
                return AddVisualPrim(parent, name, PrimitiveType.Cube, pos, euler, scale, mat, isStatic, castShadows);

            var go = new GameObject(EnsureVisualPrefix(name));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = euler;
            go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            SetStaticRecursive(go, isStatic);
            ConfigureRenderer(mr, mat, castShadows);
            return go;
        }

        public static GameObject SpawnVisualPrefab(
            GameObject prefab, Transform parent, string name,
            Vector3 pos, Vector3 euler, Vector3 scale, bool isStatic, bool castShadows = true)
        {
            if (prefab == null) return null;
            GameObject inst = Object.Instantiate(prefab);
            inst.name = EnsureVisualPrefix(name);
            inst.transform.SetParent(parent, false);
            inst.transform.localPosition = pos;
            inst.transform.localEulerAngles = euler;
            inst.transform.localScale = scale;

            foreach (MonoBehaviour mb in inst.GetComponentsInChildren<MonoBehaviour>(true))
                if (mb != null) Object.DestroyImmediate(mb);
            foreach (AudioSource src in inst.GetComponentsInChildren<AudioSource>(true))
                Object.DestroyImmediate(src);
            foreach (Collider c in inst.GetComponentsInChildren<Collider>(true))
                Object.DestroyImmediate(c);

            if (!castShadows)
            {
                foreach (Renderer r in inst.GetComponentsInChildren<Renderer>(true))
                    r.shadowCastingMode = ShadowCastingMode.Off;
            }
            SetStaticRecursive(inst, isStatic);
            return inst;
        }

        public static void SetStaticRecursive(GameObject root, bool isStatic)
        {
            if (root == null) return;
            root.isStatic = isStatic;
            foreach (Transform child in root.transform)
                SetStaticRecursive(child.gameObject, isStatic);
        }

        public static void BuildNopalVisual(Transform parent, string name, Vector3 pos, float yaw, float scale, Material foliageMat, bool isStatic = true)
        {
            var root = new GameObject(EnsureVisualPrefix(name)).transform;
            root.SetParent(parent, false);
            root.localPosition = pos;
            root.localEulerAngles = new Vector3(0f, yaw, 0f);
            root.localScale = Vector3.one * scale;

            AddVisualPrim(root, "Visual_PadBase", PrimitiveType.Sphere, new Vector3(0f, 0.24f, 0f), new Vector3(0f, 0f, 6f), new Vector3(0.30f, 0.44f, 0.11f), foliageMat, isStatic);
            AddVisualPrim(root, "Visual_PadL", PrimitiveType.Sphere, new Vector3(-0.18f, 0.52f, 0.04f), new Vector3(8f, 20f, 22f), new Vector3(0.24f, 0.36f, 0.09f), foliageMat, isStatic);
            AddVisualPrim(root, "Visual_PadR", PrimitiveType.Sphere, new Vector3(0.19f, 0.48f, -0.04f), new Vector3(-6f, -15f, -24f), new Vector3(0.25f, 0.36f, 0.09f), foliageMat, isStatic);
            AddVisualPrim(root, "Visual_PadTop", PrimitiveType.Sphere, new Vector3(-0.08f, 0.80f, 0.06f), new Vector3(10f, 12f, -10f), new Vector3(0.20f, 0.30f, 0.08f), foliageMat, isStatic);
        }

        public static void BuildOcotilloVisual(Transform parent, string name, Vector3 pos, float yaw, float scale, Material barkMat, bool isStatic = true)
        {
            var root = new GameObject(EnsureVisualPrefix(name)).transform;
            root.SetParent(parent, false);
            root.localPosition = pos;
            root.localEulerAngles = new Vector3(0f, yaw, 0f);
            root.localScale = Vector3.one * scale;

            for (int i = 0; i < 7; i++)
            {
                float a = i * (360f / 7f);
                float rad = a * Mathf.Deg2Rad;
                float lean = 16f + (i % 3) * 6f;
                Vector3 p = new Vector3(Mathf.Sin(rad) * 0.26f, 0.85f + (i % 2) * 0.12f, Mathf.Cos(rad) * 0.26f);
                Vector3 rot = new Vector3(Mathf.Cos(rad) * lean, a, -Mathf.Sin(rad) * lean);
                AddVisualPrim(root, "Visual_Cane_" + i, PrimitiveType.Cylinder, p, rot, new Vector3(0.035f, 0.95f, 0.035f), barkMat, isStatic);
            }
        }

        public static void DressPrologueNpc(
            GameObject npcRoot, float heightMeters,
            Material topMat, Material bottomMat, Material skinMat, Material hairMat,
            bool seated, bool addCap = false, bool hasSkirt = false, bool isMother = false)
        {
            if (npcRoot == null) return;
            HideRendererKeepCollider(npcRoot.transform.Find("Body")?.gameObject, topMat);
            HideRendererKeepCollider(npcRoot.transform.Find("Head")?.gameObject, skinMat);

            Transform oldVis = npcRoot.transform.Find("Visual_Character");
            if (oldVis != null) Object.DestroyImmediate(oldVis.gameObject);

            var vis = new GameObject("Visual_Character").transform;
            vis.SetParent(npcRoot.transform, false);
            vis.gameObject.isStatic = false;

            float h = Mathf.Max(0.8f, heightMeters);
            float w = h / 1.60f;
            // Sentado sobre cojín 0.44 m: la pelvis apoya en 0.42 m y el tronco+cabeza conservan proporción real (0.53*h).
            float yOff = seated ? (0.42f - 0.47f * h) : 0f;

            if (!seated)
            {
                AddVisualPrim(vis, "Visual_ShoeL", PrimitiveType.Cube, new Vector3(-0.065f * h, 0.025f * h, 0.02f * h), Vector3.zero, new Vector3(0.065f * h, 0.05f * h, 0.135f * h), hairMat, false);
                AddVisualPrim(vis, "Visual_ShoeR", PrimitiveType.Cube, new Vector3(0.065f * h, 0.025f * h, 0.02f * h), Vector3.zero, new Vector3(0.065f * h, 0.05f * h, 0.135f * h), hairMat, false);
                AddVisualPrim(vis, "Visual_LegL", PrimitiveType.Cylinder, new Vector3(-0.065f * h, 0.26f * h, 0f), Vector3.zero, new Vector3(0.072f * h, 0.22f * h, 0.072f * h), bottomMat, false);
                AddVisualPrim(vis, "Visual_LegR", PrimitiveType.Cylinder, new Vector3(0.065f * h, 0.26f * h, 0f), Vector3.zero, new Vector3(0.072f * h, 0.22f * h, 0.072f * h), bottomMat, false);
                if (hasSkirt)
                    AddVisualPrim(vis, "Visual_Skirt", PrimitiveType.Cylinder, new Vector3(0f, 0.51f * h, 0f), Vector3.zero, new Vector3(0.195f * h, 0.12f * h, 0.16f * h), bottomMat, false);
            }
            else
            {
                AddVisualPrim(vis, "Visual_Thighs", PrimitiveType.Cube, new Vector3(0f, 0.46f, 0.10f * w), Vector3.zero, new Vector3(0.18f * h, 0.08f, 0.18f * w), bottomMat, false);
                AddVisualPrim(vis, "Visual_LegL", PrimitiveType.Cylinder, new Vector3(-0.065f * h, 0.24f, 0.19f * w), Vector3.zero, new Vector3(0.065f * h, 0.22f, 0.065f * h), bottomMat, false);
                AddVisualPrim(vis, "Visual_LegR", PrimitiveType.Cylinder, new Vector3(0.065f * h, 0.24f, 0.19f * w), Vector3.zero, new Vector3(0.065f * h, 0.22f, 0.065f * h), bottomMat, false);
                AddVisualPrim(vis, "Visual_ShoeL", PrimitiveType.Cube, new Vector3(-0.065f * h, 0.025f, 0.21f * w), Vector3.zero, new Vector3(0.065f * h, 0.05f, 0.13f * w), hairMat, false);
                AddVisualPrim(vis, "Visual_ShoeR", PrimitiveType.Cube, new Vector3(0.065f * h, 0.025f, 0.21f * w), Vector3.zero, new Vector3(0.065f * h, 0.05f, 0.13f * w), hairMat, false);
            }

            AddVisualPrim(vis, "Visual_Torso", PrimitiveType.Cylinder, new Vector3(0f, yOff + 0.64f * h, 0f), Vector3.zero, new Vector3(0.185f * h, 0.17f * h, 0.135f * h), topMat, false);
            AddVisualPrim(vis, "Visual_ArmL", PrimitiveType.Cylinder, new Vector3(-0.125f * h, yOff + 0.635f * h, seated ? 0.06f * w : 0f), new Vector3(seated ? -35f : 0f, 0f, 7f), new Vector3(0.055f * h, 0.155f * h, 0.055f * h), topMat, false);
            AddVisualPrim(vis, "Visual_ArmR", PrimitiveType.Cylinder, new Vector3(0.125f * h, yOff + 0.635f * h, seated ? 0.06f * w : 0f), new Vector3(seated ? -35f : 0f, 0f, -7f), new Vector3(0.055f * h, 0.155f * h, 0.055f * h), topMat, false);
            AddVisualPrim(vis, "Visual_Neck", PrimitiveType.Cylinder, new Vector3(0f, yOff + 0.83f * h, 0f), Vector3.zero, new Vector3(0.06f * h, 0.03f * h, 0.06f * h), skinMat, false);
            AddVisualPrim(vis, "Visual_Head", PrimitiveType.Sphere, new Vector3(0f, yOff + 0.9175f * h, 0f), Vector3.zero, new Vector3(0.115f * h, 0.135f * h, 0.125f * h), skinMat, false);
            AddVisualPrim(vis, "Visual_Hair", PrimitiveType.Sphere, new Vector3(0f, yOff + 0.94f * h, -0.012f * h), Vector3.zero, new Vector3(0.124f * h, 0.12f * h, 0.132f * h), hairMat, false);
            if (isMother)
                AddVisualPrim(vis, "Visual_HairBun", PrimitiveType.Sphere, new Vector3(0f, yOff + 0.925f * h, -0.072f * h), Vector3.zero, new Vector3(0.055f * h, 0.055f * h, 0.055f * h), hairMat, false);

            if (addCap)
            {
                AddVisualPrim(vis, "Visual_CapCrown", PrimitiveType.Cylinder, new Vector3(0f, yOff + 0.985f * h, 0f), Vector3.zero, new Vector3(0.128f * h, 0.032f * h, 0.135f * h), bottomMat, false);
                AddVisualPrim(vis, "Visual_CapVisor", PrimitiveType.Cube, new Vector3(0f, yOff + 0.968f * h, 0.085f * h), new Vector3(8f, 0f, 0f), new Vector3(0.115f * h, 0.012f * h, 0.085f * h), bottomMat, false);
            }
        }

        private static void ConfigureRenderer(Renderer r, Material mat, bool castShadows)
        {
            if (r == null) return;
            if (mat != null) r.sharedMaterial = mat;
            r.shadowCastingMode = castShadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
        }

        private static string EnsureVisualPrefix(string raw) => raw.StartsWith("Visual_") ? raw : "Visual_" + raw;
    }
}
#endif
