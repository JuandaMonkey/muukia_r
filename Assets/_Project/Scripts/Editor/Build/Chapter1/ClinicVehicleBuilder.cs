#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye el sedán detallado de Gustavo (4.5 × 1.8 × 1.45 m, sin marcas, interior completo para vista InCar)
    /// más variantes de pickup y SUV con LODGroup en Assets/_Project/Scenes/Chapter1/CH01_02_Clinic/Prefabs/.
    /// </summary>
    public static class ClinicVehicleBuilder
    {
        public enum ClinicVehicleType { Sedan = 0, PickupTruck = 1, Suv = 2 }

        public struct SedanRigRefs
        {
            public GameObject Root;
            public Transform CabinRoot;
            public Transform SeatCameraAnchor;
            public Renderer DashClusterRenderer;
            public Transform IgnitionKeyTransform;
            public ClinicCarDoorInteractable DoorInteractable;
            public ClinicIgnitionInteractable IgnitionInteractable;
        }

        public static SedanRigRefs SpawnGustavoSedan(Transform parent, Vector3 pos, float yaw, ClinicMeshAndMaterialKit.ClinicMaterialSet mats, TextTableSO table)
        {
            var root = new GameObject("Veh_Gustavo_Sedan");
            root.transform.SetParent(parent, false);
            root.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));

            Material paint = mats.PlinthDark;
            Material wornDash = mats.Asphalt;
            Material rubber = mats.Asphalt;
            Material metal = mats.DoorFrameMetal;
            Material trim = mats.HandrailSteel;
            Material glass = mats.GlassDoor;
            Material seatMat = mats.WoodBench;

            var cabin = new GameObject("Sedan_Cabin_Visual").transform;
            cabin.SetParent(root.transform, false);

            // Carrocería exterior (4.50 x 1.80 x 1.45 m) con parachoques, cofre, cajuela y techo hueco por parabrisas
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Chassis_Floor", "MESH_Sed_Floor", new Vector3(0f, 0.28f, 0f), Vector3.zero, new Vector3(1.74f, 0.12f, 4.38f), 0.03f, 1.5f, rubber, false, true);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Hood", "MESH_Sed_Hood", new Vector3(0f, 0.62f, 1.48f), new Vector3(5f, 0f, 0f), new Vector3(1.72f, 0.42f, 1.42f), 0.05f, 1.5f, paint, false, true);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Trunk", "MESH_Sed_Trunk", new Vector3(0f, 0.68f, -1.56f), Vector3.zero, new Vector3(1.72f, 0.48f, 1.18f), 0.05f, 1.5f, paint, false, true);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "SideWall_R", "MESH_Sed_SideR", new Vector3(0.84f, 0.64f, 0.0f), Vector3.zero, new Vector3(0.08f, 0.56f, 2.32f), 0.02f, 1.5f, paint, false, true);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "SideWall_L", "MESH_Sed_SideL", new Vector3(-0.84f, 0.64f, 0.0f), Vector3.zero, new Vector3(0.08f, 0.56f, 2.32f), 0.02f, 1.5f, paint, false, true);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "RoofPanel", "MESH_Sed_Roof", new Vector3(0f, 1.41f, -0.18f), Vector3.zero, new Vector3(1.56f, 0.07f, 1.82f), 0.03f, 1.5f, paint, false, true);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Pillar_AL", "MESH_Sed_PilA", new Vector3(-0.77f, 1.14f, 0.72f), new Vector3(-34f, 0f, 0f), new Vector3(0.07f, 0.68f, 0.08f), 0.01f, 1f, paint, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Pillar_AR", "MESH_Sed_PilA", new Vector3(0.77f, 1.14f, 0.72f), new Vector3(-34f, 0f, 0f), new Vector3(0.07f, 0.68f, 0.08f), 0.01f, 1f, paint, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Pillar_BL", "MESH_Sed_PilB", new Vector3(-0.78f, 1.16f, -0.35f), Vector3.zero, new Vector3(0.07f, 0.56f, 0.09f), 0.01f, 1f, paint, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Pillar_BR", "MESH_Sed_PilB", new Vector3(0.78f, 1.16f, -0.35f), Vector3.zero, new Vector3(0.07f, 0.56f, 0.09f), 0.01f, 1f, paint, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Pillar_CL", "MESH_Sed_PilC", new Vector3(-0.77f, 1.14f, -1.06f), new Vector3(32f, 0f, 0f), new Vector3(0.08f, 0.66f, 0.12f), 0.01f, 1f, paint, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Pillar_CR", "MESH_Sed_PilC", new Vector3(0.77f, 1.14f, -1.06f), new Vector3(32f, 0f, 0f), new Vector3(0.08f, 0.66f, 0.12f), 0.01f, 1f, paint, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Windshield", "MESH_Sed_Wind", new Vector3(0f, 1.14f, 0.74f), new Vector3(-34f, 0f, 0f), new Vector3(1.48f, 0.62f, 0.02f), 0.005f, 1f, glass, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "RearGlass", "MESH_Sed_RearGl", new Vector3(0f, 1.14f, -1.08f), new Vector3(32f, 0f, 0f), new Vector3(1.46f, 0.60f, 0.02f), 0.005f, 1f, glass, false, false);

            // Detalles exteriores: defensas, faros, calaveras, espejos, manijas y 4 llantas con rin
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Bumper_F", "MESH_Sed_Bump", new Vector3(0f, 0.34f, 2.24f), Vector3.zero, new Vector3(1.80f, 0.18f, 0.16f), 0.03f, 1f, rubber, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Bumper_R", "MESH_Sed_Bump", new Vector3(0f, 0.36f, -2.24f), Vector3.zero, new Vector3(1.80f, 0.18f, 0.16f), 0.03f, 1f, rubber, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Grille_F", "MESH_Sed_Grille", new Vector3(0f, 0.52f, 2.21f), Vector3.zero, new Vector3(0.84f, 0.18f, 0.04f), 0.01f, 1f, metal, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Headlight_L", "MESH_Sed_Lamp", new Vector3(-0.62f, 0.56f, 2.21f), Vector3.zero, new Vector3(0.26f, 0.13f, 0.04f), 0.01f, 1f, mats.ConcreteSidewalk, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Headlight_R", "MESH_Sed_Lamp", new Vector3(0.62f, 0.56f, 2.21f), Vector3.zero, new Vector3(0.26f, 0.13f, 0.04f), 0.01f, 1f, mats.ConcreteSidewalk, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Taillight_L", "MESH_Sed_Tail", new Vector3(-0.64f, 0.72f, -2.18f), Vector3.zero, new Vector3(0.28f, 0.13f, 0.04f), 0.01f, 1f, mats.RedAccent, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Taillight_R", "MESH_Sed_Tail", new Vector3(0.64f, 0.72f, -2.18f), Vector3.zero, new Vector3(0.28f, 0.13f, 0.04f), 0.01f, 1f, mats.RedAccent, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Mirror_L", "MESH_Sed_Mir", new Vector3(-0.96f, 0.94f, 0.56f), Vector3.zero, new Vector3(0.16f, 0.10f, 0.09f), 0.015f, 1f, paint, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Mirror_R", "MESH_Sed_Mir", new Vector3(0.96f, 0.94f, 0.56f), Vector3.zero, new Vector3(0.16f, 0.10f, 0.09f), 0.015f, 1f, paint, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Handle_Drv", "MESH_Sed_Hnd", new Vector3(-0.89f, 0.78f, -0.04f), Vector3.zero, new Vector3(0.03f, 0.04f, 0.16f), 0.008f, 1f, trim, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Handle_Pass", "MESH_Sed_Hnd", new Vector3(0.89f, 0.78f, -0.04f), Vector3.zero, new Vector3(0.03f, 0.04f, 0.16f), 0.008f, 1f, trim, false, false);

            foreach (float wx in new[] { -0.82f, 0.82f })
            foreach (float wz in new[] { -1.32f, 1.38f })
            {
                SpawnWheel(cabin, $"Wheel_{wx:F1}_{wz:F1}", new Vector3(wx, 0.32f, wz), rubber, trim);
            }

            // Interior completo para vista InCar: asientos (~0.47 m), volante (~0.85 m), ojos (~1.18 m), retrovisor, consola, botella y papeles
            SpawnInterior(cabin, wornDash, rubber, metal, trim, seatMat, mats, out Renderer clusterRend, out Transform keyTr);

            var seatAnchor = new GameObject("CarSeat_EyeAnchor").transform;
            seatAnchor.SetParent(cabin, false);
            seatAnchor.localPosition = new Vector3(-0.36f, 1.18f, -0.02f);
            seatAnchor.localRotation = Quaternion.identity;

            // Colliders interactuables dedicados (puerta conductor + cilindro de encendido/tablero)
            var doorTriggerGo = new GameObject("Trigger_CarDriverDoor");
            doorTriggerGo.transform.SetParent(root.transform, false);
            doorTriggerGo.transform.localPosition = new Vector3(-0.92f, 0.85f, 0.05f);
            var doorCol = doorTriggerGo.AddComponent<BoxCollider>();
            doorCol.size = new Vector3(0.45f, 1.15f, 1.25f);
            var doorInter = doorTriggerGo.AddComponent<ClinicCarDoorInteractable>();
            doorInter.Configure(table);

            // Mantener compatibilidad con Validator (RequireComp ClinicCarInteractable)
            var compatCar = doorTriggerGo.AddComponent<ClinicCarInteractable>();
            compatCar.Configure(table);

            var ignGo = new GameObject("Trigger_CarIgnition");
            ignGo.transform.SetParent(cabin, false);
            ignGo.transform.localPosition = new Vector3(-0.26f, 0.90f, 0.44f);
            var ignCol = ignGo.AddComponent<BoxCollider>();
            ignCol.size = new Vector3(0.48f, 0.42f, 0.42f);
            var ignInter = ignGo.AddComponent<ClinicIgnitionInteractable>();
            ignInter.Configure(table, 0.85f);

            return new SedanRigRefs
            {
                Root = root,
                CabinRoot = cabin,
                SeatCameraAnchor = seatAnchor,
                DashClusterRenderer = clusterRend,
                IgnitionKeyTransform = keyTr,
                DoorInteractable = doorInter,
                IgnitionInteractable = ignInter
            };
        }

        private static void SpawnInterior(
            Transform cabin, Material dashMat, Material rubber, Material metal, Material trim, Material seatMat,
            ClinicMeshAndMaterialKit.ClinicMaterialSet mats, out Renderer clusterRend, out Transform keyTr)
        {
            // Asiento conductor (X=-0.36) y copiloto vacío (X=+0.36), cojín a Y=0.47 m
            foreach (float sx in new[] { -0.36f, 0.36f })
            {
                string tag = sx < 0 ? "Drv" : "Pass";
                ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, $"SeatCushion_{tag}", "MESH_Sed_SeatC", new Vector3(sx, 0.47f, -0.05f), new Vector3(-4f, 0f, 0f), new Vector3(0.50f, 0.12f, 0.52f), 0.03f, 1f, seatMat, false, false);
                ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, $"SeatBack_{tag}", "MESH_Sed_SeatB", new Vector3(sx, 0.78f, -0.30f), new Vector3(-14f, 0f, 0f), new Vector3(0.48f, 0.62f, 0.12f), 0.03f, 1f, seatMat, false, false);
                ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, $"Headrest_{tag}", "MESH_Sed_HRest", new Vector3(sx, 1.16f, -0.36f), new Vector3(-10f, 0f, 0f), new Vector3(0.24f, 0.18f, 0.09f), 0.02f, 1f, seatMat, false, false);
            }

            // Tablero, clúster de instrumentos iluminable, consola y palanca
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Dashboard", "MESH_Sed_Dash", new Vector3(0f, 0.79f, 0.62f), Vector3.zero, new Vector3(1.54f, 0.30f, 0.42f), 0.04f, 1f, dashMat, false, false);
            GameObject clusterGo = ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Dash_ClusterPanel", "MESH_Sed_Cluster", new Vector3(-0.36f, 0.85f, 0.43f), new Vector3(12f, 0f, 0f), new Vector3(0.32f, 0.13f, 0.03f), 0.006f, 1f, mats.DashCluster, false, false);
            clusterRend = clusterGo.GetComponent<Renderer>();

            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "CenterConsole", "MESH_Sed_Console", new Vector3(0f, 0.44f, 0.16f), Vector3.zero, new Vector3(0.22f, 0.28f, 0.92f), 0.02f, 1f, dashMat, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "GearStick", "MESH_Sed_Stick", new Vector3(0f, 0.64f, 0.28f), new Vector3(10f, 0f, 0f), new Vector3(0.024f, 0.22f, 0.024f), 0.004f, 1f, metal, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "GearKnob", "MESH_Sed_Knob", new Vector3(0f, 0.76f, 0.30f), Vector3.zero, new Vector3(0.05f, 0.055f, 0.05f), 0.015f, 1f, rubber, false, false);

            // Columna, volante (~0.85 m), llave de encendido, retrovisor interior y cinturones
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "SteeringCol", "MESH_Sed_SteerC", new Vector3(-0.36f, 0.82f, 0.44f), new Vector3(-22f, 0f, 0f), new Vector3(0.08f, 0.08f, 0.24f), 0.015f, 1f, dashMat, false, false);
            var wheelRim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheelRim.name = "SteeringWheel";
            wheelRim.transform.SetParent(cabin, false);
            wheelRim.transform.localPosition = new Vector3(-0.36f, 0.86f, 0.31f);
            wheelRim.transform.localEulerAngles = new Vector3(68f, 0f, 0f);
            wheelRim.transform.localScale = new Vector3(0.34f, 0.018f, 0.34f);
            Object.DestroyImmediate(wheelRim.GetComponent<Collider>());
            wheelRim.GetComponent<Renderer>().sharedMaterial = rubber;
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "SteeringHub", "MESH_Sed_SHub", new Vector3(-0.36f, 0.86f, 0.305f), new Vector3(-22f, 0f, 0f), new Vector3(0.11f, 0.09f, 0.04f), 0.01f, 1f, dashMat, false, false);

            var keyGo = ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "IgnitionKey", "MESH_Sed_Key", new Vector3(-0.29f, 0.81f, 0.37f), Vector3.zero, new Vector3(0.015f, 0.045f, 0.05f), 0.004f, 1f, trim, false, false);
            keyTr = keyGo.transform;

            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "InteriorMirror", "MESH_Sed_RVMir", new Vector3(0f, 1.31f, 0.56f), new Vector3(6f, -10f, 0f), new Vector3(0.22f, 0.065f, 0.025f), 0.008f, 1f, rubber, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "MirrorGlass", "MESH_Sed_MirGl", new Vector3(0f, 1.31f, 0.545f), new Vector3(6f, -10f, 0f), new Vector3(0.20f, 0.05f, 0.008f), 0.002f, 1f, trim, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Seatbelt_L", "MESH_Sed_Belt", new Vector3(-0.74f, 0.84f, -0.33f), new Vector3(22f, 0f, 0f), new Vector3(0.02f, 0.70f, 0.045f), 0.004f, 1f, rubber, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Seatbelt_R", "MESH_Sed_Belt", new Vector3(0.74f, 0.84f, -0.33f), new Vector3(22f, 0f, 0f), new Vector3(0.02f, 0.70f, 0.045f), 0.004f, 1f, rubber, false, false);

            // Objetos de uso cotidiano en copiloto y consola: botella de agua y libreta/papeles de reportero
            var bottle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            bottle.name = "Prop_WaterBottle";
            bottle.transform.SetParent(cabin, false);
            bottle.transform.localPosition = new Vector3(0.03f, 0.63f, 0.04f);
            bottle.transform.localScale = new Vector3(0.065f, 0.11f, 0.065f);
            Object.DestroyImmediate(bottle.GetComponent<Collider>());
            bottle.GetComponent<Renderer>().sharedMaterial = mats.GlassDoor;

            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Prop_ReporterPapers", "MESH_Sed_Papers", new Vector3(0.36f, 0.54f, -0.02f), new Vector3(-3f, 16f, 0f), new Vector3(0.22f, 0.015f, 0.30f), 0.003f, 1f, mats.StuccoWarmWhite, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(cabin, "Prop_ReporterPad", "MESH_Sed_Pad", new Vector3(0.32f, 0.555f, 0.02f), new Vector3(-3f, -12f, 0f), new Vector3(0.14f, 0.018f, 0.20f), 0.003f, 1f, mats.SignSchedule, false, false);
        }

        public static GameObject SpawnParkedVehicleWithLod(Transform parent, string name, ClinicVehicleType variant, Vector3 pos, float yaw, Material paint, ClinicMeshAndMaterialKit.ClinicMaterialSet mats, bool isStatic = true)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));

            var vis = new GameObject("Visual").transform;
            vis.SetParent(go.transform, false);
            VehicleStyleKit.BuildDetailedSedanVisual(vis, paint, mats.Asphalt, mats.GlassDoor, mats.HandrailSteel, false, isStatic);

            if (variant == ClinicVehicleType.PickupTruck)
            {
                vis.localScale = new Vector3(1.06f, 1.12f, 1.08f);
                ClinicMeshAndMaterialKit.SpawnWorldBox(vis, "Pickup_CargoBed", "MESH_PK_Bed", new Vector3(0f, 0.92f, -1.55f), Vector3.zero, new Vector3(1.66f, 0.36f, 1.48f), 0.03f, 1.2f, mats.Asphalt, isStatic, false);
            }
            else if (variant == ClinicVehicleType.Suv)
            {
                vis.localScale = new Vector3(1.05f, 1.15f, 1.04f);
                ClinicMeshAndMaterialKit.SpawnWorldBox(vis, "Suv_RearRoofCap", "MESH_SUV_Cap", new Vector3(0f, 1.28f, -1.25f), Vector3.zero, new Vector3(1.46f, 0.38f, 1.12f), 0.04f, 1.2f, paint, isStatic, false);
            }

            if (isStatic)
            {
                var bc = go.AddComponent<BoxCollider>();
                bc.center = new Vector3(0f, 0.80f, 0f);
                bc.size = variant == ClinicVehicleType.Sedan ? new Vector3(1.88f, 1.50f, 4.50f) : new Vector3(2.04f, 1.75f, 4.95f);

                var lod = go.AddComponent<LODGroup>();
                lod.SetLODs(new[] { new LOD(0.06f, go.GetComponentsInChildren<Renderer>()) });
                lod.RecalculateBounds();
            }
            return go;
        }

        private static void SpawnWheel(Transform parent, string name, Vector3 pos, Material tireMat, Material rimMat)
        {
            var w = new GameObject(name).transform;
            w.SetParent(parent, false); w.localPosition = pos;
            var tire = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tire.name = "Tire"; tire.transform.SetParent(w, false);
            tire.transform.localEulerAngles = new Vector3(0f, 0f, 90f);
            tire.transform.localScale = new Vector3(0.62f, 0.11f, 0.62f);
            Object.DestroyImmediate(tire.GetComponent<Collider>());
            tire.GetComponent<Renderer>().sharedMaterial = tireMat;

            var rim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            rim.name = "Rim"; rim.transform.SetParent(w, false);
            rim.transform.localPosition = new Vector3(pos.x < 0 ? -0.02f : 0.02f, 0f, 0f);
            rim.transform.localEulerAngles = new Vector3(0f, 0f, 90f);
            rim.transform.localScale = new Vector3(0.38f, 0.115f, 0.38f);
            Object.DestroyImmediate(rim.GetComponent<Collider>());
            rim.GetComponent<Renderer>().sharedMaterial = rimMat;
        }
    }
}
#endif
