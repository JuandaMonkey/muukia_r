using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Objeto interactuable de la mochila/espejo en la recámara de Gustavo (PR01_Casa).
    /// Activa el flag narrativo clave HasMirror y avanza el estado lineal de Escena 1.
    /// </summary>
    public sealed class PrologueMirrorInteractable : MonoBehaviour, IInteractable, IInteractablePrompt
    {
        [Header("Referencias")]
        [SerializeField] private PrologueScene1Director director;
        [SerializeField] private GameObject mirrorVisual;
        [SerializeField] private Collider targetCollider;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip pickupClip;
        [SerializeField] private TextTableSO textTable;

        private bool collected;

        private void Awake()
        {
            if (targetCollider == null) targetCollider = GetComponent<Collider>();
            if (sfxSource == null) sfxSource = GetComponent<AudioSource>();
        }

        public string GetInteractionPrompt()
        {
            if (collected || InventoryFlags.HasMirror) return string.Empty;
            return TextLookup.Resolve("pr.prompt.take_mirror", textTable, "Tomar espejo de mochila");
        }

        public void Interact(GameObject interactor)
        {
            if (collected || InventoryFlags.HasMirror) return;
            if (GameFlowManager.Instance != null && GameFlowManager.Instance.CurrentState != PrologueState.Scene1_PrepareMirror)
                return;

            collected = true;
            InventoryFlags.SetMirrorCollected();

            if (sfxSource != null && pickupClip != null)
            {
                sfxSource.PlayOneShot(pickupClip, 0.8f);
            }
            if (mirrorVisual != null) mirrorVisual.SetActive(false);
            if (targetCollider != null) targetCollider.enabled = false;

            if (director != null) director.NotifyMirrorCollected();
        }
    }
}
