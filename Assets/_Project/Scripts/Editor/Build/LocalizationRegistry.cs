#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using MUUKIA;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Registro centralizado en Editor para garantizar que ningún builder cree un SO sin su texto ES
    /// y que Assets/_Project/Resources/SO_LocalizationBootstrap.asset apunte siempre a SO_TextTable_Master.
    /// </summary>
    public static class LocalizationRegistry
    {
        public const string BootstrapResourcePath = "Assets/_Project/Resources/SO_LocalizationBootstrap.asset";

        public static void EnsureBootstrapAsset(TextTableSO masterTable)
        {
            if (masterTable == null) return;
            BuildReflect.EnsureDir("Assets/_Project/Resources");
            var boot = AssetDatabase.LoadAssetAtPath<LocalizationBootstrapSO>(BootstrapResourcePath);
            if (boot == null)
            {
                boot = ScriptableObject.CreateInstance<LocalizationBootstrapSO>();
                boot.name = "SO_LocalizationBootstrap";
                AssetDatabase.CreateAsset(boot, BootstrapResourcePath);
            }
            if (boot.masterTextTable != masterTable)
            {
                boot.masterTextTable = masterTable;
                EditorUtility.SetDirty(boot);
            }
            TextLookup.RegisterTable(masterTable);
        }

        public static void Register(TextTableSO table, string key, string esText, bool isProvisional = false)
        {
            if (table == null || string.IsNullOrEmpty(key)) return;
            EnsureBootstrapAsset(table);

            var so = new SerializedObject(table);
            SerializedProperty entriesProp = so.FindProperty("entries");
            int found = -1;
            for (int i = 0; i < entriesProp.arraySize; i++)
            {
                SerializedProperty el = entriesProp.GetArrayElementAtIndex(i);
                if (string.Equals(el.FindPropertyRelative("key").stringValue, key, StringComparison.OrdinalIgnoreCase))
                {
                    found = i;
                    break;
                }
            }

            SerializedProperty target = found >= 0
                ? entriesProp.GetArrayElementAtIndex(found)
                : InsertNew(entriesProp);

            target.FindPropertyRelative("key").stringValue = key;
            target.FindPropertyRelative("es").stringValue = esText ?? string.Empty;
            SerializedProperty prov = target.FindPropertyRelative("isProvisional");
            if (prov != null) prov.boolValue = isProvisional;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(table);
        }

        private static SerializedProperty InsertNew(SerializedProperty arrayProp)
        {
            int idx = arrayProp.arraySize;
            arrayProp.InsertArrayElementAtIndex(idx);
            return arrayProp.GetArrayElementAtIndex(idx);
        }
    }
}
#endif
