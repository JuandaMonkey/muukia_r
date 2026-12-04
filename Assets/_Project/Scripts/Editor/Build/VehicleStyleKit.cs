#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Modela sedanes y patrullas detallados (4.50 x 1.80 x 1.45 m) con carrocería biselada en capas,
    /// invernadero acristalado, pilares A/B/C, defensas, parrilla, faros, calaveras, espejos,
    /// manijas, pasos de rueda y rines torneados para reemplazar bloques planos en todas las escenas.
    /// </summary>
    public static class VehicleStyleKit
    {
        public const string MeshDir = "Assets/_Project/Art/Meshes/Vehicles/Detailed";
        public const string MatDir = "Assets/_Project/Art/Materials/Vehicles/Detailed";

        public static void BuildDetailedSedanVisual(
            Transform visualRoot, Material paintMat, Material rubberMat, Material glassMat, Material chromeMat,
            bool isPolicePatrol = false, bool isStatic = false)
        {
            if (visualRoot == null) return;
            BuildReflect.EnsureDir(MeshDir);
            BuildReflect.EnsureDir(MatDir);

            Material body = paintMat ?? SolidMat("M_Veh_CivicBody", new Color(0.46f, 0.36f, 0.25f), 0.34f);
            Material darkTrim = rubberMat ?? SolidMat("M_Veh_DarkTrim", new Color(0.11f, 0.11f, 0.12f), 0.18f);
            Material glass = glassMat ?? GlassMat();
            Material metal = chromeMat ?? SolidMat("M_Veh_AlloyRim", new Color(0.58f, 0.59f, 0.60f), 0.65f);
            Material roofMat = isPolicePatrol ? SolidMat("M_Veh_PatrolRoof", new Color(0.84f, 0.82f, 0.78f), 0.32f) : body;
            Material patrolDoor = isPolicePatrol ? SolidMat("M_Veh_PatrolNavy", new Color(0.11f, 0.14f, 0.20f), 0.32f) : body;
            Material headLamp = EmissiveMat("M_Veh_HeadLamp", new Color(0.92f, 0.90f, 0.80f), new Color(1.4f, 1.3f, 0.95f));
            Material tailLamp = EmissiveMat("M_Veh_TailLamp", new Color(0.70f, 0.12f, 0.10f), new Color(1.4f, 0.18f, 0.12f));

            // Carrocería principal en secciones reales (faldón/piso, cofre inclinado, cajuela, puertas con moldura)
            Spawn("LowerSill_Floor", visualRoot, Box("MESH_VSed_Sill", new Vector3(1.74f, 0.24f, 4.32f), 0.04f), darkTrim, new Vector3(0f, 0.34f, 0f), Vector3.zero, isStatic);
            Spawn("FrontBody_Fenders", visualRoot, Box("MESH_VSed_Front", new Vector3(1.76f, 0.44f, 1.46f), 0.06f), patrolDoor, new Vector3(0f, 0.62f, 1.44f), Vector3.zero, isStatic);
            Spawn("Hood_Slope", visualRoot, Box("MESH_VSed_Hood", new Vector3(1.62f, 0.10f, 1.32f), 0.04f), patrolDoor, new Vector3(0f, 0.86f, 1.38f), new Vector3(6.5f, 0f, 0f), isStatic);
            Material doorMat = isPolicePatrol ? roofMat : body;
            Spawn("DoorPanel_L", visualRoot, Box("MESH_VSed_DoorSide", new Vector3(0.12f, 0.48f, 1.88f), 0.03f), doorMat, new Vector3(-0.83f, 0.64f, -0.06f), Vector3.zero, isStatic);
            Spawn("DoorPanel_R", visualRoot, Box("MESH_VSed_DoorSide", new Vector3(0.12f, 0.48f, 1.88f), 0.03f), doorMat, new Vector3(0.83f, 0.64f, -0.06f), Vector3.zero, isStatic);
            // Asientos interiores visibles (piloto, copiloto y banca trasera) + tablero y volante
            Mesh seatCush = Box("MESH_VSed_SeatC", new Vector3(0.46f, 0.14f, 0.48f), 0.02f);
            Mesh seatBack = Box("MESH_VSed_SeatB", new Vector3(0.44f, 0.52f, 0.12f), 0.02f);
            Spawn("Seat_Driver_Cushion", visualRoot, seatCush, darkTrim, new Vector3(-0.38f, 0.54f, 0.06f), Vector3.zero, isStatic);
            Spawn("Seat_Driver_Back", visualRoot, seatBack, darkTrim, new Vector3(-0.38f, 0.84f, -0.15f), new Vector3(-10f, 0f, 0f), isStatic);
            Spawn("Seat_Passenger_Cushion", visualRoot, seatCush, darkTrim, new Vector3(0.38f, 0.54f, 0.06f), Vector3.zero, isStatic);
            Spawn("Seat_Passenger_Back", visualRoot, seatBack, darkTrim, new Vector3(0.38f, 0.84f, -0.15f), new Vector3(-10f, 0f, 0f), isStatic);
            Spawn("Seat_RearBench", visualRoot, Box("MESH_VSed_RearB", new Vector3(1.36f, 0.46f, 0.48f), 0.02f), darkTrim, new Vector3(0f, 0.68f, -0.78f), Vector3.zero, isStatic);
            Spawn("Interior_Dash", visualRoot, Box("MESH_VSed_Dash", new Vector3(1.42f, 0.24f, 0.34f), 0.02f), darkTrim, new Vector3(0f, 0.78f, 0.62f), Vector3.zero, isStatic);
            Spawn("Interior_SteeringWheel", visualRoot, Box("MESH_VSed_Wheel", new Vector3(0.30f, 0.30f, 0.04f), 0.01f), darkTrim, new Vector3(-0.38f, 0.90f, 0.44f), new Vector3(-24f, 0f, 0f), isStatic);
            Spawn("Trunk_Rear", visualRoot, Box("MESH_VSed_Trunk", new Vector3(1.74f, 0.48f, 1.06f), 0.06f), patrolDoor, new Vector3(0f, 0.66f, -1.58f), Vector3.zero, isStatic);

            // Cabina superior con techo y vidrio empotrado + pilares A / B / C
            Spawn("Cabin_Roof", visualRoot, Box("MESH_VSed_Roof", new Vector3(1.44f, 0.08f, 1.56f), 0.03f), roofMat, new Vector3(0f, 1.40f, -0.22f), Vector3.zero, isStatic);
            Spawn("Windshield_Glass", visualRoot, Box("MESH_VSed_WindF", new Vector3(1.38f, 0.56f, 0.03f), 0.008f), glass, new Vector3(0f, 1.15f, 0.78f), new Vector3(-48f, 0f, 0f), isStatic);
            Spawn("RearWindow_Glass", visualRoot, Box("MESH_VSed_WindR", new Vector3(1.36f, 0.50f, 0.03f), 0.008f), glass, new Vector3(0f, 1.16f, -1.20f), new Vector3(54f, 0f, 0f), isStatic);
            Spawn("SideGlass_L", visualRoot, Box("MESH_VSed_SideG", new Vector3(0.03f, 0.44f, 1.62f), 0.008f), glass, new Vector3(-0.76f, 1.14f, -0.18f), new Vector3(0f, 0f, -13f), isStatic);
            Spawn("SideGlass_R", visualRoot, Box("MESH_VSed_SideG", new Vector3(0.03f, 0.44f, 1.62f), 0.008f), glass, new Vector3(0.76f, 1.14f, -0.18f), new Vector3(0f, 0f, 13f), isStatic);

            Mesh pilA = Box("MESH_VSed_PilA", new Vector3(0.06f, 0.60f, 0.07f), 0.01f);
            Mesh pilB = Box("MESH_VSed_PilB", new Vector3(0.05f, 0.50f, 0.09f), 0.01f);
            foreach (float sx in new[] { -0.71f, 0.71f })
            {
                float tilt = sx < 0f ? -13f : 13f;
                Spawn("PillarA", visualRoot, pilA, roofMat, new Vector3(sx, 1.15f, 0.78f), new Vector3(-48f, 0f, tilt), isStatic);
                Spawn("PillarB", visualRoot, pilB, darkTrim, new Vector3(sx * 1.03f, 1.14f, -0.18f), new Vector3(0f, 0f, tilt), isStatic);
                Spawn("PillarC", visualRoot, pilA, roofMat, new Vector3(sx, 1.16f, -1.18f), new Vector3(52f, 0f, tilt), isStatic);
            }

            // Defensas, parrilla delantera, faros, calaveras, espejos y manijas
            Spawn("Bumper_Front", visualRoot, Box("MESH_VSed_BumpF", new Vector3(1.78f, 0.19f, 0.18f), 0.04f), darkTrim, new Vector3(0f, 0.38f, 2.20f), Vector3.zero, isStatic);
            Spawn("Bumper_Rear", visualRoot, Box("MESH_VSed_BumpR", new Vector3(1.78f, 0.20f, 0.18f), 0.04f), darkTrim, new Vector3(0f, 0.40f, -2.18f), Vector3.zero, isStatic);
            Spawn("Front_Grille", visualRoot, Box("MESH_VSed_Grille", new Vector3(0.84f, 0.20f, 0.05f), 0.01f), darkTrim, new Vector3(0f, 0.62f, 2.18f), Vector3.zero, isStatic);
            Spawn("Grille_Trim", visualRoot, Box("MESH_VSed_GrilleT", new Vector3(0.86f, 0.04f, 0.06f), 0.01f), metal, new Vector3(0f, 0.72f, 2.18f), Vector3.zero, isStatic);
            Spawn("Plate_Rear", visualRoot, Box("MESH_VSed_Plate", new Vector3(0.30f, 0.14f, 0.02f), 0.004f), roofMat, new Vector3(0f, 0.62f, -2.13f), Vector3.zero, isStatic);

            Mesh hLightM = Box("MESH_VSed_HLight", new Vector3(0.28f, 0.15f, 0.06f), 0.02f);
            Mesh tLightM = Box("MESH_VSed_TLight", new Vector3(0.32f, 0.13f, 0.06f), 0.02f);
            Mesh mirM = Box("MESH_VSed_Mirror", new Vector3(0.16f, 0.10f, 0.11f), 0.02f);
            Mesh hndlM = Box("MESH_VSed_Handle", new Vector3(0.03f, 0.035f, 0.14f), 0.008f);
            Mesh archM = Box("MESH_VSed_Arch", new Vector3(0.07f, 0.06f, 0.74f), 0.02f);

            foreach (float sx in new[] { -0.62f, 0.62f })
            {
                Spawn("HeadlightHousing", visualRoot, hLightM, headLamp, new Vector3(sx, 0.64f, 2.17f), Vector3.zero, isStatic);
                Spawn("TaillightHousing", visualRoot, tLightM, tailLamp, new Vector3(sx, 0.72f, -2.12f), Vector3.zero, isStatic);
            }
            foreach (float sx in new[] { -0.89f, 0.89f })
            {
                float sign = Mathf.Sign(sx);
                Spawn("Mirror", visualRoot, mirM, darkTrim, new Vector3(sx + sign * 0.06f, 0.94f, 0.56f), new Vector3(0f, sign * -12f, 0f), isStatic);
                Spawn("DoorHandle_F", visualRoot, hndlM, metal, new Vector3(sx + sign * 0.01f, 0.78f, 0.10f), Vector3.zero, isStatic);
                Spawn("DoorHandle_R", visualRoot, hndlM, metal, new Vector3(sx + sign * 0.01f, 0.78f, -0.78f), Vector3.zero, isStatic);
                Spawn("SideTrim", visualRoot, Box("MESH_VSed_STrim", new Vector3(0.03f, 0.05f, 1.84f), 0.01f), darkTrim, new Vector3(sx, 0.50f, -0.05f), Vector3.zero, isStatic);
                Spawn("WheelArch_F", visualRoot, archM, darkTrim, new Vector3(sx, 0.68f, 1.38f), Vector3.zero, isStatic);
                Spawn("WheelArch_R", visualRoot, archM, darkTrim, new Vector3(sx, 0.68f, -1.38f), Vector3.zero, isStatic);
            }

            // 4 llantas torneadas con rin metálico de relieve real (r = 0.33 m => apoyadas al suelo)
            Mesh tireM = TireMesh("MESH_VSed_Tire", 0.33f, 0.11f);
            Mesh rimM = RimMesh("MESH_VSed_Rim", 0.21f, 0.116f);
            foreach (float wx in new[] { -0.83f, 0.83f })
            foreach (float wz in new[] { 1.38f, -1.38f })
            {
                Spawn($"WheelTire_{wx:F1}_{wz:F1}", visualRoot, tireM, darkTrim, new Vector3(wx, 0.33f, wz), Vector3.zero, isStatic);
                Spawn($"WheelRim_{wx:F1}_{wz:F1}", visualRoot, rimM, metal, new Vector3(wx * 1.02f, 0.33f, wz), Vector3.zero, isStatic);
            }

            if (isPolicePatrol)
            {
                Material redBeacon = EmissiveMat("M_Veh_BeaconRed", new Color(0.75f, 0.12f, 0.10f), new Color(1.8f, 0.2f, 0.15f));
                Material blueBeacon = EmissiveMat("M_Veh_BeaconBlue", new Color(0.14f, 0.32f, 0.78f), new Color(0.22f, 0.65f, 1.8f));
                Spawn("Patrol_LightbarBase", visualRoot, Box("MESH_VSed_Bar", new Vector3(1.18f, 0.07f, 0.22f), 0.02f), darkTrim, new Vector3(0f, 1.47f, -0.15f), Vector3.zero, isStatic);
                Spawn("Patrol_BeaconL", visualRoot, Box("MESH_VSed_PodL", new Vector3(0.46f, 0.09f, 0.20f), 0.02f), redBeacon, new Vector3(-0.34f, 1.50f, -0.15f), Vector3.zero, isStatic);
                Spawn("Patrol_BeaconR", visualRoot, Box("MESH_VSed_PodR", new Vector3(0.46f, 0.09f, 0.20f), 0.02f), blueBeacon, new Vector3(0.34f, 1.50f, -0.15f), Vector3.zero, isStatic);
            }
        }

        private static GameObject Spawn(string name, Transform p, Mesh m, Material mat, Vector3 pos, Vector3 euler, bool isStatic)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(p, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = euler;
            go.GetComponent<MeshFilter>().sharedMesh = m;
            var r = go.GetComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            go.isStatic = isStatic;
            return go;
        }

        private static Mesh Box(string name, Vector3 size, float bevel)
        {
            var b = new MeshBuilderUtil();
            b.AddBevelBox(Vector3.zero, size, Mathf.Clamp(bevel, 0.002f, Mathf.Min(size.x, Mathf.Min(size.y, size.z)) * 0.28f), 1.5f, size.y * 0.35f, 1);
            return MeshBuilderUtil.PersistMeshAsset($"{MeshDir}/{name}.asset", b.ToMesh(false));
        }

        private static Mesh TireMesh(string name, float r, float halfW)
        {
            var b = new MeshBuilderUtil();
            b.AddLathe(new[] {
                new Vector2(0f, -halfW), new Vector2(r * 0.62f, -halfW), new Vector2(r, -halfW * 0.82f),
                new Vector2(r, halfW * 0.82f), new Vector2(r * 0.62f, halfW), new Vector2(0f, halfW)
            }, Vector3.zero, Quaternion.Euler(0f, 0f, 90f), 20, 0.35f);
            return MeshBuilderUtil.PersistMeshAsset($"{MeshDir}/{name}.asset", b.ToMesh(false));
        }

        private static Mesh RimMesh(string name, float r, float halfW)
        {
            var b = new MeshBuilderUtil();
            b.AddLathe(new[] {
                new Vector2(0f, -halfW), new Vector2(r, -halfW), new Vector2(r * 0.72f, -halfW * 0.78f),
                new Vector2(r * 0.72f, halfW * 0.78f), new Vector2(r, halfW), new Vector2(0f, halfW)
            }, Vector3.zero, Quaternion.Euler(0f, 0f, 90f), 14, 0.1f);
            return MeshBuilderUtil.PersistMeshAsset($"{MeshDir}/{name}.asset", b.ToMesh(false));
        }

        private static Material SolidMat(string name, Color col, float smooth)
        {
            string path = $"{MatDir}/{name}.mat";
            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(lit); m.name = name; AssetDatabase.CreateAsset(m, path); }
            m.name = name; m.SetColor("_BaseColor", col); m.SetFloat("_Smoothness", smooth); m.enableInstancing = true;
            EditorUtility.SetDirty(m); return m;
        }

        private static Material GlassMat()
        {
            Material loaded = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Materials/Props/M_Veh_Glass.mat");
            if (loaded != null) return loaded;
            return SolidMat("M_Veh_DetailedGlass", new Color(0.09f, 0.12f, 0.15f), 0.90f);
        }

        private static Material EmissiveMat(string name, Color col, Color em)
        {
            Material m = SolidMat(name, col, 0.70f);
            m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", em);
            EditorUtility.SetDirty(m); return m;
        }
    }
}
#endif
