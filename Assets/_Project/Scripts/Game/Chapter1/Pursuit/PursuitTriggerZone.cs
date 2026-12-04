using UnityEngine;

namespace MUUKIA
{
    public struct PursuitSceneBindings
    {
        public PursuitVoiceCueSO Data;
        public Transform PlayerTransform;
        public PlayerMovement PlayerMovement;
        public Light FlashlightSpot;
        public Transform FlashlightPivot;
        public Transform EntryDancerRoot;
        public Transform FinalDancerRoot;
        public Light FinalDancerRedLight;
        public Transform[] ShiftWalls;
        public Vector3[] ShiftTargetOffsets;
        public Light[] CorridorFluorescents;
        public Renderer[] FluorescentEmissives;
        public Material FluorescentOnMaterial;
        public Material FluorescentOffMaterial;
        public Transform ExitDoorPivot;
        public Light CryptThresholdAmberLight;
        public AudioSource[] SpatialSources;
        public AudioSource AmbienceSource;
        public AudioSource FluorescentBuzzSource;
        public AudioSource SfxOneShotSource;
        public VHSCameraEffect VhsEffect;
    }

    public enum PursuitZoneTriggerKind
    {
        FriendsVoices = 0,
        PillarHall = 1,
        SofiFirst = 2,
        DeadEndEast = 3,
        VoicesMorph = 4,
        FinalDancer = 5,
        NearExitDoor = 6
    }

    /// <summary>Relé de zona trigger del laberinto subterráneo hacia PursuitSequenceDirector.</summary>
    public sealed class PursuitTriggerZone : MonoBehaviour
    {
        [SerializeField] private PursuitZoneTriggerKind kind;
        [SerializeField] private PursuitSequenceDirector director;
        private bool fired;

        public void Configure(PursuitZoneTriggerKind zoneKind, PursuitSequenceDirector owner)
        {
            kind = zoneKind;
            director = owner;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (fired || !other.CompareTag("Player")) return;
            fired = true;
            director?.HandleZoneEntered(kind);
        }
    }
}
