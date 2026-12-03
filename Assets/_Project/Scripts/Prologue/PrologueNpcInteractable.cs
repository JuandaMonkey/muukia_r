using UnityEngine;

namespace MUUKIA
{
    public enum PrologueNpcRole
    {
        Mother = 0,
        Sofi = 1
    }

    /// <summary>
    /// Controlador contextual para interacciones de diálogo con Mamá y Sofi en PR01_Casa.
    /// Respeta estrictamente el estado lineal actual antes de disparar cada beat del guion.
    /// </summary>
    public sealed class PrologueNpcInteractable : MonoBehaviour, IInteractable, IInteractablePrompt
    {
        [Header("Configuración")]
        [SerializeField] private PrologueNpcRole role = PrologueNpcRole.Mother;
        [SerializeField] private PrologueScene1Director director;
        [SerializeField] private TextTableSO textTable;

        public string GetInteractionPrompt()
        {
            if (GameFlowManager.Instance == null) return string.Empty;
            PrologueState state = GameFlowManager.Instance.CurrentState;

            if (role == PrologueNpcRole.Mother)
            {
                if (state == PrologueState.Scene1_TalkToMother)
                    return TextLookup.Resolve("pr.prompt.talk_mom", textTable, "Hablar con mamá");
                if (state == PrologueState.Scene1_MotherFarewell)
                    return TextLookup.Resolve("pr.prompt.farewell_mom", textTable, "Despedirse de mamá");
                return string.Empty;
            }

            if (state == PrologueState.Scene1_GiveMirrorToSofi)
                return TextLookup.Resolve("pr.prompt.give_mirror_sofi", textTable, "Hablar con Sofi");

            return string.Empty;
        }

        public void Interact(GameObject interactor)
        {
            if (director == null) return;
            if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive) return;

            if (role == PrologueNpcRole.Mother) director.OnMotherInteracted();
            else director.OnSofiInteracted();
        }
    }
}
