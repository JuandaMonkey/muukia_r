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
            Music,
            SFX
        }

        [Tooltip("Canal del AudioMixer al que se enviará este AudioSource.")]
        [SerializeField] private ChannelType channel = ChannelType.SFX;

        public ChannelType Channel => channel;

        private void Awake()
        {
            if (AudioSettingsService.Instance != null)
            {
                AudioSettingsService.Instance.Route(GetComponent<AudioSource>());
            }
        }
    }
}
