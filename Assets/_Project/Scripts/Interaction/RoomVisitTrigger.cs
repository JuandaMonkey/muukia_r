using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Registra la visita del jugador a una habitación para eventos de Unease por progreso.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class RoomVisitTrigger : MonoBehaviour
    {
        [SerializeField] private string roomId = "Room_Default";
        [SerializeField] private ProgressUneaseMonitor monitor;

        private bool visited;

        public void Configure(string id, ProgressUneaseMonitor targetMonitor)
        {
            roomId = id;
            monitor = targetMonitor;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (visited) return;
            if (!other.CompareTag("Player") && other.GetComponent<PlayerMovement>() == null) return;

            visited = true;
            if (monitor == null) monitor = FindAnyObjectByType<ProgressUneaseMonitor>();
            if (monitor != null) monitor.NotifyRoomVisited(roomId);
        }
    }
}
