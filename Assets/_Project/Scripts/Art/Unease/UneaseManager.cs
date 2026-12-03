using System;
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA
{
    [Serializable]
    public struct StageDecayMapping
    {
        [Tooltip("Índice numérico de la etapa (ej. 0 = Scene1_House_Hermosillo).")]
        public int stageIndex;
        [Tooltip("Nombre opcional de la etapa para coincidencia legible (ej. Scene1_House_Hermosillo).")]
        public string stageName;
        public DecayProfileSO decayProfile;
        [Tooltip("Si es true, aplica el perfil de golpe al cargar escena; si es false, interpola suavemente.")]
        public bool snapImmediately;
        [Tooltip("Techo máximo de Decay permitido en esta etapa (ej. 0.08 en Escena 1).")]
        [Range(0f, 1f)] public float maxAllowedDecayInStage;
    }

    /// <summary>
    /// Orquestador de inquietud ambiental (Unease) conectado a Chapter1GameDirector y GlobalDecayController.
    /// Aplica transiciones con fade gradual fuera de vista y cancela si el jugador vuelve a mirar.
    /// </summary>
    public class UneaseManager : MonoBehaviour
    {
        public static UneaseManager Instance { get; private set; }

        private struct ActiveEventTransition
        {
            public UneaseEventSO Event;
            public List<UneaseAnchor> Anchors;
        }

        [Header("Referencias")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private AudioSource sfxAudioSource;
        [Tooltip("Capas que bloquean línea de vista (ej. Default/Walls/Doors; excluir Triggers y Player).")]
        [SerializeField] private LayerMask occlusionMask = ~0;

        [Header("Evaluación de Visibilidad")]
        [Range(0.05f, 1.0f)]
        [SerializeField] private float visibilityCheckInterval = 0.25f;
        [SerializeField] private float maxCheckDistance = 35f;

        [Header("Mapeo por Etapa del Capítulo 1")]
        [SerializeField] private StageDecayMapping[] stageMappings;

        [Header("Cola de Eventos Activos")]
        [SerializeField] private List<UneaseEventSO> scheduledEvents = new List<UneaseEventSO>();

        private readonly Dictionary<string, UneaseAnchor> anchorsById = new Dictionary<string, UneaseAnchor>();
        private readonly Dictionary<string, float> lastTriggerTimeByEventId = new Dictionary<string, float>();
        private readonly HashSet<string> completedOneShots = new HashSet<string>();
        private readonly List<UneaseEventSO> pendingQueue = new List<UneaseEventSO>();
        private readonly List<ActiveEventTransition> activeTransitions = new List<ActiveEventTransition>();

        private float checkTimer = 0f;
        private float currentStageMaxDecay = 1.0f;

        public float CurrentStageMaxDecay => currentStageMaxDecay;
        public int PendingQueueCount => pendingQueue.Count;
        public int ActiveTransitionCount => activeTransitions.Count;

        public event Action<UneaseEventSO> OnUneaseEventExecuted;
        public event Action<UneaseEventSO> OnUneaseEventCancelled;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            if (playerCamera == null) playerCamera = Camera.main;
            RefreshAnchorsInScene();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            TickActiveTransitions(Time.deltaTime);

            if (pendingQueue.Count == 0 && activeTransitions.Count == 0) return;

            checkTimer += Time.deltaTime;
            if (checkTimer < visibilityCheckInterval) return;
            checkTimer = 0f;

            EvaluateStepNow();
        }

        public void RegisterAnchor(UneaseAnchor anchor)
        {
            if (anchor == null || string.IsNullOrEmpty(anchor.AnchorId)) return;
            anchorsById[anchor.AnchorId] = anchor;
        }

        public void UnregisterAnchor(UneaseAnchor anchor)
        {
            if (anchor == null || string.IsNullOrEmpty(anchor.AnchorId)) return;
            if (anchorsById.TryGetValue(anchor.AnchorId, out UneaseAnchor current) && current == anchor)
            {
                anchorsById.Remove(anchor.AnchorId);
            }
        }

        public void SetPlayerCamera(Camera cam)
        {
            playerCamera = cam;
        }

        public void SetStageMappings(StageDecayMapping[] mappings)
        {
            stageMappings = mappings;
        }

        public void InitializeForTest(Camera cam, LayerMask mask)
        {
            Instance = this;
            playerCamera = cam;
            occlusionMask = mask;
        }

        /// <summary>
        /// Notificado de forma desacoplada (índice y nombre opcional de etapa).
        /// </summary>
        public void NotifyStageChanged(int stageIndex, string stageName = null)
        {
            bool isHouseStage = stageIndex == 0 || stageName == "Scene1_House_Hermosillo";
            currentStageMaxDecay = isHouseStage ? 0.08f : 1.0f;

            if (stageMappings == null) return;
            for (int i = 0; i < stageMappings.Length; i++)
            {
                bool matchesName = !string.IsNullOrEmpty(stageName) && stageMappings[i].stageName == stageName;
                bool matchesIndex = string.IsNullOrEmpty(stageMappings[i].stageName) && stageMappings[i].stageIndex == stageIndex;
                if (matchesName || matchesIndex)
                {
                    currentStageMaxDecay = stageMappings[i].maxAllowedDecayInStage;
                    if (stageMappings[i].decayProfile != null && GlobalDecayController.Instance != null)
                    {
                        GlobalDecayController.Instance.TransitionToProfile(
                            stageMappings[i].decayProfile,
                            stageMappings[i].snapImmediately
                        );
                    }
                    break;
                }
            }
        }

        public bool QueueEvent(UneaseEventSO uneaseEvent)
        {
            if (uneaseEvent == null) return false;
            if (!CanEvaluateEvent(uneaseEvent)) return false;

            if (!pendingQueue.Contains(uneaseEvent))
            {
                pendingQueue.Add(uneaseEvent);
                return true;
            }
            return false;
        }

        public void TriggerEventById(string eventId)
        {
            if (string.IsNullOrEmpty(eventId)) return;

            for (int i = 0; i < scheduledEvents.Count; i++)
            {
                UneaseEventSO evt = scheduledEvents[i];
                if (evt != null && evt.EventId == eventId)
                {
                    QueueEvent(evt);
                    return;
                }
            }
        }

        /// <summary>
        /// Ejecuta un ciclo determinista de evaluación (también usado por tests EditMode).
        /// </summary>
        public void EvaluateStepNow(float? overrideDeltaTime = null)
        {
            if (playerCamera == null) playerCamera = Camera.main;
            if (playerCamera != null)
            {
                OffscreenVisibilityUtility.UpdateFrustumPlanes(playerCamera);
            }

            // 1. Verificar si el jugador volvió a mirar algún anchor en plena transición
            for (int i = activeTransitions.Count - 1; i >= 0; i--)
            {
                ActiveEventTransition active = activeTransitions[i];
                if (active.Event == null)
                {
                    activeTransitions.RemoveAt(i);
                    continue;
                }

                if (active.Event.CancelIfPlayerLooksDuringTransition && IsAnyAnchorListVisible(active.Anchors))
                {
                    for (int a = 0; a < active.Anchors.Count; a++)
                    {
                        if (active.Anchors[a] != null) active.Anchors[a].CancelTransition();
                    }
                    activeTransitions.RemoveAt(i);
                    OnUneaseEventCancelled?.Invoke(active.Event);
                }
            }

            // 2. Evaluar eventos en cola
            for (int i = pendingQueue.Count - 1; i >= 0; i--)
            {
                UneaseEventSO evt = pendingQueue[i];
                if (evt == null || !CanEvaluateEvent(evt))
                {
                    pendingQueue.RemoveAt(i);
                    continue;
                }

                if (evt.RequirePlayerNotLooking && IsAnyEventAnchorVisible(evt))
                {
                    continue;
                }

                BeginEventTransition(evt);
                pendingQueue.RemoveAt(i);
            }

            // 3. Si se simuló un delta explícito (tests EditMode), avanzar las transiciones activas este paso
            if (overrideDeltaTime.HasValue && overrideDeltaTime.Value > 0f)
            {
                TickActiveTransitions(overrideDeltaTime.Value);
            }
        }

        public bool CanEvaluateEvent(UneaseEventSO evt)
        {
            if (evt == null) return false;

            if (evt.OneShot && completedOneShots.Contains(evt.EventId))
            {
                return false;
            }

            if (lastTriggerTimeByEventId.TryGetValue(evt.EventId, out float lastTime))
            {
                if (Time.time - lastTime < evt.CooldownSeconds)
                {
                    return false;
                }
            }

            float globalDecay = GlobalDecayController.Instance != null ? GlobalDecayController.Instance.CurrentDecayLevel : 0f;
            return globalDecay >= evt.MinGlobalDecay && globalDecay <= evt.MaxGlobalDecay;
        }

        private void RefreshAnchorsInScene()
        {
            anchorsById.Clear();
            UneaseAnchor[] found = FindObjectsByType<UneaseAnchor>(FindObjectsInactive.Include);
            for (int i = 0; i < found.Length; i++)
            {
                RegisterAnchor(found[i]);
            }
        }

        private void TickActiveTransitions(float deltaTime)
        {
            if (activeTransitions.Count == 0) return;

            for (int i = activeTransitions.Count - 1; i >= 0; i--)
            {
                ActiveEventTransition active = activeTransitions[i];
                bool allDone = true;

                for (int a = 0; a < active.Anchors.Count; a++)
                {
                    UneaseAnchor anchor = active.Anchors[a];
                    if (anchor != null && !anchor.TickTransition(deltaTime))
                    {
                        allDone = false;
                    }
                }

                if (allDone)
                {
                    FinalizeEventCommit(active.Event);
                    activeTransitions.RemoveAt(i);
                }
            }
        }

        private bool IsAnyEventAnchorVisible(UneaseEventSO evt)
        {
            if (playerCamera == null || evt.Actions == null) return false;

            for (int i = 0; i < evt.Actions.Length; i++)
            {
                string id = evt.Actions[i].targetAnchorId;
                if (string.IsNullOrEmpty(id)) continue;

                if (anchorsById.TryGetValue(id, out UneaseAnchor anchor) && anchor != null)
                {
                    if (OffscreenVisibilityUtility.IsBoundsVisibleToCamera(
                        playerCamera,
                        anchor.GetVisibilityBounds(),
                        occlusionMask,
                        maxCheckDistance,
                        useCachedPlanes: true,
                        ignoredSelfRoot: anchor.VisibilityRootTransform))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private bool IsAnyAnchorListVisible(List<UneaseAnchor> anchors)
        {
            if (playerCamera == null || anchors == null) return false;

            for (int i = 0; i < anchors.Count; i++)
            {
                UneaseAnchor anchor = anchors[i];
                if (anchor == null) continue;

                if (OffscreenVisibilityUtility.IsBoundsVisibleToCamera(
                    playerCamera,
                    anchor.GetVisibilityBounds(),
                    occlusionMask,
                    maxCheckDistance,
                    useCachedPlanes: true,
                    ignoredSelfRoot: anchor.VisibilityRootTransform))
                {
                    return true;
                }
            }

            return false;
        }

        private void BeginEventTransition(UneaseEventSO evt)
        {
            List<UneaseAnchor> touchedAnchors = new List<UneaseAnchor>();

            if (evt.Actions != null)
            {
                for (int i = 0; i < evt.Actions.Length; i++)
                {
                    UneaseActionEntry entry = evt.Actions[i];
                    if (anchorsById.TryGetValue(entry.targetAnchorId, out UneaseAnchor anchor) && anchor != null)
                    {
                        anchor.BeginTransition(entry.actionType, entry.floatParameter, evt.TransitionDuration);
                        if (anchor.IsTransitioning)
                        {
                            touchedAnchors.Add(anchor);
                        }
                    }
                }
            }

            if (evt.SfxClip != null && sfxAudioSource != null)
            {
                sfxAudioSource.PlayOneShot(evt.SfxClip, evt.SfxVolume);
            }

            if (touchedAnchors.Count == 0)
            {
                FinalizeEventCommit(evt);
            }
            else
            {
                activeTransitions.Add(new ActiveEventTransition
                {
                    Event = evt,
                    Anchors = touchedAnchors
                });
            }
        }

        private void FinalizeEventCommit(UneaseEventSO evt)
        {
            if (evt == null) return;

            lastTriggerTimeByEventId[evt.EventId] = Time.time;
            if (evt.OneShot)
            {
                completedOneShots.Add(evt.EventId);
            }

            if (GlobalDecayController.Instance != null)
            {
                if (Mathf.Abs(evt.DeltaGlobalDecay) > 0.0001f)
                {
                    float nextTarget = Mathf.Min(
                        currentStageMaxDecay,
                        GlobalDecayController.Instance.TargetDecayLevel + evt.DeltaGlobalDecay
                    );
                    GlobalDecayController.Instance.SetTargetDecay(nextTarget);
                }

                if (!string.IsNullOrEmpty(evt.TargetZoneId) && Mathf.Abs(evt.DeltaZoneDecay) > 0.0001f)
                {
                    DecayZone zone = GlobalDecayController.Instance.FindZone(evt.TargetZoneId);
                    if (zone != null)
                    {
                        zone.AddZoneDecay(evt.DeltaZoneDecay);
                    }
                }
            }

            if (evt.TriggerVhsGlitchIfEquipped
                && VideoCameraEventsBridge.CurrentProvider != null
                && VideoCameraEventsBridge.CurrentProvider.IsCameraEquipped)
            {
                VideoCameraEventsBridge.CurrentProvider.TriggerGlitchSpike(evt.GlitchIntensity, evt.GlitchDuration);
            }

            OnUneaseEventExecuted?.Invoke(evt);
        }
    }
}
