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
            CharacterVisualSpec spec = InferSpecFromNpcName(npcRoot.name, heightMeters, seated, addCap, hasSkirt, isMother);
            string speakerKey = isMother ? "speaker.mother" : (npcRoot.name.Contains("Sofi") ? "speaker.sofi" : string.Empty);
            string fallbackSpeaker = isMother ? "MAMÁ" : (npcRoot.name.Contains("Sofi") ? "SOFÍ" : string.Empty);
            DressPrologueCharacter(npcRoot, spec, speakerKey, fallbackSpeaker);
        }

        public static void DressPrologueCharacter(
            GameObject npcRoot, CharacterVisualSpec spec,
            string speakerKey = "", string fallbackSpeaker = "")
        {
            if (npcRoot == null) return;
            HideRendererKeepCollider(npcRoot.transform.Find("Body")?.gameObject, null);
            HideRendererKeepCollider(npcRoot.transform.Find("Head")?.gameObject, null);

            Transform oldVis = npcRoot.transform.Find("Visual_Character");
            if (oldVis != null) Object.DestroyImmediate(oldVis.gameObject);

            CharacterRigHierarchy rig = CharacterStyleKit.BuildRiggedHierarchy(npcRoot.transform, "Visual_Character", spec);
            CharacterStyleKit.AttachControllerAndAnchor(npcRoot, rig, spec, speakerKey, fallbackSpeaker, allowHeadLook: true);
        }

        private static CharacterVisualSpec InferSpecFromNpcName(
            string objName, float height, bool seated, bool addCap, bool hasSkirt, bool isMother)
        {
            string key = "GustavoChild";
            if (isMother || objName.Contains("Mama")) key = "MotherPrologue";
            else if (objName.Contains("Sofi")) key = "Sofi";
            else if (objName.Contains("Kike")) key = "Kike";
            else if (objName.Contains("Carlitos")) key = "Carlitos";
            else if (objName.Contains("Alexito")) key = "Alexito";
            else if (objName.Contains("Juanda")) key = "Juanda";
            else if (objName.Contains("Driver")) key = "BusDriver";

            CharacterVisualSpec spec = CharacterStyleKit.GetPreset(key);
            spec.HeightMeters = height;
            if (addCap) spec.HairStyle = CharacterHairStyle.Cap;
            if (hasSkirt) spec.GarmentLayer = CharacterGarmentLayer.SkirtHem;
            if (seated)
            {
                spec.DefaultPose = CharacterPoseId.SeatedBus;
                spec.SeatHeight = 0.44f;
            }
            return spec;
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
