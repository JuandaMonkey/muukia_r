using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Ancla persistente en Resources/SO_LocalizationBootstrap para garantizar que
    /// SO_TextTable_Master se cargue antes de cualquier escena sin depender del Bootstrap.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_LocalizationBootstrap", menuName = "MUUKIA/Narrative/Localization Bootstrap")]
    public sealed class LocalizationBootstrapSO : ScriptableObject
    {
        public const string ResourceName = "SO_LocalizationBootstrap";
        public TextTableSO masterTextTable;
        public TextTableSO MasterTextTable => masterTextTable;
    }
}
