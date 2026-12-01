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
        public const float DefaultMouseSensitivity = 1.0f;

        public const float MinMouseSensitivity = 0.1f;
        public const float MaxMouseSensitivity = 5.0f;

        // Claves conservadas del sistema anterior para no perder los volúmenes guardados.
        private const string KeyMaster = "MUUKIA_MasterVolume";
        private const string KeyMusic = "MUUKIA_MusicVolume";
        private const string KeySfx = "MUUKIA_SFXVolume";
        private const string KeySensitivity = "MUUKIA_MouseSensitivity";

        private static bool loaded;
        private static float masterVolume;
        private static float musicVolume;
        private static float sfxVolume;
        private static float mouseSensitivity;

        /// <summary>Se dispara cada vez que cambia cualquier valor (aplicado en vivo, no necesariamente guardado).</summary>
        public static event Action Changed;

        public static float MasterVolume { get { EnsureLoaded(); return masterVolume; } }
        public static float MusicVolume { get { EnsureLoaded(); return musicVolume; } }
        public static float SfxVolume { get { EnsureLoaded(); return sfxVolume; } }
        public static float MouseSensitivity { get { EnsureLoaded(); return mouseSensitivity; } }

        /// <summary>True si hay valores aplicados que todavía no se han guardado en disco.</summary>
        public static bool HasUnsavedChanges
        {
            get
            {
                EnsureLoaded();
                return !Mathf.Approximately(masterVolume, PlayerPrefs.GetFloat(KeyMaster, DefaultMasterVolume)) ||
                       !Mathf.Approximately(musicVolume, PlayerPrefs.GetFloat(KeyMusic, DefaultMusicVolume)) ||
                       !Mathf.Approximately(sfxVolume, PlayerPrefs.GetFloat(KeySfx, DefaultSfxVolume)) ||
                       !Mathf.Approximately(mouseSensitivity, PlayerPrefs.GetFloat(KeySensitivity, DefaultMouseSensitivity));
            }
        }

        public static void SetMasterVolume(float value) { EnsureLoaded(); masterVolume = Mathf.Clamp01(value); RaiseChanged(); }
        public static void SetMusicVolume(float value) { EnsureLoaded(); musicVolume = Mathf.Clamp01(value); RaiseChanged(); }
        public static void SetSfxVolume(float value) { EnsureLoaded(); sfxVolume = Mathf.Clamp01(value); RaiseChanged(); }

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
            PlayerPrefs.SetFloat(KeySensitivity, mouseSensitivity);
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
            mouseSensitivity = DefaultMouseSensitivity;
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
            mouseSensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(KeySensitivity, DefaultMouseSensitivity), MinMouseSensitivity, MaxMouseSensitivity);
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
