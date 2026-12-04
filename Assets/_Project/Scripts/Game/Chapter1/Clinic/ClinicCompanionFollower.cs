using System;
using System.Collections;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Controla la caminata guiada de Mamá por la ruta de CH01_02_Clinic (~0.9 m/s):
    /// desacelera en paso peatonal y rampa, espera si Gustavo se queda >6 m atrás o detenido >15 s,
    /// voltea brevemente sin voz y ejecuta el gesto final antes de entrar por la puerta doble.
    /// </summary>
    public sealed class ClinicCompanionFollower : MonoBehaviour
    {
        private static readonly int HashIsWalking = Animator.StringToHash("IsWalking");
        private static readonly int HashSpeed = Animator.StringToHash("Speed");

        [Serializable]
        public struct PathWaypoint
        {
            public Transform point;
            public float speedMultiplier;
            public bool isCrosswalk;
            public bool isRamp;
        }

        [Header("Ruta y Movimiento")]
        [SerializeField] private PathWaypoint[] waypoints;
        [SerializeField] private float baseWalkSpeed = 0.90f;
        [SerializeField] private float playerLagDistance = 6.0f;
        [SerializeField] private float playerResumeDistance = 4.5f;
        [SerializeField] private float playerIdleWaitTimeout = 15.0f;
        [SerializeField] private float maxTurnSpeedDeg = 180f;

        [Header("Referencias de Personaje")]
        [SerializeField] private Animator characterAnimator;
        [SerializeField] private CharacterRigController rigController;
        [SerializeField] private Transform headBone;
        [SerializeField] private Transform chestBone;
        [SerializeField] private Transform doorInsidePoint;

        private Transform playerTransform;
        private Vector3 lastPlayerPos;
        private float playerIdleTimer;
        private int currentIndex;
        private bool walkingActive;
        private bool waitingForPlayer;
        private bool completedWalk;
        private bool enteringDoor;

        public bool IsWalking => walkingActive && !waitingForPlayer;
        public bool IsWaitingForPlayer => waitingForPlayer;
        public bool HasReachedLanding => completedWalk;
        public Transform HeadFocusPoint => headBone != null ? headBone : transform;

        public void Configure(
            PathWaypoint[] pathPoints,
            Transform player,
            Transform insideLobbyPoint,
            Animator anim = null,
            CharacterRigController rig = null)
        {
            waypoints = pathPoints;
            playerTransform = player;
            doorInsidePoint = insideLobbyPoint;
            if (anim != null) characterAnimator = anim;
            if (rig != null) rigController = rig;
            CacheBones();
        }

        private void Awake()
        {
            if (characterAnimator == null) characterAnimator = GetComponentInChildren<Animator>();
            if (rigController == null) rigController = GetComponent<CharacterRigController>();
            CacheBones();
        }

        private void CacheBones()
        {
            if (headBone == null) headBone = FindDeepChild(transform, "Head");
            if (chestBone == null) chestBone = FindDeepChild(transform, "Chest");
        }

        public void BeginWalk(Transform player)
        {
            if (player != null) playerTransform = player;
            if (playerTransform != null) lastPlayerPos = playerTransform.position;
            playerIdleTimer = 0f;
            currentIndex = 0;
            walkingActive = true;
            waitingForPlayer = false;
            completedWalk = false;
            enteringDoor = false;
        }

        public void ForceReachLandingForTest()
        {
            walkingActive = false;
            waitingForPlayer = false;
            completedWalk = true;
            if (waypoints != null && waypoints.Length > 0 && waypoints[waypoints.Length - 1].point != null)
            {
                transform.position = waypoints[waypoints.Length - 1].point.position;
            }
            SetWalkingAnim(false, 0f);
        }

        private void Update()
        {
            if (Time.timeScale == 0f || enteringDoor || completedWalk || !walkingActive)
            {
                return;
            }

            if (waypoints == null || waypoints.Length == 0)
            {
                completedWalk = true;
                walkingActive = false;
                SetWalkingAnim(false, 0f);
                return;
            }

            UpdatePlayerPacingState();
            if (waitingForPlayer)
            {
                SetWalkingAnim(false, 0f);
                LookSlightlyTowardPlayer();
                return;
            }

            while (currentIndex < waypoints.Length && waypoints[currentIndex].point == null)
            {
                currentIndex++;
            }

            if (currentIndex >= waypoints.Length)
            {
                completedWalk = true;
                walkingActive = false;
                SetWalkingAnim(false, 0f);
                return;
            }

            PathWaypoint wp = waypoints[currentIndex];
            Vector3 target = wp.point.position;
            Vector3 flatDelta = new Vector3(target.x - transform.position.x, 0f, target.z - transform.position.z);
            float distSq = flatDelta.sqrMagnitude;
            if (distSq < 0.04f)
            {
                transform.position = new Vector3(target.x, target.y, target.z);
                currentIndex++;
                if (currentIndex >= waypoints.Length)
                {
                    completedWalk = true;
                    walkingActive = false;
                    SetWalkingAnim(false, 0f);
                }
                return;
            }

            float mult = wp.speedMultiplier > 0.05f ? wp.speedMultiplier : 1f;
            if (wp.isCrosswalk) mult = Mathf.Min(mult, 0.72f);
            if (wp.isRamp) mult = Mathf.Min(mult, 0.78f);
            float speed = baseWalkSpeed * mult;

            Vector3 dir = flatDelta.normalized;
            Quaternion targetRot = Quaternion.LookRotation(dir, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, maxTurnSpeedDeg * Time.deltaTime);

            Vector3 nextFlat = Vector3.MoveTowards(
                new Vector3(transform.position.x, 0f, transform.position.z),
                new Vector3(target.x, 0f, target.z),
                speed * Time.deltaTime);
            float nextY = Mathf.MoveTowards(transform.position.y, target.y, speed * 0.65f * Time.deltaTime);
            transform.position = new Vector3(nextFlat.x, nextY, nextFlat.z);

            SetWalkingAnim(true, speed);
        }

        private void LateUpdate()
        {
            // Postura ligeramente encorvada de Mamá (~58-62 años) sin invadir animación cuando entra
            if (chestBone != null && !enteringDoor)
            {
                chestBone.localRotation *= Quaternion.Euler(7.5f, 0f, 0f);
            }
        }

        private void UpdatePlayerPacingState()
        {
            if (playerTransform == null)
            {
                waitingForPlayer = false;
                return;
            }

            float playerMoveDist = Vector3.Distance(playerTransform.position, lastPlayerPos);
            if (playerMoveDist > 0.12f * Time.deltaTime)
            {
                playerIdleTimer = 0f;
            }
            else
            {
                playerIdleTimer += Time.deltaTime;
            }
            lastPlayerPos = playerTransform.position;

            float distToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            Vector3 ahead = transform.forward;
            float along = Vector3.Dot((playerTransform.position - transform.position), ahead);
            bool playerBehindTooFar = along < 0.5f && distToPlayer > playerLagDistance;
            bool playerStalledTooLong = playerIdleTimer >= playerIdleWaitTimeout && distToPlayer > 2.8f;

            if (playerBehindTooFar || playerStalledTooLong)
            {
                waitingForPlayer = true;
            }
            else if (waitingForPlayer && distToPlayer <= playerResumeDistance && playerIdleTimer < playerIdleWaitTimeout * 0.5f)
            {
                waitingForPlayer = false;
            }
        }

        private void LookSlightlyTowardPlayer()
        {
            if (playerTransform == null) return;
            Vector3 dir = playerTransform.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) return;
            Quaternion look = Quaternion.LookRotation(dir.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * 2.4f);
        }

        public Coroutine StartEntranceSequence(Transform player, Action onOpenDoors, Action onCompleted)
        {
            if (player != null) playerTransform = player;
            return StartCoroutine(EntranceRoutine(onOpenDoors, onCompleted));
        }

        private IEnumerator EntranceRoutine(Action onOpenDoors, Action onCompleted)
        {
            enteringDoor = true;
            walkingActive = false;
            SetWalkingAnim(false, 0f);

            // Respira y gira brevemente la cabeza hacia Gustavo (sin diálogo)
            if (playerTransform != null)
            {
                Vector3 toPlayer = playerTransform.position - transform.position;
                toPlayer.y = 0f;
                if (toPlayer.sqrMagnitude > 0.05f)
                {
                    Quaternion glance = Quaternion.LookRotation(toPlayer.normalized, Vector3.up);
                    Quaternion halfTurn = Quaternion.Slerp(transform.rotation, glance, 0.52f);
                    float t = 0f;
                    while (t < 1.35f)
                    {
                        t += Time.deltaTime;
                        transform.rotation = Quaternion.Slerp(transform.rotation, halfTurn, Time.deltaTime * 3.5f);
                        yield return null;
                    }
                }
            }

            onOpenDoors?.Invoke();
            yield return new WaitForSeconds(0.35f);

            if (doorInsidePoint != null)
            {
                SetWalkingAnim(true, 0.85f);
                Vector3 dst = doorInsidePoint.position;
                float guard = 6.5f;
                while ((transform.position - dst).sqrMagnitude > 0.04f && guard > 0f)
                {
                    guard -= Time.deltaTime;
                    Vector3 flat = new Vector3(dst.x - transform.position.x, 0f, dst.z - transform.position.z);
                    if (flat.sqrMagnitude > 0.005f)
                    {
                        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(flat.normalized, Vector3.up), 180f * Time.deltaTime);
                    }
                    transform.position = Vector3.MoveTowards(transform.position, dst, 0.85f * Time.deltaTime);
                    yield return null;
                }
            }

            SetWalkingAnim(false, 0f);
            gameObject.SetActive(false);
            onCompleted?.Invoke();
        }

        private void SetWalkingAnim(bool walking, float speed)
        {
            if (characterAnimator != null && characterAnimator.runtimeAnimatorController != null)
            {
                characterAnimator.SetBool(HashIsWalking, walking);
                characterAnimator.SetFloat(HashSpeed, speed);
            }
            if (rigController != null)
            {
                rigController.SetWalking(walking);
            }
        }

        private static Transform FindDeepChild(Transform parent, string name)
        {
            for (int i = 0; i < parent.childCount; i++)
            {
                Transform c = parent.GetChild(i);
                if (c.name == name) return c;
                Transform d = FindDeepChild(c, name);
                if (d != null) return d;
            }
            return null;
        }
    }
}
