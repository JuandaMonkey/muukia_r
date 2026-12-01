using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MUUKIA
{
    /// <summary>
    /// Controlador del panel de configuracion de MUUKIA.
    /// Controla Audio (Master, Musica, SFX) en tiempo real con AudioMixer,
    /// Sensibilidad del Mouse para la rotacion de camara de Gustavo,
    /// y persistencia con PlayerPrefs / GameSettings.
    /// </summary>
    public class OptionsMenuController : MonoBehaviour
    {
        [Header("Audio Sliders")]
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Slider musicVolumeSlider;
        [SerializeField] private Slider sfxVolumeSlider;

        [Header("Etiquetas de Porcentaje de Audio")]
        [SerializeField] private Text masterVolumeText;
        [SerializeField] private Text musicVolumeText;
        [SerializeField] private Text sfxVolumeText;
        [SerializeField] private TMP_Text masterVolumeTMP;
        [SerializeField] private TMP_Text musicVolumeTMP;
        [SerializeField] private TMP_Text sfxVolumeTMP;

        [Header("Sensibilidad del Mouse")]
        [SerializeField] private Slider mouseSensitivitySlider;
        [SerializeField] private Text mouseSensitivityText;
        [SerializeField] private TMP_Text mouseSensitivityTMP;

        [Header("Video Settings (Opcional)")]
        [SerializeField] private TMP_Dropdown resolutionDropdownTMP;
        [SerializeField] private Dropdown resolutionDropdownLegacy;
        [SerializeField] private Toggle fullscreenToggle;

        [Header("Botones de Accion")]
        [SerializeField] private Button applyButton;
        [SerializeField] private Button restoreDefaultsButton;
        [SerializeField] private Button backButton;

        [Header("Audio de Interfaz")]
        [SerializeField] private AudioSource uiAudioSource;
        [SerializeField] private AudioClip hoverClip;
        [SerializeField] private AudioClip clickClip;

        [Header("Paneles")]
        [SerializeField] private GameObject optionsPanel;
        [SerializeField] private GameObject previousPanel;

        public event Action OnBackRequested;

        private void Awake()
        {
            if (optionsPanel == null) optionsPanel = gameObject;
            RegisterUIListeners();
        }

        private void Start()
        {
            LoadCurrentSettingsToUI();
        }

        private void Update()
        {
            // ESC para volver al panel anterior
            if (optionsPanel != null && optionsPanel.activeSelf && Input.GetKeyDown(KeyCode.Escape))
            {
                OnBackButtonClicked();
            }
        }

        public void LoadCurrentSettingsToUI()
        {
            float master = GameSettings.MasterVolume;
            float music = GameSettings.MusicVolume;
            float sfx = GameSettings.SfxVolume;
            float sens = GameSettings.MouseSensitivity;

            if (masterVolumeSlider != null) masterVolumeSlider.value = master;
            if (musicVolumeSlider != null) musicVolumeSlider.value = music;
            if (sfxVolumeSlider != null) sfxVolumeSlider.value = sfx;
            if (mouseSensitivitySlider != null)
            {
                mouseSensitivitySlider.minValue = GameSettings.MinMouseSensitivity;
                mouseSensitivitySlider.maxValue = GameSettings.MaxMouseSensitivity;
                mouseSensitivitySlider.value = sens;
            }

            UpdateLabels(master, music, sfx, sens);
        }

        private void UpdateLabels(float master, float music, float sfx, float sens)
        {
            string masterStr = $"{Mathf.RoundToInt(master * 100f)}%";
            string musicStr = $"{Mathf.RoundToInt(music * 100f)}%";
            string sfxStr = $"{Mathf.RoundToInt(sfx * 100f)}%";
            string sensStr = $"{sens:F1}x";

            if (masterVolumeText != null) masterVolumeText.text = masterStr;
            if (masterVolumeTMP != null) masterVolumeTMP.text = masterStr;

            if (musicVolumeText != null) musicVolumeText.text = musicStr;
            if (musicVolumeTMP != null) musicVolumeTMP.text = musicStr;

            if (sfxVolumeText != null) sfxVolumeText.text = sfxStr;
            if (sfxVolumeTMP != null) sfxVolumeTMP.text = sfxStr;

            if (mouseSensitivityText != null) mouseSensitivityText.text = sensStr;
            if (mouseSensitivityTMP != null) mouseSensitivityTMP.text = sensStr;
        }

        private void EnsureButtonRaycastable(Button btn, UnityEngine.Events.UnityAction action)
        {
            if (btn == null) return;
            Image img = btn.GetComponent<Image>();
            if (img == null)
            {
                img = btn.gameObject.AddComponent<Image>();
                img.color = Color.clear;
            }
            img.raycastTarget = true;
            if (btn.targetGraphic == null) btn.targetGraphic = img;

            foreach (var t in btn.GetComponentsInChildren<Text>(true)) t.raycastTarget = false;
            foreach (var t in btn.GetComponentsInChildren<TMP_Text>(true)) t.raycastTarget = false;

            if (action != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(action);
            }
        }

        private void RegisterUIListeners()
        {
            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.onValueChanged.RemoveAllListeners();
                masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
            }

            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.onValueChanged.RemoveAllListeners();
                musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.onValueChanged.RemoveAllListeners();
                sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
            }

            if (mouseSensitivitySlider != null)
            {
                mouseSensitivitySlider.onValueChanged.RemoveAllListeners();
                mouseSensitivitySlider.onValueChanged.AddListener(OnMouseSensitivityChanged);
            }

            EnsureButtonRaycastable(applyButton, OnApplyButtonClicked);
            EnsureButtonRaycastable(restoreDefaultsButton, OnRestoreDefaultsClicked);
            EnsureButtonRaycastable(backButton, OnBackButtonClicked);
        }

        public void OnMasterVolumeChanged(float value)
        {
            GameSettings.SetMasterVolume(value);
            UpdateLabels(value, GameSettings.MusicVolume, GameSettings.SfxVolume, GameSettings.MouseSensitivity);
        }

        public void OnMusicVolumeChanged(float value)
        {
            GameSettings.SetMusicVolume(value);
            UpdateLabels(GameSettings.MasterVolume, value, GameSettings.SfxVolume, GameSettings.MouseSensitivity);
        }

        public void OnSFXVolumeChanged(float value)
        {
            GameSettings.SetSfxVolume(value);
            UpdateLabels(GameSettings.MasterVolume, GameSettings.MusicVolume, value, GameSettings.MouseSensitivity);
        }

        public void OnMouseSensitivityChanged(float value)
        {
            GameSettings.SetMouseSensitivity(value);
            UpdateLabels(GameSettings.MasterVolume, GameSettings.MusicVolume, GameSettings.SfxVolume, value);
        }

        public void OnApplyButtonClicked()
        {
            PlaySound(clickClip);
            GameSettings.Save();
        }

        public void OnRestoreDefaultsClicked()
        {
            PlaySound(clickClip);
            GameSettings.ResetToDefaults();
            LoadCurrentSettingsToUI();
        }

        public void OnBackButtonClicked()
        {
            PlaySound(clickClip);
            if (GameSettings.HasUnsavedChanges)
            {
                GameSettings.RevertToSaved();
            }

            CloseOptions();
            OnBackRequested?.Invoke();
        }

        public void OpenOptions(GameObject callerPanel = null)
        {
            if (callerPanel != null) previousPanel = callerPanel;
            if (previousPanel != null) previousPanel.SetActive(false);
            if (optionsPanel != null) optionsPanel.SetActive(true);
            LoadCurrentSettingsToUI();

            if (masterVolumeSlider != null) masterVolumeSlider.Select();
            else if (backButton != null) backButton.Select();
        }

        public void CloseOptions()
        {
            if (optionsPanel != null) optionsPanel.SetActive(false);
            if (previousPanel != null) previousPanel.SetActive(true);
        }

        private void PlaySound(AudioClip clip)
        {
            if (uiAudioSource != null && clip != null)
            {
                uiAudioSource.PlayOneShot(clip, 0.7f);
            }
        }
    }
}
