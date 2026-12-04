using System;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Orquesta la vida ambiental ligera de CH01_02_Clinic:
    /// tráfico distante en bucle al sur, caminantes/personal/guardia/familia/jardinero,
    /// aves picoteando, gata en la barda y leve reverberación térmica sobre el asfalto.
    /// </summary>
    public sealed class ClinicAmbientAgents : MonoBehaviour
    {
        [Serializable]
        public struct TrafficCarEntry
        {
            public Transform target;
            public float speed;
            public float minX;
            public float maxX;
            public float direction;
        }

        [Serializable]
        public struct PatrollingWalkerEntry
        {
            public Transform target;
            public Animator animator;
            public Vector3 pointA;
            public Vector3 pointB;
            public float speed;
            public float pauseAtEnds;
            [HideInInspector] public float phaseOffset;
        }

        [Serializable]
        public struct BirdEntry
        {
            public Transform target;
            public Vector3 homePos;
            public float phase;
        }

        [Header("Tráfico Exterior Sur (Z ≈ -26)")]
        [SerializeField] private TrafficCarEntry[] trafficCars;

        [Header("Figurantes de la Clínica")]
        [SerializeField] private PatrollingWalkerEntry[] walkers;
        [SerializeField] private Transform[] gentleIdleActors;

        [Header("Fauna y Calor de Hermosillo")]
        [SerializeField] private BirdEntry[] birds;
        [SerializeField] private Transform catTailTransform;
        [SerializeField] private Transform[] heatHazeQuads;

        private float[] walkerPauseTimers;
        private bool[] walkerForward;
        private Vector3[] idleBaseForward;

        public void Configure(
            TrafficCarEntry[] cars,
            PatrollingWalkerEntry[] patrolWalkers,
            Transform[] idleActors,
            BirdEntry[] plazaBirds,
            Transform wallCatTail,
            Transform[] hazePlanes)
        {
            trafficCars = cars;
            walkers = patrolWalkers;
            gentleIdleActors = idleActors;
            birds = plazaBirds;
            catTailTransform = wallCatTail;
            heatHazeQuads = hazePlanes;
            InitState();
        }

        private void Awake()
        {
            InitState();
        }

        private void InitState()
        {
            if (walkers != null)
            {
                walkerPauseTimers = new float[walkers.Length];
                walkerForward = new bool[walkers.Length];
                for (int i = 0; i < walkers.Length; i++)
                {
                    walkerForward[i] = true;
                    if (walkers[i].target != null)
                        walkers[i].target.position = Vector3.Lerp(walkers[i].pointA, walkers[i].pointB, (i * 0.31f) % 1f);
                }
            }

            if (gentleIdleActors != null)
            {
                idleBaseForward = new Vector3[gentleIdleActors.Length];
                for (int i = 0; i < gentleIdleActors.Length; i++)
                {
                    idleBaseForward[i] = gentleIdleActors[i] != null ? gentleIdleActors[i].forward : Vector3.forward;
                }
            }
        }

        private void Update()
        {
            if (Time.timeScale == 0f) return;
            float dt = Time.deltaTime;
            float t = Time.time;

            UpdateTraffic(dt);
            UpdateWalkers(dt);
            UpdateIdleActors(t);
            UpdateBirds(t);
            UpdateCatAndHeatHaze(t);
        }

        private void UpdateTraffic(float dt)
        {
            if (trafficCars == null) return;
            for (int i = 0; i < trafficCars.Length; i++)
            {
                TrafficCarEntry car = trafficCars[i];
                if (car.target == null) continue;
                Vector3 pos = car.target.position;
                pos.x += car.speed * car.direction * dt;
                if (car.direction > 0f && pos.x > car.maxX) pos.x = car.minX;
                else if (car.direction < 0f && pos.x < car.minX) pos.x = car.maxX;
                car.target.position = pos;
            }
        }

        private void UpdateWalkers(float dt)
        {
            if (walkers == null) return;
            for (int i = 0; i < walkers.Length; i++)
            {
                PatrollingWalkerEntry w = walkers[i];
                if (w.target == null) continue;

                if (walkerPauseTimers != null && walkerPauseTimers[i] > 0f)
                {
                    walkerPauseTimers[i] -= dt;
                    if (w.animator != null && w.animator.runtimeAnimatorController != null)
                        w.animator.SetBool("IsWalking", false);
                    continue;
                }

                Vector3 dest = walkerForward != null && walkerForward[i] ? w.pointB : w.pointA;
                Vector3 flatDelta = new Vector3(dest.x - w.target.position.x, 0f, dest.z - w.target.position.z);
                if (flatDelta.sqrMagnitude < 0.05f)
                {
                    if (walkerForward != null) walkerForward[i] = !walkerForward[i];
                    if (walkerPauseTimers != null) walkerPauseTimers[i] = w.pauseAtEnds;
                    continue;
                }

                Quaternion rot = Quaternion.LookRotation(flatDelta.normalized, Vector3.up);
                w.target.rotation = Quaternion.RotateTowards(w.target.rotation, rot, 160f * dt);
                w.target.position = Vector3.MoveTowards(w.target.position, dest, Mathf.Max(0.4f, w.speed) * dt);

                if (w.animator != null && w.animator.runtimeAnimatorController != null)
                {
                    w.animator.SetBool("IsWalking", true);
                    w.animator.SetFloat("Speed", w.speed);
                }
            }
        }

        private void UpdateIdleActors(float t)
        {
            if (gentleIdleActors == null || idleBaseForward == null) return;
            for (int i = 0; i < gentleIdleActors.Length; i++)
            {
                Transform a = gentleIdleActors[i];
                if (a == null) continue;
                float yaw = Mathf.Sin(t * 0.45f + i * 1.7f) * 6f;
                Vector3 fwd = idleBaseForward[i].sqrMagnitude > 0.01f ? idleBaseForward[i] : Vector3.forward;
                a.rotation = Quaternion.LookRotation(fwd, Vector3.up) * Quaternion.Euler(0f, yaw, 0f);
            }
        }

        private void UpdateBirds(float t)
        {
            if (birds == null) return;
            for (int i = 0; i < birds.Length; i++)
            {
                BirdEntry b = birds[i];
                if (b.target == null) continue;
                float p = t * 2.1f + b.phase;
                float hop = Mathf.Max(0f, Mathf.Sin(p * 1.8f)) * 0.055f;
                float peckPitch = Mathf.Max(0f, Mathf.Sin(p * 3.1f)) * 22f;
                float swayX = Mathf.Sin(p * 0.4f) * 0.25f;
                float swayZ = Mathf.Cos(p * 0.35f) * 0.20f;
                b.target.position = b.homePos + new Vector3(swayX, hop, swayZ);
                b.target.localEulerAngles = new Vector3(peckPitch, Mathf.Sin(p * 0.25f) * 45f, 0f);
            }
        }

        private void UpdateCatAndHeatHaze(float t)
        {
            if (catTailTransform != null)
            {
                catTailTransform.localRotation = Quaternion.Euler(14f, Mathf.Sin(t * 1.9f) * 18f, 0f);
            }

            if (heatHazeQuads != null && !GameSettings.ReducedMotion)
            {
                for (int i = 0; i < heatHazeQuads.Length; i++)
                {
                    Transform q = heatHazeQuads[i];
                    if (q == null) continue;
                    Vector3 s = q.localScale;
                    q.localScale = new Vector3(s.x, 1f + Mathf.Sin(t * 2.6f + i) * 0.08f, s.z);
                }
            }
        }
    }
}
