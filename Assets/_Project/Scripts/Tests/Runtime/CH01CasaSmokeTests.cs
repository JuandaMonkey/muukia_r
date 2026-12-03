using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using MUUKIA;

namespace MUUKIA.Tests.PlayMode
{
    /// <summary>
    /// Smoke test PlayMode para CH01_Casa:
    /// verifica que al cargar la escena existan Jugador (1.80 m), Mamá (Humanoid + LookAt),
    /// objetivo inicial activo, diálogos canon asignados, AudioSources conectados y 0 referencias rotas.
    /// </summary>
    public class CH01CasaSmokeTests
    {
        private static Type FindRuntimeType(string fullTypeName)
        {
            Type t = Type.GetType($"{fullTypeName}, MUUKIA.Game.Runtime")
                  ?? Type.GetType($"{fullTypeName}, MUUKIA.Art.Runtime");
            return t;
        }

        private static object GetFieldOrProp(object target, string memberName)
        {
            if (target == null) return null;
            Type t = target.GetType();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            FieldInfo fi = t.GetField(memberName, flags);
            if (fi != null) return fi.GetValue(target);
            PropertyInfo pi = t.GetProperty(memberName, flags);
            return pi != null ? pi.GetValue(target) : null;
        }

        private static void InvokeMethod(object target, string methodName, params object[] args)
        {
            if (target == null) return;
            MethodInfo mi = target.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.NotNull(mi, $"Falta método '{methodName}' en {target.GetType().Name}.");
            mi.Invoke(target, args);
        }

