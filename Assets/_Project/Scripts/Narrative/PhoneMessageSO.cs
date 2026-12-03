using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Definición reutilizable de mensaje de teléfono móvil para escenas del Capítulo 1.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_PhoneMsg_New", menuName = "MUUKIA/Narrative/Phone Message")]
    public sealed class PhoneMessageSO : ScriptableObject
    {
        [SerializeField] private string messageId;
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private string senderKey;
        [SerializeField] private string bodyKey;
        [SerializeField] private string timestampText = "09:42";
        [SerializeField] private float displayDuration = 6.0f;
        [SerializeField] private AudioClip vibrateClip;

        public string MessageId => messageId;
        public TextTableSO TextTable => textTable;
        public string SenderKey => senderKey;
        public string BodyKey => bodyKey;
        public string TimestampText => timestampText;
        public float DisplayDuration => displayDuration;
        public AudioClip VibrateClip => vibrateClip;

        public string ResolveSender() => TextLookup.Resolve(senderKey, textTable);
        public string ResolveBody() => TextLookup.Resolve(bodyKey, textTable);
    }
}
