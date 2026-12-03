using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace MUUKIA
{
    /// <summary>
    /// Servicio persistente que conecta <see cref="GameSettings"/> con el AudioMixer real del juego.
    /// - Aplica los parámetros expuestos MasterVolume / MusicVolume / SFXVolume en decibelios.
    /// - Enruta al grupo SFX cualquier AudioSource de las escenas que no tenga grupo asignado
    ///   (o al grupo Music si lleva un <see cref="AudioChannel"/> configurado como música).
    /// Se crea automáticamente antes de cargar la primera escena y sobrevive a los cambios de escena.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AudioSettingsService : MonoBehaviour
    {
        public const string MixerResourcePath = "MUUKIA_AudioMixer";
        public const string MasterParam = "MasterVolume";
        public const string MusicParam = "MusicVolume";
        public const string SfxParam = "SFXVolume";
        public const string AmbienceParam = "AmbienceVolume";
        public const string VoiceParam = "VoiceVolume";
        public const string UiParam = "UIVolume";

        public static AudioSettingsService Instance { get; private set; }

        [Header("AudioMixer")]
        [Tooltip("Mixer principal con 6 grupos: Master, Music, SFX, Ambience, Voice y UI.")]
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private AudioMixerGroup musicGroup;
        [SerializeField] private AudioMixerGroup sfxGroup;
        [SerializeField] private AudioMixerGroup ambienceGroup;
        [SerializeField] private AudioMixerGroup voiceGroup;
        [SerializeField] private AudioMixerGroup uiGroup;
        [Tooltip("Activar solo si los parámetros fueron expuestos nativamente desde AudioMixer.")]
        [SerializeField] private bool useExposedMixerParameters = false;

        private readonly System.Collections.Generic.Dictionary<AudioSource, float> baseVolumesBySource = new System.Collections.Generic.Dictionary<AudioSource, float>();
        private bool hasTestedParameters = false;
        private bool hasMasterParam = false;
        private bool hasMusicParam = false;
        private bool hasSfxParam = false;
        private bool hasAmbienceParam = false;
        private bool hasVoiceParam = false;
        private bool hasUiParam = false;

        public AudioMixer Mixer => mixer;
        public AudioMixerGroup MusicGroup => musicGroup;
        public AudioMixerGroup SfxGroup => sfxGroup;
        public AudioMixerGroup AmbienceGroup => ambienceGroup;
        public AudioMixerGroup VoiceGroup => voiceGroup;
        public AudioMixerGroup UiGroup => uiGroup;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (Instance != null) return;
            GameObject go = new GameObject("[MUUKIA] AudioSettingsService");
            DontDestroyOnLoad(go);
            go.AddComponent<AudioSettingsService>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            ResolveMixer();
            GameSettings.Changed += ApplyVolumes;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void Start()
        {
            // AudioMixer.SetFloat no se conserva si se llama durante Awake: se aplica en Start.
            ApplyVolumes();
            RouteSceneAudioSources();
        }

        private void OnDestroy()
        {
            if (Instance != this) return;
            GameSettings.Changed -= ApplyVolumes;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }

        private void ResolveMixer()
        {
            if (mixer == null) mixer = Resources.Load<AudioMixer>(MixerResourcePath);

            if (mixer == null)
            {
                // Fallback elegante mientras se termina de enlazar el mixer
                AudioListener.volume = GameSettings.MasterVolume;
                return;
            }

            if (musicGroup == null) musicGroup = FindGroup("Music");
            if (sfxGroup == null) sfxGroup = FindGroup("SFX");
            if (ambienceGroup == null) ambienceGroup = FindGroup("Ambience");
            if (voiceGroup == null) voiceGroup = FindGroup("Voice");
            if (uiGroup == null) uiGroup = FindGroup("UI");

            DetectExposedParameters();
        }

        private void DetectExposedParameters()
        {
            if (mixer == null || !useExposedMixerParameters)
            {
                hasMasterParam = hasMusicParam = hasSfxParam = hasAmbienceParam = hasVoiceParam = hasUiParam = false;
                hasTestedParameters = true;
                return;
            }

            hasMasterParam = mixer.GetFloat(MasterParam, out _);
            hasMusicParam = mixer.GetFloat(MusicParam, out _);
            hasSfxParam = mixer.GetFloat(SfxParam, out _);
            hasAmbienceParam = mixer.GetFloat(AmbienceParam, out _);
            hasVoiceParam = mixer.GetFloat(VoiceParam, out _);
            hasUiParam = mixer.GetFloat(UiParam, out _);
            hasTestedParameters = true;
        }

        private AudioMixerGroup FindGroup(string groupName)
        {
            AudioMixerGroup[] groups = mixer.FindMatchingGroups(groupName);
            foreach (AudioMixerGroup g in groups)
            {
                if (g != null && g.name == groupName) return g;
            }
            Debug.LogWarning($"[MUUKIA Audio] El AudioMixer no contiene el grupo '{groupName}'.");
            return null;
        }

        /// <summary>Escribe en el mixer los volúmenes actuales de <see cref="GameSettings"/>.</summary>
        public void ApplyVolumes()
        {
            AudioListener.volume = GameSettings.MasterVolume;

            if (mixer == null) return;
            if (!hasTestedParameters) DetectExposedParameters();

            if (hasMasterParam) mixer.SetFloat(MasterParam, GameSettings.LinearToDecibels(GameSettings.MasterVolume));
            if (hasMusicParam) mixer.SetFloat(MusicParam, GameSettings.LinearToDecibels(GameSettings.MusicVolume));
            if (hasSfxParam) mixer.SetFloat(SfxParam, GameSettings.LinearToDecibels(GameSettings.SfxVolume));
            if (hasAmbienceParam) mixer.SetFloat(AmbienceParam, GameSettings.LinearToDecibels(GameSettings.AmbienceVolume));
            if (hasVoiceParam) mixer.SetFloat(VoiceParam, GameSettings.LinearToDecibels(GameSettings.VoiceVolume));
            if (hasUiParam) mixer.SetFloat(UiParam, GameSettings.LinearToDecibels(GameSettings.UiVolume));

            AudioSource[] sources = FindObjectsByType<AudioSource>(FindObjectsInactive.Include);
            for (int i = 0; i < sources.Length; i++)
            {
                ApplyChannelVolumeToSource(sources[i]);
            }
        }

        private void ApplyChannelVolumeToSource(AudioSource source)
        {
            if (source == null) return;

            if (!baseVolumesBySource.TryGetValue(source, out float baseVol))
            {
                baseVol = source.volume;
                baseVolumesBySource[source] = baseVol;
            }

            AudioChannel channel = source.GetComponent<AudioChannel>();
            float scalar = GameSettings.SfxVolume;
            if (channel != null)
            {
                scalar = channel.Channel switch
                {
                    AudioChannel.ChannelType.Music => hasMusicParam ? 1f : GameSettings.MusicVolume,
                    AudioChannel.ChannelType.Ambience => hasAmbienceParam ? 1f : GameSettings.AmbienceVolume,
                    AudioChannel.ChannelType.Voice => hasVoiceParam ? 1f : GameSettings.VoiceVolume,
                    AudioChannel.ChannelType.UI => hasUiParam ? 1f : GameSettings.UiVolume,
                    _ => hasSfxParam ? 1f : GameSettings.SfxVolume
                };
            }
            else if (musicGroup != null && source.outputAudioMixerGroup == musicGroup) scalar = hasMusicParam ? 1f : GameSettings.MusicVolume;
            else if (ambienceGroup != null && source.outputAudioMixerGroup == ambienceGroup) scalar = hasAmbienceParam ? 1f : GameSettings.AmbienceVolume;
            else if (voiceGroup != null && source.outputAudioMixerGroup == voiceGroup) scalar = hasVoiceParam ? 1f : GameSettings.VoiceVolume;
            else if (uiGroup != null && source.outputAudioMixerGroup == uiGroup) scalar = hasUiParam ? 1f : GameSettings.UiVolume;
            else if (hasSfxParam) scalar = 1f;

            source.volume = baseVol * scalar;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            baseVolumesBySource.Clear();
            ApplyVolumes();
            RouteSceneAudioSources();
            StopAllCoroutines();
            StartCoroutine(DelayedRouting());
        }

        private System.Collections.IEnumerator DelayedRouting()
        {
            // Segunda pasada para fuentes creadas en Start o por sistemas de arranque en tiempo de ejecución.
            yield return null;
            RouteSceneAudioSources();
            yield return new WaitForSecondsRealtime(1.5f);
            RouteSceneAudioSources();
        }

        /// <summary>
        /// Asigna un grupo del mixer a todos los AudioSource sin salida configurada.
        /// Sin esto, los sonidos del juego ignorarían los sliders de Music y SFX.
        /// </summary>
        public void RouteSceneAudioSources()
        {
            if (mixer == null) return;

            AudioSource[] sources = FindObjectsByType<AudioSource>(FindObjectsInactive.Include);
            foreach (AudioSource source in sources)
            {
                Route(source);
            }
        }

        /// <summary>Enruta un AudioSource concreto (usado también por fuentes creadas en tiempo de ejecución).</summary>
        public void Route(AudioSource source)
        {
            if (source == null || source.outputAudioMixerGroup != null) return;

            AudioChannel channel = source.GetComponent<AudioChannel>();
            AudioMixerGroup group = sfxGroup;
            if (channel != null)
            {
                group = channel.Channel switch
                {
                    AudioChannel.ChannelType.Music => musicGroup,
                    AudioChannel.ChannelType.Ambience => ambienceGroup != null ? ambienceGroup : musicGroup,
                    AudioChannel.ChannelType.Voice => voiceGroup != null ? voiceGroup : sfxGroup,
                    AudioChannel.ChannelType.UI => uiGroup != null ? uiGroup : sfxGroup,
                    _ => sfxGroup
                };
            }
            source.outputAudioMixerGroup = group != null ? group : sfxGroup;
            ApplyChannelVolumeToSource(source);
        }

        /// <summary>Lee el valor en dB de un parámetro expuesto de forma segura.</summary>
        public bool TryGetParameter(string parameter, out float decibels)
        {
            decibels = 0f;
            if (mixer == null || string.IsNullOrEmpty(parameter)) return false;

            if (parameter == MasterParam && !hasMasterParam) return false;
            if (parameter == MusicParam && !hasMusicParam) return false;
            if (parameter == SfxParam && !hasSfxParam) return false;
            if (parameter == AmbienceParam && !hasAmbienceParam) return false;
            if (parameter == VoiceParam && !hasVoiceParam) return false;
            if (parameter == UiParam && !hasUiParam) return false;

            return mixer.GetFloat(parameter, out decibels);
        }
    }
}
