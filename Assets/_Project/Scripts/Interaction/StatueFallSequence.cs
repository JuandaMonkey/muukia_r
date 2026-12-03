using System.Collections;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>Caída legible y no letal de la estatua repuesta, activada al acercarse Gustavo.</summary>
    public sealed class StatueFallSequence : MonoBehaviour
    {
        [SerializeField] private StatuePresentStateSO presentState;
        [SerializeField] private Transform statuePivot;
        [SerializeField] private GameObject statueVisual;
        [SerializeField] private float fallDuration = 2.4f;
        [SerializeField] private float fallAngle = 78f;
        [SerializeField] private string objectiveId = "ch01_s5_crash";
        private bool started;

        public void Configure(StatuePresentStateSO state, Transform pivot, GameObject visual)
        {
            presentState = state;
            statuePivot = pivot;
            statueVisual = visual;
        }

        private void Start()
        {
            if (presentState != null && presentState.Mode == StatuePresentMode.BrokenEmptyPedestal && statueVisual != null)
                statueVisual.SetActive(false);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player") || started) return;
            started = true;
            if (presentState == null || presentState.FallsDuringCrashScene)
                StartCoroutine(FallRoutine());
            else
                CompleteBeat();
        }

        private IEnumerator FallRoutine()
        {
            if (statuePivot == null) { CompleteBeat(); yield break; }
            Quaternion initial = statuePivot.localRotation;
            Quaternion fallen = initial * Quaternion.Euler(0f, 0f, fallAngle);
            float elapsed = 0f;
            while (elapsed < fallDuration)
            {
                elapsed += Time.deltaTime;
                float eased = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / fallDuration));
                statuePivot.localRotation = Quaternion.Slerp(initial, fallen, eased);
                yield return null;
            }
            statuePivot.localRotation = fallen;
            CompleteBeat();
        }

        private void CompleteBeat()
        {
            ObjectiveSystem.EnsureInstance().CompleteObjective(objectiveId, autoActivateNext: false);
            SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_CRASH, "ch01_s5_statue_fell");
        }
    }
}
