using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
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
        [SerializeField] private Slider ambienceVolumeSlider;
        [SerializeField] private Slider voiceVolumeSlider;
        [SerializeField] private Slider uiVolumeSlider;

        [Header("Etiquetas de Porcentaje de Audio")]
        [SerializeField] private Text masterVolumeText;
        [SerializeField] private Text musicVolumeText;
        [SerializeField] private Text sfxVolumeText;
        [SerializeField] private TMP_Text masterVolumeTMP;
        [SerializeField] private TMP_Text musicVolumeTMP;
        [SerializeField] private TMP_Text sfxVolumeTMP;
        [SerializeField] private TMP_Text ambienceVolumeTMP;
        [SerializeField] private TMP_Text voiceVolumeTMP;
        [SerializeField] private TMP_Text uiVolumeTMP;

        [Header("Brillo, FOV y Sensibilidad")]
        [SerializeField] private Slider brightnessSlider;
        [SerializeField] private TMP_Text brightnessTMP;
        [SerializeField] private Slider mouseSensitivitySlider;
        [SerializeField] private Text mouseSensitivityText;
        [SerializeField] private TMP_Text mouseSensitivityTMP;
        [SerializeField] private Slider fovSlider;
        [SerializeField] private TMP_Text fovTMP;
        [SerializeField] private Toggle invertYToggle;
        [SerializeField] private Toggle subtitlesToggle;
        [SerializeField] private Toggle autoFocusDialogueToggle;
        [SerializeField] private Toggle reducedMotionToggle;
        [SerializeField] private Toggle reduceCameraEffectsToggle = null;

        [Header("Idioma (ES / EN)")]
        [SerializeField] private Button languageButton;
        [SerializeField] private TMP_Text languageValueTMP;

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
            if (optionsPanel != null && optionsPanel.activeSelf)
            {
                bool cancel = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                           || (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame);
                if (cancel)
                {
                    OnBackButtonClicked();
                }
            }
        }

        public void LoadCurrentSettingsToUI()
        {
            float master = GameSettings.MasterVolume;
            float music = GameSettings.MusicVolume;
            float sfx = GameSettings.SfxVolume;
            float amb = GameSettings.AmbienceVolume;
            float voice = GameSettings.VoiceVolume;
            float ui = GameSettings.UiVolume;
            float bright = GameSettings.Brightness;
            float sens = GameSettings.MouseSensitivity;
            float fov = GameSettings.Fov;

            if (masterVolumeSlider != null) masterVolumeSlider.value = master;
            if (musicVolumeSlider != null) musicVolumeSlider.value = music;
            if (sfxVolumeSlider != null) sfxVolumeSlider.value = sfx;
            if (ambienceVolumeSlider != null) ambienceVolumeSlider.value = amb;
            if (voiceVolumeSlider != null) voiceVolumeSlider.value = voice;
            if (uiVolumeSlider != null) uiVolumeSlider.value = ui;
            if (brightnessSlider != null) brightnessSlider.value = bright;
            if (invertYToggle != null) invertYToggle.SetIsOnWithoutNotify(GameSettings.InvertY);
            if (subtitlesToggle != null) subtitlesToggle.SetIsOnWithoutNotify(GameSettings.SubtitlesEnabled);
            if (autoFocusDialogueToggle != null) autoFocusDialogueToggle.SetIsOnWithoutNotify(GameSettings.DialogueAutoFocus);
            if (reducedMotionToggle != null) reducedMotionToggle.SetIsOnWithoutNotify(GameSettings.ReducedMotion);
            if (reduceCameraEffectsToggle != null) reduceCameraEffectsToggle.SetIsOnWithoutNotify(GameSettings.ReduceCameraEffects);
            if (fovSlider != null)
            {
                fovSlider.minValue = GameSettings.MinFov;
                fovSlider.maxValue = GameSettings.MaxFov;
                fovSlider.value = fov;
            }
            if (mouseSensitivitySlider != null)
            {
                mouseSensitivitySlider.minValue = GameSettings.MinMouseSensitivity;
                mouseSensitivitySlider.maxValue = GameSettings.MaxMouseSensitivity;
                mouseSensitivitySlider.value = sens;
            }

            UpdateLabels(master, music, sfx, bright, sens, GameSettings.Language);
        }

        private void UpdateLabels(float master, float music, float sfx, float bright, float sens, LanguageCode lang)
        {
            string masterStr = $"{Mathf.RoundToInt(master * 100f)}%";
            string musicStr = $"{Mathf.RoundToInt(music * 100f)}%";
            string sfxStr = $"{Mathf.RoundToInt(sfx * 100f)}%";
            string ambStr = $"{Mathf.RoundToInt(GameSettings.AmbienceVolume * 100f)}%";
            string voiceStr = $"{Mathf.RoundToInt(GameSettings.VoiceVolume * 100f)}%";
            string uiStr = $"{Mathf.RoundToInt(GameSettings.UiVolume * 100f)}%";
            string brightStr = $"{Mathf.RoundToInt(bright * 100f)}%";
            string sensStr = $"{sens:F1}x";
            string fovStr = $"{Mathf.RoundToInt(GameSettings.Fov)}°";
            string langStr = lang == LanguageCode.ES ? "ESPAÑOL" : "ENGLISH";

            if (masterVolumeText != null) masterVolumeText.text = masterStr;
            if (masterVolumeTMP != null) masterVolumeTMP.text = masterStr;

            if (musicVolumeText != null) musicVolumeText.text = musicStr;
            if (musicVolumeTMP != null) musicVolumeTMP.text = musicStr;

            if (sfxVolumeText != null) sfxVolumeText.text = sfxStr;
            if (sfxVolumeTMP != null) sfxVolumeTMP.text = sfxStr;

            if (ambienceVolumeTMP != null) ambienceVolumeTMP.text = ambStr;
            if (voiceVolumeTMP != null) voiceVolumeTMP.text = voiceStr;
            if (uiVolumeTMP != null) uiVolumeTMP.text = uiStr;
            if (brightnessTMP != null) brightnessTMP.text = brightStr;
            if (fovTMP != null) fovTMP.text = fovStr;

            if (mouseSensitivityText != null) mouseSensitivityText.text = sensStr;
            if (mouseSensitivityTMP != null) mouseSensitivityTMP.text = sensStr;

            if (languageValueTMP != null) languageValueTMP.text = langStr;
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

            if (brightnessSlider != null)
            {
                brightnessSlider.onValueChanged.RemoveAllListeners();
                brightnessSlider.onValueChanged.AddListener(OnBrightnessChanged);
            }

            if (mouseSensitivitySlider != null)
            {
                mouseSensitivitySlider.onValueChanged.RemoveAllListeners();
                mouseSensitivitySlider.onValueChanged.AddListener(OnMouseSensitivityChanged);
            }

            if (ambienceVolumeSlider != null)
            {
                ambienceVolumeSlider.onValueChanged.RemoveAllListeners();
                ambienceVolumeSlider.onValueChanged.AddListener(v => { GameSettings.SetAmbienceVolume(v); RefreshAllLabels(); });
            }
            if (voiceVolumeSlider != null)
            {
                voiceVolumeSlider.onValueChanged.RemoveAllListeners();
                voiceVolumeSlider.onValueChanged.AddListener(v => { GameSettings.SetVoiceVolume(v); RefreshAllLabels(); });
            }
            if (uiVolumeSlider != null)
            {
                uiVolumeSlider.onValueChanged.RemoveAllListeners();
                uiVolumeSlider.onValueChanged.AddListener(v => { GameSettings.SetUiVolume(v); RefreshAllLabels(); });
            }
            if (fovSlider != null)
            {
                fovSlider.onValueChanged.RemoveAllListeners();
                fovSlider.onValueChanged.AddListener(v => { GameSettings.SetFov(v); RefreshAllLabels(); });
            }
            if (invertYToggle != null)
            {
                invertYToggle.onValueChanged.RemoveAllListeners();
                invertYToggle.onValueChanged.AddListener(GameSettings.SetInvertY);
            }
            if (subtitlesToggle != null)
            {
                subtitlesToggle.onValueChanged.RemoveAllListeners();
                subtitlesToggle.onValueChanged.AddListener(GameSettings.SetSubtitlesEnabled);
            }
            if (autoFocusDialogueToggle != null)
            {
                autoFocusDialogueToggle.onValueChanged.RemoveAllListeners();
                autoFocusDialogueToggle.onValueChanged.AddListener(GameSettings.SetDialogueAutoFocus);
            }
            if (reducedMotionToggle != null)
            {
                reducedMotionToggle.onValueChanged.RemoveAllListeners();
                reducedMotionToggle.onValueChanged.AddListener(GameSettings.SetReducedMotion);
            }
            if (reduceCameraEffectsToggle != null)
            {
                reduceCameraEffectsToggle.onValueChanged.RemoveAllListeners();
                reduceCameraEffectsToggle.onValueChanged.AddListener(GameSettings.SetReduceCameraEffects);
            }

            EnsureButtonRaycastable(languageButton, OnLanguageToggleClicked);
            EnsureButtonRaycastable(applyButton, OnApplyButtonClicked);
            EnsureButtonRaycastable(restoreDefaultsButton, OnRestoreDefaultsClicked);
            EnsureButtonRaycastable(backButton, OnBackButtonClicked);
        }

        private void RefreshAllLabels() =>
            UpdateLabels(GameSettings.MasterVolume, GameSettings.MusicVolume, GameSettings.SfxVolume, GameSettings.Brightness, GameSettings.MouseSensitivity, GameSettings.Language);

        public void OnMasterVolumeChanged(float value)
        {
            GameSettings.SetMasterVolume(value);
            UpdateLabels(value, GameSettings.MusicVolume, GameSettings.SfxVolume, GameSettings.Brightness, GameSettings.MouseSensitivity, GameSettings.Language);
        }

        public void OnMusicVolumeChanged(float value)
        {
            GameSettings.SetMusicVolume(value);
            UpdateLabels(GameSettings.MasterVolume, value, GameSettings.SfxVolume, GameSettings.Brightness, GameSettings.MouseSensitivity, GameSettings.Language);
        }

        public void OnSFXVolumeChanged(float value)
        {
            GameSettings.SetSfxVolume(value);
            UpdateLabels(GameSettings.MasterVolume, GameSettings.MusicVolume, value, GameSettings.Brightness, GameSettings.MouseSensitivity, GameSettings.Language);
        }

        public void OnBrightnessChanged(float value)
        {
            GameSettings.SetBrightness(value);
            UpdateLabels(GameSettings.MasterVolume, GameSettings.MusicVolume, GameSettings.SfxVolume, value, GameSettings.MouseSensitivity, GameSettings.Language);
        }

        public void OnMouseSensitivityChanged(float value)
        {
            GameSettings.SetMouseSensitivity(value);
            UpdateLabels(GameSettings.MasterVolume, GameSettings.MusicVolume, GameSettings.SfxVolume, GameSettings.Brightness, value, GameSettings.Language);
        }

        public void OnLanguageToggleClicked()
        {
            PlaySound(clickClip);
            LanguageCode next = GameSettings.Language == LanguageCode.ES ? LanguageCode.EN : LanguageCode.ES;
            GameSettings.SetLanguage(next);
            UpdateLabels(GameSettings.MasterVolume, GameSettings.MusicVolume, GameSettings.SfxVolume, GameSettings.Brightness, GameSettings.MouseSensitivity, next);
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
