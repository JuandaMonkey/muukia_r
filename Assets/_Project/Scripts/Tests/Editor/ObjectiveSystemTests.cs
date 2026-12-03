using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using MUUKIA;

namespace MUUKIA.Tests.EditMode
{
    /// <summary>
    /// Pruebas unitarias en EditMode para verificar activación, finalización y cadena
    /// automática de dependencias de ObjectiveDefinitionSO en ObjectiveSystem.
    /// </summary>
    public sealed class ObjectiveSystemTests
    {
        [Test]
        public void ObjectiveSystem_ActivatesCompletesAndChainsNextObjective()
        {
            var go = new GameObject("TestObjectiveSystem");
            var sys = go.AddComponent<ObjectiveSystem>();

            var objNext = ScriptableObject.CreateInstance<ObjectiveDefinitionSO>();
            SetField(objNext, "objectiveId", "ch01_s1_talk_mother");
            SetField(objNext, "titleKey", "obj.mother.title");

            var objFirst = ScriptableObject.CreateInstance<ObjectiveDefinitionSO>();
            SetField(objFirst, "objectiveId", "ch01_s1_pack_gear");
            SetField(objFirst, "titleKey", "obj.pack.title");
            SetObjField(objFirst, "nextObjective", objNext);

            sys.ActivateObjective(objFirst, setAsPrimary: true);
            Assert.IsTrue(sys.IsObjectiveActive("ch01_s1_pack_gear"));
            Assert.IsTrue(sys.TryGetPrimaryObjective(out var primary));
            Assert.AreEqual("ch01_s1_pack_gear", primary.ObjectiveId);

            sys.CompleteObjective(objFirst, autoActivateNext: true);
            Assert.IsTrue(sys.IsObjectiveCompleted("ch01_s1_pack_gear"));
            Assert.IsFalse(sys.IsObjectiveActive("ch01_s1_pack_gear"));
            Assert.IsTrue(sys.IsObjectiveActive("ch01_s1_talk_mother"));

            Object.DestroyImmediate(objFirst);
            Object.DestroyImmediate(objNext);
            Object.DestroyImmediate(go);
        }

        private static void SetField(Object target, string name, string value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(name).stringValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetObjField(Object target, string name, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(name).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
