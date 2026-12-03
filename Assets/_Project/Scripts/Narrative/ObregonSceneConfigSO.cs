using UnityEngine;

namespace MUUKIA
{
    /// <summary>Valores de producción sustituibles de la escena del crimen; no fija víctima ni acceso.</summary>
    [CreateAssetMenu(fileName = "SO_CH01_04_ObregonConfig", menuName = "MUUKIA/Chapter 1/Obregon Scene Config")]
    public sealed class ObregonSceneConfigSO : ScriptableObject
    {
        [SerializeField] private bool showVictimPlaceholder;
        [SerializeField] private bool crimeSiteAccessible = true;
        [SerializeField] private string victimLabelKey = "ch01.s4.victim.pending";
        [SerializeField] private string siteNameKey = "ch01.s4.location";

        public bool ShowVictimPlaceholder => showVictimPlaceholder;
        public bool CrimeSiteAccessible => crimeSiteAccessible;
        public string VictimLabelKey => victimLabelKey;
        public string SiteNameKey => siteNameKey;
    }
}
