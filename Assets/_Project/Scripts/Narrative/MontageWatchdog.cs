using UnityEngine;
using UnityEngine.Playables;

namespace MUUKIA
{
    /// <summary>
    /// Watchdog anti-congelamiento de MONTAGE_01:
    /// si el tiempo efectivo no avanza durante 3 s reales (con timeScale &gt; 0 y sin pausa),
    /// registra diagnóstico completo y fuerza avance seguro al siguiente plano o a CH01_01_Home.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MontageWatchdog : MonoBehaviour
    {
        [SerializeField] private float stallThresholdSeconds = 3.0f;

        private MontageDirector director;
        private PlayableDirector playableDirector;
        private float lastObservedTime = -1f;
        private float stallAccumulated;
        private int recoveryCount;

        public bool WasTriggered { get; private set; }

        public void Configure(MontageDirector dir, PlayableDirector pd)
        {
            director = dir;
            playableDirector = pd;
            lastObservedTime = -1f;
            stallAccumulated = 0f;
            recoveryCount = 0;
            WasTriggered = false;
        }

        private void Update()
        {
            if (director == null || director.IsFinished) return;
            if (PauseMenuController.IsPaused || Time.timeScale <= 0.001f)
            {
                stallAccumulated = 0f;
                return;
            }

            float current = director.ElapsedTime;
            if (lastObservedTime < 0f)
            {
                lastObservedTime = current;
                return;
            }

            if (Mathf.Abs(current - lastObservedTime) > 0.01f)
            {
                lastObservedTime = current;
                stallAccumulated = 0f;
                return;
            }

            stallAccumulated += Time.unscaledDeltaTime;
            if (stallAccumulated < stallThresholdSeconds) return;

            stallAccumulated = 0f;
            WasTriggered = true;
            recoveryCount++;

            string pdState = playableDirector != null ? playableDirector.state.ToString() : "null";
            string pdAsset = playableDirector != null && playableDirector.playableAsset != null ? playableDirector.playableAsset.name : "null";
            Debug.LogError(
                $"[MUUKIA MontageWatchdog] Bloqueo detectado ({stallThresholdSeconds:F1}s sin avance). " +
                $"shot={director.CurrentShotId}, elapsed={current:F2}s, timeScale={Time.timeScale:F2}, " +
                $"pdState={pdState}, asset={pdAsset}, isPaused={PauseMenuController.IsPaused}. " +
                $"Forzando avance seguro (#{recoveryCount}).");

            if (recoveryCount >= 3 || current >= director.TimelineDuration - 1f)
            {
                director.CompleteMontageImmediately();
            }
            else
            {
                director.ForceAdvanceToNextShot();
            }
        }
    }
}
