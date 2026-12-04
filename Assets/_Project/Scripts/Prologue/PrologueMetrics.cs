using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Fuente única de verdad para medidas físicas, poses del autobús chocado, huecos de gateo
    /// y claves de banderas narrativas del Prólogo (1 unidad = 1 metro).
    /// </summary>
    public static class PrologueMetrics
    {
        // Gustavo joven (niño/adolescente)
        public const float GustavoHeight = 1.48f;
        public const float GustavoEyeHeight = 1.36f;
        public const float GustavoCrouchHeight = 0.90f;
        public const float GustavoCrouchEyeHeight = 0.80f;
        public const float GustavoCrawlHeight = 0.64f;
        public const float GustavoCrawlEyeHeight = 0.54f;
        public const float GustavoRadius = 0.24f;
        public const float GustavoSkinWidth = 0.025f;
        public const float GustavoStepOffset = 0.30f;
        public const float GustavoSlopeLimit = 45f;
        public const float PrologueMotherHeight = 1.64f;

        // Hueco de gateo/agachado en PR03_Restos (0.96 m local => ~0.92 m vertical real para pasar agachado o gateando)
        public const float CrawlGapHeight = 0.96f;
        public const float CrawlGapWidth = 1.05f;

        // Autobús escolar/foráneo (ancho exterior 2.60 m = muros 2*0.10 + 2+2 asientos 0.42 + moldura 0.04 + pasillo 0.64)
        public const float BusLength = 10.60f;
        public const float BusWidth = 2.60f;
        public const float BusHeight = 3.20f;
        public const float BusFloorY = 1.00f;
        public const float BusAisleWidth = 0.64f;
        public const float BusSeatWidth = 0.42f;
        public const float BusDoorWidth = 0.85f;
        public const float BusDoorHeight = 2.05f;

        // Pose final exacta del autobús chocado en PR03_Restos (empuje hacia -X por caída desde +X)
        public static readonly Vector3 WreckBusPosition = new Vector3(1.20f, -0.15f, 300.00f);
        public static readonly Vector3 WreckBusEuler = new Vector3(7.5f, -22.0f, 3.5f);

        // Coordenadas locales dentro de BusWreck_Root
        public static readonly Vector3 LocalPuntoA = new Vector3(0.00f, BusFloorY, -2.80f);
        public static readonly Vector3 LocalObstacle1 = new Vector3(0.00f, BusFloorY, 0.20f);
        public static readonly Vector3 LocalObstacle2 = new Vector3(0.00f, BusFloorY, 2.80f);
        public static readonly Vector3 LocalPuntoB = new Vector3(0.15f, 0.97f, 6.25f);

        // Posiciones exteriores compartidas de PR03_Restos (Muukia cerca al bajar del camión)
        public static readonly Vector3 WorldTriggerCPos = new Vector3(0.80f, 0.90f, 314.00f);
        public static readonly Vector3 WorldDancerPos = new Vector3(3.20f, 0.00f, 327.50f);

        // Claves de inventario y banderas narrativas del Prólogo
        public const string FlagHasMirror = "HasMirror";
        public const string FlagMirrorGivenToSofi = "MirrorGivenToSofi";
        public const string FlagMomInitialTalked = "Prologue_MomInitialTalked";
        public const string FlagMomFarewellDone = "Prologue_MomFarewellDone";
        public const string FlagFrontDoorUnlocked = "Prologue_FrontDoorUnlocked";
        public const string FlagObstacle2Cleared = "Prologue_Obstacle2Cleared";
        public const string FlagPrologueCompleted = "Prologue_Completed";
    }
}
