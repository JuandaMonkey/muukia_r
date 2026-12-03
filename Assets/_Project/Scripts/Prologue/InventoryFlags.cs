using System;

namespace MUUKIA
{
    /// <summary>
    /// Sistema de inventario narrativo y banderas del Prólogo respaldado por NarrativeFlags.
    /// Registra objetos clave para el resto del juego (ej. HasMirror y MirrorGivenToSofi).
    /// </summary>
    public static class InventoryFlags
    {
        public static event Action<string, bool> OnFlagUpdated;

        public static bool HasMirror => HasFlag(PrologueMetrics.FlagHasMirror);
        public static bool MirrorGivenToSofi => HasFlag(PrologueMetrics.FlagMirrorGivenToSofi);

        public static bool HasFlag(string key)
        {
            return NarrativeFlags.Instance != null && NarrativeFlags.Instance.HasFlag(key);
        }

        public static void SetFlag(string key, bool value = true)
        {
            if (string.IsNullOrEmpty(key)) return;
            NarrativeFlags.EnsureInstance().SetFlag(key, value);
            OnFlagUpdated?.Invoke(key, value);
        }

        /// <summary>
        /// Registra el espejo portátil obtenido en la mochila de Gustavo (objeto narrativo clave).
        /// </summary>
        public static void SetMirrorCollected()
        {
            SetFlag(PrologueMetrics.FlagHasMirror, true);
            if (PlayerInventory.Instance != null)
            {
                PlayerInventory.Instance.AddPackedItem(PrologueMetrics.FlagHasMirror);
            }
        }

        /// <summary>
        /// Registra la entrega del espejo a Sofi conservando HasMirror activo en la historia.
        /// </summary>
        public static void SetMirrorGivenToSofi()
        {
            SetMirrorCollected();
            SetFlag(PrologueMetrics.FlagMirrorGivenToSofi, true);
            if (PlayerInventory.Instance != null)
            {
                PlayerInventory.Instance.AddPackedItem(PrologueMetrics.FlagMirrorGivenToSofi);
            }
        }

        public static void ResetPrologueFlags()
        {
            SetFlag(PrologueMetrics.FlagHasMirror, false);
            SetFlag(PrologueMetrics.FlagMirrorGivenToSofi, false);
            SetFlag(PrologueMetrics.FlagMomInitialTalked, false);
            SetFlag(PrologueMetrics.FlagMomFarewellDone, false);
            SetFlag(PrologueMetrics.FlagFrontDoorUnlocked, false);
            SetFlag(PrologueMetrics.FlagObstacle2Cleared, false);
            SetFlag(PrologueMetrics.FlagPrologueCompleted, false);
        }
    }
}
