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

        public static AudioSettingsService Instance { get; private set; }

        [Header("AudioMixer")]
        [Tooltip("Mixer principal con los grupos Master, Music y SFX. Se carga desde Resources si está vacío.")]
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private AudioMixerGroup musicGroup;
        [SerializeField] private AudioMixerGroup sfxGroup;

        private bool hasTestedParameters = false;
        private bool hasMasterParam = false;
        private bool hasMusicParam = false;
        private bool hasSfxParam = false;

        public AudioMixer Mixer => mixer;
        public AudioMixerGroup MusicGroup => musicGroup;
        public AudioMixerGroup SfxGroup => sfxGroup;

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

            DetectExposedParameters();
        }

        private void DetectExposedParameters()
        {
            if (mixer == null) return;

            // Validar contra el mixer compilado en tiempo de ejecución; si GetFloat es false,
            // evita llamadas repetidas a SetFloat que emiten "Exposed name does not exist".
            hasMasterParam = mixer.GetFloat(MasterParam, out _);
            hasMusicParam = mixer.GetFloat(MusicParam, out _);
            hasSfxParam = mixer.GetFloat(SfxParam, out _);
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
            // Control maestro garantizado a nivel de AudioListener (hardware/salida global)
            AudioListener.volume = GameSettings.MasterVolume;

            if (mixer == null) return;

            if (!hasTestedParameters)
            {
                DetectExposedParameters();
            }

            if (hasMasterParam)
            {
                mixer.SetFloat(MasterParam, GameSettings.LinearToDecibels(GameSettings.MasterVolume));
            }

            if (hasMusicParam)
            {
                mixer.SetFloat(MusicParam, GameSettings.LinearToDecibels(GameSettings.MusicVolume));
            }

            if (hasSfxParam)
            {
                mixer.SetFloat(SfxParam, GameSettings.LinearToDecibels(GameSettings.SfxVolume));
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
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
            bool isMusic = channel != null && channel.Channel == AudioChannel.ChannelType.Music;
            source.outputAudioMixerGroup = isMusic ? musicGroup : sfxGroup;
        }

        /// <summary>Lee el valor en dB de un parámetro expuesto de forma segura.</summary>
        public bool TryGetParameter(string parameter, out float decibels)
        {
            decibels = 0f;
            if (mixer == null || string.IsNullOrEmpty(parameter)) return false;

            if (parameter == MasterParam && !hasMasterParam) return false;
            if (parameter == MusicParam && !hasMusicParam) return false;
            if (parameter == SfxParam && !hasSfxParam) return false;

            return mixer.GetFloat(parameter, out decibels);
        }
    }
}
