#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Barrio genérico de Ciudad Obregón: calle de 7 m desgastada con baches, banquetas 2 m,
    /// casas de un piso de block y ladrillo con rejas/tinacos/cables/antenas, tiendita ficticia,
    /// puestos cerrados, árboles de nim/mezquites/palmeras (LOD), canal de riego, campos agrícolas y horizonte.
    /// </summary>
    public static class ObregonNeighborhoodBuilder
    {
        public static void BuildNeighborhood(
            Transform parent,
            ObregonMeshAndMaterialKit.ObregonMatSet mats,
            ObregonNameTableSO names)
        {
            var root = new GameObject("Obregon_Barrio_Environment").transform;
            root.SetParent(parent, false);

            // Calle E-W de 7.0 m ancho (Z=-3.5..+3.5), asfalto desgastado + parches + baches
            var street = ObregonMeshAndMaterialKit.SpawnBox(root, "Street_Asphalt_Main", "MESH_Obr_Street",
                new Vector3(0f, -0.05f, 0f), Vector3.zero, new Vector3(96f, 0.10f, 7.0f), 0.01f, 3.0f, mats.AsphaltWorn, true, true, 0.95f);
            street.AddComponent<SurfaceTag>().Configure(SurfaceType.Asphalt);

            for (float sx = -32f; sx <= 32f; sx += 7.5f)
                ObregonMeshAndMaterialKit.SpawnBox(root, $"StreetPatch_{sx:F0}", "MESH_Obr_Patch",
                    new Vector3(sx, 0.004f, (sx % 15f == 0f) ? 1.2f : -1.1f), new Vector3(0f, sx * 2f, 0f),
                    new Vector3(2.4f, 0.008f, 1.5f), 0.002f, 1.5f, mats.StainDecal, true, false, 1f);

            // Banquetas 2.0 m norte y sur con rebaje suave en extremos (<= 0.08 m, SurfaceType.Concrete)
            var swN = ObregonMeshAndMaterialKit.SpawnBox(root, "Sidewalk_North", "MESH_Obr_SWN",
                new Vector3(0f, 0.04f, 4.5f), Vector3.zero, new Vector3(88f, 0.08f, 2.0f), 0.015f, 1.5f, mats.SidewalkConcrete, true, true, 0.90f);
            swN.AddComponent<SurfaceTag>().Configure(SurfaceType.Concrete);
            var swS = ObregonMeshAndMaterialKit.SpawnBox(root, "Sidewalk_South", "MESH_Obr_SWS",
                new Vector3(0f, 0.04f, -4.5f), Vector3.zero, new Vector3(88f, 0.08f, 2.0f), 0.015f, 1.5f, mats.SidewalkConcrete, true, true, 0.90f);
            swS.AddComponent<SurfaceTag>().Configure(SurfaceType.Concrete);

            // Suelo continuo 320x320 m para evitar bordes vacíos desde cualquier punto jugable
            var ground = ObregonMeshAndMaterialKit.SpawnBox(root, "Barrio_GroundBase", "MESH_Obr_Ground",
                new Vector3(-10f, -0.09f, 25f), Vector3.zero, new Vector3(320f, 0.18f, 320f), 0.02f, 12f, mats.YardDirtGravel, true, true, 0.96f);
            ground.AddComponent<SurfaceTag>().Configure(SurfaceType.Gravel);

            // Casas de 1 piso flanqueando norte (Z=14) excluyendo lote del asesinato X=-9..+9 y dejando pasillo visual libre hacia castillo
            BuildHouse(root, "House_NW_2", new Vector3(-26f, 0f, 13f), mats.PlasterCream, mats.ConcreteBlock, mats, isNorth: true);
            BuildHouse(root, "House_NW_1", new Vector3(-15f, 0f, 13f), mats.ConcreteBlock, mats.BrickHouse, mats, isNorth: true);
            BuildHouse(root, "House_NE_1", new Vector3(18.5f, 0f, 13f), mats.PlasterWarm, mats.BrickHouse, mats, isNorth: true);
            BuildHouse(root, "House_NE_2", new Vector3(30.0f, 0f, 13f), mats.BrickHouse, mats.ConcreteBlock, mats, isNorth: true);

            // Casas lado sur (Z=-13) + tiendita ficticia ("Abarrotes El Mezquite") y puesto cerrado
            BuildHouse(root, "House_SW_1", new Vector3(-27f, 0f, -13f), mats.BrickHouse, mats.PlasterCream, mats, isNorth: false);
            BuildStoreAndStall(root, mats, names);
            BuildHouse(root, "House_SC_1", new Vector3(-3f, 0f, -13f), mats.PlasterWarm, mats.ConcreteBlock, mats, isNorth: false);
            BuildHouse(root, "House_SE_1", new Vector3(12f, 0f, -13f), mats.ConcreteBlock, mats.PlasterCream, mats, isNorth: false);
            BuildHouse(root, "House_SE_2", new Vector3(26f, 0f, -13f), mats.BrickHouse, mats.PlasterWarm, mats, isNorth: false);

            // Señalética de esquina ficticia ("C. Los Álamos Sur", distinta de Fernando Montes de Oca)
            ObregonMeshAndMaterialKit.SpawnBox(root, "StreetSign_Post", "MESH_Obr_SSPost", new Vector3(-10.2f, 1.35f, -3.8f), Vector3.zero, new Vector3(0.06f, 2.7f, 0.06f), 0.008f, 1f, mats.RustMetal, true, true);
            ObregonMeshAndMaterialKit.SpawnBox(root, "StreetSign_Board", "MESH_Obr_SSBrd", new Vector3(-10.2f, 2.55f, -3.8f), Vector3.zero, new Vector3(0.95f, 0.24f, 0.04f), 0.008f, 1f, mats.SignStreet, true, false);
            ClinicBuildingBuilder.AddWorldLabel(root, "Txt_StreetSign", new Vector3(-10.2f, 2.55f, -3.77f), names != null ? names.VisibleStreetSign : "C. Los Álamos Sur", 0.55f, Color.white, false);

            // Postes de luz y cables aéreos, botes de basura y topes creíbles de calle
            for (float px = -30f; px <= 30f; px += 15f)
            {
                ObregonMeshAndMaterialKit.SpawnBox(root, $"UtilPole_{px:F0}", "MESH_Obr_Pole", new Vector3(px, 3.2f, -5.6f), Vector3.zero, new Vector3(0.20f, 6.4f, 0.20f), 0.02f, 1f, mats.WoodWorn, true, true);
                if (px < 30f)
                {
                    ObregonMeshAndMaterialKit.SpawnBox(root, $"WireSpan_{px:F0}", "MESH_Obr_Wire", new Vector3(px + 7.5f, 6.0f, -5.6f), Vector3.zero, new Vector3(15.0f, 0.025f, 0.025f), 0.004f, 1f, mats.CastleDarkTrim, true, false);
                }
            }

            // Árboles de nim, mezquites y palmeras con LODGroup (sin obstruir línea de vista al castillo)
            SpawnNeighborhoodTrees(root, mats);

            // Límites de cuadra con autos estacionados y bardas de cierre + canal de riego y campos agrícolas al fondo
            BuildCredibleBoundsAndDistantValley(root, mats);
        }

        private static void BuildHouse(Transform root, string name, Vector3 pos, Material wallMat, Material trimMat, ObregonMeshAndMaterialKit.ObregonMatSet mats, bool isNorth)
        {
            var h = new GameObject(name).transform;
            h.SetParent(root, false); h.localPosition = pos;
            float sZ = isNorth ? -1f : 1f;

            ObregonMeshAndMaterialKit.SpawnBox(h, "Body", "MESH_Obr_HBody", new Vector3(0f, 1.65f, 0f), Vector3.zero, new Vector3(9.4f, 3.30f, 7.2f), 0.03f, 1.75f, wallMat);
            ObregonMeshAndMaterialKit.SpawnBox(h, "Parapet", "MESH_Obr_HPara", new Vector3(0f, 3.45f, 0f), Vector3.zero, new Vector3(9.6f, 0.34f, 7.4f), 0.02f, 1.5f, trimMat, true, false);
            ObregonMeshAndMaterialKit.SpawnBox(h, "Door", "MESH_Obr_HDoor", new Vector3(-1.4f, 1.05f, sZ * 3.62f), Vector3.zero, new Vector3(0.90f, 2.10f, 0.08f), 0.01f, 1f, mats.WoodWorn, true, false);
            ObregonMeshAndMaterialKit.SpawnBox(h, "Window", "MESH_Obr_HWin", new Vector3(1.8f, 1.55f, sZ * 3.62f), Vector3.zero, new Vector3(1.55f, 1.15f, 0.08f), 0.01f, 1f, mats.WindowGlass, true, false);
            ObregonMeshAndMaterialKit.SpawnBox(h, "YardWall_L", "MESH_Obr_YWall", new Vector3(-3.2f, 0.70f, sZ * 5.8f), Vector3.zero, new Vector3(3.0f, 1.40f, 0.20f), 0.02f, 1.5f, wallMat);
            ObregonMeshAndMaterialKit.SpawnBox(h, "YardFence_R", "MESH_Obr_YFence", new Vector3(2.2f, 0.85f, sZ * 5.8f), Vector3.zero, new Vector3(4.2f, 1.70f, 0.08f), 0.01f, 1f, mats.RustMetal);

            // Tinaco y antena TV en azotea
            var tank = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tank.name = "Tinaco"; tank.transform.SetParent(h, false);
            tank.transform.localPosition = new Vector3(-2.4f, 4.15f, -1.2f); tank.transform.localScale = new Vector3(0.95f, 0.58f, 0.95f);
            Object.DestroyImmediate(tank.GetComponent<Collider>()); tank.GetComponent<Renderer>().sharedMaterial = mats.CastleDarkTrim;
            ObregonMeshAndMaterialKit.SpawnBox(h, "AntennaPole", "MESH_Obr_Ant", new Vector3(2.5f, 4.4f, 0.8f), Vector3.zero, new Vector3(0.05f, 1.9f, 0.05f), 0.008f, 1f, mats.RustMetal, true, false);
        }

        private static void BuildStoreAndStall(Transform root, ObregonMeshAndMaterialKit.ObregonMatSet mats, ObregonNameTableSO names)
        {
            BuildHouse(root, "Tienda_ElMezquite", new Vector3(-16f, 0f, -11.5f), mats.PlasterCream, mats.MarkerYellow, mats, isNorth: false);
            ObregonMeshAndMaterialKit.SpawnBox(root, "Store_Awning", "MESH_Obr_Awning", new Vector3(-16f, 2.75f, -7.2f), new Vector3(14f, 0f, 0f), new Vector3(7.2f, 0.14f, 1.4f), 0.02f, 1f, mats.RustMetal, true, false);
            ObregonMeshAndMaterialKit.SpawnBox(root, "Store_SignPlate", "MESH_Obr_SSign", new Vector3(-16f, 3.25f, -7.8f), Vector3.zero, new Vector3(4.2f, 0.65f, 0.08f), 0.015f, 1f, mats.SignStore, true, false);
            ClinicBuildingBuilder.AddWorldLabel(root, "Txt_StoreSign", new Vector3(-16f, 3.25f, -7.75f), names != null ? names.VisibleCornerStoreSign : "Abarrotes El Mezquite", 1.1f, new Color(0.18f, 0.15f, 0.12f), false);

            // Puesto ambulante cerrado en banqueta sur
            ObregonMeshAndMaterialKit.SpawnBox(root, "ClosedStall_Body", "MESH_Obr_Stall", new Vector3(19f, 0.55f, -5.0f), Vector3.zero, new Vector3(2.1f, 1.05f, 1.05f), 0.02f, 1f, mats.RustMetal);
            ObregonMeshAndMaterialKit.SpawnBox(root, "ClosedStall_Tarp", "MESH_Obr_StallT", new Vector3(19f, 1.65f, -5.0f), Vector3.zero, new Vector3(2.3f, 0.10f, 1.25f), 0.02f, 1f, mats.PlasterCream, true, false);
        }

        private static void SpawnNeighborhoodTrees(Transform root, ObregonMeshAndMaterialKit.ObregonMatSet mats)
        {
            (Vector3 p, float h, bool palm)[] trees =
            {
                (new Vector3(-10.5f, 0f, -5.6f), 4.6f, false), (new Vector3(-2.5f, 0f, -5.6f), 4.2f, false),
                (new Vector3(15f, 0f, -5.4f), 5.0f, false), (new Vector3(-24f, 0f, 5.6f), 7.2f, true),
                (new Vector3(22f, 0f, 5.6f), 7.6f, true), (new Vector3(28f, 0f, -5.4f), 6.8f, true)
            };
            for (int i = 0; i < trees.Length; i++)
            {
                var tr = new GameObject($"BarrioTree_{i}");
                tr.transform.SetParent(root, false); tr.transform.localPosition = trees[i].p;
                var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.name = "Trunk"; trunk.transform.SetParent(tr.transform, false);
                trunk.transform.localPosition = new Vector3(0f, trees[i].h * 0.42f, 0f);
                trunk.transform.localScale = trees[i].palm ? new Vector3(0.30f, trees[i].h * 0.44f, 0.30f) : new Vector3(0.28f, trees[i].h * 0.30f, 0.28f);
                Object.DestroyImmediate(trunk.GetComponent<Collider>()); trunk.GetComponent<Renderer>().sharedMaterial = mats.BarkMesquite;
                var canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                canopy.name = "Canopy"; canopy.transform.SetParent(tr.transform, false);
                canopy.transform.localPosition = new Vector3(0f, trees[i].h * (trees[i].palm ? 0.86f : 0.72f), 0f);
                canopy.transform.localScale = trees[i].palm ? new Vector3(3.0f, 1.1f, 3.0f) : new Vector3(3.4f, 2.2f, 3.2f);
                Object.DestroyImmediate(canopy.GetComponent<Collider>()); canopy.GetComponent<Renderer>().sharedMaterial = mats.FoliageNeem;

                var lod = tr.AddComponent<LODGroup>();
                lod.SetLODs(new[] { new LOD(0.04f, new Renderer[] { trunk.GetComponent<Renderer>(), canopy.GetComponent<Renderer>() }) });
                lod.RecalculateBounds();
            }
        }

        private static void BuildCredibleBoundsAndDistantValley(Transform root, ObregonMeshAndMaterialKit.ObregonMatSet mats)
        {
            // Cierres creíbles en extremos este/oeste de la calle (autos estacionados y bardas transversales, sin pared invisible obvia)
            ObregonMeshAndMaterialKit.SpawnBox(root, "StreetEnd_Barrier_W", "MESH_Obr_EndBar", new Vector3(-34f, 0.9f, 0f), Vector3.zero, new Vector3(0.4f, 1.8f, 14f), 0.02f, 1.5f, mats.ConcreteBlock);
            ObregonMeshAndMaterialKit.SpawnBox(root, "StreetEnd_Barrier_E", "MESH_Obr_EndBar", new Vector3(34f, 0.9f, 0f), Vector3.zero, new Vector3(0.4f, 1.8f, 14f), 0.02f, 1.5f, mats.ConcreteBlock);
            var carW = new GameObject("ParkedNeighborCar_W"); carW.transform.SetParent(root, false); carW.transform.SetPositionAndRotation(new Vector3(-30f, 0.02f, -1.9f), Quaternion.Euler(0f, 90f, 0f));
            VehicleStyleKit.BuildDetailedSedanVisual(carW.transform, mats.ConcreteBlock, mats.AsphaltWorn, mats.WindowGlass, mats.RustMetal, false, true);
            var carE = new GameObject("ParkedNeighborCar_E"); carE.transform.SetParent(root, false); carE.transform.SetPositionAndRotation(new Vector3(26f, 0.02f, 1.9f), Quaternion.Euler(0f, -90f, 0f));
            VehicleStyleKit.BuildDetailedSedanVisual(carE.transform, mats.PlasterWarm, mats.AsphaltWorn, mats.WindowGlass, mats.RustMetal, false, true);

            // Canal de riego / dren continuo (Z=+44) + campos agrícolas asentados en terreno + cierre perimetral sin vacío
            ObregonMeshAndMaterialKit.SpawnBox(root, "IrrigationCanal_Water", "MESH_Obr_Canal", new Vector3(-10f, -0.02f, 44f), Vector3.zero, new Vector3(320f, 0.12f, 6.5f), 0.01f, 4f, mats.CanalWater, true, false);
            ObregonMeshAndMaterialKit.SpawnBox(root, "IrrigationCanal_BankN", "MESH_Obr_CBank", new Vector3(-10f, 0.40f, 48f), Vector3.zero, new Vector3(320f, 0.9f, 2.2f), 0.04f, 4f, mats.YardDirtGravel, true, false);
            ObregonMeshAndMaterialKit.SpawnBox(root, "FarmField_NorthBelt", "MESH_Obr_FarmG", new Vector3(-10f, -0.01f, 110f), Vector3.zero, new Vector3(320f, 0.14f, 120f), 0.01f, 14f, mats.FarmFieldOchre, true, false);

            // Cierre visual de horizonte en los cuatro rumbos (sin bordes negros visibles)
            ObregonMeshAndMaterialKit.SpawnBox(root, "Horizon_Wall_North", "MESH_Obr_HorizN", new Vector3(-10f, 4.5f, 180f), Vector3.zero, new Vector3(340f, 10f, 12f), 0.04f, 8f, mats.ConcreteBlock, true, false);
            ObregonMeshAndMaterialKit.SpawnBox(root, "Horizon_Wall_South", "MESH_Obr_HorizS", new Vector3(-10f, 3.2f, -130f), Vector3.zero, new Vector3(340f, 7f, 10f), 0.04f, 8f, mats.YardDirtGravel, true, false);
            ObregonMeshAndMaterialKit.SpawnBox(root, "Horizon_Wall_East", "MESH_Obr_HorizE", new Vector3(145f, 3.5f, 25f), Vector3.zero, new Vector3(10f, 7.5f, 320f), 0.04f, 8f, mats.YardDirtGravel, true, false);
            ObregonMeshAndMaterialKit.SpawnBox(root, "Horizon_Wall_West", "MESH_Obr_HorizW", new Vector3(-165f, 3.5f, 25f), Vector3.zero, new Vector3(10f, 7.5f, 320f), 0.04f, 8f, mats.YardDirtGravel, true, false);
        }
    }
}
#endif
