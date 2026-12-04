using UnityEngine;

namespace MUUKIA
{
    public struct CryptsSceneBindings
    {
        public CryptsNarrativeDataSO Data;
        public Transform PlayerTransform;
        public PlayerMovement PlayerMovement;
        public PlayerLook PlayerLook;
        public CharacterController CharacterController;
        public Camera PlayerCamera;
        public VideoCameraRig CameraRig;
        public VHSCameraEffect VhsEffect;
        public Transform PitLookTarget;
        public Light[] TorchLights;
        public AudioSource SourceDistantTenabaris;
        public AudioSource SourcePitSofi;
        public AudioSource AmbienceSource;
        public AudioSource SfxSource;
        public CanvasGroup CutToBlackGroup;
    }

    public enum CryptsTriggerKind
    {
        DistantTenabaris = 0,
        PitEdgeEncounter = 1
    }

    /// <summary>Relé de zonas trigger en CH01_07_Crypts.</summary>
    public sealed class CryptsTriggerZone : MonoBehaviour
    {
        [SerializeField] private CryptsTriggerKind kind;
        [SerializeField] private CryptsSequenceDirector director;
        private bool fired;

        public void Configure(CryptsTriggerKind triggerKind, CryptsSequenceDirector owner)
        {
            kind = triggerKind;
            director = owner;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (fired || !other.CompareTag("Player")) return;
            fired = true;
            director?.HandleTriggerEntered(kind);
        }
    }
}
