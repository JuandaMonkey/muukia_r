using UnityEngine;

namespace MUUKIA
{
    /// <summary>Salida narrativa explícita: conserva checkpoint y transita al siguiente capítulo.</summary>
    public sealed class ChapterSceneExitInteractable : MonoBehaviour, IInteractable, IInteractablePrompt
    {
        [SerializeField] private string nextScene = SceneTransitionManager.SCENE_MAIN_MENU;
        [SerializeField] private string promptKey = "ui.prompt.continue_scene";
        [SerializeField] private string promptFallback = "Continuar [E]";
        [SerializeField] private string checkpointId;
        [SerializeField] private string objectiveIdToComplete;

        public void Configure(string target, string checkpoint, string completeObjective = "")
        {
            nextScene = target;
            checkpointId = checkpoint;
            objectiveIdToComplete = completeObjective;
        }

        public string GetInteractionPrompt() => TextLookup.Resolve(promptKey, fallbackIfMissing: promptFallback);

        public void Interact(GameObject interactor)
        {
            if (string.IsNullOrEmpty(nextScene) || SceneTransitionManager.Instance?.IsTransitioning == true) return;
            if (!string.IsNullOrEmpty(objectiveIdToComplete))
                ObjectiveSystem.EnsureInstance().CompleteObjective(objectiveIdToComplete, autoActivateNext: false);
            SaveSystem.SaveCheckpoint(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name, checkpointId);
            if (SceneTransitionManager.Instance != null) SceneTransitionManager.Instance.TransitionToScene(nextScene);
            else UnityEngine.SceneManagement.SceneManager.LoadScene(nextScene);
        }
    }
}
