using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Batería de repuesto recolectable para la videocámara (útiles en zonas oscuras como las criptas).
    /// </summary>
    public sealed class BatteryPickupInteractable : MonoBehaviour, IInteractable, IInteractablePrompt
    {
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private string promptKey = "ui.prompt.pickup_battery";
        [SerializeField] private string fallbackPrompt = "Tomar batería";
        [SerializeField] private int reserveAmount = 1;
        [SerializeField] private AudioClip pickupClip;

        private bool collected;

        public void Configure(TextTableSO table, AudioClip clip = null, int amount = 1)
        {
            textTable = table;
            pickupClip = clip;
            reserveAmount = Mathf.Max(1, amount);
        }

        public string GetInteractionPrompt()
        {
            if (collected) return string.Empty;
            return TextLookup.Resolve(promptKey, textTable, fallbackPrompt);
        }

        public void Interact(GameObject interactor)
        {
            if (collected) return;

            BatterySystem battery = interactor != null
                ? interactor.GetComponentInChildren<BatterySystem>()
                : null;
            if (battery == null) battery = FindAnyObjectByType<BatterySystem>();
            if (battery == null) return;

            if (!battery.AddReserveBattery(reserveAmount))
            {
                VideoCameraRig rig = FindAnyObjectByType<VideoCameraRig>();
                if (rig != null) rig.RechargeBattery(0.5f);
            }

            collected = true;
            if (pickupClip != null)
            {
                AudioSource.PlayClipAtPoint(pickupClip, transform.position, 0.7f);
            }

            gameObject.SetActive(false);
        }
    }
}
