using UnityEngine;

namespace MUUKIA
{
    public enum StatuePresentMode
    {
        RestoredNewStatue = 0,
        BrokenEmptyPedestal = 1,
        SupernaturalVision = 2
    }

    /// <summary>
    /// Estado configurable de la estatua en el presente (CH01_05_Crash) para cambiar
    /// su explicación/estado sin rehacer la escena.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_StatuePresentState", menuName = "MUUKIA/Narrative/Statue Present State")]
    public sealed class StatuePresentStateSO : ScriptableObject
    {
        [SerializeField] private StatuePresentMode mode = StatuePresentMode.RestoredNewStatue;
        [SerializeField] private bool fallsDuringCrashScene = true;
        [SerializeField] private string descriptionKey = "ch01.s5.statue_state";

        public StatuePresentMode Mode => mode;
        public bool FallsDuringCrashScene => fallsDuringCrashScene;
        public string DescriptionKey => descriptionKey;

        public void Configure(StatuePresentMode presentMode, bool falls, string descKey)
        {
            mode = presentMode;
            fallsDuringCrashScene = falls;
            descriptionKey = descKey;
        }
    }
}
