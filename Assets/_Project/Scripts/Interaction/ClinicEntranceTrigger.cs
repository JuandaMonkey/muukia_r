using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Trigger en la entrada de la clínica psiquiátrica que inicia el ingreso de Mamá.
    /// </summary>
    public sealed class ClinicEntranceTrigger : MonoBehaviour
    {
        private bool triggered;

        private void OnTriggerEnter(Collider other)
        {
            if (triggered || !other.CompareTag("Player")) return;
            TriggerEntrance();
        }

        public void TriggerEntrance()
        {
            if (triggered) return;
            triggered = true;
            CH01ClinicDirector.Instance?.NotifyPlayerReachedEntranceWithMother();
        }
    }
}
