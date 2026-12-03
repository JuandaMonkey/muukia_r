using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Trigger en Punto C (PR03_Restos): dispara el encuentro con la figura del Danzante Yaqui.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class PrologueFaintTrigger : MonoBehaviour
    {
        [SerializeField] private PrologueWreckDirector director;
        private bool triggered;

        public void Configure(PrologueWreckDirector wreckDirector) => director = wreckDirector;

        private void Awake()
        {
            Collider col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (triggered) return;
            if (!other.CompareTag("Player") && other.GetComponent<CharacterController>() == null) return;

            triggered = true;
            director?.TriggerDancerEncounter();
        }
    }
}
