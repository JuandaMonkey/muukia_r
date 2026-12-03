using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MUUKIA
{
    /// <summary>
    /// Escena Bootstrap persistente: asegura que todos los servicios globales estén inicializados,
    /// registra la tabla maestra de textos y realiza la transición con fade hacia MainMenu.
    /// </summary>
    public sealed class BootstrapSceneController : MonoBehaviour
    {
        [Header("Servicios y Datos Globales")]
        [SerializeField] private TextTableSO masterTextTable;
        [SerializeField] private string nextSceneName = SceneTransitionManager.SCENE_MAIN_MENU;
        [SerializeField] private float fadeDuration = 0.7f;

        private IEnumerator Start()
        {
            Time.timeScale = 1f;

            if (masterTextTable != null)
            {
                TextLookup.RegisterTable(masterTextTable);
            }

            // Inicializa servicios persistentes en orden limpio
            _ = GameSettings.MasterVolume;
            NarrativeFlags.EnsureInstance();
            ObjectiveSystem.EnsureInstance();
            ClueSystem.EnsureInstance();
            CheckpointSystem.EnsureInstance();
            BrightnessController.EnsureInstance();

            yield return null;

            if (SceneTransitionManager.Instance != null)
            {
                SceneTransitionManager.Instance.TransitionToScene(nextSceneName, fadeDuration);
            }
            else
            {
                SceneManager.LoadSceneAsync(nextSceneName);
            }
        }
    }
}
