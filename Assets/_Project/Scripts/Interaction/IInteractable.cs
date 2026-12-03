
public interface IInteractable
{
    void Interact(UnityEngine.GameObject interactor);
}

public interface IInteractablePrompt
{
    string GetInteractionPrompt();
}
