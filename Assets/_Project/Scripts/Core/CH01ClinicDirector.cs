using System.Collections;
using TMPro;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Orquesta CH01_02_Clinic (guion literal §4):
    /// Gustavo acompaña a Mamá a la entrada de la clínica psiquiátrica, espera a que entre,
    /// recibe el mensaje de Ramírez en PhoneMessageUI y enciende el automóvil hacia CH01_03_Road.
    /// </summary>
    public sealed class CH01ClinicDirector : MonoBehaviour
    {
        public static CH01ClinicDirector Instance { get; private set; }

        [Header("Datos ScriptableObject")]
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private ObjectiveDefinitionSO objAccompanyMother;
        [SerializeField] private ObjectiveDefinitionSO objBoardCar;
        [SerializeField] private PhoneMessageSO ramirezPhoneMessage;

        [Header("Referencias de Escena")]
        [SerializeField] private MotherNPC motherNPC;
        [SerializeField] private PhoneMessageUI phoneMessageUI;
        [SerializeField] private CanvasGroup fadeOverlayGroup;
        [SerializeField] private CanvasGroup bannerGroup;
        [SerializeField] private TMP_Text bannerText;
        [SerializeField] private AudioSource sceneAudioSource;
        [SerializeField] private AudioClip carStartClip;

        private bool motherEnteredClinic;
        private bool messageReceived;
        private bool sceneCompleted;

        public bool CanBoardCar =>
            (ClinicSequenceDirector.Instance != null && ClinicSequenceDirector.Instance.CanBoardCar)
            || (messageReceived && !sceneCompleted);

        public void Configure(
            TextTableSO table,
            ObjectiveDefinitionSO accompanyObj,
            ObjectiveDefinitionSO carObj,
            PhoneMessageSO phoneMsg,
            MotherNPC mother,
            PhoneMessageUI phoneUi,
            CanvasGroup fadeGroup,
            CanvasGroup banGroup,
            TMP_Text banText,
            AudioSource sfxSource,
            AudioClip carClip)
        {
            textTable = table;
            objAccompanyMother = accompanyObj;
            objBoardCar = carObj;
            ramirezPhoneMessage = phoneMsg;
            motherNPC = mother;
            phoneMessageUI = phoneUi;
            fadeOverlayGroup = fadeGroup;
            bannerGroup = banGroup;
            bannerText = banText;
            sceneAudioSource = sfxSource;
            carStartClip = carClip;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            if (textTable != null) TextLookup.RegisterTable(textTable);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private IEnumerator Start()
        {
            Time.timeScale = 1f;
            if (AudioSettingsService.Instance != null)
            {
                AudioSettingsService.Instance.ApplyVolumes();
                AudioSettingsService.Instance.RouteSceneAudioSources();
            }

            if (ClinicSequenceDirector.Instance != null || FindAnyObjectByType<ClinicSequenceDirector>() != null)
            {
                yield break;
            }

            if (fadeOverlayGroup != null) fadeOverlayGroup.alpha = 1f;
            if (bannerGroup != null) bannerGroup.alpha = 0f;

            yield return null;
            yield return FadeGroup(fadeOverlayGroup, 0f, 1.0f);

            StartCoroutine(ShowBannerRoutine(TextLookup.Resolve("ch01.s2.location", textTable, "Clínica Psiquiátrica · Hermosillo"), 3.2f));

            ObjectiveSystem objSys = ObjectiveSystem.EnsureInstance();
            if (objAccompanyMother != null && !objSys.IsObjectiveCompleted(objAccompanyMother.ObjectiveId))
            {
                objSys.ActivateObjective(objAccompanyMother, setAsPrimary: true);
            }
        }

        public void NotifyPlayerReachedEntranceWithMother()
        {
            if (ClinicSequenceDirector.Instance != null)
            {
                ClinicSequenceDirector.Instance.NotifyEntranceTriggered();
                return;
            }
            if (motherEnteredClinic) return;
            motherEnteredClinic = true;
            StartCoroutine(MotherEntersAndPhoneSequenceRoutine());
        }

        public void CompleteClinicAndDriveToRoad()
        {
            if (ClinicSequenceDirector.Instance != null)
            {
                ClinicSequenceDirector.Instance.NotifyBoardedCar();
                return;
            }
            if (!CanBoardCar) return;
            sceneCompleted = true;
            StartCoroutine(ExitToRoadRoutine());
        }

        private IEnumerator MotherEntersAndPhoneSequenceRoutine()
        {
            if (objAccompanyMother != null)
            {
                ObjectiveSystem.EnsureInstance().CompleteObjective(objAccompanyMother, autoActivateNext: false);
            }

            bool motherDone = false;
            if (motherNPC != null)
            {
                motherNPC.WalkOutToCar(() =>
                {
                    motherNPC.gameObject.SetActive(false);
                    motherDone = true;
                });
            }
            else
            {
                motherDone = true;
            }

            float waitTimeout = 8f;
            while (!motherDone && waitTimeout > 0f)
            {
                waitTimeout -= Time.deltaTime;
                yield return null;
            }

            yield return new WaitForSeconds(0.8f);

            bool msgDone = false;
            if (phoneMessageUI != null && ramirezPhoneMessage != null)
            {
                phoneMessageUI.ShowMessage(ramirezPhoneMessage, () => msgDone = true);
                float msgTimeout = 10f;
                while (!msgDone && msgTimeout > 0f)
                {
                    msgTimeout -= Time.deltaTime;
                    yield return null;
                }
            }

            messageReceived = true;
            NarrativeFlags.EnsureInstance().SetFlag("ch01_s2_ramirez_message_read", true);
            if (objBoardCar != null)
            {
                ObjectiveSystem.EnsureInstance().ActivateObjective(objBoardCar, setAsPrimary: true);
            }
        }

        private IEnumerator ExitToRoadRoutine()
        {
            if (objBoardCar != null)
            {
                ObjectiveSystem.EnsureInstance().CompleteObjective(objBoardCar, autoActivateNext: false);
                ObjectiveSystem.EnsureInstance().HidePrimaryObjective();
            }

            if (GustavoController.Instance != null)
            {
                GustavoController.Instance.LockPlayerForCutscene(true, hideHUD: true);
            }

            if (sceneAudioSource != null && carStartClip != null)
            {
                sceneAudioSource.PlayOneShot(carStartClip, 0.85f);
            }

            yield return FadeGroup(fadeOverlayGroup, 1f, 1.1f);
            SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_CLINIC, "SpawnPoint_Clinic");

            string nextScene = SceneTransitionManager.Instance != null
                ? SceneTransitionManager.Instance.GetNextSceneName(SceneTransitionManager.SCENE_CH01_CLINIC)
                : (FlowConfigSO.IsRoadEnabledActive() ? SceneTransitionManager.SCENE_CH01_ROAD : SceneTransitionManager.SCENE_CH01_OBREGON);
            if (Application.CanStreamedLevelBeLoaded(nextScene))
            {
                if (SceneTransitionManager.Instance != null)
                {
                    SceneTransitionManager.Instance.TransitionToScene(nextScene, 0.6f);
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

        private IEnumerator ShowBannerRoutine(string message, float holdSeconds)
        {
            if (bannerGroup == null || bannerText == null) yield break;
            bannerText.text = message;
            yield return FadeGroup(bannerGroup, 1f, 0.6f);
            yield return new WaitForSeconds(holdSeconds);
            yield return FadeGroup(bannerGroup, 0f, 0.7f);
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
