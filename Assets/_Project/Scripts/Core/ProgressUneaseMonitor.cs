using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Monitor de eventos sutiles de Unease disparados por PROGRESO (sin timers)
    /// y verificando siempre que el foco o ancla esté fuera de vista del jugador.
    /// </summary>
    public sealed class ProgressUneaseMonitor : MonoBehaviour
    {
        [Header("Fuentes Ambientales Mutables")]
        [SerializeField] private AudioSource clockAudioSource;
        [SerializeField] private AudioSource fridgeAudioSource;

        [Header("Eventos de Ancla Offscreen")]
        [SerializeField] private UneaseEventSO hallwayDoorAjarEvent;
        [SerializeField] private UneaseEventSO objectShiftEvent;

        private readonly HashSet<string> visitedRooms = new HashSet<string>();
        private bool clockCutTriggered;
        private bool fridgeDipTriggered;
        private bool doorAjarTriggered;
        private bool propShiftTriggered;

        public void Configure(AudioSource clock, AudioSource fridge, UneaseEventSO doorEvent, UneaseEventSO propEvent)
        {
            clockAudioSource = clock;
            fridgeAudioSource = fridge;
            hallwayDoorAjarEvent = doorEvent;
            objectShiftEvent = propEvent;
        }

        private void OnEnable()
        {
            if (NarrativeFlags.Instance != null)
            {
                NarrativeFlags.Instance.OnFlagChanged += HandleFlagChanged;
            }
        }

        private void OnDisable()
        {
            if (NarrativeFlags.Instance != null)
            {
                NarrativeFlags.Instance.OnFlagChanged -= HandleFlagChanged;
            }
        }

        public void NotifyRoomVisited(string roomId)
        {
            if (string.IsNullOrEmpty(roomId)) return;
            if (!visitedRooms.Add(roomId)) return;

            NarrativeFlags.EnsureInstance().SetInt("rooms_visited", visitedRooms.Count);
            EvaluateProgressAnomalies();
        }

        private void HandleFlagChanged(string key)
        {
            EvaluateProgressAnomalies();
        }

        public void EvaluateProgressAnomalies()
        {
            NarrativeFlags flags = NarrativeFlags.Instance;
            if (flags == null) return;

            int packedCount = flags.GetInt("packed_count", 0);
            int roomsCount = flags.GetInt("rooms_visited", 0);
            bool packedAll = flags.HasFlag("packed_all");

            // 1. El tictac del reloj se corta un instante al empacar el primer objeto (si no se está mirando directo al reloj)
            if (!clockCutTriggered && packedCount >= 1 && IsTargetOffscreen(clockAudioSource != null ? clockAudioSource.transform : null))
            {
                clockCutTriggered = true;
                StartCoroutine(CutAndRestoreAudioRoutine(clockAudioSource, 0.70f));
            }

            // 2. El refri se apaga breve momento y regresa al llevar >= 2 objetos empacados
            if (!fridgeDipTriggered && packedCount >= 2 && IsTargetOffscreen(fridgeAudioSource != null ? fridgeAudioSource.transform : null))
            {
                fridgeDipTriggered = true;
                StartCoroutine(CutAndRestoreAudioRoutine(fridgeAudioSource, 1.55f));
            }

            // 3. Una puerta del pasillo queda entreabierta al explorar >= 3 zonas (offscreen gestionado por UneaseManager)
            if (!doorAjarTriggered && (roomsCount >= 3 || packedCount >= 3) && hallwayDoorAjarEvent != null && UneaseManager.Instance != null)
            {
                if (UneaseManager.Instance.QueueEvent(hallwayDoorAjarEvent))
                {
                    doorAjarTriggered = true;
                }
            }

            // 4. Un objeto cambia levemente de lugar tras completar equipaje (offscreen gestionado por UneaseManager)
            if (!propShiftTriggered && packedAll && objectShiftEvent != null && UneaseManager.Instance != null)
            {
                if (UneaseManager.Instance.QueueEvent(objectShiftEvent))
                {
                    propShiftTriggered = true;
                }
            }
        }

        private static bool IsTargetOffscreen(Transform target)
        {
            if (target == null) return true;
            Camera cam = Camera.main;
            if (cam == null) return true;

            OffscreenVisibilityUtility.UpdateFrustumPlanes(cam);
            return !OffscreenVisibilityUtility.IsBoundsVisibleToCamera(
                cam,
                new Bounds(target.position, Vector3.one * 0.6f),
                ~0,
                30f,
                useCachedPlanes: true,
                ignoredSelfRoot: target);
        }

        private static IEnumerator CutAndRestoreAudioRoutine(AudioSource src, float silenceSeconds)
        {
            if (src == null) yield break;
            float prevVolume = src.volume;
            bool wasPlaying = src.isPlaying;
            if (!wasPlaying) yield break;

            src.Pause();
            yield return new WaitForSeconds(silenceSeconds);
            if (src != null)
            {
                src.volume = prevVolume;
                src.UnPause();
            }
        }
    }
}
