using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Llaves del sedán de Gustavo en la casa: se recogen después o durante la partida
    /// para habilitar la salida en el patio (flujo canon §4: "Gustavo toma sus llaves.").
    /// </summary>
    public sealed class KeysInteractable : MonoBehaviour, IInteractable, IInteractablePrompt
    {
        public const string FlagKeysTaken = "ch01_s1_keys_taken";

        [SerializeField] private TextTableSO textTable;
        [SerializeField] private string promptKey = "ui.prompt.take_keys";
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip pickupClip;
        [SerializeField] private GameObject visualRoot;

        private bool pickedUp;
        private InteractableOutline outline;

        private void Awake()
        {
            outline = GetComponent<InteractableOutline>();
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (visualRoot == null)
            {
                Transform vis = transform.Find("Visual");
                if (vis != null) visualRoot = vis.gameObject;
            }
        }

        public void Configure(TextTableSO table, AudioClip clip = null)
        {
            textTable = table;
            if (clip != null) pickupClip = clip;
        }

        public string GetInteractionPrompt()
        {
            if (pickedUp) return string.Empty;
            return TextLookup.Resolve(promptKey, textTable, "Tomar llaves");
        }

        public void Interact(GameObject interactor)
        {
            if (pickedUp) return;
            pickedUp = true;

            if (outline != null) outline.SetHighlighted(false);
            if (audioSource != null && pickupClip != null) audioSource.PlayOneShot(pickupClip, 0.85f);
            if (visualRoot != null) visualRoot.SetActive(false);

            Collider col = GetComponent<Collider>();
            if (col != null) col.enabled = false;

            NarrativeFlags.EnsureInstance().SetFlag(FlagKeysTaken, true);

            if (CH01CasaDirector.Instance != null)
            {
                CH01CasaDirector.Instance.NotifyKeysTaken();
            }
        }
    }
}
