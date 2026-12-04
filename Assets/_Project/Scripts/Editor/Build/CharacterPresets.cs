#if UNITY_EDITOR
using UnityEngine;

namespace MUUKIA.BuildTools
{
    public enum CharacterHairStyle { Short = 0, Parted = 1, Bun = 2, Ponytail = 3, Cap = 4 }
    public enum CharacterGarmentLayer { StandardShirt = 0, CardiganFold = 1, SkirtHem = 2, JacketCollar = 3, ClinicCoat = 4, SafetyVest = 5 }

    public struct CharacterVisualSpec
    {
        public string Id;
        public float HeightMeters;
        public float WidthScale;
        public float DepthScale;
        public Color SkinColor;
        public Color HairColor;
        public Color TopColor;
        public Color BottomColor;
        public Color LayerColor;
        public Color ShoeColor;
        public CharacterHairStyle HairStyle;
        public CharacterGarmentLayer GarmentLayer;
        public CharacterPoseId DefaultPose;
        public float SeatHeight;
        public bool Hunched;
        public bool IncludeEyelids;
        public bool RolledRightSleeve;
    }

    /// <summary>
    /// Tabla de variación única por personaje (complexión, piel, cabello, vestimenta y calzado).
    /// </summary>
    public static class CharacterPresets
    {
        public static CharacterVisualSpec Get(string presetKey)
        {
            switch (presetKey)
            {
                case "GustavoChild":
                    return Spec("GustavoChild", 1.48f, 0.94f, 0.94f,
                        new Color(0.68f, 0.50f, 0.37f), new Color(0.11f, 0.09f, 0.08f),
                        new Color(0.56f, 0.41f, 0.24f), new Color(0.18f, 0.22f, 0.28f),
                        new Color(0.42f, 0.30f, 0.18f), new Color(0.14f, 0.11f, 0.09f),
                        CharacterHairStyle.Parted, CharacterGarmentLayer.StandardShirt, CharacterPoseId.Standing);
                case "MotherPrologue":
                    return Spec("MotherPrologue", PrologueMetrics.PrologueMotherHeight, 0.96f, 0.96f,
                        new Color(0.66f, 0.49f, 0.38f), new Color(0.24f, 0.22f, 0.21f),
                        new Color(0.46f, 0.39f, 0.34f), new Color(0.19f, 0.18f, 0.17f),
                        new Color(0.30f, 0.25f, 0.22f), new Color(0.12f, 0.10f, 0.09f),
                        CharacterHairStyle.Bun, CharacterGarmentLayer.SkirtHem, CharacterPoseId.Standing);
                case "Sofi":
                    return Spec("Sofi", 1.32f, 0.90f, 0.90f,
                        new Color(0.70f, 0.53f, 0.40f), new Color(0.14f, 0.10f, 0.08f),
                        new Color(0.52f, 0.34f, 0.31f), new Color(0.21f, 0.20f, 0.24f),
                        new Color(0.38f, 0.23f, 0.22f), new Color(0.15f, 0.12f, 0.11f),
                        CharacterHairStyle.Ponytail, CharacterGarmentLayer.SkirtHem, CharacterPoseId.Standing);
                case "Kike":
                    return Spec("Kike", 1.52f, 0.98f, 0.96f,
                        new Color(0.62f, 0.45f, 0.33f), new Color(0.09f, 0.08f, 0.07f),
                        new Color(0.52f, 0.39f, 0.21f), new Color(0.17f, 0.21f, 0.27f),
                        new Color(0.34f, 0.26f, 0.17f), new Color(0.12f, 0.11f, 0.10f),
                        CharacterHairStyle.Short, CharacterGarmentLayer.JacketCollar, CharacterPoseId.Standing);
                case "Carlitos":
                    return Spec("Carlitos", 1.44f, 0.90f, 0.92f,
                        new Color(0.69f, 0.52f, 0.39f), new Color(0.16f, 0.12f, 0.09f),
                        new Color(0.33f, 0.37f, 0.28f), new Color(0.22f, 0.20f, 0.17f),
                        new Color(0.25f, 0.28f, 0.22f), new Color(0.14f, 0.12f, 0.10f),
                        CharacterHairStyle.Parted, CharacterGarmentLayer.CardiganFold, CharacterPoseId.Standing);
                case "Alexito":
                    return Spec("Alexito", 1.38f, 0.92f, 0.90f,
                        new Color(0.64f, 0.47f, 0.35f), new Color(0.12f, 0.10f, 0.09f),
                        new Color(0.34f, 0.39f, 0.44f), new Color(0.24f, 0.21f, 0.18f),
                        new Color(0.45f, 0.34f, 0.22f), new Color(0.13f, 0.12f, 0.11f),
                        CharacterHairStyle.Short, CharacterGarmentLayer.StandardShirt, CharacterPoseId.Standing);
                case "Juanda":
                    return Spec("Juanda", 1.50f, 1.06f, 1.04f,
                        new Color(0.60f, 0.43f, 0.31f), new Color(0.10f, 0.09f, 0.08f),
                        new Color(0.44f, 0.26f, 0.19f), new Color(0.18f, 0.18f, 0.19f),
                        new Color(0.32f, 0.19f, 0.14f), new Color(0.12f, 0.10f, 0.08f),
                        CharacterHairStyle.Cap, CharacterGarmentLayer.JacketCollar, CharacterPoseId.Standing);
                case "BusDriver":
                    return Spec("BusDriver", 1.75f, 1.12f, 1.10f,
                        new Color(0.61f, 0.44f, 0.33f), new Color(0.18f, 0.16f, 0.15f),
                        new Color(0.34f, 0.36f, 0.38f), new Color(0.14f, 0.14f, 0.16f),
                        new Color(0.21f, 0.23f, 0.26f), new Color(0.09f, 0.08f, 0.08f),
                        CharacterHairStyle.Cap, CharacterGarmentLayer.JacketCollar, CharacterPoseId.SeatedBus, 0.44f);
                case "MotherAged":
                    return Spec("MotherAged", 1.58f, 0.94f, 0.95f,
                        new Color(0.64f, 0.50f, 0.41f), new Color(0.42f, 0.41f, 0.40f),
                        new Color(0.34f, 0.36f, 0.40f), new Color(0.19f, 0.18f, 0.18f),
                        new Color(0.24f, 0.26f, 0.31f), new Color(0.11f, 0.10f, 0.10f),
                        CharacterHairStyle.Bun, CharacterGarmentLayer.CardiganFold, CharacterPoseId.SeatedChair, 0.45f, hunched: true);
                case "ClinicStaff":
                    return Spec("ClinicStaff", 1.72f, 0.98f, 0.96f,
                        new Color(0.67f, 0.51f, 0.39f), new Color(0.14f, 0.12f, 0.11f),
                        new Color(0.66f, 0.67f, 0.65f), new Color(0.21f, 0.24f, 0.26f),
                        new Color(0.54f, 0.56f, 0.55f), new Color(0.18f, 0.18f, 0.18f),
                        CharacterHairStyle.Bun, CharacterGarmentLayer.ClinicCoat, CharacterPoseId.Standing);
                case "Neighbor":
                    return Spec("Neighbor", 1.74f, 1.06f, 1.04f,
                        new Color(0.62f, 0.45f, 0.34f), new Color(0.28f, 0.26f, 0.24f),
                        new Color(0.44f, 0.36f, 0.27f), new Color(0.19f, 0.18f, 0.16f),
                        new Color(0.32f, 0.25f, 0.19f), new Color(0.13f, 0.10f, 0.08f),
                        CharacterHairStyle.Parted, CharacterGarmentLayer.JacketCollar, CharacterPoseId.Standing);
                case "Rescuer":
                    return Spec("Rescuer", 1.76f, 1.08f, 1.06f,
                        new Color(0.64f, 0.47f, 0.35f), new Color(0.12f, 0.11f, 0.10f),
                        new Color(0.14f, 0.17f, 0.22f), new Color(0.12f, 0.13f, 0.16f),
                        new Color(0.74f, 0.36f, 0.14f), new Color(0.09f, 0.09f, 0.09f),
                        CharacterHairStyle.Cap, CharacterGarmentLayer.SafetyVest, CharacterPoseId.Standing);
                case "SecurityGuard":
                    return Spec("SecurityGuard", 1.77f, 1.08f, 1.05f,
                        new Color(0.60f, 0.44f, 0.33f), new Color(0.12f, 0.11f, 0.10f),
                        new Color(0.24f, 0.32f, 0.44f), new Color(0.12f, 0.14f, 0.18f),
                        new Color(0.18f, 0.23f, 0.31f), new Color(0.08f, 0.08f, 0.09f),
                        CharacterHairStyle.Cap, CharacterGarmentLayer.JacketCollar, CharacterPoseId.Standing);
                case "WaitingWoman":
                    return Spec("WaitingWoman", 1.62f, 0.96f, 0.96f,
                        new Color(0.66f, 0.50f, 0.38f), new Color(0.28f, 0.24f, 0.22f),
                        new Color(0.58f, 0.46f, 0.42f), new Color(0.22f, 0.20f, 0.24f),
                        new Color(0.42f, 0.31f, 0.29f), new Color(0.14f, 0.12f, 0.11f),
                        CharacterHairStyle.Bun, CharacterGarmentLayer.SkirtHem, CharacterPoseId.SeatedChair, 0.46f);
                case "Gardener":
                    return Spec("Gardener", 1.71f, 1.04f, 1.02f,
                        new Color(0.58f, 0.41f, 0.30f), new Color(0.15f, 0.13f, 0.11f),
                        new Color(0.48f, 0.44f, 0.32f), new Color(0.21f, 0.22f, 0.19f),
                        new Color(0.32f, 0.36f, 0.24f), new Color(0.14f, 0.11f, 0.09f),
                        CharacterHairStyle.Cap, CharacterGarmentLayer.StandardShirt, CharacterPoseId.Standing);
                case "DepartingParent":
                    return Spec("DepartingParent", 1.68f, 1.00f, 0.98f,
                        new Color(0.65f, 0.48f, 0.36f), new Color(0.16f, 0.12f, 0.10f),
                        new Color(0.42f, 0.45f, 0.40f), new Color(0.19f, 0.21f, 0.26f),
                        new Color(0.32f, 0.30f, 0.27f), new Color(0.12f, 0.11f, 0.10f),
                        CharacterHairStyle.Ponytail, CharacterGarmentLayer.CardiganFold, CharacterPoseId.Standing);
                default:
                    return Spec("GustavoAdult", 1.80f, 1.02f, 1.00f,
                        new Color(0.66f, 0.49f, 0.36f), new Color(0.11f, 0.09f, 0.08f),
                        new Color(0.54f, 0.41f, 0.25f), new Color(0.17f, 0.21f, 0.28f),
                        new Color(0.35f, 0.27f, 0.18f), new Color(0.12f, 0.10f, 0.09f),
                        CharacterHairStyle.Parted, CharacterGarmentLayer.JacketCollar, CharacterPoseId.Standing, rolledSleeve: true);
            }
        }

        private static CharacterVisualSpec Spec(
            string id, float h, float w, float d,
            Color skin, Color hair, Color top, Color bottom, Color layer, Color shoe,
            CharacterHairStyle hs, CharacterGarmentLayer gl, CharacterPoseId pose,
            float seatH = 0.45f, bool hunched = false, bool rolledSleeve = false)
        {
            return new CharacterVisualSpec
            {
                Id = id, HeightMeters = h, WidthScale = w, DepthScale = d,
                SkinColor = skin, HairColor = hair, TopColor = top, BottomColor = bottom,
                LayerColor = layer, ShoeColor = shoe, HairStyle = hs, GarmentLayer = gl,
                DefaultPose = pose, SeatHeight = seatH, Hunched = hunched, IncludeEyelids = true,
                RolledRightSleeve = rolledSleeve
            };
        }
    }
}
#endif
