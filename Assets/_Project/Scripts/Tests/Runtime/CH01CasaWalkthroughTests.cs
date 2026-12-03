using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MUUKIA.Tests.PlayMode
{
    /// <summary>
    /// Prueba automatizada End-to-End de CH01_Casa:
    /// 5 objetos equipaje -> hablar con Mamá -> diálogo hasta espera meds -> acomodar medicamentos ->
    /// resto del diálogo hasta flag "gustavo_silencio_papa" -> salir al auto -> SaveSystem.HasSave().
    /// </summary>
    public class CH01CasaWalkthroughTests
    {
        [UnityTest]
        public IEnumerator CH01Casa_FullEndToEndWalkthrough_SavesCheckpointAndSetsFatherFlag()
        {
            Assert.IsTrue(Application.CanStreamedLevelBeLoaded(SceneTransitionManager.SCENE_CH01_HOME),
                "CH01_01_Home debe estar incluida en Build Settings.");

            CheckpointSystem.EnsureInstance().ResetAllProgress();
            AsyncOperation op = SceneManager.LoadSceneAsync(SceneTransitionManager.SCENE_CH01_HOME, LoadSceneMode.Single);
            while (!op.isDone) yield return null;
            yield return null;
            yield return new WaitForSecondsRealtime(0.2f);

            var player = Object.FindAnyObjectByType<PlayerMovement>();
            Assert.NotNull(player);

            // 1. Recoger 5 objetos de equipaje
            var packables = Object.FindObjectsByType<PackableItemInteractable>(FindObjectsInactive.Include);
            Assert.GreaterOrEqual(packables.Length, 5);
            for (int i = 0; i < packables.Length; i++)
            {
                packables[i].Interact(player.gameObject);
            }
            yield return null;

            NarrativeFlags flags = NarrativeFlags.Instance;
            Assert.NotNull(flags);
            Assert.IsTrue(flags.HasFlag("packed_all"), "Deben haberse completado los 5 objetos de equipaje.");

            // 2. Hablar con Mamá -> iniciar secuencia canon 15 pasos
            var mother = Object.FindAnyObjectByType<MotherNPC>();
            Assert.NotNull(mother);
            mother.Interact(player.gameObject);
            yield return null;

            // Acelerar avance de pasos en prueba esperando bandera de medicamentos
            DialogueManager dmg = DialogueManager.Instance;
            Assert.NotNull(dmg);

            float timeout = 35f;
            float elapsed = 0f;
            while (!flags.HasFlag("ch01_s1_ready_arrange_meds") && elapsed < timeout)
            {
                dmg.RequestSkipOrAdvance();
                yield return new WaitForSeconds(0.15f);
                elapsed += 0.15f;
            }
            Assert.IsTrue(flags.HasFlag("ch01_s1_ready_arrange_meds"), "El diálogo debe pausar pidiendo acomodar medicamentos.");

            // 3. Interactuar con mesa de medicamentos
            var meds = Object.FindAnyObjectByType<MedicineTableInteractable>();
            Assert.NotNull(meds);
            meds.Interact(player.gameObject);

            elapsed = 0f;
            while (!flags.HasFlag("ch01_s1_meds_arranged") && elapsed < 6f)
            {
                yield return new WaitForSeconds(0.1f);
                elapsed += 0.1f;
            }
            Assert.IsTrue(flags.HasFlag("ch01_s1_meds_arranged"));

            // 4. Terminar Parte 2 del diálogo -> verificar "gustavo_silencio_papa" y "ch01_s1_ready_car"
            elapsed = 0f;
            while (!flags.HasFlag("ch01_s1_ready_car") && elapsed < 35f)
            {
                dmg.RequestSkipOrAdvance();
                yield return new WaitForSeconds(0.15f);
                elapsed += 0.15f;
            }
            Assert.IsTrue(flags.HasFlag("gustavo_silencio_papa"), "El silencio de 3s tras mención del papá debe setear gustavo_silencio_papa.");
            Assert.IsTrue(flags.HasFlag("ch01_s1_ready_car"), "Debe habilitarse salida al auto tras línea final.");

            // 5. Tomar llaves y luego interactuar con el sedán -> verificar guardado SaveSystem.HasSave()
            var keys = Object.FindAnyObjectByType<KeysInteractable>();
            if (keys != null) keys.Interact(player.gameObject);
            yield return null;

            var car = Object.FindAnyObjectByType<CarExitInteractable>();
            Assert.NotNull(car);
            car.Interact(player.gameObject);

            elapsed = 0f;
            while (!SaveSystem.HasSave() && elapsed < 6f)
            {
                yield return new WaitForSecondsRealtime(0.2f);
                elapsed += 0.2f;
            }
            Assert.IsTrue(SaveSystem.HasSave(), "Completar la escena en el auto debe guardar checkpoint real en SaveSystem.");
        }
    }
}
