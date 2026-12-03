#if UNITY_EDITOR
using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Utilidades compartidas de reflexión y Editor para el pipeline MUUKIA/Build
    /// manteniendo desacoplado MUUKIA.Art.Editor respecto a Assembly-CSharp.
    /// </summary>
    public static class BuildReflect
    {
        public static void EnsureDir(string dirPath)
        {
            if (!string.IsNullOrEmpty(dirPath) && !Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }
        }

        public static Type FindType(string fullTypeName)
        {
            Type t = Type.GetType($"{fullTypeName}, MUUKIA.Game.Runtime")
                  ?? Type.GetType($"{fullTypeName}, MUUKIA.Art.Runtime");
            return t;
        }

        public static Component AddComp(GameObject go, string fullTypeName)
        {
            if (go == null) return null;
            Type t = FindType(fullTypeName);
            if (t == null)
            {
                Debug.LogError($"[MUUKIA Build] No se encontró el tipo '{fullTypeName}'.");
                return null;
            }
            Component existing = go.GetComponent(t);
            return existing != null ? existing : go.AddComponent(t);
        }

        public static Component FindAnyInScene(string fullTypeName)
        {
            Type t = FindType(fullTypeName);
            if (t == null) return null;
            return UnityEngine.Object.FindAnyObjectByType(t, FindObjectsInactive.Include) as Component;
        }

        public static int CountInScene(string fullTypeName)
        {
            Type t = FindType(fullTypeName);
            if (t == null) return 0;
            UnityEngine.Object[] items = UnityEngine.Object.FindObjectsByType(t, FindObjectsInactive.Include);
            return items != null ? items.Length : 0;
        }

        public static ScriptableObject LoadOrCreateSO(string assetPath, string fullTypeName)
        {
            EnsureDir(Path.GetDirectoryName(assetPath));
            ScriptableObject existing = AssetDatabase.LoadAssetAtPath<ScriptableObject>(assetPath);
            if (existing != null) return existing;

            if (File.Exists(assetPath))
            {
                AssetDatabase.DeleteAsset(assetPath);
            }

            Type t = FindType(fullTypeName);
            if (t == null)
            {
                Debug.LogError($"[MUUKIA Build] No se encontró ScriptableObject '{fullTypeName}'.");
                return null;
            }

            ScriptableObject inst = ScriptableObject.CreateInstance(t);
            AssetDatabase.CreateAsset(inst, assetPath);
            return inst;
        }

        public static void SetObj(UnityEngine.Object target, string propName, UnityEngine.Object val)
        {
            if (target == null) return;
            SerializedObject so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(propName);
            if (p != null) { p.objectReferenceValue = val; so.ApplyModifiedPropertiesWithoutUndo(); }
        }

        public static void SetStr(UnityEngine.Object target, string propName, string val)
        {
            if (target == null) return;
            SerializedObject so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(propName);
            if (p != null) { p.stringValue = val; so.ApplyModifiedPropertiesWithoutUndo(); }
        }

        public static void SetBool(UnityEngine.Object target, string propName, bool val)
        {
            if (target == null) return;
            SerializedObject so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(propName);
            if (p != null) { p.boolValue = val; so.ApplyModifiedPropertiesWithoutUndo(); }
        }

        public static void SetFloat(UnityEngine.Object target, string propName, float val)
        {
            if (target == null) return;
            SerializedObject so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(propName);
            if (p != null) { p.floatValue = val; so.ApplyModifiedPropertiesWithoutUndo(); }
        }

        public static void SetInt(UnityEngine.Object target, string propName, int val)
        {
            if (target == null) return;
            SerializedObject so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(propName);
            if (p != null) { p.intValue = val; so.ApplyModifiedPropertiesWithoutUndo(); }
        }

        public static void SetEnum(UnityEngine.Object target, string propName, int index)
        {
            if (target == null) return;
            SerializedObject so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(propName);
            if (p != null) { p.enumValueIndex = index; so.ApplyModifiedPropertiesWithoutUndo(); }
        }

        public static UnityEngine.Object GetObj(UnityEngine.Object target, string propName)
        {
            if (target == null) return null;
            SerializedObject so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(propName);
            return p != null ? p.objectReferenceValue : null;
        }

        public static GameObject SavePrefab(GameObject root, string prefabPath)
        {
            EnsureDir(Path.GetDirectoryName(prefabPath));
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            return saved;
        }

        public static void AssignSceneAudioMixerGroups()
        {
            AudioMixer mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>("Assets/_Project/Resources/MUUKIA_AudioMixer.mixer");
            if (mixer == null) return;

            AudioSource[] sources = UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include);
            for (int i = 0; i < sources.Length; i++)
            {
                AudioSource src = sources[i];
                if (src == null || src.outputAudioMixerGroup != null) continue;

                AudioChannel ch = src.GetComponent<AudioChannel>();
                string groupName = ch != null ? ch.Channel.ToString() : "SFX";
                AudioMixerGroup[] groups = mixer.FindMatchingGroups(groupName);
                if (groups == null || groups.Length == 0) groups = mixer.FindMatchingGroups("SFX");
                if (groups == null || groups.Length == 0) groups = mixer.FindMatchingGroups("Master");
                if (groups != null && groups.Length > 0)
                {
                    src.outputAudioMixerGroup = groups[0];
                    EditorUtility.SetDirty(src);
                    if (PrefabUtility.IsPartOfPrefabInstance(src))
                    {
                        PrefabUtility.RecordPrefabInstancePropertyModifications(src);
                    }
                }
            }
        }
    }
}
#endif
