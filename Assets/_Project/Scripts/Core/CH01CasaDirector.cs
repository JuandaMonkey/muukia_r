using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MUUKIA
{
    /// <summary>
    /// Orquesta el flujo completo de Escena 1 ("CH01_Casa" — Hermosillo, mañana):
    /// 1) Fade desde negro + título de ubicación ("Hermosillo, Sonora — Mañana")
    /// 2) Exploración no lineal + objetivo "Terminar de preparar el equipaje" (desbloquea cámara)
    /// 3) Objetivo "Ir con mamá" + diálogo canon Parte 1 -> "Acomodar medicamentos" -> Parte 2 + flag padre
    /// 4) Objetivo "Salir al auto" -> fade a negro + "Capítulo 1: El regreso" + guardado de checkpoint
    /// </summary>
    public sealed class CH01CasaDirector : MonoBehaviour
    {
        public static CH01CasaDirector Instance { get; private set; }

        [Header("Tablas y Definiciones ScriptableObject")]
        [SerializeField] private TextTableSO masterTextTable;
        [SerializeField] private DecayProfileSO houseCleanDecayProfile;
        [SerializeField] private ObjectiveDefinitionSO objPackGear;
        [SerializeField] private ObjectiveDefinitionSO objGoToMother;
        [SerializeField] private ObjectiveDefinitionSO objArrangeMeds;
        [SerializeField] private ObjectiveDefinitionSO objTakeKeys;
        [SerializeField] private ObjectiveDefinitionSO objGoToCar;

        [Header("Referencias de Escena")]
        [SerializeField] private MotherNPC motherNPC;
        [SerializeField] private ProgressUneaseMonitor uneaseMonitor;
        [SerializeField] private CanvasGroup fadeOverlayGroup;
        [SerializeField] private CanvasGroup titleBannerGroup;
        [SerializeField] private TMP_Text titleBannerText;

        [Header("Audio Cierre")]
        [SerializeField] private AudioSource sceneSfxSource;
        [SerializeField] private AudioClip carBoardClip;

        private PlayerLook cachedPlayerLook;
        private Coroutine audioDuckCoroutine;
        private System.Collections.Generic.Dictionary<AudioSource, float> duckedBaselineVolumes;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            if (masterTextTable != null)
            {
                TextLookup.RegisterTable(masterTextTable);
            }
        }

        private void OnDestroy()
        {
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.OnBeatCueTriggered -= HandleDialogueBeatCue;
            }
            if (Instance == this) Instance = null;
        }

        public void Configure(
            TextTableSO table,
            DecayProfileSO cleanDecay,
            ObjectiveDefinitionSO packObj,
            ObjectiveDefinitionSO motherObj,
            ObjectiveDefinitionSO medsObj,
            ObjectiveDefinitionSO carObj,
            MotherNPC mother,
            ProgressUneaseMonitor unease,
            CanvasGroup fadeGroup,
            CanvasGroup bannerGroup,
            TMP_Text bannerText,
            AudioSource sfxSrc,
            AudioClip carClip)
        {
            masterTextTable = table;
            houseCleanDecayProfile = cleanDecay;
            objPackGear = packObj;
            objGoToMother = motherObj;
            objArrangeMeds = medsObj;
            objGoToCar = carObj;
            motherNPC = mother;
            uneaseMonitor = unease;
            fadeOverlayGroup = fadeGroup;
            titleBannerGroup = bannerGroup;
            titleBannerText = bannerText;
            sceneSfxSource = sfxSrc;
            carBoardClip = carClip;
        }

        private IEnumerator Start()
        {
            Time.timeScale = 1f;

            if (GlobalDecayController.Instance != null && houseCleanDecayProfile != null)
            {
                GlobalDecayController.Instance.TransitionToProfile(houseCleanDecayProfile, immediate: true);
            }

            if (UneaseManager.Instance != null)
            {
                UneaseManager.Instance.NotifyStageChanged(0, "Scene1_House_Hermosillo");
            }

            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.OnBeatCueTriggered += HandleDialogueBeatCue;
            }

            if (AudioSettingsService.Instance != null)
            {
                AudioSettingsService.Instance.ApplyVolumes();
                AudioSettingsService.Instance.RouteSceneAudioSources();
            }

            if (fadeOverlayGroup != null) fadeOverlayGroup.alpha = 1f;
            if (titleBannerGroup != null) titleBannerGroup.alpha = 0f;

            yield return null;
            yield return StartCoroutine(FadeGroup(fadeOverlayGroup, 0f, 1.35f));

            StartCoroutine(ShowBannerRoutine(TextLookup.Resolve("ch01.s1.location", masterTextTable), 4.0f));

            // Inicia objetivo principal de equipaje si no fue ya completado en restore
            ObjectiveSystem objectives = ObjectiveSystem.EnsureInstance();
            if (!objectives.IsObjectiveCompleted(objPackGear != null ? objPackGear.ObjectiveId : "ch01_s1_pack_gear"))
            {
                if (objPackGear != null) objectives.ActivateObjective(objPackGear, setAsPrimary: true);
            }

            // Garantiza que ningún estado residual de niño persista y registra el checkpoint de inicio de CH01
            InventoryFlags.SetFlag(PrologueMetrics.FlagObstacle2Cleared, false);
            bool hasLaterSave = SaveSystem.TryLoad(out SaveData existingSave)
                             && !string.IsNullOrEmpty(existingSave.sceneName)
                             && existingSave.sceneName != SceneTransitionManager.SCENE_PR01_CASA
                             && existingSave.sceneName != SceneTransitionManager.SCENE_PR02_AUTOBUS
                             && existingSave.sceneName != SceneTransitionManager.SCENE_PR03_RESTOS
                             && existingSave.sceneName != SceneTransitionManager.SCENE_MONTAGE_01;
            if (!hasLaterSave)
            {
                CheckpointSystem.EnsureInstance().SaveCheckpoint("SpawnPoint_Casa");
                SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_HOME, "SpawnPoint_Casa");
            }
        }

        public void NotifyPackItemCollected(string flagKey)
        {
            NarrativeFlags flags = NarrativeFlags.Instance;
            if (flags == null) return;

            bool allPacked = flags.HasFlag("packed_shirts")
                          && flags.HasFlag("packed_camcorder")
                          && flags.HasFlag("packed_chargers")
                          && flags.HasFlag("packed_notebooks")
                          && flags.HasFlag("packed_reporter_kit");

            if (allPacked && !flags.HasFlag("packed_all"))
            {
                flags.SetFlag("packed_all", true);
                ObjectiveSystem objectives = ObjectiveSystem.EnsureInstance();
                if (objPackGear != null) objectives.CompleteObjective(objPackGear, autoActivateNext: false);
                if (objGoToMother != null) objectives.ActivateObjective(objGoToMother, setAsPrimary: true);
            }

            if (uneaseMonitor != null) uneaseMonitor.EvaluateProgressAnomalies();
        }

        public void StartMotherConversationPart1()
        {
            if (motherNPC == null) return;

            ObjectiveSystem objectives = ObjectiveSystem.EnsureInstance();
            if (objGoToMother != null) objectives.CompleteObjective(objGoToMother, autoActivateNext: false);

            motherNPC.TriggerFullHouseDialogue(() =>
            {
                if (motherNPC != null && motherNPC.LookAt != null) motherNPC.LookAt.SetLookDown(false);
                if (motherNPC != null) motherNPC.WalkOutToCar();

                NarrativeFlags.EnsureInstance().SetFlag("ch01_s1_ready_car", true);
                bool hasKeys = NarrativeFlags.Instance != null && NarrativeFlags.Instance.HasFlag(KeysInteractable.FlagKeysTaken);
                if (!hasKeys && objTakeKeys != null)
                {
                    ObjectiveSystem.EnsureInstance().ActivateObjective(objTakeKeys, setAsPrimary: true);
                }
                else if (objGoToCar != null)
                {
                    ObjectiveSystem.EnsureInstance().ActivateObjective(objGoToCar, setAsPrimary: true);
                }
            }, HandleDialogueBeatCue);
        }

        public void NotifyKeysTaken()
        {
            ObjectiveSystem objectives = ObjectiveSystem.EnsureInstance();
            if (objTakeKeys != null) objectives.CompleteObjective(objTakeKeys, autoActivateNext: false);

            bool readyCar = NarrativeFlags.Instance != null && NarrativeFlags.Instance.HasFlag("ch01_s1_ready_car");
            if (readyCar && objGoToCar != null)
            {
                objectives.ActivateObjective(objGoToCar, setAsPrimary: true);
            }
        }

        public void NotifyMedicationsArranged()
        {
            ObjectiveSystem objectives = ObjectiveSystem.EnsureInstance();
            if (objArrangeMeds != null) objectives.CompleteObjective(objArrangeMeds, autoActivateNext: false);

            if (motherNPC != null && motherNPC.LookAt != null)
            {
                motherNPC.LookAt.SetLookDown(false);
            }
        }

        public void CompleteSceneAndDriveOff()
        {
            StartCoroutine(EndingSequenceRoutine());
        }

        private IEnumerator EndingSequenceRoutine()
        {
            if (objGoToCar != null)
            {
                ObjectiveSystem.EnsureInstance().CompleteObjective(objGoToCar, autoActivateNext: false);
                ObjectiveSystem.EnsureInstance().HidePrimaryObjective();
            }

            if (GustavoController.Instance != null)
            {
                GustavoController.Instance.LockPlayerForCutscene(true, hideHUD: true);
            }

            if (sceneSfxSource != null && carBoardClip != null)
            {
                sceneSfxSource.PlayOneShot(carBoardClip, 0.85f);
            }

            yield return StartCoroutine(FadeGroup(fadeOverlayGroup, 1f, 1.4f));

            CheckpointSystem.EnsureInstance().SaveCheckpoint("SpawnPoint_Casa");
            SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_HOME, "SpawnPoint_Casa");

            yield return StartCoroutine(ShowBannerRoutine(TextLookup.Resolve("ch01.s1.chapter_card", masterTextTable), 3.4f));
            yield return new WaitForSeconds(0.4f);

            string nextScene = SceneTransitionManager.SCENE_CH01_CLINIC;
            if (Application.CanStreamedLevelBeLoaded(nextScene))
            {
                if (SceneTransitionManager.Instance != null)
                {
                    SceneTransitionManager.Instance.TransitionToScene(nextScene, 0.8f);
                }
                else
                {
                    UnityEngine.SceneManagement.SceneManager.LoadScene(nextScene);
                }
            }
            else
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                UnityEngine.SceneManagement.SceneManager.LoadScene(SceneTransitionManager.SCENE_MAIN_MENU);
            }
        }

        private void HandleDialogueBeatCue(string cueId)
        {
            if (string.IsNullOrEmpty(cueId)) return;

            switch (cueId)
            {
                case "mother_look_down":
                    if (motherNPC != null && motherNPC.LookAt != null) motherNPC.LookAt.SetLookDown(true);
                    break;

                case "mother_look_up":
                    if (motherNPC != null && motherNPC.LookAt != null) motherNPC.LookAt.SetLookDown(false);
                    break;

                case "mother_smile":
                    if (motherNPC != null && motherNPC.LookAt != null) motherNPC.LookAt.TriggerGentleSmile();
                    break;

                case "meds_wait":
                    NarrativeFlags.EnsureInstance().SetFlag("ch01_s1_ready_arrange_meds", true);
                    if (objArrangeMeds != null) ObjectiveSystem.EnsureInstance().ActivateObjective(objArrangeMeds, setAsPrimary: true);
                    break;

                case "gustavo_step_stop":
                    StartCoroutine(PauseGustavoMovementRoutine(0.8f));
                    break;

                case "audio_duck_silence":
                    StartAudioDuck(0.18f, 0.45f);
                    break;

                case "audio_restore_silence":
                    StartAudioDuck(1.0f, 0.85f);
                    break;
            }
        }

        private void StartAudioDuck(float multiplier, float duration)
        {
            if (audioDuckCoroutine != null) StopCoroutine(audioDuckCoroutine);
            audioDuckCoroutine = StartCoroutine(DuckAmbientRoutine(multiplier, duration));
        }

        private IEnumerator DuckAmbientRoutine(float targetMultiplier, float duration)
        {
            if (duckedBaselineVolumes == null)
            {
                duckedBaselineVolumes = new System.Collections.Generic.Dictionary<AudioSource, float>();
                AudioChannel[] channels = FindObjectsByType<AudioChannel>(FindObjectsInactive.Exclude);
                for (int i = 0; i < channels.Length; i++)
                {
                    if (channels[i] == null || channels[i].Channel != AudioChannel.ChannelType.Ambience) continue;
                    AudioSource src = channels[i].GetComponent<AudioSource>();
                    if (src != null) duckedBaselineVolumes[src] = src.volume;
                }
            }

            if (duckedBaselineVolumes.Count == 0) yield break;

            var startVols = new System.Collections.Generic.Dictionary<AudioSource, float>();
            foreach (var kv in duckedBaselineVolumes)
            {
                if (kv.Key != null) startVols[kv.Key] = kv.Key.volume;
            }

            float t = 0f;
            float dur = Mathf.Max(0.05f, duration);
            while (t < dur)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / dur);
                foreach (var kv in startVols)
                {
                    if (kv.Key != null && duckedBaselineVolumes.TryGetValue(kv.Key, out float baseVol))
                    {
                        kv.Key.volume = Mathf.Lerp(kv.Value, baseVol * targetMultiplier, u);
                    }
                }
                yield return null;
            }

            foreach (var kv in duckedBaselineVolumes)
            {
                if (kv.Key != null) kv.Key.volume = kv.Value * targetMultiplier;
            }
        }

        private IEnumerator PauseGustavoMovementRoutine(float seconds)
        {
            PlayerMovement move = FindAnyObjectByType<PlayerMovement>();
            if (move != null) move.enabled = false;
            yield return new WaitForSeconds(seconds);
            if (move != null) move.enabled = true;
        }

        private void AcquirePlayerLook()
        {
            if (cachedPlayerLook == null) cachedPlayerLook = FindAnyObjectByType<PlayerLook>();
        }

        private IEnumerator ShowBannerRoutine(string message, float holdSeconds)
        {
            if (titleBannerGroup == null || titleBannerText == null) yield break;

            titleBannerText.text = message;
            yield return StartCoroutine(FadeGroup(titleBannerGroup, 1f, 0.7f));
            yield return new WaitForSeconds(holdSeconds);
            yield return StartCoroutine(FadeGroup(titleBannerGroup, 0f, 0.8f));
        }

        private static IEnumerator FadeGroup(CanvasGroup group, float target, float duration)
        {
            if (group == null) yield break;
            float start = group.alpha;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                group.alpha = Mathf.Lerp(start, target, elapsed / Mathf.Max(0.01f, duration));
                yield return null;
            }
            group.alpha = target;
        }
    }
}
