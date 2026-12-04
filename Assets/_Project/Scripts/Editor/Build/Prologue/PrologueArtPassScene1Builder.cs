#if UNITY_EDITOR
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Pasada artística 5C para PR01_Casa: viste la casa rural de Sonora, recámara, espejo hero,
    /// foto familiar, sala/comedor, porche con tejabán, jardín desértico, autobús y NPCs sin alterar
    /// ni un solo collider, vano ni waypoint de CapsuleCast.
    /// </summary>
    public static class PrologueArtPassScene1Builder
    {
        public static void Apply()
        {
            if (!PrologueArtPassUtil.LoadStyleAndMaterials(out MUUKIA_StyleProfile style, out PrologueMaterialLibrarySO mats)) return;
            GameObject envGo = GameObject.Find("[PR01] Blockout_CasaYParada");
            if (envGo == null) return;
            Transform env = envGo.transform;

            PrologueArtPassUtil.HideDebugBlockoutVisuals(env);
            DressHouseArchitecture(env, style, mats);
            DressFurnitureAndHeroProps(env, style, mats);
            DressPorchYardAndRoad(env, style, mats);
            DressCharacters(env, mats);
        }

        private static void DressHouseArchitecture(Transform env, MUUKIA_StyleProfile style, PrologueMaterialLibrarySO mats)
        {
            Transform house = env.Find("House_7p5x8p0_H2p50");
            if (house == null) return;

            PrologueArtPassUtil.ApplyMat(house, "House_Floor", mats.TileFloor);
            PrologueArtPassUtil.ApplyMat(house, "House_Ceiling_2p50m", mats.BrickAdobePlaster);
            foreach (Transform t in house)
            {
                if (!t.name.StartsWith("Wall_")) continue;
                PrologueArtPassUtil.ApplyMat(t.gameObject, mats.BrickAdobePlaster);
                foreach (Transform seg in t) PrologueArtPassUtil.ApplyMat(seg.gameObject, mats.BrickAdobePlaster);
            }

            Transform prev = house.Find("Visual_HouseDetails");
            if (prev != null) Object.DestroyImmediate(prev.gameObject);
            var det = new GameObject("Visual_HouseDetails").transform;
            det.SetParent(house, false);

            // Vigas rústicas del techo (Y=2.44 m, muy por encima del jugador 1.48 m)
            for (int i = 0; i < 4; i++)
            {
                PrologueArtPassUtil.AddVisualPrim(det, "CeilingBeam_" + i, PrimitiveType.Cube,
                    new Vector3(3.75f, 2.44f, 1.15f + i * 1.90f), Vector3.zero, new Vector3(7.30f, 0.11f, 0.14f), mats.WoodDarkWorn, true);
            }

            // Ventana Este con marco, vidrio sucio y persianas del MainMenu (encajada al vano 1.40 x 1.15 m)
            GameObject blindsPrefab = PrologueArtPassUtil.LoadPrefab("Assets/_Project/Prefabs/Environment/PF_ENV_WindowBlindsSet.prefab");
            if (blindsPrefab != null)
            {
                PrologueArtPassUtil.SpawnVisualPrefab(blindsPrefab, det, "Visual_EastWindowBlinds",
                    new Vector3(7.50f, 0.95f, 2.25f), new Vector3(0f, 90f, 0f), new Vector3(1.00f, 0.9293f, 0.82f), true);
            }
            else
            {
                Mesh wf = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Architecture/MESH_WindowFrame.asset");
                PrologueArtPassUtil.AddVisualMesh(det, "EastWindowFrame", wf, new Vector3(7.50f, 0.95f, 2.25f), new Vector3(0f, 90f, 0f), new Vector3(1f, 0.9293f, 0.82f), mats.WoodDarkWorn, true);
            }

            // Marcos de puertas estrictamente fuera de los vanos libres 0.90 x 2.10 m
            Mesh doorTrim = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Architecture/MESH_DoorFrame.asset");
            PrologueArtPassUtil.AddVisualMesh(det, "Trim_FrontDoor", doorTrim, new Vector3(3.75f, 0f, 0f), Vector3.zero, new Vector3(1.02f, 1.025f, 1.32f), mats.WoodDarkWorn, true);
            PrologueArtPassUtil.AddVisualMesh(det, "Trim_BedroomDoor", doorTrim, new Vector3(2.25f, 0f, 4.50f), Vector3.zero, new Vector3(1.02f, 1.025f, 1.00f), mats.WoodDarkWorn, true);
            PrologueArtPassUtil.AddVisualMesh(det, "Trim_BathDoor", doorTrim, new Vector3(6.00f, 0f, 4.50f), Vector3.zero, new Vector3(1.02f, 1.025f, 1.00f), mats.WoodDarkWorn, true);

            // Hoja visual real en la bisagra FrontExitDoor_Hinge (se abre hacia afuera al porche)
            Transform hinge = house.Find("FrontExitDoor_Hinge");
            if (hinge != null)
            {
                Transform blockLeaf = hinge.Find("INT_FrontExitDoor");
                PrologueArtPassUtil.HideRendererKeepCollider(blockLeaf != null ? blockLeaf.gameObject : null, mats.WoodDarkWorn);
                Transform oldLeaf = hinge.Find("Visual_FrontDoorLeaf");
                if (oldLeaf != null) Object.DestroyImmediate(oldLeaf.gameObject);

                var doorVis = new GameObject("Visual_FrontDoorLeaf").transform;
                doorVis.SetParent(hinge, false);
                doorVis.gameObject.isStatic = false;
                Material woodDoor = style != null && style.WoodDoor != null ? style.WoodDoor : mats.WoodDarkWorn;
                Material metal = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Props/M_Prop_MetalBrushed.mat", mats.PaintedMetalRust);
                Mesh leafMesh = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Architecture/MESH_DoorLeaf_Int.asset");
                Mesh leverMesh = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Architecture/MESH_DoorLever.asset");
                PrologueArtPassUtil.AddVisualMesh(doorVis, "Leaf", leafMesh, Vector3.zero, Vector3.zero, new Vector3(1.01f, 1.024f, 1.12f), woodDoor, false);
                PrologueArtPassUtil.AddVisualMesh(doorVis, "LeverIn", leverMesh, new Vector3(0.81f, 1.00f, 0.028f), Vector3.zero, Vector3.one, metal, false);
                PrologueArtPassUtil.AddVisualMesh(doorVis, "LeverOut", leverMesh, new Vector3(0.81f, 1.00f, -0.028f), new Vector3(0f, 180f, 0f), Vector3.one, metal, false);
            }

            // Zoclos decorativos en muros interiores sin invadir pasillos ni vanos
            PrologueArtPassUtil.AddVisualPrim(det, "Baseboard_W", PrimitiveType.Cube, new Vector3(0.115f, 0.045f, 4.0f), Vector3.zero, new Vector3(0.02f, 0.09f, 7.80f), mats.WoodDarkWorn, true);
            PrologueArtPassUtil.AddVisualPrim(det, "Baseboard_N", PrimitiveType.Cube, new Vector3(3.75f, 0.045f, 7.89f), Vector3.zero, new Vector3(7.30f, 0.09f, 0.02f), mats.WoodDarkWorn, true);
        }

        private static void DressFurnitureAndHeroProps(Transform env, MUUKIA_StyleProfile style, PrologueMaterialLibrarySO mats)
        {
            Transform props = env.Find("Furniture_And_Markers");
            if (props == null) return;

            Transform old = props.Find("Visual_HomeProps");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var home = new GameObject("Visual_HomeProps").transform;
            home.SetParent(props, false);

            Material woodDark = mats.WoodDarkWorn;
            Material fabricSofa = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Props/M_Prop_FabricSofa.mat", mats.FabricCanvas);
            Material fabricSheet = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Props/M_Prop_FabricSheet.mat", mats.YaquiCeremonialCloth);
            Material ceramic = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Props/M_Prop_CeramicWhite.mat", mats.BrickAdobePlaster);
            Material paper = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Props/M_Prop_PaperPrinted.mat", mats.BrickAdobePlaster);
            Material bulb = style != null && style.EmissiveBulb != null ? style.EmissiveBulb : ceramic;

            // 1. Recámara de Gustavo (cama, escritorio, juguetes, foto del padre, mochila y espejo hero)
            PrologueArtPassUtil.HideRendererKeepCollider(props.Find("Bed_Gustavo")?.gameObject, woodDark);
            Mesh bedFrame = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_Bed_Frame.asset");
            Mesh mattress = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_Bed_Mattress.asset");
            Mesh pillow = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_Pillow.asset");
            Mesh shirtFolded = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_ShirtFolded.asset");
            var bed = new GameObject("Visual_Bed_Gustavo").transform;
            bed.SetParent(home, false);
            bed.localPosition = new Vector3(1.00f, 0f, 6.95f);
            bed.localEulerAngles = new Vector3(0f, 180f, 0f);
            bed.localScale = new Vector3(1.00f, 1.00f, 0.95f);
            PrologueArtPassUtil.AddVisualMesh(bed, "Frame", bedFrame, Vector3.zero, Vector3.zero, Vector3.one, woodDark, true);
            PrologueArtPassUtil.AddVisualMesh(bed, "Mattress", mattress, new Vector3(0f, 0.28f, 0f), Vector3.zero, Vector3.one, fabricSheet, true);
            PrologueArtPassUtil.AddVisualMesh(bed, "Pillow", pillow, new Vector3(0f, 0.50f, -0.72f), Vector3.zero, Vector3.one, fabricSheet, true);
            PrologueArtPassUtil.AddVisualMesh(bed, "FoldedBlanket", shirtFolded, new Vector3(0f, 0.50f, 0.56f), Vector3.zero, new Vector3(2.4f, 0.7f, 1.8f), mats.FabricCanvas, true);
            PrologueArtPassUtil.AddVisualPrim(home, "BedroomRug", PrimitiveType.Cube, new Vector3(1.95f, 0.008f, 6.75f), Vector3.zero, new Vector3(1.15f, 0.015f, 1.55f), fabricSofa, true, false);

            PrologueArtPassUtil.HideRendererKeepCollider(props.Find("Desk_Gustavo_0p69m")?.gameObject, woodDark);
            var desk = new GameObject("Visual_Desk_Gustavo").transform;
            desk.SetParent(home, false);
            desk.localPosition = new Vector3(3.00f, 0f, 7.30f);
            PrologueArtPassUtil.AddVisualPrim(desk, "Top", PrimitiveType.Cube, new Vector3(0f, 0.67f, 0f), Vector3.zero, new Vector3(1.20f, 0.04f, 0.64f), woodDark, true);
            PrologueArtPassUtil.AddVisualPrim(desk, "DrawerPedestal", PrimitiveType.Cube, new Vector3(0.40f, 0.325f, 0f), Vector3.zero, new Vector3(0.38f, 0.65f, 0.58f), style != null && style.WoodDoor != null ? style.WoodDoor : woodDark, true);
            PrologueArtPassUtil.AddVisualPrim(desk, "LegFL", PrimitiveType.Cube, new Vector3(-0.56f, 0.325f, -0.28f), Vector3.zero, new Vector3(0.045f, 0.65f, 0.045f), woodDark, true);
            PrologueArtPassUtil.AddVisualPrim(desk, "LegBL", PrimitiveType.Cube, new Vector3(-0.56f, 0.325f, 0.28f), Vector3.zero, new Vector3(0.045f, 0.65f, 0.045f), woodDark, true);
            PrologueArtPassUtil.AddVisualMesh(desk, "DeskNotebook", PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_Notebook.asset"), new Vector3(-0.34f, 0.69f, -0.06f), new Vector3(0f, 18f, 0f), Vector3.one, fabricSofa, true);
            PrologueArtPassUtil.AddVisualPrim(desk, "ToyWoodCar", PrimitiveType.Cube, new Vector3(-0.16f, 0.713f, 0.12f), new Vector3(0f, -24f, 0f), new Vector3(0.11f, 0.045f, 0.06f), mats.PaintedMetalRust, true);
            PrologueArtPassUtil.AddVisualPrim(desk, "ToyBlockA", PrimitiveType.Cube, new Vector3(-0.48f, 0.713f, 0.14f), new Vector3(0f, 12f, 0f), Vector3.one * 0.045f, mats.TileFloor, true);
            // Foto familiar del padre fallecido (marco de madera y retrato sepia abstracto, sin texto)
            PrologueArtPassUtil.AddVisualPrim(desk, "FatherPhotoFrame", PrimitiveType.Cube, new Vector3(-0.42f, 0.785f, 0.22f), new Vector3(-14f, 22f, 0f), new Vector3(0.15f, 0.19f, 0.02f), woodDark, true);
            PrologueArtPassUtil.AddVisualPrim(desk, "FatherPhotoBacking", PrimitiveType.Cube, new Vector3(-0.42f, 0.785f, 0.21f), new Vector3(-14f, 22f, 0f), new Vector3(0.11f, 0.15f, 0.01f), mats.BrickAdobePlasterDamaged, true, false);
            PrologueArtPassUtil.AddVisualPrim(desk, "FatherPhotoSilhouette", PrimitiveType.Sphere, new Vector3(-0.42f, 0.795f, 0.203f), Vector3.zero, new Vector3(0.055f, 0.08f, 0.01f), mats.WoodDarkWornDamaged, true, false);

            Mesh chairFrame = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_Chair_Frame.asset");
            Mesh chairSeat = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_Chair_Seat.asset");
            PrologueArtPassUtil.AddVisualMesh(home, "DeskChair_Frame", chairFrame, new Vector3(2.96f, 0f, 6.72f), new Vector3(0f, 12f, 0f), Vector3.one * 0.90f, woodDark, true);
            PrologueArtPassUtil.AddVisualMesh(home, "DeskChair_Seat", chairSeat, new Vector3(2.96f, 0.36f, 6.72f), new Vector3(0f, 12f, 0f), Vector3.one * 0.90f, fabricSofa, true);

            DressBackpackAndMirror(props.Find("INT_MochilaYEspejo_HasMirror"), mats, woodDark);

            // 2. Sala, comedor y cocina modesta
            PrologueArtPassUtil.HideRendererKeepCollider(props.Find("Sofa_Sala")?.gameObject, fabricSofa);
            var sofa = new GameObject("Visual_Sofa_Sala").transform;
            sofa.SetParent(home, false);
            sofa.localPosition = new Vector3(1.10f, 0f, 1.80f);
            sofa.localEulerAngles = new Vector3(0f, 90f, 0f);
            PrologueArtPassUtil.AddVisualMesh(sofa, "Base", PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_Sofa_Base.asset"), Vector3.zero, Vector3.zero, Vector3.one, fabricSofa, true);
            Mesh cushion = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_Sofa_Cushion.asset");
            for (int c = -1; c <= 1; c++)
                PrologueArtPassUtil.AddVisualMesh(sofa, "Cushion_" + (c + 2), cushion, new Vector3(c * 0.59f, 0.30f, 0.04f), Vector3.zero, Vector3.one, fabricSofa, true);
            PrologueArtPassUtil.AddVisualPrim(home, "LivingRug", PrimitiveType.Cube, new Vector3(2.25f, 0.006f, 1.80f), Vector3.zero, new Vector3(1.25f, 0.012f, 1.85f), mats.FabricCanvas, true, false);

            PrologueArtPassUtil.HideRendererKeepCollider(props.Find("DiningTable_0p75m")?.gameObject, woodDark);
            var table = new GameObject("Visual_DiningTable").transform;
            table.SetParent(home, false);
            table.localPosition = new Vector3(5.80f, 0f, 2.00f);
            PrologueArtPassUtil.AddVisualMesh(table, "TableTop", PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_Table_Top.asset"), new Vector3(0f, 0.71f, 0f), Vector3.zero, new Vector3(0.875f, 1f, 1f), woodDark, true);
            Mesh leg = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_Table_Leg.asset");
            foreach (float lx in new[] { -0.58f, 0.58f })
            foreach (float lz in new[] { -0.35f, 0.35f })
                PrologueArtPassUtil.AddVisualMesh(table, $"Leg_{lx:F1}_{lz:F1}", leg, new Vector3(lx, 0f, lz), Vector3.zero, Vector3.one, woodDark, true);
            Mesh glass = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_WaterGlass.asset");
            PrologueArtPassUtil.AddVisualMesh(table, "TableMug", glass, new Vector3(0.24f, 0.755f, -0.14f), Vector3.zero, Vector3.one * 0.85f, ceramic, true);
            PrologueArtPassUtil.AddVisualPrim(table, "TablePitcher", PrimitiveType.Cylinder, new Vector3(-0.18f, 0.86f, 0.08f), Vector3.zero, new Vector3(0.14f, 0.11f, 0.14f), ceramic, true);
            PrologueArtPassUtil.AddVisualPrim(table, "SewingBasket", PrimitiveType.Cylinder, new Vector3(-0.36f, 0.81f, -0.18f), Vector3.zero, new Vector3(0.24f, 0.06f, 0.20f), mats.FabricCanvas, true);
            PrologueArtPassUtil.AddVisualMesh(home, "Chair_East_Frame", chairFrame, new Vector3(6.68f, 0f, 2.00f), new Vector3(0f, -90f, 0f), Vector3.one, woodDark, true);
            PrologueArtPassUtil.AddVisualMesh(home, "Chair_East_Seat", chairSeat, new Vector3(6.68f, 0.40f, 2.00f), new Vector3(0f, -90f, 0f), Vector3.one, fabricSofa, true);
            PrologueArtPassUtil.AddVisualMesh(home, "Chair_South_Frame", chairFrame, new Vector3(5.85f, 0f, 1.32f), new Vector3(0f, 6f, 0f), Vector3.one, woodDark, true);
            PrologueArtPassUtil.AddVisualMesh(home, "Chair_South_Seat", chairSeat, new Vector3(5.85f, 0.40f, 1.32f), new Vector3(0f, 6f, 0f), Vector3.one, fabricSofa, true);

            // Alacena sencilla, reloj de pared y calendario familiar en sala/comedor
            PrologueArtPassUtil.AddVisualPrim(home, "KitchenCupboard", PrimitiveType.Cube, new Vector3(6.95f, 0.46f, 0.55f), Vector3.zero, new Vector3(0.88f, 0.92f, 0.72f), woodDark, true);
            PrologueArtPassUtil.AddVisualMesh(home, "KitchenStove", PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_Stove.asset"), new Vector3(5.75f, 0f, 0.44f), Vector3.zero, Vector3.one, ceramic, true);
            PrologueArtPassUtil.AddVisualMesh(home, "WallClock", PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_WallClock.asset"), new Vector3(5.85f, 1.82f, 4.41f), Vector3.zero, Vector3.one, woodDark, true);
            PrologueArtPassUtil.AddVisualMesh(home, "WallCalendar", PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_PaperCurled.asset"), new Vector3(4.58f, 1.56f, 2.86f), new Vector3(-90f, -90f, 0f), new Vector3(1.4f, 1.2f, 1f), paper, true, false);

            // Focos colgantes apagados/tenues de referencia
            foreach (Vector3 bp in new[] { new Vector3(2.25f, 2.48f, 6.20f), new Vector3(2.85f, 2.48f, 2.15f), new Vector3(5.85f, 2.48f, 2.00f) })
            {
                PrologueArtPassUtil.AddVisualPrim(home, $"BulbCord_{bp.x:F0}", PrimitiveType.Cylinder, bp - new Vector3(0f, 0.08f, 0f), Vector3.zero, new Vector3(0.014f, 0.08f, 0.014f), woodDark, true, false);
                PrologueArtPassUtil.AddVisualPrim(home, $"BulbGlobe_{bp.x:F0}", PrimitiveType.Sphere, bp - new Vector3(0f, 0.19f, 0f), Vector3.zero, new Vector3(0.07f, 0.09f, 0.07f), bulb, true, false);
            }
        }

        private static void DressBackpackAndMirror(Transform bag, PrologueMaterialLibrarySO mats, Material woodDark)
        {
            if (bag == null) return;
            PrologueArtPassUtil.HideRendererKeepCollider(bag.Find("Blockout_Bag")?.gameObject, mats.FabricCanvas);
            Transform oldBag = bag.Find("Visual_Backpack_Hero");
            if (oldBag != null) Object.DestroyImmediate(oldBag.gameObject);

            Mesh backpackMesh = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Props/MESH_BackpackReporter.asset");
            PrologueArtPassUtil.AddVisualMesh(bag, "Visual_Backpack_Hero", backpackMesh, Vector3.zero, new Vector3(0f, 165f, 0f), new Vector3(1.15f, 1.00f, 1.15f), mats.FabricCanvas, true);

            Transform mirrorParent = bag.Find("Mirror_Visual");
            if (mirrorParent != null)
            {
                PrologueArtPassUtil.HideRendererKeepCollider(mirrorParent.Find("Blockout_Mirror")?.gameObject, mats.MirrorReflective);
                Transform oldMir = mirrorParent.Find("Visual_Mirror_Hero");
                if (oldMir != null) Object.DestroyImmediate(oldMir.gameObject);

                var mir = new GameObject("Visual_Mirror_Hero").transform;
                mir.SetParent(mirrorParent, false);
                mir.localPosition = Vector3.zero;
                mir.localEulerAngles = new Vector3(0f, -24f, 0f);
                mir.gameObject.isStatic = false;
                PrologueArtPassUtil.AddVisualPrim(mir, "Frame", PrimitiveType.Cube, Vector3.zero, Vector3.zero, new Vector3(0.11f, 0.014f, 0.15f), woodDark, false);
                PrologueArtPassUtil.AddVisualPrim(mir, "ReflectiveGlass", PrimitiveType.Cube, new Vector3(0f, 0.006f, 0f), Vector3.zero, new Vector3(0.092f, 0.004f, 0.130f), mats.MirrorReflective, false, false);
            }
        }

        private static void DressPorchYardAndRoad(Transform env, MUUKIA_StyleProfile style, PrologueMaterialLibrarySO mats)
        {
            Transform ext = env.Find("Porch_And_BusStop");
            if (ext == null) return;

            Material concrete = style != null && style.ConcretePatio != null ? style.ConcretePatio : mats.PedestalConcrete;
            PrologueArtPassUtil.ApplyMat(ext, "Ground_YardAndStreet", mats.SonoraDirtStone);
            PrologueArtPassUtil.ApplyMat(ext, "Porch_Elevated_0p35m", concrete);
            PrologueArtPassUtil.ApplyMat(ext, "Step_2_0p350m", concrete);
            PrologueArtPassUtil.ApplyMat(ext, "Step_1_0p175m", concrete);
            PrologueArtPassUtil.ApplyMat(ext, "Sidewalk_Z-7p5", concrete);
            PrologueArtPassUtil.ApplyMat(ext, "RuralRoad_Asphalt", mats.AsphaltRoad);

            Transform bus = ext.Find("Bus_Stop_Parked");
            PrologueBusVisualBuilder.DressBus(bus, style, mats, damaged: false, isStatic: true);

            Transform old = ext.Find("Visual_ExteriorHouse");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var vis = new GameObject("Visual_ExteriorHouse").transform;
            vis.SetParent(ext, false);

            // Tejabán del porche con postes bien fuera del eje X=3.75 de salida
            PrologueArtPassUtil.AddVisualPrim(vis, "PorchPost_L", PrimitiveType.Cylinder, new Vector3(1.85f, 1.50f, -1.42f), Vector3.zero, new Vector3(0.12f, 1.15f, 0.12f), mats.WoodDarkWorn, true);
            PrologueArtPassUtil.AddVisualPrim(vis, "PorchPost_R", PrimitiveType.Cylinder, new Vector3(5.65f, 1.50f, -1.42f), Vector3.zero, new Vector3(0.12f, 1.15f, 0.12f), mats.WoodDarkWorn, true);
            Mesh corr = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Architecture/MESH_Corrugated_3x2.asset");
            PrologueArtPassUtil.AddVisualMesh(vis, "PorchRoof_L", corr, new Vector3(2.80f, 2.66f, -0.85f), new Vector3(-6f, 0f, 0f), new Vector3(0.75f, 1f, 0.90f), mats.PaintedMetalRust, true);
            PrologueArtPassUtil.AddVisualMesh(vis, "PorchRoof_R", corr, new Vector3(4.85f, 2.66f, -0.85f), new Vector3(-6f, 0f, 0f), new Vector3(0.75f, 1f, 0.90f), mats.PaintedMetalRust, true);

            // Cerca rural en laterales del patio (deja 4.7 m completamente despejados hacia la parada)
            BuildFenceSpan(vis, "West", -6.5f, 1.25f, -6.20f, mats.WoodDarkWorn, mats.PaintedMetalRust);
            BuildFenceSpan(vis, "East", 6.15f, 13.8f, -6.20f, mats.WoodDarkWorn, mats.PaintedMetalRust);

            // Líneas viales y vegetación sonorense sin colliders
            for (float rx = -5f; rx <= 18f; rx += 5f)
                PrologueArtPassUtil.AddVisualPrim(vis, $"RoadDash_{rx:F0}", PrimitiveType.Cube, new Vector3(rx, 0.012f, -12.0f), Vector3.zero, new Vector3(2.4f, 0.008f, 0.14f), mats.BrickAdobePlaster, true, false);

            GameObject agave = PrologueArtPassUtil.LoadPrefab("Assets/_Project/Prefabs/Props/PF_EXT_Agave.prefab");
            GameObject saguaro = PrologueArtPassUtil.LoadPrefab("Assets/_Project/Prefabs/Props/PF_EXT_Saguaro.prefab");
            GameObject mesquite = PrologueArtPassUtil.LoadPrefab("Assets/_Project/Prefabs/Props/PF_EXT_Mesquite.prefab");
            GameObject bush = PrologueArtPassUtil.LoadPrefab("Assets/_Project/Prefabs/Props/PF_EXT_DesertBush.prefab");
            GameObject horizon = PrologueArtPassUtil.LoadPrefab("Assets/_Project/Prefabs/Props/PF_EXT_SonoraHorizon.prefab");
            GameObject pole = PrologueArtPassUtil.LoadPrefab("Assets/_Project/Prefabs/Props/PF_EXT_UtilityPole.prefab");
            Material foliage = style != null && style.FoliageDesert != null ? style.FoliageDesert : mats.SonoraDirtStone;
            Material bark = style != null && style.MesquiteBark != null ? style.MesquiteBark : mats.WoodDarkWorn;

            PrologueArtPassUtil.SpawnVisualPrefab(agave, vis, "PorchAgave_L", new Vector3(2.35f, 0.35f, -1.25f), Vector3.zero, Vector3.one * 0.9f, true);
            PrologueArtPassUtil.SpawnVisualPrefab(agave, vis, "PorchAgave_R", new Vector3(5.15f, 0.35f, -1.25f), new Vector3(0f, 35f, 0f), Vector3.one * 0.9f, true);
            PrologueArtPassUtil.SpawnVisualPrefab(mesquite, vis, "YardMesquite_W", new Vector3(-2.6f, 0f, -3.5f), new Vector3(0f, 28f, 0f), Vector3.one * 1.05f, true);
            PrologueArtPassUtil.SpawnVisualPrefab(saguaro, vis, "YardSaguaro_E", new Vector3(9.4f, 0f, -4.1f), new Vector3(0f, -40f, 0f), Vector3.one, true);
            PrologueArtPassUtil.SpawnVisualPrefab(saguaro, vis, "YardSaguaro_FarW", new Vector3(-7.5f, 0f, -18.5f), new Vector3(0f, 55f, 0f), Vector3.one * 1.15f, true);
            PrologueArtPassUtil.SpawnVisualPrefab(bush, vis, "YardBush_W", new Vector3(0.4f, 0f, -4.8f), new Vector3(0f, 40f, 0f), Vector3.one, true);
            PrologueArtPassUtil.SpawnVisualPrefab(bush, vis, "YardBush_E", new Vector3(7.6f, 0f, -4.6f), new Vector3(0f, -20f, 0f), Vector3.one, true);
            PrologueArtPassUtil.BuildNopalVisual(vis, "YardNopal_E", new Vector3(6.6f, 0f, -3.1f), 25f, 1.1f, foliage);
            PrologueArtPassUtil.BuildOcotilloVisual(vis, "YardOcotillo_W", new Vector3(-4.2f, 0f, -5.2f), -18f, 1.0f, bark);
            PrologueArtPassUtil.SpawnVisualPrefab(pole, vis, "StreetPole_W", new Vector3(-5.5f, 0f, -16.8f), new Vector3(0f, 90f, 0f), Vector3.one, true);
            PrologueArtPassUtil.SpawnVisualPrefab(pole, vis, "StreetPole_E", new Vector3(13.5f, 0f, -16.8f), new Vector3(0f, 90f, 0f), Vector3.one, true);
            PrologueArtPassUtil.SpawnVisualPrefab(horizon, vis, "SonoraHorizon_South", new Vector3(4f, 0f, -10f), new Vector3(0f, 180f, 0f), Vector3.one, true, false);
            BuildNeighborhoodSilhouette(vis, mats);
        }

        private static void BuildNeighborhoodSilhouette(Transform parent, PrologueMaterialLibrarySO mats)
        {
            Material adobe = mats.BrickAdobePlasterDamaged;
            Material trim = mats.WoodDarkWorn;
            Material metal = mats.PaintedMetalRust;
            BuildFarHouse(parent, "WestNeighbor", new Vector3(-10.4f, 0f, -14.5f), new Vector3(4.4f, 2.8f, 3.2f), adobe, trim, metal);
            BuildFarHouse(parent, "EastNeighbor", new Vector3(15.2f, 0f, -15.1f), new Vector3(4.8f, 2.5f, 3.8f), mats.BrickAdobePlaster, trim, metal);

            // Tendedero y ropa en la barda oeste, fuera del corredor casa-parada.
            PrologueArtPassUtil.AddVisualPrim(parent, "Clothesline_PostA", PrimitiveType.Cylinder,
                new Vector3(-7.1f, 1.02f, -4.7f), Vector3.zero, new Vector3(0.045f, 1.02f, 0.045f), trim, true);
            PrologueArtPassUtil.AddVisualPrim(parent, "Clothesline_PostB", PrimitiveType.Cylinder,
                new Vector3(-4.6f, 1.02f, -4.7f), Vector3.zero, new Vector3(0.045f, 1.02f, 0.045f), trim, true);
            PrologueArtPassUtil.AddVisualPrim(parent, "Clothesline_Wire", PrimitiveType.Cylinder,
                new Vector3(-5.85f, 1.80f, -4.7f), new Vector3(0f, 0f, 90f), new Vector3(0.012f, 1.25f, 0.012f), metal, true, false);
            PrologueArtPassUtil.AddVisualPrim(parent, "Laundry_Shirt", PrimitiveType.Cube,
                new Vector3(-6.55f, 1.48f, -4.7f), new Vector3(0f, 0f, 3f), new Vector3(0.52f, 0.62f, 0.025f), mats.FabricCanvas, true, false);
            PrologueArtPassUtil.AddVisualPrim(parent, "Laundry_Sheet", PrimitiveType.Cube,
                new Vector3(-5.25f, 1.42f, -4.7f), new Vector3(0f, 0f, -2f), new Vector3(0.72f, 0.74f, 0.025f), mats.YaquiCeremonialCloth, true, false);
        }

        private static void BuildFarHouse(Transform parent, string name, Vector3 pos, Vector3 size, Material wall, Material trim, Material roof)
        {
            PrologueArtPassUtil.AddVisualPrim(parent, name + "_AdobeBody", PrimitiveType.Cube,
                pos + Vector3.up * (size.y * 0.5f), Vector3.zero, size, wall, true, false);
            PrologueArtPassUtil.AddVisualPrim(parent, name + "_TinRoof", PrimitiveType.Cube,
                pos + Vector3.up * (size.y + 0.06f), Vector3.zero, new Vector3(size.x + 0.22f, 0.12f, size.z + 0.22f), roof, true, false);
            PrologueArtPassUtil.AddVisualPrim(parent, name + "_Door", PrimitiveType.Cube,
                pos + new Vector3(0f, 0.85f, -size.z * 0.5f - 0.012f), Vector3.zero, new Vector3(0.72f, 1.70f, 0.035f), trim, true, false);
            PrologueArtPassUtil.AddVisualPrim(parent, name + "_Window", PrimitiveType.Cube,
                pos + new Vector3(size.x * 0.27f, 1.45f, -size.z * 0.5f - 0.02f), Vector3.zero, new Vector3(0.78f, 0.64f, 0.025f), matsafe(trim, wall), true, false);
        }

        private static Material matsafe(Material preferred, Material fallback) => preferred != null ? preferred : fallback;

        private static void BuildFenceSpan(Transform vis, string tag, float x0, float x1, float z, Material postMat, Material wireMat)
        {
            for (float x = x0; x <= x1 + 0.01f; x += 1.9f)
                PrologueArtPassUtil.AddVisualPrim(vis, $"FencePost_{tag}_{x:F1}", PrimitiveType.Cylinder, new Vector3(x, 0.56f, z), Vector3.zero, new Vector3(0.10f, 0.56f, 0.10f), postMat, true);
            float len = x1 - x0;
            float mid = (x0 + x1) * 0.5f;
            PrologueArtPassUtil.AddVisualPrim(vis, $"FenceRailTop_{tag}", PrimitiveType.Cube, new Vector3(mid, 0.96f, z), Vector3.zero, new Vector3(len, 0.03f, 0.03f), wireMat, true);
            PrologueArtPassUtil.AddVisualPrim(vis, $"FenceRailMid_{tag}", PrimitiveType.Cube, new Vector3(mid, 0.54f, z), Vector3.zero, new Vector3(len, 0.025f, 0.025f), wireMat, true);
        }

        private static void DressCharacters(Transform env, PrologueMaterialLibrarySO mats)
        {
            Material skin = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Characters/M_Char_Skin.mat", mats.BrickAdobePlaster);
            Material hairDark = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Characters/M_Char_HairDark.mat", mats.WoodDarkWorn);
            Material hairGray = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Characters/M_Char_MotherHairGray.mat", mats.PedestalConcrete);
            Material momCardigan = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Characters/M_Char_MotherCardigan.mat", mats.FabricCanvas);
            Material momBlouse = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Characters/M_Char_MotherBlouse.mat", mats.YaquiCeremonialCloth);
            Material shirtOchre = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Characters/M_Char_GustavoShirt.mat", mats.BrickAdobePlaster);
            Material jeans = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Characters/M_Char_GustavoJeans.mat", mats.BusVinylSeat);
            Material sofaCloth = PrologueArtPassUtil.LoadMat("Assets/_Project/Art/Materials/Props/M_Prop_FabricSofa.mat", mats.FabricCanvas);

            PrologueArtPassUtil.DressPrologueNpc(GameObject.Find("NPC_Mama_1p64"), PrologueMetrics.PrologueMotherHeight, momCardigan, sofaCloth, skin, hairGray, seated: false, hasSkirt: true, isMother: true);
            PrologueArtPassUtil.DressPrologueNpc(GameObject.Find("NPC_Sofi_1p32"), 1.32f, momBlouse, jeans, skin, hairDark, seated: false, hasSkirt: true);
            PrologueArtPassUtil.DressPrologueNpc(GameObject.Find("NPC_Sofi_Stop"), 1.32f, momBlouse, jeans, skin, hairDark, seated: false, hasSkirt: true);
            PrologueArtPassUtil.DressPrologueNpc(GameObject.Find("NPC_Driver_Parked"), 1.75f, mats.FabricCanvas, mats.BusRubberFloor, skin, hairDark, seated: true, addCap: true);
            PrologueArtPassUtil.DressPrologueNpc(GameObject.Find("NPC_Kike_Stop"), 1.52f, shirtOchre, jeans, skin, hairDark, seated: false);
            PrologueArtPassUtil.DressPrologueNpc(GameObject.Find("NPC_Carlitos_Stop"), 1.44f, sofaCloth, mats.FabricCanvas, skin, hairDark, seated: false);
            PrologueArtPassUtil.DressPrologueNpc(GameObject.Find("NPC_Alexito_Stop"), 1.38f, momBlouse, jeans, skin, hairDark, seated: false);
            PrologueArtPassUtil.DressPrologueNpc(GameObject.Find("NPC_Juanda_Stop"), 1.50f, mats.PaintedMetalRust, jeans, skin, hairDark, seated: false);
        }
    }
}
#endif