        [UnityTest]
        public IEnumerator CH01Casa_LoadsWithPlayerMotherObjectivesAndDialogues()
        {
            Assert.IsTrue(
                Application.CanStreamedLevelBeLoaded(SceneTransitionManager.SCENE_CH01_HOME),
                "CH01_01_Home no está en Build Settings. Ejecuta primero en Unity: MUUKIA -> Build -> Construir Juego.");

            AsyncOperation loadOp = SceneManager.LoadSceneAsync(SceneTransitionManager.SCENE_CH01_HOME, LoadSceneMode.Single);
            Assert.NotNull(loadOp);
            while (!loadOp.isDone) yield return null;

            // El objetivo se activa después del fade de entrada, no durante los primeros frames.
            yield return null;
            yield return new WaitForSecondsRealtime(1.5f);

            // 1. Verificar Jugador y escala física (1.80m / r=0.30m)
            Type playerMoveType = FindRuntimeType("PlayerMovement");
            Assert.NotNull(playerMoveType, "No se encontró PlayerMovement.");
            Component playerMove = UnityEngine.Object.FindAnyObjectByType(playerMoveType) as Component;
            Assert.NotNull(playerMove, "CH01_Casa debe instanciar Player_Gustavo con PlayerMovement.");

            CharacterController cc = playerMove.GetComponent<CharacterController>();
            Assert.NotNull(cc);
            Assert.AreEqual(1.80f, cc.height, 0.05f, "Altura del jugador debe seguir SCALE_SPEC (1.80 m).");
            Assert.AreEqual(0.30f, cc.radius, 0.05f, "Radio del jugador debe seguir SCALE_SPEC (0.30 m).");

            Camera mainCam = playerMove.GetComponentInChildren<Camera>(true);
            Assert.NotNull(mainCam, "Jugador debe contener Main Camera.");

            // 2. Verificar Videocámara bloqueada inicialmente hasta recoger la cámara del cuarto/sala
            Type rigType = FindRuntimeType("MUUKIA.VideoCameraRig");
            Component rig = UnityEngine.Object.FindAnyObjectByType(rigType) as Component;
            Assert.NotNull(rig, "Falta VideoCameraRig en el jugador.");
            Assert.IsFalse((bool)GetFieldOrProp(rig, "AllowFreeToggle"), "VideoCameraRig debe empezar bloqueada antes de recogerla.");

            // 3. Verificar Mamá + LookAt + Diálogos Canon Part 1 y Part 2
            Type motherType = FindRuntimeType("MUUKIA.MotherNPC");
            Component mother = UnityEngine.Object.FindAnyObjectByType(motherType) as Component;
            Assert.NotNull(mother, "Falta MotherNPC sentada en el comedor de CH01_Casa.");

            Type lookAtType = FindRuntimeType("MUUKIA.MotherLookAtController");
            Component lookAt = mother.GetComponent(lookAtType);
            Assert.NotNull(lookAt, "Falta MotherLookAtController en Mamá.");

            Animator motherAnim = mother.GetComponentInChildren<Animator>();
            Assert.NotNull(motherAnim);
            Assert.NotNull(motherAnim.avatar, "Mamá necesita Avatar Humanoid.");
            Assert.IsTrue(motherAnim.avatar.isHuman, "El Avatar de Mamá debe ser Humanoid.");
            Assert.NotNull(motherAnim.runtimeAnimatorController, "Mamá necesita RuntimeAnimatorController.");

            // 3. Verificar Mamá + LookAt + Diálogo Canon DialogueSequenceSO
            object dlgSeq = GetFieldOrProp(mother, "houseDialogueSequence");
            Assert.NotNull(dlgSeq, "MotherNPC debe tener SO_Dialogue_CH01_S1 asignado.");

            var steps = GetFieldOrProp(dlgSeq, "steps") as IList;
            Assert.NotNull(steps);
            Assert.GreaterOrEqual(steps.Count, 17, "La secuencia canon debe contener todos los pasos de líneas, acciones, pausas, espera y flag.");

            // Verificar TextLookup resuelve el diálogo literal §4 (paso índice 2)
            TextTableSO tbl = GetFieldOrProp(dlgSeq, "textTable") as TextTableSO;
            string line3Key = (string)GetFieldOrProp(steps[2], "textKey");
            Assert.AreEqual("No me gusta que te vayas.", TextLookup.Resolve(line3Key, tbl));

            // 4. Verificar DialogueManager + Objectives + Director activo
            Type dlgMgrType = FindRuntimeType("MUUKIA.DialogueManager");
            Component dlgMgr = UnityEngine.Object.FindAnyObjectByType(dlgMgrType) as Component;
            Assert.NotNull(dlgMgr, "Falta DialogueManager en la escena.");

            Type objSysType = FindRuntimeType("MUUKIA.ObjectiveSystem");
            Component objSys = UnityEngine.Object.FindAnyObjectByType(objSysType) as Component;
            Assert.NotNull(objSys, "ObjectiveSystem debe estar activo.");

            // Verificar que el objetivo inicial es "ch01_s1_pack_gear"
            object currentState = null;
            MethodInfo tryPrimary = objSysType.GetMethod("TryGetPrimaryObjective");
            object[] args = new object[] { null };
            bool hasPrimary = (bool)tryPrimary.Invoke(objSys, args);
            currentState = args[0];
            Assert.IsTrue(hasPrimary, "Debe haber un objetivo principal activo al iniciar CH01_Casa.");
            Assert.AreEqual("ch01_s1_pack_gear", GetFieldOrProp(currentState, "ObjectiveId"));

            // Verificar textos TMP con fuente asignada (sin cuadrados blancos / null font)
            TMP_Text[] tmps = UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include);
            Assert.IsTrue(tmps.Length > 0);
            for (int i = 0; i < tmps.Length; i++)
            {
                Assert.NotNull(tmps[i].font, $"TMP_Text '{tmps[i].name}' tiene font == null.");
            }

            // Verificar AudioSources con Mixer asignado
            AudioSource[] sources = UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include);
            Assert.GreaterOrEqual(sources.Length, 5, "Debe haber al menos 5 AudioSources 3D/UI en CH01_Casa.");
            for (int i = 0; i < sources.Length; i++)
            {
                Assert.NotNull(sources[i].outputAudioMixerGroup, $"AudioSource '{sources[i].name}' sin outputAudioMixerGroup.");
            }

            // 5. Verificar transición real al recolectar los 5 objetos del equipaje (incl. cámara y equipo reportero)
            Type packType = FindRuntimeType("MUUKIA.PackableItemInteractable");
            UnityEngine.Object[] packables = UnityEngine.Object.FindObjectsByType(packType, FindObjectsInactive.Include);
            Assert.GreaterOrEqual(packables.Length, 5, "Deben existir los 5 interactuables del equipaje.");
            for (int i = 0; i < packables.Length; i++)
            {
                InvokeMethod(packables[i], "Interact", playerMove.gameObject);
            }
            yield return null;

            Assert.IsTrue((bool)GetFieldOrProp(rig, "AllowFreeToggle"), "Al empacar la cámara debe desbloquearse VideoCameraRig.");
            bool hasNewPrimary = (bool)tryPrimary.Invoke(objSys, args);
            Assert.IsTrue(hasNewPrimary);
            Assert.AreEqual("ch01_s1_talk_mother", GetFieldOrProp(args[0], "ObjectiveId"));
        }
    }
}
