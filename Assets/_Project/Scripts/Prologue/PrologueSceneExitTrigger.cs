using UnityEngine;
using UnityEngine.Events;

namespace MUUKIA
{
    /// <summary>
    /// Trigger de salida que bloquea el avance de escena hasta cumplir los objetivos del estado actual.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class PrologueSceneExitTrigger : MonoBehaviour
    {
        [Header("Condición")]
        [SerializeField] private PrologueState requiredState = PrologueState.Scene1_BoardBus;
        public UnityEvent onValidatedEnter = new UnityEvent();
        public UnityEvent onBlockedEnter = new UnityEvent();

        private bool triggered;

        private void Awake()
        {
            Collider col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (triggered) return;
            if (!other.CompareTag("Player") && other.GetComponent<CharacterController>() == null) return;

            PrologueState current = GameFlowManager.Instance != null ? GameFlowManager.Instance.CurrentState : PrologueState.None;
            if (current == requiredState)
            {
                triggered = true;
                onValidatedEnter?.Invoke();
            }
            else
            {
                onBlockedEnter?.Invoke();
            }
        }
    }
}
