using System;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Configuración persistente del jugador (audio y sensibilidad del ratón).
    /// Los valores se aplican en vivo mediante eventos y se guardan en PlayerPrefs solo
    /// cuando se llama a <see cref="Save"/> (botón APLICAR) o <see cref="ResetToDefaults"/>.
    /// </summary>
    public static class GameSettings
    {
        public const float DefaultMasterVolume = 0.85f;
        public const float DefaultMusicVolume = 0.7f;
        public const float DefaultSfxVolume = 0.9f;
        public const float DefaultAmbienceVolume = 0.85f;
        public const float DefaultVoiceVolume = 0.95f;
        public const float DefaultUiVolume = 0.85f;
        public const float DefaultMouseSensitivity = 1.0f;
        public const float DefaultBrightness = 0.5f;
        public const bool DefaultInvertY = false;
        public const float DefaultFov = 60f;
        public const bool DefaultSubtitlesEnabled = true;
        public const bool DefaultDialogueAutoFocus = true;
        public const bool DefaultReducedMotion = false;
        public const bool DefaultReduceCameraEffects = false;
        public const LanguageCode DefaultLanguage = LanguageCode.ES;

        public const float MinMouseSensitivity = 0.1f;
        public const float MaxMouseSensitivity = 5.0f;
        public const float MinFov = 50f;
        public const float MaxFov = 90f;

        private const string KeyMaster = "MUUKIA_MasterVolume";
        private const string KeyMusic = "MUUKIA_MusicVolume";
        private const string KeySfx = "MUUKIA_SFXVolume";
        private const string KeyAmbience = "MUUKIA_AmbienceVolume";
        private const string KeyVoice = "MUUKIA_VoiceVolume";
        private const string KeyUi = "MUUKIA_UIVolume";
        private const string KeySensitivity = "MUUKIA_MouseSensitivity";
        private const string KeyBrightness = "MUUKIA_Brightness";
        private const string KeyInvertY = "MUUKIA_InvertY";
        private const string KeyFov = "MUUKIA_Fov";
        private const string KeySubtitles = "MUUKIA_Subtitles";
        private const string KeyDialogueAutoFocus = "MUUKIA_DialogueAutoFocus";
        private const string KeyReducedMotion = "MUUKIA_ReducedMotion";
        private const string KeyReduceCameraEffects = "MUUKIA_ReduceCameraEffects";
        private const string KeyLanguage = "MUUKIA_Language";

        private static bool loaded;
        private static float masterVolume;
        private static float musicVolume;
        private static float sfxVolume;
        private static float ambienceVolume;
        private static float voiceVolume;
        private static float uiVolume;
        private static float mouseSensitivity;
        private static float brightness;
        private static bool invertY;
        private static float fov;
        private static bool subtitlesEnabled;
        private static bool dialogueAutoFocus;
        private static bool reducedMotion;
        private static bool reduceCameraEffects;
        private static LanguageCode language;

        /// <summary>Se dispara cada vez que cambia cualquier valor (aplicado en vivo, no necesariamente guardado).</summary>
        public static event Action Changed;

        public static float MasterVolume { get { EnsureLoaded(); return masterVolume; } }
        public static float MusicVolume { get { EnsureLoaded(); return musicVolume; } }
        public static float SfxVolume { get { EnsureLoaded(); return sfxVolume; } }
        public static float AmbienceVolume { get { EnsureLoaded(); return ambienceVolume; } }
        public static float VoiceVolume { get { EnsureLoaded(); return voiceVolume; } }
        public static float UiVolume { get { EnsureLoaded(); return uiVolume; } }
        public static float MouseSensitivity { get { EnsureLoaded(); return mouseSensitivity; } }
        public static float Brightness { get { EnsureLoaded(); return brightness; } }
        public static bool InvertY { get { EnsureLoaded(); return invertY; } }
        public static float Fov { get { EnsureLoaded(); return fov; } }
        public static bool SubtitlesEnabled { get { EnsureLoaded(); return subtitlesEnabled; } }
        public static bool DialogueAutoFocus { get { EnsureLoaded(); return dialogueAutoFocus; } }
        public static bool ReducedMotion { get { EnsureLoaded(); return reducedMotion; } }
        public static bool ReduceCameraEffects { get { EnsureLoaded(); return reduceCameraEffects; } }
        public static LanguageCode Language { get { EnsureLoaded(); return language; } }

        /// <summary>True si hay valores aplicados que todavía no se han guardado en disco.</summary>
        public static bool HasUnsavedChanges
        {
            get
            {
                EnsureLoaded();
                return !Mathf.Approximately(masterVolume, PlayerPrefs.GetFloat(KeyMaster, DefaultMasterVolume)) ||
                       !Mathf.Approximately(musicVolume, PlayerPrefs.GetFloat(KeyMusic, DefaultMusicVolume)) ||
                       !Mathf.Approximately(sfxVolume, PlayerPrefs.GetFloat(KeySfx, DefaultSfxVolume)) ||
                       !Mathf.Approximately(ambienceVolume, PlayerPrefs.GetFloat(KeyAmbience, DefaultAmbienceVolume)) ||
                       !Mathf.Approximately(voiceVolume, PlayerPrefs.GetFloat(KeyVoice, DefaultVoiceVolume)) ||
                       !Mathf.Approximately(uiVolume, PlayerPrefs.GetFloat(KeyUi, DefaultUiVolume)) ||
                       !Mathf.Approximately(mouseSensitivity, PlayerPrefs.GetFloat(KeySensitivity, DefaultMouseSensitivity)) ||
                       !Mathf.Approximately(brightness, PlayerPrefs.GetFloat(KeyBrightness, DefaultBrightness)) ||
                       invertY != (PlayerPrefs.GetInt(KeyInvertY, DefaultInvertY ? 1 : 0) != 0) ||
                       !Mathf.Approximately(fov, PlayerPrefs.GetFloat(KeyFov, DefaultFov)) ||
                       subtitlesEnabled != (PlayerPrefs.GetInt(KeySubtitles, DefaultSubtitlesEnabled ? 1 : 0) != 0) ||
                       dialogueAutoFocus != (PlayerPrefs.GetInt(KeyDialogueAutoFocus, DefaultDialogueAutoFocus ? 1 : 0) != 0) ||
                       reducedMotion != (PlayerPrefs.GetInt(KeyReducedMotion, DefaultReducedMotion ? 1 : 0) != 0) ||
                       (int)language != PlayerPrefs.GetInt(KeyLanguage, (int)DefaultLanguage);
            }
        }

        public static void SetMasterVolume(float value) { EnsureLoaded(); masterVolume = Mathf.Clamp01(value); RaiseChanged(); }
        public static void SetMusicVolume(float value) { EnsureLoaded(); musicVolume = Mathf.Clamp01(value); RaiseChanged(); }
        public static void SetSfxVolume(float value) { EnsureLoaded(); sfxVolume = Mathf.Clamp01(value); RaiseChanged(); }
        public static void SetAmbienceVolume(float value) { EnsureLoaded(); ambienceVolume = Mathf.Clamp01(value); RaiseChanged(); }
        public static void SetVoiceVolume(float value) { EnsureLoaded(); voiceVolume = Mathf.Clamp01(value); RaiseChanged(); }
        public static void SetUiVolume(float value) { EnsureLoaded(); uiVolume = Mathf.Clamp01(value); RaiseChanged(); }
        public static void SetBrightness(float value) { EnsureLoaded(); brightness = Mathf.Clamp01(value); RaiseChanged(); }
        public static void SetInvertY(bool value) { EnsureLoaded(); invertY = value; RaiseChanged(); }
        public static void SetFov(float value) { EnsureLoaded(); fov = Mathf.Clamp(value, MinFov, MaxFov); RaiseChanged(); }
        public static void SetSubtitlesEnabled(bool value) { EnsureLoaded(); subtitlesEnabled = value; RaiseChanged(); }
        public static void SetDialogueAutoFocus(bool value) { EnsureLoaded(); dialogueAutoFocus = value; RaiseChanged(); }
        public static void SetReducedMotion(bool value) { EnsureLoaded(); reducedMotion = value; RaiseChanged(); }
        public static void SetReduceCameraEffects(bool value) { EnsureLoaded(); reduceCameraEffects = value; RaiseChanged(); }

        public static void SetLanguage(LanguageCode lang)
        {
            EnsureLoaded();
            language = lang;
            TextLookup.CurrentLanguage = lang;
            RaiseChanged();
        }

        public static void SetMouseSensitivity(float value)
        {
            EnsureLoaded();
            mouseSensitivity = Mathf.Clamp(value, MinMouseSensitivity, MaxMouseSensitivity);
            RaiseChanged();
        }

        /// <summary>Escribe los valores actuales en PlayerPrefs.</summary>
        public static void Save()
        {
            EnsureLoaded();
            PlayerPrefs.SetFloat(KeyMaster, masterVolume);
            PlayerPrefs.SetFloat(KeyMusic, musicVolume);
            PlayerPrefs.SetFloat(KeySfx, sfxVolume);
            PlayerPrefs.SetFloat(KeyAmbience, ambienceVolume);
            PlayerPrefs.SetFloat(KeyVoice, voiceVolume);
            PlayerPrefs.SetFloat(KeyUi, uiVolume);
            PlayerPrefs.SetFloat(KeySensitivity, mouseSensitivity);
            PlayerPrefs.SetFloat(KeyBrightness, brightness);
            PlayerPrefs.SetInt(KeyInvertY, invertY ? 1 : 0);
            PlayerPrefs.SetFloat(KeyFov, fov);
            PlayerPrefs.SetInt(KeySubtitles, subtitlesEnabled ? 1 : 0);
            PlayerPrefs.SetInt(KeyDialogueAutoFocus, dialogueAutoFocus ? 1 : 0);
            PlayerPrefs.SetInt(KeyReducedMotion, reducedMotion ? 1 : 0);
            PlayerPrefs.SetInt(KeyReduceCameraEffects, reduceCameraEffects ? 1 : 0);
            PlayerPrefs.SetInt(KeyLanguage, (int)language);
            PlayerPrefs.Save();
        }

        /// <summary>Descarta los valores aplicados no guardados y vuelve a los últimos guardados.</summary>
        public static void RevertToSaved()
        {
            ReadFromPrefs();
            RaiseChanged();
        }

        /// <summary>Restablece los valores de fábrica, los aplica y los guarda.</summary>
        public static void ResetToDefaults()
        {
            loaded = true;
            masterVolume = DefaultMasterVolume;
            musicVolume = DefaultMusicVolume;
            sfxVolume = DefaultSfxVolume;
            ambienceVolume = DefaultAmbienceVolume;
            voiceVolume = DefaultVoiceVolume;
            uiVolume = DefaultUiVolume;
            mouseSensitivity = DefaultMouseSensitivity;
            brightness = DefaultBrightness;
            invertY = DefaultInvertY;
            fov = DefaultFov;
            subtitlesEnabled = DefaultSubtitlesEnabled;
            dialogueAutoFocus = DefaultDialogueAutoFocus;
            reducedMotion = DefaultReducedMotion;
            reduceCameraEffects = DefaultReduceCameraEffects;
            language = DefaultLanguage;
            TextLookup.CurrentLanguage = language;
            Save();
            RaiseChanged();
        }

        /// <summary>Convierte un volumen lineal (0-1) a decibelios para el AudioMixer.</summary>
        public static float LinearToDecibels(float linear)
        {
            return linear <= 0.0001f ? -80f : Mathf.Max(-80f, 20f * Mathf.Log10(linear));
        }

        private static void EnsureLoaded()
        {
            if (!loaded) ReadFromPrefs();
        }

        private static void ReadFromPrefs()
        {
            loaded = true;
            masterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeyMaster, DefaultMasterVolume));
            musicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeyMusic, DefaultMusicVolume));
            sfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeySfx, DefaultSfxVolume));
            ambienceVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeyAmbience, DefaultAmbienceVolume));
            voiceVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeyVoice, DefaultVoiceVolume));
            uiVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeyUi, DefaultUiVolume));
            mouseSensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(KeySensitivity, DefaultMouseSensitivity), MinMouseSensitivity, MaxMouseSensitivity);
            brightness = Mathf.Clamp01(PlayerPrefs.GetFloat(KeyBrightness, DefaultBrightness));
            invertY = PlayerPrefs.GetInt(KeyInvertY, DefaultInvertY ? 1 : 0) != 0;
            fov = Mathf.Clamp(PlayerPrefs.GetFloat(KeyFov, DefaultFov), MinFov, MaxFov);
            subtitlesEnabled = PlayerPrefs.GetInt(KeySubtitles, DefaultSubtitlesEnabled ? 1 : 0) != 0;
            dialogueAutoFocus = PlayerPrefs.GetInt(KeyDialogueAutoFocus, DefaultDialogueAutoFocus ? 1 : 0) != 0;
            reducedMotion = PlayerPrefs.GetInt(KeyReducedMotion, DefaultReducedMotion ? 1 : 0) != 0;
            reduceCameraEffects = PlayerPrefs.GetInt(KeyReduceCameraEffects, DefaultReduceCameraEffects ? 1 : 0) != 0;
            int rawLang = PlayerPrefs.GetInt(KeyLanguage, (int)DefaultLanguage);
            language = Enum.IsDefined(typeof(LanguageCode), rawLang) ? (LanguageCode)rawLang : DefaultLanguage;
            TextLookup.CurrentLanguage = language;
        }

        private static void RaiseChanged()
        {
            Changed?.Invoke();
        }

#if UNITY_EDITOR
        // Con "Enter Play Mode Options" sin recarga de dominio, el estado estático debe reiniciarse.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            loaded = false;
            Changed = null;
        }
#endif
    }
}
