using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Bloqueador físico separado para puertas dependientes de progresión narrativa.
    /// HOOK FASE 3: En Fase 2 (blockout), startsLocked=false y debugUnlockInBlockout=true dejan el paso abierto.
    /// En Fase 3, PrologueScene1Director llamará a Lock() al inicio y a Unlock() únicamente cuando
    /// HasMirror && MirrorGivenToSofi && Mamá complete su despedida.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DoorLock : MonoBehaviour
    {
        [Header("Estado de Bloqueo")]
        [SerializeField] private bool startsLocked = false;
        [SerializeField] private bool debugUnlockInBlockout = true;
        [SerializeField] private Collider blockerCollider;

        public bool StartsLocked => startsLocked;
        public bool DebugUnlockInBlockout => debugUnlockInBlockout;
        public Collider BlockerCollider => blockerCollider;
        public bool IsLocked => blockerCollider != null && blockerCollider.enabled;

        private void Awake()
        {
            if (blockerCollider == null) blockerCollider = GetComponent<Collider>();
            ApplyLockState(startsLocked && !debugUnlockInBlockout);
        }

        public void Configure(bool lockOnStart, bool debugUnlock)
        {
            startsLocked = lockOnStart;
            debugUnlockInBlockout = debugUnlock;
            if (blockerCollider == null) blockerCollider = GetComponent<Collider>();
            ApplyLockState(startsLocked && !debugUnlockInBlockout);
        }

        public void Unlock()
        {
            ApplyLockState(false);
        }

        public void Lock()
        {
            ApplyLockState(true);
        }

        private void ApplyLockState(bool locked)
        {
            if (blockerCollider != null)
            {
                blockerCollider.enabled = locked;
            }
        }
    }
}
