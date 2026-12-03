using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Declara a qué canal del mixer pertenece un AudioSource cuando no tiene grupo asignado
    /// en el Inspector. <see cref="AudioSettingsService"/> lo usa al enrutar las fuentes de cada escena.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AudioSource))]
    public sealed class AudioChannel : MonoBehaviour
    {
        public enum ChannelType
        {
            Music = 0,
            SFX = 1,
            Ambience = 2,
            Voice = 3,
            UI = 4
        }

        [Tooltip("Canal del AudioMixer al que se enviará este AudioSource.")]
        [SerializeField] private ChannelType channel = ChannelType.SFX;

        public ChannelType Channel => channel;

        public void SetChannel(ChannelType targetChannel)
        {
            channel = targetChannel;
        }

        private void Awake()
        {
            if (AudioSettingsService.Instance != null)
            {
                AudioSettingsService.Instance.Route(GetComponent<AudioSource>());
            }
        }
    }
}
