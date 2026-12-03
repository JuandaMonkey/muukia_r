using UnityEngine;

namespace MUUKIA
{
    [CreateAssetMenu(fileName = "SO_CH01_ChaseProfile", menuName = "MUUKIA/Chapter 1/Chase Profile")]
    public sealed class ChaseProfileSO : ScriptableObject
    {
        [SerializeField, Min(0.1f)] private float pursuerSpeed = 2.65f;
        [SerializeField, Min(0.1f)] private float acceleration = 7f;
        [SerializeField, Min(0.1f)] private float waypointRadius = 0.8f;
        [SerializeField, Min(0.1f)] private float catchBuffer = 1.25f;
        [SerializeField, Min(0f)] private float disorientationSeconds = 1.25f;
        public float PursuerSpeed => pursuerSpeed;
        public float Acceleration => acceleration;
        public float WaypointRadius => waypointRadius;
        public float CatchBuffer => catchBuffer;
        public float DisorientationSeconds => disorientationSeconds;
    }
}
