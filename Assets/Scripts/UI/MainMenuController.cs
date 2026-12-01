using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace MUUKIA
{
    /// <summary>
    /// Controlador principal del Menu de Inicio de MUUKIA con estetica PS2 Horror.
    /// Gestiona:
    /// - CONTINUAR (cargar ultimo checkpoint, deshabilitado si no hay guardado)
    /// - PARTIDA NUEVA (confirmacion para no sobreescribir accidentalmente, inicia prologo)
    /// - CONFIGURACIÓN (abre panel de audio y sensibilidad del mouse)
    /// - SALIR (confirmacion y cierre seguro en build y editor)
    /// - Sonidos de seleccion, confirmacion y navegacion por mouse y teclado.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Configuracion de Escena Jugable")]
        [SerializeField] private string firstPlayableSceneName = SceneTransitionManager.SCENE_PROLOGUE_CASA;

        [Header("Botones Principales (Lado Izquierdo)")]
        [SerializeField] private Button continueButton;
        [SerializeField] private Button playButton; // Partida Nueva
        [SerializeField] private Button optionsButton;
        [SerializeField] private Button quitButton;

        [Header("Contenedores de Interfaz")]
        [SerializeField] private GameObject mainButtonsContainer;
        [SerializeField] private OptionsMenuController optionsMenu;

        [Header("Modales de Confirmacion")]
        [SerializeField] private GameObject newGameConfirmModal;
        [SerializeField] private Button confirmNewGameBtn;
        [SerializeField] private Button cancelNewGameBtn;

        [SerializeField] private GameObject quitConfirmModal;
        [SerializeField] private Button confirmQuitBtn;
        [SerializeField] private Button cancelQuitBtn;

        [Header("Textos Informativos")]
        [SerializeField] private TMP_Text statusMessageTMP;
        [SerializeField] private Text statusMessageLegacy;

        [Header("Audio")]
        [SerializeField] private AudioSource ambientAudioSource;
        [SerializeField] private AudioSource uiAudioSource;
        [SerializeField] private AudioClip buttonHoverClip;
        [SerializeField] private AudioClip buttonClickClip;
        [SerializeField] private AudioClip confirmActionClip;

        private bool isTransitioning = false;

        private void Start()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            EnsureEventSystem();
            InitializeButtons();
            CheckSaveGame();
            CloseAllModals();
        }

        private void Update()
        {
            if (isTransitioning) return;

            // Tecla Escape para cancelar modales abiertos
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (newGameConfirmModal != null && newGameConfirmModal.activeSelf)
                {
                    OnCancelNewGame();
                }
                else if (quitConfirmModal != null && quitConfirmModal.activeSelf)
                {
                    OnCancelQuit();
                }
            }
        }

        private void EnsureEventSystem()
        {
            UnityEngine.EventSystems.EventSystem es = UnityEngine.EventSystems.EventSystem.current;
            if (es == null) es = FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>();
            if (es == null)
            {
                GameObject esGO = new GameObject("EventSystem");
                es = esGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
            }

#if ENABLE_INPUT_SYSTEM
            var standalone = es.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            var inputSystemModule = es.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            if (inputSystemModule == null)
            {
                if (standalone != null) Destroy(standalone);
                es.gameObject.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            }
#else
            var standalone = es.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            if (standalone == null)
            {
                es.gameObject.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
#endif
        }

        private void EnsureButtonRaycastable(Button btn, UnityEngine.Events.UnityAction action)
        {
            if (btn == null) return;

            // 1. Asegurar componente Image para recibir raycasts del cursor
            Image img = btn.GetComponent<Image>();
            if (img == null)
            {
                img = btn.gameObject.AddComponent<Image>();
                img.color = Color.clear;
            }
            img.raycastTarget = true;

            // 2. Vincular targetGraphic si estaba vacío
            if (btn.targetGraphic == null)
            {
                btn.targetGraphic = img;
            }

            // 3. Desactivar raycastTarget en textos hijos para que los clics vayan directo al botón
            Text[] childTexts = btn.GetComponentsInChildren<Text>(true);
            foreach (Text t in childTexts)
            {
                t.raycastTarget = false;
            }

            TMP_Text[] childTMPTexts = btn.GetComponentsInChildren<TMP_Text>(true);
            foreach (TMP_Text t in childTMPTexts)
            {
                t.raycastTarget = false;
            }

            // 4. Conectar listener de OnClick
            if (action != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(action);
            }

            // 5. Asegurar efectos visuales y sonido de hover
            if (btn.GetComponent<MainMenuButtonVisuals>() == null)
            {
                btn.gameObject.AddComponent<MainMenuButtonVisuals>();
            }
            AddButtonHoverSound(btn);
        }

        private void InitializeButtons()
        {
            EnsureButtonRaycastable(continueButton, OnContinueClicked);
            EnsureButtonRaycastable(playButton, OnPlayClicked);
            EnsureButtonRaycastable(optionsButton, OnOptionsClicked);
            EnsureButtonRaycastable(quitButton, OnQuitClicked);

            // Modales
            EnsureButtonRaycastable(confirmNewGameBtn, OnConfirmNewGame);
            EnsureButtonRaycastable(cancelNewGameBtn, OnCancelNewGame);
            EnsureButtonRaycastable(confirmQuitBtn, OnConfirmQuit);
            EnsureButtonRaycastable(cancelQuitBtn, OnCancelQuit);

            if (optionsMenu != null)
            {
                optionsMenu.OnBackRequested -= HandleOptionsBack;
                optionsMenu.OnBackRequested += HandleOptionsBack;
            }

            // Seleccionar por defecto el boton apropiado
            if (continueButton != null && continueButton.interactable)
            {
                continueButton.Select();
            }
            else if (playButton != null)
            {
                playButton.Select();
            }
        }

        private void HandleOptionsBack()
        {
            CloseAllModals();
            if (optionsButton != null)
            {
                optionsButton.Select();
            }
        }

        private void OnDestroy()
        {
            if (optionsMenu != null)
            {
                optionsMenu.OnBackRequested -= HandleOptionsBack;
            }
        }

        private void AddButtonHoverSound(Button btn)
        {
            if (btn == null) return;
            UnityEngine.EventSystems.EventTrigger trigger = btn.gameObject.GetComponent<UnityEngine.EventSystems.EventTrigger>();
            if (trigger == null) trigger = btn.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();

            UnityEngine.EventSystems.EventTrigger.Entry entry = new UnityEngine.EventSystems.EventTrigger.Entry();
            entry.eventID = UnityEngine.EventSystems.EventTriggerType.PointerEnter;
            entry.callback.AddListener((data) => { PlayHoverSound(); });
            trigger.triggers.Add(entry);
        }

        private void CheckSaveGame()
        {
            bool hasSave = SaveSystem.HasSave() || PlayerPrefs.HasKey("MUUKIA_SavedStage");

            if (continueButton != null)
            {
                continueButton.interactable = hasSave;

                Text legacyText = continueButton.GetComponentInChildren<Text>();
                if (legacyText != null)
                {
                    Color c = legacyText.color;
                    c.a = hasSave ? 1.0f : 0.30f;
                    legacyText.color = c;
                }

                TMP_Text tmpText = continueButton.GetComponentInChildren<TMP_Text>();
                if (tmpText != null)
                {
                    Color c = tmpText.color;
                    c.a = hasSave ? 1.0f : 0.30f;
                    tmpText.color = c;
                }

                MainMenuButtonVisuals visuals = continueButton.GetComponent<MainMenuButtonVisuals>();
                if (visuals != null) visuals.Refresh();
            }
        }

        public void PlayHoverSound()
        {
            if (uiAudioSource != null && buttonHoverClip != null)
            {
                uiAudioSource.PlayOneShot(buttonHoverClip, 0.5f);
            }
        }

        public void PlayClickSound()
        {
            if (uiAudioSource != null && buttonClickClip != null)
            {
                uiAudioSource.PlayOneShot(buttonClickClip, 0.7f);
            }
        }

        public void PlayConfirmSound()
        {
            if (uiAudioSource != null && confirmActionClip != null)
            {
                uiAudioSource.PlayOneShot(confirmActionClip, 0.8f);
            }
        }

        #region BOTÓN CONTINUAR

        public void OnContinueClicked()
        {
            if (isTransitioning) return;
            if (continueButton != null && !continueButton.interactable) return;
            PlayClickSound();

            if (SaveSystem.TryLoad(out SaveData data))
            {
                ShowStatusMessage($"Cargando {data.sectionTitle}...");
                ExecuteLoadScene(data.sceneName);
            }
            else if (PlayerPrefs.HasKey("MUUKIA_SavedScene"))
            {
                string savedScene = PlayerPrefs.GetString("MUUKIA_SavedScene", firstPlayableSceneName);
                ShowStatusMessage("Cargando partida guardada...");
                ExecuteLoadScene(savedScene);
            }
            else
            {
                ShowStatusMessage("No se encontró partida guardada.");
            }
        }

        #endregion

        #region BOTÓN PARTIDA NUEVA

        public void OnPlayClicked()
        {
            if (isTransitioning) return;
            PlayClickSound();

            bool hasSave = SaveSystem.HasSave() || PlayerPrefs.HasKey("MUUKIA_SavedStage");
            if (hasSave && newGameConfirmModal != null)
            {
                // Mostrar confirmacion antes de sobrescribir progreso
                newGameConfirmModal.SetActive(true);
                if (cancelNewGameBtn != null) cancelNewGameBtn.Select();
            }
            else
            {
                OnConfirmNewGame();
            }
        }

        public void OnConfirmNewGame()
        {
            PlayConfirmSound();
            CloseAllModals();
            SaveSystem.DeleteSave();
            ShowStatusMessage("Iniciando Capítulo 1: Hermosillo...");
            ExecuteLoadScene(firstPlayableSceneName);
        }

        public void OnCancelNewGame()
        {
            PlayClickSound();
            CloseAllModals();
            if (playButton != null) playButton.Select();
        }

        #endregion

        #region BOTÓN CONFIGURACIÓN

        public void OnOptionsClicked()
        {
            if (isTransitioning) return;
            PlayClickSound();
            CloseAllModals();

            if (optionsMenu != null)
            {
                optionsMenu.OpenOptions(mainButtonsContainer);
            }
        }

        #endregion

        #region BOTÓN SALIR

        public void OnQuitClicked()
        {
            if (isTransitioning) return;
            PlayClickSound();

            if (quitConfirmModal != null)
            {
                quitConfirmModal.SetActive(true);
                if (cancelQuitBtn != null) cancelQuitBtn.Select();
            }
            else
            {
                OnConfirmQuit();
            }
        }

        public void OnConfirmQuit()
        {
            PlayConfirmSound();
            Debug.Log("[MUUKIA MainMenu] Saliendo del juego.");

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void OnCancelQuit()
        {
            PlayClickSound();
            CloseAllModals();
            if (quitButton != null) quitButton.Select();
        }

        #endregion

        private void CloseAllModals()
        {
            if (newGameConfirmModal != null) newGameConfirmModal.SetActive(false);
            if (quitConfirmModal != null) quitConfirmModal.SetActive(false);
        }

        private void ExecuteLoadScene(string targetScene)
        {
            if (isTransitioning) return;
            isTransitioning = true;

            // Deshabilitar botones para evitar clics repetidos
            SetButtonsInteractable(false);

            StartCoroutine(LoadSceneRoutine(targetScene));
        }

        private IEnumerator LoadSceneRoutine(string sceneName)
        {
            yield return new WaitForSeconds(0.3f);

            if (SceneTransitionManager.Instance != null)
            {
                SceneTransitionManager.Instance.TransitionToScene(sceneName, 0.8f);
                yield break;
            }

            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
            if (asyncLoad == null)
            {
                Debug.LogError($"[MUUKIA MainMenu] No se pudo cargar la escena '{sceneName}'. Asegúrate de que esté en Build Settings.");
                ShowStatusMessage("Error al cargar escena.");
                SetButtonsInteractable(true);
                isTransitioning = false;
                yield break;
            }

            while (!asyncLoad.isDone)
            {
                yield return null;
            }
        }

        private void SetButtonsInteractable(bool state)
        {
            bool hasSave = SaveSystem.HasSave() || PlayerPrefs.HasKey("MUUKIA_SavedStage") || PlayerPrefs.HasKey("MUUKIA_SavedScene");
            if (continueButton != null) continueButton.interactable = state && hasSave;
            if (playButton != null) playButton.interactable = state;
            if (optionsButton != null) optionsButton.interactable = state;
            if (quitButton != null) quitButton.interactable = state;
        }

        private void ShowStatusMessage(string message)
        {
            if (statusMessageTMP != null)
            {
                statusMessageTMP.text = message;
                statusMessageTMP.gameObject.SetActive(true);
            }

            if (statusMessageLegacy != null)
            {
                statusMessageLegacy.text = message;
                statusMessageLegacy.gameObject.SetActive(true);
            }
        }
    }
}
