using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Tabla única de nombres sensibles de CH01_04_Obregon para permitir su ficcionalización o ajuste
    /// sin editar diálogos ni notas en código, manteniendo separada la señalética visible de calle.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_Obregon_NameTable", menuName = "MUUKIA/Narrative/Obregon Name Table")]
    public sealed class ObregonNameTableSO : ScriptableObject
    {
        [Header("Nombres Sensibles de Guion (§4 / Notas)")]
        [SerializeField] private string doctorMaderosName = "Miguel Maderos";
        [SerializeField] private string granjasMicasName = "Granjas Micas";
        [SerializeField] private string crimeStreetMentionName = "Fernando Montes de Oca";

        [Header("Señalética Visible Ficticia (Distinta al Guion)")]
        [SerializeField] private string visibleStreetSign = "C. Los Álamos Sur";
        [SerializeField] private string visibleCornerStoreSign = "Abarrotes El Mezquite";
        [SerializeField] private string visibleCastlePlaque = "Quinta Mirador · Propiedad Particular";

        public string DoctorMaderosName => doctorMaderosName;
        public string GranjasMicasName => granjasMicasName;
        public string CrimeStreetMentionName => crimeStreetMentionName;
        public string VisibleStreetSign => visibleStreetSign;
        public string VisibleCornerStoreSign => visibleCornerStoreSign;
        public string VisibleCastlePlaque => visibleCastlePlaque;

        public string Format(string template)
        {
            if (string.IsNullOrEmpty(template)) return string.Empty;
            return template
                .Replace("{Miguel Maderos}", doctorMaderosName)
                .Replace("{Granjas Micas}", granjasMicasName)
                .Replace("{Fernando Montes de Oca}", crimeStreetMentionName);
        }
    }
}
