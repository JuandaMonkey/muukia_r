using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Zona de gateo bajo obstáculos (hueco 0.70 x 0.85 m -> cápsula unificada 0.64 m).
    /// Activa automáticamente el modo gateo cuando Gustavo está agachado y avisa discretamente si está de pie.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class PrologueCrawlZone : MonoBehaviour
    {
        [SerializeField] private TextTableSO textTable;
        private bool hintShown;

        private void Awake()
        {
            Collider col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerCrouch crouch = other.GetComponent<PlayerCrouch>();
            if (crouch == null) return;

            crouch.SetCrawlZoneActive(true);
            if (!crouch.IsCrawling && !hintShown)
            {
                hintShown = true;
                var hud = FindAnyObjectByType<PlayerHUD>();
                hud?.ShowDirectNotification(TextLookup.Resolve("pr.s3.hint_crawl", textTable, "Agáchate [Ctrl] para pasar por debajo"));
            }
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerCrouch crouch = other.GetComponent<PlayerCrouch>();
            if (crouch != null) crouch.SetCrawlZoneActive(false);
        }
    }
}
