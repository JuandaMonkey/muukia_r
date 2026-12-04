using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Interruptor configurable del flujo narrativo entre el Prólogo (PR03_Restos) y CH01_01_Home.
    /// Permite reactivar MONTAGE_01 o las tarjetas puente negras sin recompilar código.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_FlowConfig", menuName = "MUUKIA/Core/Flow Config")]
    public sealed class FlowConfigSO : ScriptableObject
    {
        public const string ResourcesPath = "SO_FlowConfig";

        [Header("Flujo Prólogo -> Capítulo 1")]
        [SerializeField] private bool montageEnabled = false;
        [SerializeField] private bool bridgeCardsEnabled = false;
        [SerializeField] private bool roadEnabled = false;

        [Header("Tiempos de Tarjetas (segundos)")]
        [SerializeField, Min(0.5f)] private float bridgeCardDuration = 3.2f;
        [SerializeField, Min(0.5f)] private float chapterCardDuration = 3.0f;

        public bool MontageEnabled => montageEnabled;
        public bool BridgeCardsEnabled => bridgeCardsEnabled;
        public bool RoadEnabled => roadEnabled;
        public float BridgeCardDuration => bridgeCardDuration;
        public float ChapterCardDuration => chapterCardDuration;

        public static FlowConfigSO LoadActive()
        {
            return Resources.Load<FlowConfigSO>(ResourcesPath);
        }

        public static bool IsMontageEnabledActive()
        {
            FlowConfigSO cfg = LoadActive();
            return cfg != null && cfg.montageEnabled;
        }

        public static bool IsRoadEnabledActive()
        {
            FlowConfigSO cfg = LoadActive();
            return cfg != null && cfg.roadEnabled;
        }
    }
}
