using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MUUKIA
{
    /// <summary>
    /// Sistema de puntos de control que sincroniza escena, SpawnPoint,
    /// NarrativeFlags, ObjectiveSystem y ClueSystem con SaveSystem.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CheckpointSystem : MonoBehaviour
    {
        public static CheckpointSystem Instance { get; private set; }

        private SaveData pendingRestoreData;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            EnsureInstance();
        }

        public static CheckpointSystem EnsureInstance()
        {
            if (Instance != null) return Instance;

            GameObject go = new GameObject("[MUUKIA] CheckpointSystem");
            DontDestroyOnLoad(go);
            return go.AddComponent<CheckpointSystem>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void ResetAllProgress()
        {
            pendingRestoreData = null;
            SaveSystem.DeleteSave();

            if (NarrativeFlags.Instance != null) NarrativeFlags.Instance.ClearAll();
            if (ObjectiveSystem.Instance != null) ObjectiveSystem.Instance.ClearAll();
            if (ClueSystem.Instance != null) ClueSystem.Instance.ClearAll();
            if (DiarySystem.Instance != null) DiarySystem.Instance.ClearAll();
        }

        public void QueueRestore(SaveData data)
        {
            pendingRestoreData = data;
        }

        public void ApplyPendingRestoreIfMatches(string loadedSceneName, Transform playerTransform = null)
        {
            if (pendingRestoreData == null || pendingRestoreData.sceneName != loadedSceneName)
            {
                return;
            }

            SaveData data = pendingRestoreData;
            pendingRestoreData = null;

            RestoreSystemsState(data);
            TryPlacePlayerAtSavedSpawn(data.spawnPointId, playerTransform);
        }

        public void SaveCheckpoint(string spawnPointId = "")
        {
            string activeScene = SceneManager.GetActiveScene().name;
            if (!SaveSystem.IsCheckpointScene(activeScene)) return;

            SaveData data = CaptureCurrentState(activeScene, spawnPointId);
            SaveSystem.WriteSaveData(data);
        }

        public SaveData CaptureCurrentState(string sceneName, string spawnPointId = "")
        {
            var data = new SaveData
            {
                version = SaveSystem.CurrentVersion,
                sceneName = sceneName,
                spawnPointId = spawnPointId ?? string.Empty,
                sectionTitle = SaveSystem.GetSectionTitle(sceneName),
                savedAtUtc = System.DateTime.UtcNow.ToString("o")
            };

            if (NarrativeFlags.Instance != null)
            {
                data.narrativeFlags = NarrativeFlags.Instance.ExportSnapshot();
            }

            if (ObjectiveSystem.Instance != null)
            {
                ObjectiveSystem.Instance.ExportState(
                    out data.activePrimaryObjectiveId,
                    out data.activeObjectiveIds,
                    out data.completedObjectiveIds);
            }

            if (ClueSystem.Instance != null)
            {
                data.discoveredClueIds = ClueSystem.Instance.ExportDiscoveredIds();
            }

            if (DiarySystem.Instance != null)
            {
                data.diaryEntryIds = DiarySystem.Instance.ExportEntryIds();
            }

            EvidenceRecorder recorder = FindAnyObjectByType<EvidenceRecorder>();
            if (recorder != null)
            {
                data.recordedEvidenceIds = recorder.ExportRecordedIds();
            }

            BatterySystem battery = FindAnyObjectByType<BatterySystem>();
            if (battery != null)
            {
                data.batteryLevel = battery.CurrentCharge;
                data.reserveBatteries = battery.ReserveBatteries;
            }

            return data;
        }

        private static void RestoreSystemsState(SaveData data)
        {
            if (data == null) return;

            NarrativeFlags.EnsureInstance().ImportSnapshot(data.narrativeFlags);
            ObjectiveSystem.EnsureInstance().ImportState(
                data.activePrimaryObjectiveId,
                data.activeObjectiveIds,
                data.completedObjectiveIds);
            ClueSystem.EnsureInstance().ImportDiscoveredIds(data.discoveredClueIds);
            DiarySystem.EnsureInstance().ImportEntryIds(data.diaryEntryIds);

            EvidenceRecorder recorder = FindAnyObjectByType<EvidenceRecorder>();
            if (recorder != null)
            {
                recorder.ImportRecordedIds(data.recordedEvidenceIds);
            }

            BatterySystem battery = FindAnyObjectByType<BatterySystem>();
            if (battery != null && data.version >= 3)
            {
                battery.ImportState(data.batteryLevel, data.reserveBatteries);
            }
        }

        private static void TryPlacePlayerAtSavedSpawn(string spawnPointId, Transform playerTransform)
        {
            if (string.IsNullOrEmpty(spawnPointId)) return;

            if (playerTransform == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) playerTransform = player.transform;
            }

            if (playerTransform == null) return;

            SpawnPoint[] spawns = FindObjectsByType<SpawnPoint>();
            for (int i = 0; i < spawns.Length; i++)
            {
                if (spawns[i] != null && spawns[i].name == spawnPointId)
                {
                    spawns[i].Spawn(playerTransform);
                    return;
                }
            }
        }
    }
}
