using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Objeto de equipaje/trabajo recogible en Escena 1 (camisas, videocámara, cargadores, libretas).
    /// Registra progreso en NarrativeFlags y muestra pensamiento interno opcional mediante TextTableSO.
    /// </summary>
    public sealed class PackableItemInteractable : MonoBehaviour, IInteractable, IInteractablePrompt
    {
        [Header("Identidad y Progreso")]
        [SerializeField] private string packFlagKey = "packed_shirts";
        [SerializeField] private string promptKey = "ui.prompt.pack_item";
        [SerializeField] private string thoughtTextKey = "ch01.s1.thought.shirts";
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private bool unlocksVideoCamera = false;
        [SerializeField] private bool showOptionalThoughts = false;

        [Header("Visual y Audio")]
        [SerializeField] private GameObject visualRoot;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip pickupClip;

        private bool hasPacked;
        private Collider[] cachedColliders;
        private InteractableOutline outline;

        private void Awake()
        {
            if (visualRoot == null)
            {
                Transform v = transform.Find("Visual");
                visualRoot = v != null ? v.gameObject : gameObject;
            }
            cachedColliders = GetComponentsInChildren<Collider>(true);
            outline = GetComponent<InteractableOutline>();
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
        }

        public void Configure(string flagKey, string prompt, string thought, TextTableSO table, AudioClip clip, bool unlocksCam)
        {
            packFlagKey = flagKey;
            promptKey = prompt;
            thoughtTextKey = thought;
            textTable = table;
            pickupClip = clip;
            unlocksVideoCamera = unlocksCam;
        }

        public string GetInteractionPrompt()
        {
            return hasPacked ? string.Empty : TextLookup.Resolve(promptKey, textTable);
        }

        public void Interact(GameObject interactor)
        {
            if (hasPacked) return;
            hasPacked = true;

            if (outline != null) outline.SetHighlighted(false);

            if (audioSource != null && pickupClip != null)
            {
                audioSource.PlayOneShot(pickupClip, 0.8f);
            }

            NarrativeFlags flags = NarrativeFlags.EnsureInstance();
            flags.SetFlag(packFlagKey, true);
            flags.IncrementInt("packed_count", 1);

            if (PlayerInventory.Instance != null)
            {
                PlayerInventory.Instance.AddPackedItem(packFlagKey);
            }

            if (unlocksVideoCamera && VideoCameraRig.Instance != null)
            {
                VideoCameraRig.Instance.LockToggle(true);
                PlayerHUD hud = FindAnyObjectByType<PlayerHUD>();
                if (hud != null)
                {
                    hud.ShowDirectNotification(TextLookup.Resolve("ch01.s1.tutorial.camcorder", textTable), 5.5f);
                }
            }

            if (showOptionalThoughts && DialogueManager.Instance != null && !string.IsNullOrEmpty(thoughtTextKey))
            {
                DialogueManager.Instance.ShowThoughtByKey(thoughtTextKey, textTable, 2.5f);
            }

            // Oculta visual y colliders manteniendo audio activo hasta terminar reproducción
            if (visualRoot != null && visualRoot != gameObject) visualRoot.SetActive(false);
            if (cachedColliders != null)
            {
                for (int i = 0; i < cachedColliders.Length; i++)
                {
                    if (cachedColliders[i] != null) cachedColliders[i].enabled = false;
                }
            }

            if (CH01CasaDirector.Instance != null)
            {
                CH01CasaDirector.Instance.NotifyPackItemCollected(packFlagKey);
            }
        }
    }
}
