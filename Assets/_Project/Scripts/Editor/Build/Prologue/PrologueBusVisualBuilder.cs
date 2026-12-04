#if UNITY_EDITOR
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Viste visualmente los autobuses de PR01 (estacionado), PR02 (en movimiento, isStatic=false)
    /// y PR03 (chocado/dañado, manteniendo intactos todos los colliders, rampas y huecos de gateo).
    /// </summary>
    public static class PrologueBusVisualBuilder
    {
        public static void DressBus(
            Transform busRoot, MUUKIA_StyleProfile style, PrologueMaterialLibrarySO mats,
            bool damaged, bool isStatic)
        {
            if (busRoot == null || mats == null) return;

            Transform old = busRoot.Find("Visual_BusDetails");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            Material bodyMat = damaged ? mats.PaintedMetalRustDamaged : mats.PaintedMetalRust;
            Material floorMat = damaged ? mats.BusRubberFloorDamaged : mats.BusRubberFloor;
            Material seatMat = damaged ? mats.BusVinylSeatDamaged : mats.BusVinylSeat;
            Material woodMat = damaged ? mats.WoodDarkWornDamaged : mats.WoodDarkWorn;
            Material rubberMat = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Props/M_Veh_Rubber.mat", damaged ? mats.AsphaltRoadDamaged : mats.AsphaltRoad);
            Material metalBrushed = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Props/M_Prop_MetalBrushed.mat", bodyMat);
            Material glassPaneMat = damaged ? mats.GlassShattered : mats.GlassDirty;
            Material fabricMat = damaged ? mats.FabricCanvasDamaged : mats.FabricCanvas;

            RematerializeShell(busRoot, bodyMat, floorMat, seatMat, rubberMat, isStatic);

            var details = new GameObject("Visual_BusDetails").transform;
            details.SetParent(busRoot, false);
            details.gameObject.isStatic = isStatic;

            BuildExteriorTrim(details, bodyMat, metalBrushed, rubberMat, glassPaneMat, mats, damaged, isStatic);
            BuildInteriorDetails(details, style, mats, bodyMat, seatMat, woodMat, metalBrushed, rubberMat, fabricMat, damaged, isStatic);

            if (damaged)
            {
                DressWreckObstaclesAndDebris(busRoot, details, mats, bodyMat, seatMat, fabricMat, metalBrushed);
            }
        }

        private static void RematerializeShell(
            Transform busRoot, Material bodyMat, Material floorMat, Material seatMat, Material rubberMat, bool isStatic)
        {
            PrologueArtPassUtil.ApplyMat(busRoot, "Chassis", rubberMat);
            for (int i = 0; i < 4; i++) PrologueArtPassUtil.ApplyMat(busRoot, "Wheel_" + i, rubberMat);
            PrologueArtPassUtil.ApplyMat(busRoot, "Floor_Main", floorMat);
            PrologueArtPassUtil.ApplyMat(busRoot, "Floor_Cabin", floorMat);
            for (int s = 0; s < 4; s++) PrologueArtPassUtil.ApplyMat(busRoot, "Step_" + s, floorMat);
            PrologueArtPassUtil.ApplyMatByPrefix(busRoot, "Wall_", bodyMat, recursive: false);
            PrologueArtPassUtil.ApplyMatByPrefix(busRoot, "WinPillar", bodyMat, recursive: false);
            PrologueArtPassUtil.ApplyMatByPrefix(busRoot, "Roof_", bodyMat, recursive: false);
            PrologueArtPassUtil.ApplyMatByPrefix(busRoot, "Front_", bodyMat, recursive: false);
            PrologueArtPassUtil.ApplyMat(busRoot, "Exit_WindshieldRamp", bodyMat);
            Transform drvSeat = busRoot.Find("DriverSeat");
            if (drvSeat != null)
            {
                PrologueArtPassUtil.ApplyMat(drvSeat.gameObject, seatMat);
                foreach (Transform p in drvSeat) PrologueArtPassUtil.ApplyMat(p.gameObject, seatMat);
            }

            foreach (Transform child in busRoot)
            {
                if (!child.name.StartsWith("Seat_R")) continue;
                Transform cushion = child.Find("Cushion");
                Transform back = child.Find("Back");
                PrologueArtPassUtil.ApplyMat(cushion != null ? cushion.gameObject : null, seatMat);
                PrologueArtPassUtil.ApplyMat(back != null ? back.gameObject : null, seatMat);
                if (back != null)
                {
                    PrologueArtPassUtil.AddVisualPrim(back, "Visual_TopRail", PrimitiveType.Cube,
                        new Vector3(0f, 0.50f, 0f), Vector3.zero, new Vector3(1.02f, 0.05f, 1.35f), bodyMat, isStatic);
                }
            }
        }

        private static void BuildExteriorTrim(
            Transform details, Material bodyMat, Material metalBrushed, Material rubberMat,
            Material glassPaneMat, PrologueMaterialLibrarySO mats, bool damaged, bool isStatic)
        {
            float[] wx = { -1.13f, 1.13f };
            float[] wz = { -3.15f, 3.35f };
            for (int i = 0; i < 4; i++)
            {
                float sx = wx[i % 2];
                float sign = sx < 0 ? -1f : 1f;
                PrologueArtPassUtil.AddVisualPrim(details, "Rim_" + i, PrimitiveType.Cylinder,
                    new Vector3(sx + sign * 0.06f, 0.48f, wz[i / 2]), new Vector3(0f, 0f, 90f),
                    new Vector3(0.50f, 0.04f, 0.50f), metalBrushed, isStatic);
                PrologueArtPassUtil.AddVisualPrim(details, "HubCap_" + i, PrimitiveType.Cylinder,
                    new Vector3(sx + sign * 0.095f, 0.48f, wz[i / 2]), new Vector3(0f, 0f, 90f),
                    new Vector3(0.22f, 0.03f, 0.22f), rubberMat, isStatic);
                PrologueArtPassUtil.AddVisualPrim(details, "WheelArch_" + i, PrimitiveType.Cube,
                    new Vector3(sign * 1.27f, 1.02f, wz[i / 2]), Vector3.zero, new Vector3(0.06f, 0.07f, 1.12f), rubberMat, isStatic);
                PrologueArtPassUtil.AddVisualPrim(details, "WheelArchF_" + i, PrimitiveType.Cube,
                    new Vector3(sign * 1.27f, 0.78f, wz[i / 2] + 0.57f), new Vector3(38f, 0f, 0f), new Vector3(0.055f, 0.46f, 0.07f), rubberMat, isStatic);
                PrologueArtPassUtil.AddVisualPrim(details, "WheelArchR_" + i, PrimitiveType.Cube,
                    new Vector3(sign * 1.27f, 0.78f, wz[i / 2] - 0.57f), new Vector3(-38f, 0f, 0f), new Vector3(0.055f, 0.46f, 0.07f), rubberMat, isStatic);
            }

            PrologueArtPassUtil.AddVisualPrim(details, "BumperFront", PrimitiveType.Cube, new Vector3(0f, 0.42f, 5.36f), Vector3.zero, new Vector3(2.62f, 0.18f, 0.16f), rubberMat, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "BumperRear", PrimitiveType.Cube, new Vector3(0f, 0.44f, -5.36f), Vector3.zero, new Vector3(2.62f, 0.18f, 0.16f), rubberMat, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "FrontGrille", PrimitiveType.Cube, new Vector3(0f, 0.92f, 5.32f), Vector3.zero, new Vector3(1.24f, 0.34f, 0.05f), rubberMat, isStatic);
            for (int g = 0; g < 3; g++)
                PrologueArtPassUtil.AddVisualPrim(details, "GrilleBar_" + g, PrimitiveType.Cube, new Vector3(0f, 0.82f + g * 0.10f, 5.345f), Vector3.zero, new Vector3(1.18f, 0.024f, 0.02f), metalBrushed, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "LicensePlate_F", PrimitiveType.Cube, new Vector3(0f, 0.62f, 5.36f), Vector3.zero, new Vector3(0.36f, 0.16f, 0.02f), mats.BrickAdobePlasterDamaged, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "LicensePlate_R", PrimitiveType.Cube, new Vector3(0f, 0.78f, -5.34f), Vector3.zero, new Vector3(0.36f, 0.16f, 0.02f), mats.BrickAdobePlasterDamaged, isStatic);

            PrologueArtPassUtil.AddVisualPrim(details, "HeadlightHousing_L", PrimitiveType.Cylinder, new Vector3(-0.96f, 0.94f, 5.30f), new Vector3(90f, 0f, 0f), new Vector3(0.24f, 0.03f, 0.24f), rubberMat, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "Headlight_L", PrimitiveType.Cylinder, new Vector3(-0.96f, 0.94f, 5.32f), new Vector3(90f, 0f, 0f), new Vector3(0.18f, 0.03f, 0.18f), metalBrushed, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "TurnFront_L", PrimitiveType.Cube, new Vector3(-1.16f, 0.86f, 5.31f), Vector3.zero, new Vector3(0.11f, 0.08f, 0.04f), mats.PaintedMetalRust, isStatic);
            if (!damaged)
            {
                PrologueArtPassUtil.AddVisualPrim(details, "HeadlightHousing_R", PrimitiveType.Cylinder, new Vector3(0.96f, 0.94f, 5.30f), new Vector3(90f, 0f, 0f), new Vector3(0.24f, 0.03f, 0.24f), rubberMat, isStatic);
                PrologueArtPassUtil.AddVisualPrim(details, "Headlight_R", PrimitiveType.Cylinder, new Vector3(0.96f, 0.94f, 5.32f), new Vector3(90f, 0f, 0f), new Vector3(0.18f, 0.03f, 0.18f), metalBrushed, isStatic);
                PrologueArtPassUtil.AddVisualPrim(details, "TurnFront_R", PrimitiveType.Cube, new Vector3(1.16f, 0.86f, 5.31f), Vector3.zero, new Vector3(0.11f, 0.08f, 0.04f), mats.PaintedMetalRust, isStatic);
            }

            PrologueArtPassUtil.AddVisualPrim(details, "TailLight_L", PrimitiveType.Cube, new Vector3(-1.02f, 1.12f, -5.31f), Vector3.zero, new Vector3(0.24f, 0.11f, 0.04f), mats.DancerRedEyesEmissive, isStatic, false);
            PrologueArtPassUtil.AddVisualPrim(details, "TailLight_R", PrimitiveType.Cube, new Vector3(1.02f, 1.12f, -5.31f), Vector3.zero, new Vector3(0.24f, 0.11f, 0.04f), mats.DancerRedEyesEmissive, isStatic, false);
            PrologueArtPassUtil.AddVisualPrim(details, "TailTurn_L", PrimitiveType.Cube, new Vector3(-1.02f, 1.00f, -5.31f), Vector3.zero, new Vector3(0.22f, 0.06f, 0.04f), mats.PaintedMetalRust, isStatic, false);
            PrologueArtPassUtil.AddVisualPrim(details, "TailTurn_R", PrimitiveType.Cube, new Vector3(1.02f, 1.00f, -5.31f), Vector3.zero, new Vector3(0.22f, 0.06f, 0.04f), mats.PaintedMetalRust, isStatic, false);
            PrologueArtPassUtil.AddVisualPrim(details, "RearDeckTrim", PrimitiveType.Cube, new Vector3(0f, 1.38f, -5.31f), Vector3.zero, new Vector3(2.38f, 0.06f, 0.04f), metalBrushed, isStatic);

            for (int m = -1; m <= 1; m++)
            {
                PrologueArtPassUtil.AddVisualPrim(details, "RoofClearanceF_" + (m + 1), PrimitiveType.Cube, new Vector3(m * 0.42f, 3.07f, 5.26f), Vector3.zero, new Vector3(0.11f, 0.055f, 0.04f), mats.PaintedMetalRust, isStatic, false);
                PrologueArtPassUtil.AddVisualPrim(details, "RoofClearanceR_" + (m + 1), PrimitiveType.Cube, new Vector3(m * 0.42f, 3.07f, -5.26f), Vector3.zero, new Vector3(0.11f, 0.055f, 0.04f), mats.DancerRedEyesEmissive, isStatic, false);
            }
            for (int s = 0; s < 3; s++)
            {
                float mz = -3.8f + s * 3.6f;
                PrologueArtPassUtil.AddVisualPrim(details, "SideMarker_L_" + s, PrimitiveType.Cube, new Vector3(-1.305f, 0.62f, mz), Vector3.zero, new Vector3(0.02f, 0.045f, 0.12f), mats.PaintedMetalRust, isStatic, false);
                PrologueArtPassUtil.AddVisualPrim(details, "SideMarker_R_" + s, PrimitiveType.Cube, new Vector3(1.305f, 0.62f, mz), Vector3.zero, new Vector3(0.02f, 0.045f, 0.12f), mats.PaintedMetalRust, isStatic, false);
            }
            PrologueArtPassUtil.AddVisualPrim(details, "WiperArm_L", PrimitiveType.Cube, new Vector3(-0.62f, 2.08f, 5.28f), new Vector3(0f, 0f, -24f), new Vector3(0.025f, 0.54f, 0.025f), rubberMat, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "WiperArm_R", PrimitiveType.Cube, new Vector3(0.56f, 2.08f, 5.28f), new Vector3(0f, 0f, -20f), new Vector3(0.025f, 0.54f, 0.025f), rubberMat, isStatic);

            PrologueArtPassUtil.AddVisualPrim(details, "Stripe_L", PrimitiveType.Cube, new Vector3(-1.305f, 1.78f, 0f), Vector3.zero, new Vector3(0.015f, 0.14f, 10.50f), mats.BrickAdobePlasterDamaged, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "Stripe_R", PrimitiveType.Cube, new Vector3(1.305f, 1.78f, -0.82f), Vector3.zero, new Vector3(0.015f, 0.14f, 8.85f), mats.BrickAdobePlasterDamaged, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "RoofHatch_A", PrimitiveType.Cube, new Vector3(0f, 3.19f, -1.6f), Vector3.zero, new Vector3(0.75f, 0.05f, 0.75f), metalBrushed, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "RoofHatch_B", PrimitiveType.Cube, new Vector3(0f, 3.19f, 2.2f), Vector3.zero, new Vector3(0.75f, 0.05f, 0.75f), metalBrushed, isStatic);

            // Espejos laterales exteriores + puerta plegable trasera del vano delantero
            PrologueArtPassUtil.AddVisualPrim(details, "MirrorArm_L", PrimitiveType.Cube, new Vector3(-1.38f, 2.26f, 4.92f), Vector3.zero, new Vector3(0.24f, 0.03f, 0.03f), rubberMat, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "MirrorHead_L", PrimitiveType.Cube, new Vector3(-1.50f, 2.18f, 4.94f), new Vector3(0f, 18f, 0f), new Vector3(0.05f, 0.30f, 0.14f), rubberMat, isStatic);
            if (!damaged)
            {
                PrologueArtPassUtil.AddVisualPrim(details, "MirrorArm_R", PrimitiveType.Cube, new Vector3(1.38f, 2.26f, 4.92f), Vector3.zero, new Vector3(0.24f, 0.03f, 0.03f), rubberMat, isStatic);
                PrologueArtPassUtil.AddVisualPrim(details, "MirrorHead_R", PrimitiveType.Cube, new Vector3(1.50f, 2.18f, 4.94f), new Vector3(0f, -18f, 0f), new Vector3(0.05f, 0.30f, 0.14f), rubberMat, isStatic);
                PrologueArtPassUtil.AddVisualPrim(details, "FoldDoorPanel", PrimitiveType.Cube, new Vector3(1.26f, 1.98f, 3.74f), new Vector3(0f, 75f, 0f), new Vector3(0.04f, 1.92f, 0.42f), bodyMat, isStatic);
            }

            // Cristales de ventanas laterales + parabrisas (PR02 limpio; PR03 roto dejando paso libre)
            float[] winCentersZ = { -4.02f, -2.87f, -1.72f, -0.57f, 0.57f, 1.72f, 2.87f };
            for (int w = 0; w < winCentersZ.Length; w++)
            {
                PrologueArtPassUtil.AddVisualPrim(details, "WinGlass_L_" + w, PrimitiveType.Cube,
                    new Vector3(-1.25f, 2.42f, winCentersZ[w]), Vector3.zero, new Vector3(0.014f, 0.80f, 1.01f), glassPaneMat, isStatic, false);
                bool dentedBay = damaged && w >= 5;
                if (!dentedBay)
                {
                    PrologueArtPassUtil.AddVisualPrim(details, "WinGlass_R_" + w, PrimitiveType.Cube,
                        new Vector3(1.25f, 2.42f, winCentersZ[w]), Vector3.zero, new Vector3(0.014f, 0.80f, 1.01f), glassPaneMat, isStatic, false);
                }
                else
                {
                    PrologueArtPassUtil.AddVisualPrim(details, "WinShard_R_" + w, PrimitiveType.Cube,
                        new Vector3(1.23f, 2.12f, winCentersZ[w] - 0.18f), new Vector3(0f, 0f, 14f), new Vector3(0.016f, 0.24f, 0.42f), mats.GlassShattered, isStatic, false);
                }
            }

            if (!damaged)
            {
                PrologueArtPassUtil.AddVisualPrim(details, "Windshield_Glass", PrimitiveType.Cube,
                    new Vector3(0f, 2.42f, 5.24f), Vector3.zero, new Vector3(2.42f, 0.82f, 0.016f), mats.GlassClean, isStatic, false);
            }
            else
            {
                PrologueArtPassUtil.AddVisualPrim(details, "Windshield_ShardL", PrimitiveType.Cube,
                    new Vector3(-0.48f, 2.38f, 5.22f), new Vector3(0f, 0f, -16f), new Vector3(0.18f, 0.56f, 0.018f), mats.GlassShattered, isStatic, false);
                PrologueArtPassUtil.AddVisualPrim(details, "Windshield_ShardR", PrimitiveType.Cube,
                    new Vector3(0.78f, 2.48f, 5.22f), new Vector3(0f, 0f, 20f), new Vector3(0.18f, 0.48f, 0.018f), mats.GlassShattered, isStatic, false);
                PrologueArtPassUtil.AddVisualPrim(details, "Windshield_ShardTop", PrimitiveType.Cube,
                    new Vector3(0.16f, 2.94f, 5.22f), new Vector3(10f, 0f, 0f), new Vector3(1.18f, 0.14f, 0.018f), mats.GlassShattered, isStatic, false);
            }
        }

        private static void BuildInteriorDetails(
            Transform details, MUUKIA_StyleProfile style, PrologueMaterialLibrarySO mats,
            Material bodyMat, Material seatMat, Material woodMat, Material metalBrushed, Material rubberMat, Material fabricMat,
            bool damaged, bool isStatic)
        {
            // Tablero, volante y palanca (superficie superior en Y=1.50 para apoyar gorra caída en PR03)
            PrologueArtPassUtil.AddVisualPrim(details, "Dashboard", PrimitiveType.Cube, new Vector3(-0.48f, 1.32f, 4.94f), new Vector3(6f, 0f, 0f), new Vector3(1.52f, 0.36f, 0.52f), rubberMat, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "DashBinnacle", PrimitiveType.Cube, new Vector3(-0.75f, 1.44f, 4.78f), new Vector3(14f, 0f, 0f), new Vector3(0.46f, 0.14f, 0.20f), rubberMat, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "DashCluster", PrimitiveType.Cube, new Vector3(-0.75f, 1.42f, 4.685f), new Vector3(14f, 0f, 0f), new Vector3(0.40f, 0.10f, 0.02f), metalBrushed, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "SteeringCol", PrimitiveType.Cylinder, new Vector3(-0.75f, 1.46f, 4.72f), new Vector3(40f, 0f, 0f), new Vector3(0.06f, 0.34f, 0.06f), metalBrushed, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "SteeringWheelRim", PrimitiveType.Cylinder, new Vector3(-0.75f, 1.70f, 4.54f), new Vector3(48f, 0f, 0f), new Vector3(0.42f, 0.03f, 0.42f), rubberMat, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "SteeringHub", PrimitiveType.Cylinder, new Vector3(-0.75f, 1.71f, 4.55f), new Vector3(48f, 0f, 0f), new Vector3(0.11f, 0.035f, 0.11f), metalBrushed, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "SteeringSpoke_H", PrimitiveType.Cube, new Vector3(-0.75f, 1.70f, 4.545f), new Vector3(48f, 0f, 0f), new Vector3(0.38f, 0.022f, 0.035f), metalBrushed, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "SunVisor_L", PrimitiveType.Cube, new Vector3(-0.62f, 2.86f, 5.10f), new Vector3(-24f, 0f, 0f), new Vector3(0.56f, 0.16f, 0.02f), fabricMat, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "GearStick", PrimitiveType.Cylinder, new Vector3(-0.36f, 1.38f, 4.55f), new Vector3(-12f, 0f, -8f), new Vector3(0.025f, 0.34f, 0.025f), metalBrushed, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "GearKnob", PrimitiveType.Sphere, new Vector3(-0.33f, 1.71f, 4.48f), Vector3.zero, Vector3.one * 0.065f, woodMat, isStatic);

            // Retrovisor interior y rosario (nombrado Visual_HangingRosary para 5E)
            PrologueArtPassUtil.AddVisualPrim(details, "RearviewMirror", PrimitiveType.Cube, new Vector3(-0.14f, 2.74f, 5.04f), new Vector3(10f, 14f, 0f), new Vector3(0.24f, 0.08f, 0.03f), rubberMat, isStatic);
            var rosary = new GameObject("Visual_HangingRosary").transform;
            rosary.SetParent(details, false);
            rosary.localPosition = new Vector3(-0.14f, 2.70f, 5.02f);
            rosary.gameObject.isStatic = false;
            PrologueArtPassUtil.AddVisualPrim(rosary, "Cord", PrimitiveType.Cylinder, new Vector3(0f, -0.07f, 0f), Vector3.zero, new Vector3(0.012f, 0.07f, 0.012f), fabricMat, false);
            PrologueArtPassUtil.AddVisualPrim(rosary, "CrossV", PrimitiveType.Cube, new Vector3(0f, -0.16f, 0f), Vector3.zero, new Vector3(0.014f, 0.065f, 0.012f), woodMat, false);
            PrologueArtPassUtil.AddVisualPrim(rosary, "CrossH", PrimitiveType.Cube, new Vector3(0f, -0.145f, 0f), Vector3.zero, new Vector3(0.044f, 0.013f, 0.012f), woodMat, false);

            // Pasamanos de techo y portaequipajes altos laterales (X=±1.02, Y=2.76 - fuera de pasillo y gateo)
            PrologueArtPassUtil.AddVisualPrim(details, "CeilingRail_L", PrimitiveType.Cylinder, new Vector3(-0.42f, 2.94f, -0.35f), new Vector3(90f, 0f, 0f), new Vector3(0.03f, 4.10f, 0.03f), metalBrushed, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "CeilingRail_R", PrimitiveType.Cylinder, new Vector3(0.42f, 2.94f, -0.35f), new Vector3(90f, 0f, 0f), new Vector3(0.03f, 4.10f, 0.03f), metalBrushed, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "OverheadRack_L", PrimitiveType.Cube, new Vector3(-1.02f, 2.74f, -0.45f), Vector3.zero, new Vector3(0.36f, 0.035f, 7.60f), metalBrushed, isStatic);
            PrologueArtPassUtil.AddVisualPrim(details, "OverheadRack_R", PrimitiveType.Cube, new Vector3(1.02f, 2.74f, -0.45f), Vector3.zero, new Vector3(0.36f, 0.035f, 7.60f), metalBrushed, isStatic);

            // Cortinas recogidas junto a pilares para no bloquear visibilidad exterior en PR02
            float[] curZ = { -4.55f, -2.25f, 0.05f, 2.35f };
            for (int c = 0; c < curZ.Length; c++)
            {
                PrologueArtPassUtil.AddVisualPrim(details, "Curtain_L_" + c, PrimitiveType.Cube, new Vector3(-1.17f, 2.42f, curZ[c]), Vector3.zero, new Vector3(0.04f, 0.80f, 0.16f), fabricMat, isStatic);
                PrologueArtPassUtil.AddVisualPrim(details, "Curtain_R_" + c, PrimitiveType.Cube, new Vector3(1.17f, 2.42f, curZ[c]), Vector3.zero, new Vector3(0.04f, 0.80f, 0.16f), fabricMat, isStatic);
            }

            Material stripeMat = style != null && style.WoodDark != null ? style.WoodDark : woodMat;
            for (int s = 0; s < 4; s++)
            {
                float sy = 0.30f + s * 0.175f;
                float sx = 1.12f - s * 0.19f;
                PrologueArtPassUtil.AddVisualPrim(details, "StepNosing_" + s, PrimitiveType.Cube,
                    new Vector3(sx - 0.095f, sy - 0.004f, 4.205f), Vector3.zero, new Vector3(0.025f, 0.012f, 0.84f), stripeMat, isStatic);
            }
        }

        private static void DressWreckObstaclesAndDebris(
            Transform busRoot, Transform details, PrologueMaterialLibrarySO mats,
            Material bodyMat, Material seatMat, Material fabricMat, Material metalBrushed)
        {
            PrologueArtPassUtil.AddVisualPrim(details, "DentPlate_Right", PrimitiveType.Cube, new Vector3(0.99f, 1.56f, 2.40f), new Vector3(2f, -4f, 12f), new Vector3(0.06f, 0.92f, 2.10f), metalBrushed, true);

            Transform cap = busRoot.Find("Prop_DriverCap_EmptySeat");
            if (cap != null)
            {
                PrologueArtPassUtil.ApplyMat(cap.gameObject, fabricMat);
                PrologueArtPassUtil.AddVisualPrim(cap, "CapVisor", PrimitiveType.Cube, new Vector3(0f, -0.35f, 0.58f), new Vector3(10f, 0f, 0f), new Vector3(0.85f, 0.22f, 0.45f), fabricMat, true);
            }

            Transform obs1 = busRoot.Find("Obstacle1_LowBeam_0p78x0p85");
            if (obs1 != null)
            {
                PrologueArtPassUtil.ApplyMat(obs1, "Overhead_Beam", bodyMat);
                PrologueArtPassUtil.ApplyMat(obs1, "SideDebris_L", seatMat);
                PrologueArtPassUtil.ApplyMat(obs1, "SideDebris_R", seatMat);
                float gapH = PrologueMetrics.CrawlGapHeight;
                PrologueArtPassUtil.AddVisualPrim(obs1, "BeamFlange_Top", PrimitiveType.Cube, new Vector3(0f, gapH + 0.34f, 0f), Vector3.zero, new Vector3(2.36f, 0.06f, 0.50f), metalBrushed, true);
                PrologueArtPassUtil.AddVisualPrim(obs1, "BeamBracket_L", PrimitiveType.Cube, new Vector3(-0.62f, gapH + 0.14f, 0f), new Vector3(0f, 0f, 8f), new Vector3(0.32f, 0.22f, 0.48f), metalBrushed, true);
                PrologueArtPassUtil.AddVisualPrim(obs1, "BeamBracket_R", PrimitiveType.Cube, new Vector3(0.62f, gapH + 0.14f, 0f), new Vector3(0f, 0f, -8f), new Vector3(0.32f, 0.22f, 0.48f), metalBrushed, true);
            }

            Transform obs2 = busRoot.Find("Obstacle2_PushableLuggage");
            if (obs2 != null)
            {
                PrologueArtPassUtil.HideRendererKeepCollider(obs2.Find("Blockout_Box")?.gameObject, fabricMat);
                PrologueArtPassUtil.HideRendererKeepCollider(obs2.gameObject, fabricMat);
                Transform prevStack = obs2.Find("Visual_PushableLuggageStack");
                if (prevStack != null) Object.DestroyImmediate(prevStack.gameObject);

                var stack = new GameObject("Visual_PushableLuggageStack").transform;
                stack.SetParent(obs2, false);
                stack.localPosition = Vector3.zero;
                stack.gameObject.isStatic = false;

                Mesh suitLow = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_Suitcase_Lower.asset");
                Mesh suitLid = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_Suitcase_Lid.asset");
                Mesh backpack = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_BackpackReporter.asset");
                PrologueArtPassUtil.AddVisualMesh(stack, "SuitcaseLow_Main", suitLow, new Vector3(0f, 0.005f, 0f), new Vector3(0f, 8f, 0f), new Vector3(0.95f, 1.35f, 1.05f), fabricMat, false);
                PrologueArtPassUtil.AddVisualMesh(stack, "SuitcaseLid_Main", suitLid, new Vector3(0f, 0.195f, 0f), new Vector3(0f, 8f, 0f), new Vector3(0.95f, 1.25f, 1.05f), fabricMat, false);
                PrologueArtPassUtil.AddVisualMesh(stack, "SuitcaseTop", suitLow, new Vector3(-0.02f, 0.29f, 0.02f), new Vector3(0f, -18f, 2f), new Vector3(0.80f, 1.20f, 0.88f), seatMat, false);
                PrologueArtPassUtil.AddVisualMesh(stack, "DuffelTop", backpack, new Vector3(0.02f, 0.45f, -0.02f), new Vector3(72f, 22f, 0f), Vector3.one * 0.95f, mats.YaquiCeremonialClothDamaged, false);
            }

            Mesh paperMesh = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_PaperCurled.asset");
            PrologueArtPassUtil.AddVisualMesh(details, "FloorPaper_1", paperMesh, new Vector3(-0.22f, 1.006f, -1.35f), new Vector3(0f, 34f, 0f), Vector3.one, mats.BrickAdobePlasterDamaged, true, false);
            PrologueArtPassUtil.AddVisualMesh(details, "FloorPaper_2", paperMesh, new Vector3(0.18f, 1.006f, 1.45f), new Vector3(0f, -48f, 0f), Vector3.one * 0.9f, mats.BrickAdobePlasterDamaged, true, false);
        }
    }
}
#endif
