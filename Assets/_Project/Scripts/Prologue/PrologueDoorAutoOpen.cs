using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Abre automáticamente hacia afuera la puerta exterior cuando Gustavo se acerca
    /// y el bloqueador físico está desbloqueado, sin volver a cerrarla.
    /// </summary>
    public sealed class PrologueDoorAutoOpen : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private InteractiveDoor targetDoor;
        [SerializeField] private DoorLock doorLock;

        public void Configure(InteractiveDoor door, DoorLock lockComp)
        {
            targetDoor = door;
            doorLock = lockComp;
        }

        private void OnTriggerEnter(Collider other)
        {
            TryOpen(other);
        }

        private void OnTriggerStay(Collider other)
        {
            TryOpen(other);
        }

        private void TryOpen(Collider other)
        {
            if (other == null || !other.CompareTag("Player")) return;
            if (doorLock != null && doorLock.IsLocked) return;
            if (targetDoor == null || targetDoor.IsOpen) return;

            targetDoor.Unlock();
            targetDoor.SetDoorState(true);
        }
    }
}
