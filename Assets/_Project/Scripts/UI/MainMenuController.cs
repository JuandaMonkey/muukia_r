using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace MUUKIA
{
    /// <summary>
    /// Controlador principal del Menu de Inicio de MUUKIA con estetica PS2 Horror.
    /// Gestiona:
    /// - CONTINUAR (cargar ultimo checkpoint, deshabilitado si no hay guardado)
    /// - PARTIDA NUEVA (confirmacion para no sobreescribir accidentalmente, inicia Capitulo 1)
    /// - CONFIGURACIÓN (abre panel de audio y sensibilidad del mouse)
    /// - SALIR (confirmacion y cierre seguro en build y editor)
    /// - Sonidos de seleccion, confirmacion y navegacion por mouse y teclado.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Configuracion de Escena Jugable")]
        [SerializeField] private string firstPlayableSceneName = SceneTransitionManager.SCENE_PR01_CASA;

        [Header("Botones Principales (Centrados)")]
        [SerializeField] private Button continueButton;
        [SerializeField] private Button playButton; // Partida Nueva
        [SerializeField] private Button optionsButton;
        [SerializeField] private Button creditsButton;
        [SerializeField] private Button quitButton;

        [Header("Contenedores de Interfaz")]
        [SerializeField] private GameObject mainButtonsContainer;
        [SerializeField] private OptionsMenuController optionsMenu;
        [SerializeField] private GameObject creditsPanel;
        [SerializeField] private Button closeCreditsBtn;
        [SerializeField] private TextTableSO textTable;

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
            if (textTable != null) TextLookup.RegisterTable(textTable);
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

            bool cancelPressed = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                              || (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame);

            if (cancelPressed)
            {
                if (newGameConfirmModal != null && newGameConfirmModal.activeSelf)
                {
                    OnCancelNewGame();
                }
                else if (creditsPanel != null && creditsPanel.activeSelf)
                {
                    OnCloseCreditsClicked();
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
            EnsureButtonRaycastable(creditsButton, OnCreditsClicked);
            EnsureButtonRaycastable(closeCreditsBtn, OnCloseCreditsClicked);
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

            // Continuar visible/interactivo únicamente si existe un save válido
            CheckSaveGame();
            if (continueButton != null && continueButton.gameObject.activeSelf && continueButton.interactable)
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
            bool hasSave = SaveSystem.HasSave();

            if (continueButton != null)
            {
                continueButton.gameObject.SetActive(hasSave);
                continueButton.interactable = hasSave;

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
                CheckpointSystem.EnsureInstance().QueueRestore(data);
                ShowStatusMessage($"{TextLookup.Resolve("ui.menu.loading_save", textTable)} {data.sectionTitle}...");
                ExecuteLoadScene(data.sceneName);
            }
            else if (PlayerPrefs.HasKey("MUUKIA_SavedScene"))
            {
                string savedScene = SaveSystem.NormalizeLegacySceneName(PlayerPrefs.GetString("MUUKIA_SavedScene", firstPlayableSceneName));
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
            CheckpointSystem.EnsureInstance().ResetAllProgress();
            ShowStatusMessage(TextLookup.Resolve("ui.menu.loading_prologue", textTable, "Cargando Prólogo..."));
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

        public void OnCreditsClicked()
        {
            if (isTransitioning) return;
            PlayClickSound();
            CloseAllModals();
            if (mainButtonsContainer != null) mainButtonsContainer.SetActive(false);
            if (creditsPanel != null) creditsPanel.SetActive(true);
            if (closeCreditsBtn != null) closeCreditsBtn.Select();
        }

        public void OnCloseCreditsClicked()
        {
            PlayClickSound();
            if (creditsPanel != null) creditsPanel.SetActive(false);
            if (mainButtonsContainer != null) mainButtonsContainer.SetActive(true);
            if (creditsButton != null) creditsButton.Select();
        }

        private void CloseAllModals()
        {
            if (newGameConfirmModal != null) newGameConfirmModal.SetActive(false);
            if (quitConfirmModal != null) quitConfirmModal.SetActive(false);
            if (creditsPanel != null) creditsPanel.SetActive(false);
            if (mainButtonsContainer != null) mainButtonsContainer.SetActive(true);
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
