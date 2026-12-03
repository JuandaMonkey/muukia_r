using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace MUUKIA
{
    public enum ChaseState { Dormant, Pursuing, Staggered, WaitingAtExit, Escaped }

    /// <summary>Persecución guiada con NavMesh, ventana de reacción y sin muerte instantánea.</summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class ChaseDirector : MonoBehaviour
    {
        [SerializeField] private ChaseProfileSO profile;
        [SerializeField] private Transform[] route = Array.Empty<Transform>();
        [SerializeField] private string objectiveId = "ch01_s6_escape";
        private NavMeshAgent agent;
        private Transform player;
        private ChaseState state;
        private int routeIndex;
        private float staggerTimer;
        public ChaseState State => state;
        public event Action<ChaseState> OnStateChanged;

        public void Configure(ChaseProfileSO chaseProfile, Transform[] guidedRoute, string objective)
        {
            profile = chaseProfile;
            route = guidedRoute ?? Array.Empty<Transform>();
            objectiveId = objective;
            if (agent != null && profile != null)
            {
                agent.speed = profile.PursuerSpeed;
                agent.acceleration = profile.Acceleration;
                agent.stoppingDistance = profile.WaypointRadius;
            }
        }

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            agent.isStopped = true;
            agent.speed = profile != null ? profile.PursuerSpeed : 2.65f;
            agent.acceleration = profile != null ? profile.Acceleration : 7f;
            agent.stoppingDistance = profile != null ? profile.WaypointRadius : 0.8f;
            state = ChaseState.Dormant;
        }

        private void Start()
        {
            GameObject target = GameObject.FindGameObjectWithTag("Player");
            if (target != null) player = target.transform;
        }

        public void BeginChase()
        {
            if (state != ChaseState.Dormant || route.Length == 0 || !agent.isOnNavMesh) return;
            SaveSystem.SaveCheckpoint(SceneManager.GetActiveScene().name, "ch01_s6_chase_start");
            routeIndex = 0;
            agent.isStopped = false;
            MoveToWaypoint();
            ChangeState(ChaseState.Pursuing);
        }

        private void Update()
        {
            if (state == ChaseState.Staggered)
            {
                staggerTimer -= Time.deltaTime;
                if (staggerTimer <= 0f) { agent.isStopped = false; ChangeState(ChaseState.Pursuing); }
                return;
            }
            if (state != ChaseState.Pursuing || agent.pathPending) return;
            if (player != null && Vector3.Distance(transform.position, player.position) <= (profile != null ? profile.CatchBuffer : 1.25f))
            {
                agent.isStopped = true;
                staggerTimer = profile != null ? profile.DisorientationSeconds : 1.25f;
                ChangeState(ChaseState.Staggered);
                return;
            }
            if (agent.remainingDistance > agent.stoppingDistance + 0.15f) return;
            routeIndex++;
            if (routeIndex >= route.Length)
            {
                agent.isStopped = true;
                ChangeState(ChaseState.WaitingAtExit);
                return;
            }
            MoveToWaypoint();
        }

        public void Escape()
        {
            if (state != ChaseState.Pursuing && state != ChaseState.Staggered && state != ChaseState.WaitingAtExit) return;
            agent.isStopped = true;
            ChangeState(ChaseState.Escaped);
            ObjectiveSystem.EnsureInstance().CompleteObjective(objectiveId, autoActivateNext: false);
            SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_PURSUIT, "ch01_s6_escape");
            if (SceneTransitionManager.Instance != null) SceneTransitionManager.Instance.TransitionToScene(SceneTransitionManager.SCENE_CH01_CRYPTS);
            else SceneManager.LoadScene(SceneTransitionManager.SCENE_CH01_CRYPTS);
        }

        private void MoveToWaypoint()
        {
            if (route[routeIndex] != null) agent.SetDestination(route[routeIndex].position);
        }

        private void ChangeState(ChaseState next)
        {
            if (state == next) return;
            state = next;
            OnStateChanged?.Invoke(state);
        }
    }

    public sealed class ChaseStartTrigger : MonoBehaviour
    {
        [SerializeField] private ChaseDirector director;
        public void Configure(ChaseDirector value) => director = value;
        private void OnTriggerEnter(Collider other) { if (other.CompareTag("Player")) director?.BeginChase(); }
    }

    public sealed class ChaseFinishTrigger : MonoBehaviour
    {
        [SerializeField] private ChaseDirector director;
        public void Configure(ChaseDirector value) => director = value;
        private void OnTriggerEnter(Collider other) { if (other.CompareTag("Player")) director?.Escape(); }
    }
}
