#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye la geometría exacta de la casa en Hermosillo (11.0 × 8.6 m + patio 11..20 m)
    /// siguiendo 1 u = 1 m, altura techo 2.70 m, pasillo 1.20 m, y retorna anclas clave de habitaciones y puertas.
    /// </summary>
    public static class CH01CasaLayoutBuilder
    {
        public sealed class HouseRefs
        {
            public Transform EnvRoot;
            public GameObject BathroomDoorLeaf;
            public Light HallwayBulbLight;
            public Renderer HallwayBulbRenderer;
            public Light SunLight;
            public Light[] FillLights;
        }

        public static HouseRefs BuildHouseShell(
            MaterialFactory.MaterialLibrary mats,
            PrefabFactory_House.HousePrefabLibrary house,
            PrefabFactory_Props.PropsPrefabLibrary props)
        {
            var env = new GameObject("House_11x8p6_And_Patio").transform;
            var refs = new HouseRefs { EnvRoot = env };

            BuildFloorsAndCeilings(env, mats, house);
            BuildPerimeterWalls(env, house, props);
            BuildInteriorPartitions(env, house, out refs.BathroomDoorLeaf);
            BuildPatioExterior(env, mats, house, props);
            BuildExteriorVista(mats, props);
            BuildLightingRig(env, house, out refs.SunLight, out refs.FillLights, out refs.HallwayBulbLight, out refs.HallwayBulbRenderer);

            return refs;
        }

        private static void BuildFloorsAndCeilings(Transform env, MaterialFactory.MaterialLibrary mats, PrefabFactory_House.HousePrefabLibrary house)
        {
            var floors = new GameObject("Floors_And_Ceilings").transform;
            floors.SetParent(env, false);

            // Casa 11.0 x 8.6 -> losas base limpias y tileado visual 2x2
            for (float x = 1.0f; x <= 9.0f; x += 2.0f)
            for (float z = 1.0f; z <= 7.0f; z += 2.0f)
            {
                Spawn(house.Floor2x2, new Vector3(x, 0f, z), Quaternion.identity, floors);
                Spawn(house.Ceiling2x2, new Vector3(x, 2.78f, z), Quaternion.identity, floors);
            }
            // Remate borde Este (x 10..11) y Norte (z 8..8.6) sin superponer losas (techo inferior a Y=2.70 exacto)
            for (float z = 1.0f; z <= 7.0f; z += 2.0f)
            {
                var f = Spawn(house.Floor2x2, new Vector3(10.5f, 0f, z), Quaternion.identity, floors);
                f.transform.localScale = new Vector3(0.5f, 1f, 1f);
                var c = Spawn(house.Ceiling2x2, new Vector3(10.5f, 2.78f, z), Quaternion.identity, floors);
                c.transform.localScale = new Vector3(0.5f, 1f, 1f);
            }
            for (float x = 1.0f; x <= 9.0f; x += 2.0f)
            {
                var f = Spawn(house.Floor2x2, new Vector3(x, 0f, 8.30f), Quaternion.identity, floors);
                f.transform.localScale = new Vector3(1f, 1f, 0.30f);
                var c = Spawn(house.Ceiling2x2, new Vector3(x, 2.78f, 8.30f), Quaternion.identity, floors);
                c.transform.localScale = new Vector3(1f, 1f, 0.30f);
            }
            var fNE = Spawn(house.Floor2x2, new Vector3(10.5f, 0f, 8.30f), Quaternion.identity, floors);
            fNE.transform.localScale = new Vector3(0.5f, 1f, 0.30f);
            var cNE = Spawn(house.Ceiling2x2, new Vector3(10.5f, 2.78f, 8.30f), Quaternion.identity, floors);
            cNE.transform.localScale = new Vector3(0.5f, 1f, 0.30f);

            // Suelo de tierra sonorense patio exterior (x 11..20.5, z -0.5..9.0) + plataforma cochera
            var yard = GameObject.CreatePrimitive(PrimitiveType.Cube);
            yard.name = "Patio_DirtGround";
            yard.transform.SetParent(floors, false);
            yard.transform.position = new Vector3(15.75f, -0.05f, 4.30f);
            yard.transform.localScale = new Vector3(9.6f, 0.10f, 9.2f);
            yard.GetComponent<Renderer>().sharedMaterial = mats.PatioDirt;

            var pad = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pad.name = "Cochera_ConcretePad";
            pad.transform.SetParent(floors, false);
            pad.transform.position = new Vector3(15.2f, 0.01f, 3.0f);
            pad.transform.localScale = new Vector3(5.6f, 0.02f, 4.4f);
            pad.GetComponent<Renderer>().sharedMaterial = mats.ConcretePatio;
        }

        private static void BuildPerimeterWalls(Transform env, PrefabFactory_House.HousePrefabLibrary house, PrefabFactory_Props.PropsPrefabLibrary props)
        {
            var walls = new GameObject("Perimeter_Walls").transform;
            walls.SetParent(env, false);

            // Muro Sur (Z = 0): Puerta Principal en X=2.0, Ventana Comedor X=6.2
            Spawn(house.WallExt2m, new Vector3(0.6f, 0f, 0f), Quaternion.identity, walls).transform.localScale = new Vector3(0.6f, 1f, 1f);
            Spawn(house.WallDoorExt, new Vector3(2.0f, 0f, 0f), Quaternion.identity, walls);
            Spawn(house.DoorFrameExt, new Vector3(2.0f, 0f, 0f), Quaternion.identity, walls);
            var frontDoor = Spawn(house.DoorLeafExt, new Vector3(1.51f, 0f, 0f), Quaternion.identity, walls);
            BuildReflect.SetFloat(frontDoor.GetComponent(BuildReflect.FindType("MUUKIA.InteractiveDoor")), "openAngle", -90f);
            Spawn(house.WallExt2m, new Vector3(3.8f, 0f, 0f), Quaternion.identity, walls);
            Spawn(house.WallWinExt, new Vector3(5.9f, 0f, 0f), Quaternion.identity, walls);
            Spawn(house.WindowBlindsSet, new Vector3(5.9f, 0.95f, -0.02f), Quaternion.Euler(0f, 180f, 0f), walls);
            Spawn(house.WallExt4m, new Vector3(9.0f, 0f, 0f), Quaternion.identity, walls);

            // Haces solares y motas cuadradas entrando por las 4 ventanas principales (Comedor Sur, Gustavo Norte, Mamá Norte, Cocina Este)
            AddWindowSunlight(walls, props, new Vector3(5.9f, 1.85f, 0.15f), new Vector3(28f, 12f, 0f), new Vector3(6.0f, 1.35f, 1.8f));
            AddWindowSunlight(walls, props, new Vector3(1.9f, 1.85f, 8.42f), new Vector3(32f, 180f, 0f), new Vector3(1.9f, 1.35f, 7.1f));
            AddWindowSunlight(walls, props, new Vector3(7.9f, 1.85f, 8.42f), new Vector3(32f, 180f, 0f), new Vector3(7.8f, 1.35f, 7.1f));
            AddWindowSunlight(walls, props, new Vector3(10.85f, 1.85f, 2.10f), new Vector3(28f, -90f, 0f), new Vector3(9.3f, 1.35f, 2.1f));

            // Muro Oeste (X = 0) encajado entre Sur/Norte sin superponerse en esquinas (Z = 0.125..8.475)
            Spawn(house.WallExt4m, new Vector3(0f, 0f, 2.125f), Quaternion.Euler(0f, 90f, 0f), walls);
            Spawn(house.WallExt4m, new Vector3(0f, 0f, 6.125f), Quaternion.Euler(0f, 90f, 0f), walls);
            Spawn(house.WallExt2m, new Vector3(0f, 0f, 8.30f), Quaternion.Euler(0f, 90f, 0f), walls).transform.localScale = new Vector3(0.175f, 1f, 1f);

            // Muro Norte (Z = 8.6): juntas exactas [0..0.8][0.8..3.0][3.0..6.8][6.8..9.0][9.0..11.0]
            Spawn(house.WallExt2m, new Vector3(0.4f, 0f, 8.6f), Quaternion.identity, walls).transform.localScale = new Vector3(0.4f, 1f, 1f);
            Spawn(house.WallWinExt, new Vector3(1.9f, 0f, 8.6f), Quaternion.identity, walls);
            Spawn(house.WindowBlindsSet, new Vector3(1.9f, 0.95f, 8.62f), Quaternion.identity, walls);
            Spawn(house.WallExt4m, new Vector3(4.9f, 0f, 8.6f), Quaternion.identity, walls).transform.localScale = new Vector3(0.95f, 1f, 1f);
            Spawn(house.WallWinExt, new Vector3(7.9f, 0f, 8.6f), Quaternion.identity, walls);
            Spawn(house.WindowBlindsSet, new Vector3(7.9f, 0.95f, 8.62f), Quaternion.identity, walls);
            Spawn(house.WallExt2m, new Vector3(10.0f, 0f, 8.6f), Quaternion.identity, walls);

            // Muro Este (X = 11.0): Puerta Exterior Patio Z=4.80 con bisagra Z=5.29 hacia -Z (Euler 0,90,0)
            Spawn(house.WallExt2m, new Vector3(11.0f, 0f, 0.5625f), Quaternion.Euler(0f, 90f, 0f), walls).transform.localScale = new Vector3(0.4375f, 1f, 1f);
            Spawn(house.WallWinExt, new Vector3(11.0f, 0f, 2.10f), Quaternion.Euler(0f, 90f, 0f), walls);
            Spawn(house.WindowBlindsSet, new Vector3(11.02f, 0.95f, 2.10f), Quaternion.Euler(0f, 90f, 0f), walls);
            Spawn(house.WallExt2m, new Vector3(11.0f, 0f, 3.60f), Quaternion.Euler(0f, 90f, 0f), walls).transform.localScale = new Vector3(0.40f, 1f, 1f);
            Spawn(house.WallDoorExt, new Vector3(11.0f, 0f, 4.80f), Quaternion.Euler(0f, 90f, 0f), walls);
            Spawn(house.DoorFrameExt, new Vector3(11.0f, 0f, 4.80f), Quaternion.Euler(0f, 90f, 0f), walls);
            var extDoor = Spawn(house.DoorLeafExt, new Vector3(11.0f, 0f, 5.29f), Quaternion.Euler(0f, 90f, 0f), walls);
            BuildReflect.SetFloat(extDoor.GetComponent(BuildReflect.FindType("MUUKIA.InteractiveDoor")), "openAngle", -90f);
            Spawn(house.WallExt4m, new Vector3(11.0f, 0f, 7.0375f), Quaternion.Euler(0f, 90f, 0f), walls).transform.localScale = new Vector3(0.71875f, 1f, 1f);
        }

        private static void BuildInteriorPartitions(Transform env, PrefabFactory_House.HousePrefabLibrary house, out GameObject bathDoorLeaf)
        {
            var walls = new GameObject("Interior_Partitions").transform;
            walls.SetParent(env, false);

            // Sur del Pasillo (Z = 4.2) con pasos abiertos amplios hacia Sala (1.8), Comedor (5.8) y Cocina (9.1)
            Spawn(house.Wall1m, new Vector3(0.625f, 0f, 4.2f), Quaternion.identity, walls);
            Spawn(house.Wall2m, new Vector3(4.0f, 0f, 4.2f), Quaternion.identity, walls);
            Spawn(house.Wall1m, new Vector3(7.4f, 0f, 4.2f), Quaternion.identity, walls);
            Spawn(house.Wall1m, new Vector3(10.375f, 0f, 4.2f), Quaternion.identity, walls);

            // Pilastras divisorias parciales Sala/Comedor (X=4.5) y Comedor/Cocina (X=7.5)
            Spawn(house.Wall1m, new Vector3(4.5f, 0f, 0.625f), Quaternion.Euler(0f, 90f, 0f), walls);
            Spawn(house.Wall1m, new Vector3(7.5f, 0f, 0.625f), Quaternion.Euler(0f, 90f, 0f), walls);
            Spawn(house.Wall2m, new Vector3(7.5f, 0f, 3.125f), Quaternion.Euler(0f, 90f, 0f), walls);

            // Norte del Pasillo (Z = 5.4, pasillo = 1.20 m): Puertas Gustavo (1.9), Baño (4.9), Mamá (7.8) abren hacia adentro (-90°)
            Spawn(house.Wall2m, new Vector3(0.6625f, 0f, 5.4f), Quaternion.identity, walls).transform.localScale = new Vector3(0.5375f, 1f, 1f);
            Spawn(house.WallDoorInt, new Vector3(1.9f, 0f, 5.4f), Quaternion.identity, walls);
            Spawn(house.DoorFrameInt, new Vector3(1.9f, 0f, 5.4f), Quaternion.identity, walls);
            var gustavoDoor = Spawn(house.DoorLeafInt, new Vector3(1.46f, 0f, 5.4f), Quaternion.identity, walls);
            var gdComp = gustavoDoor.GetComponent(BuildReflect.FindType("MUUKIA.InteractiveDoor"));
            BuildReflect.SetBool(gdComp, "isOpen", true);
            BuildReflect.SetFloat(gdComp, "openAngle", -90f);

            Spawn(house.Wall2m, new Vector3(3.4f, 0f, 5.4f), Quaternion.identity, walls).transform.localScale = new Vector3(0.8f, 1f, 1f);
            Spawn(house.WallDoorInt, new Vector3(4.9f, 0f, 5.4f), Quaternion.identity, walls);
            Spawn(house.DoorFrameInt, new Vector3(4.9f, 0f, 5.4f), Quaternion.identity, walls);
            bathDoorLeaf = Spawn(house.DoorLeafInt, new Vector3(4.46f, 0f, 5.4f), Quaternion.identity, walls);
            BuildReflect.SetFloat(bathDoorLeaf.GetComponent(BuildReflect.FindType("MUUKIA.InteractiveDoor")), "openAngle", -90f);

            Spawn(house.Wall2m, new Vector3(6.35f, 0f, 5.4f), Quaternion.identity, walls).transform.localScale = new Vector3(0.75f, 1f, 1f);
            Spawn(house.WallDoorInt, new Vector3(7.8f, 0f, 5.4f), Quaternion.identity, walls);
            Spawn(house.DoorFrameInt, new Vector3(7.8f, 0f, 5.4f), Quaternion.identity, walls);
            var momDoor = Spawn(house.DoorLeafInt, new Vector3(7.36f, 0f, 5.4f), Quaternion.identity, walls);
            BuildReflect.SetFloat(momDoor.GetComponent(BuildReflect.FindType("MUUKIA.InteractiveDoor")), "openAngle", -90f);

            // Remate pasillo Norte con puerta cerrada del cuarto de Sofi (hook narrativo en X=10.10, Z=5.40)
            Spawn(house.Wall2m, new Vector3(9.00f, 0f, 5.4f), Quaternion.identity, walls).transform.localScale = new Vector3(0.50f, 1f, 1f);
            Spawn(house.WallDoorInt, new Vector3(10.10f, 0f, 5.4f), Quaternion.identity, walls);
            Spawn(house.DoorFrameInt, new Vector3(10.10f, 0f, 5.4f), Quaternion.identity, walls);
            var sofiDoor = Spawn(house.DoorLeafInt, new Vector3(9.66f, 0f, 5.4f), Quaternion.identity, walls);
            sofiDoor.name = "Door_CuartoSofi_Locked";
            var sofiDoorComp = sofiDoor.GetComponent(BuildReflect.FindType("MUUKIA.InteractiveDoor"));
            BuildReflect.SetBool(sofiDoorComp, "isLocked", true);
            BuildReflect.SetStr(sofiDoorComp, "lockedReason", "La recámara de Sofi sigue intacta. No es momento de entrar.");
            Spawn(house.Wall1m, new Vector3(10.875f, 0f, 5.4f), Quaternion.identity, walls).transform.localScale = new Vector3(0.25f, 1f, 1f);

            // Tabiques Norte-Sur exactos entre Z = 5.475 y Z = 8.475 (3.00 m)
            Spawn(house.Wall4m, new Vector3(3.8f, 0f, 6.975f), Quaternion.Euler(0f, 90f, 0f), walls).transform.localScale = new Vector3(0.75f, 1f, 1f);
            Spawn(house.Wall4m, new Vector3(6.0f, 0f, 6.975f), Quaternion.Euler(0f, 90f, 0f), walls).transform.localScale = new Vector3(0.75f, 1f, 1f);
            Spawn(house.Wall4m, new Vector3(9.6f, 0f, 6.975f), Quaternion.Euler(0f, 90f, 0f), walls).transform.localScale = new Vector3(0.75f, 1f, 1f);
        }

        private static void BuildPatioExterior(
            Transform env, MaterialFactory.MaterialLibrary mats,
            PrefabFactory_House.HousePrefabLibrary house, PrefabFactory_Props.PropsPrefabLibrary props)
        {
            var patio = new GameObject("Patio_Perimeter").transform;
            patio.SetParent(env, false);

            for (float x = 12.5f; x <= 18.5f; x += 3.0f)
            {
                Spawn(house.PatioWall3m, new Vector3(x, 0f, 0f), Quaternion.identity, patio);
                Spawn(house.PatioWall3m, new Vector3(x, 0f, 8.6f), Quaternion.identity, patio);
            }
            Spawn(house.PatioWall3m, new Vector3(20.0f, 0f, 6.8f), Quaternion.Euler(0f, 90f, 0f), patio);
            Spawn(house.PatioWall3m, new Vector3(20.0f, 0f, 0.8f), Quaternion.Euler(0f, 90f, 0f), patio).transform.localScale = new Vector3(0.6f, 1f, 1f);

            Spawn(props.PatioGate, new Vector3(20.0f, 0f, 3.2f), Quaternion.Euler(0f, 90f, 0f), patio);
            Spawn(house.CarportRoof3x2, new Vector3(15.2f, 0f, 3.0f), Quaternion.identity, patio);
            Spawn(props.Mesquite, new Vector3(17.8f, 0f, 6.9f), Quaternion.identity, patio);
            Spawn(props.Saguaro, new Vector3(12.6f, 0f, 7.4f), Quaternion.Euler(0f, 32f, 0f), patio);
            Spawn(props.Saguaro, new Vector3(18.6f, 0f, 1.3f), Quaternion.Euler(0f, -45f, 0f), patio);
            Spawn(props.Agave, new Vector3(11.65f, 0f, 6.1f), Quaternion.identity, patio);
        }

        private static void BuildLightingRig(
            Transform env, PrefabFactory_House.HousePrefabLibrary house,
            out Light sunLight, out Light[] fills, out Light hallwayBulb, out Renderer hallwayBulbRend)
        {
            var lightsRoot = new GameObject("Lights_Rig").transform;
            lightsRoot.SetParent(env, false);

            var sunGo = new GameObject("Sun_Sonora_Morning");
            sunGo.transform.SetParent(lightsRoot, false);
            sunGo.transform.rotation = Quaternion.Euler(34f, -38f, 0f);
            sunLight = sunGo.AddComponent<Light>();

            Vector3[] roomCenters = {
                new Vector3(1.9f, 2.70f, 7.0f), // Gustavo
                new Vector3(4.9f, 2.70f, 7.0f), // Baño
                new Vector3(7.8f, 2.70f, 7.0f), // Mamá
                new Vector3(2.2f, 2.70f, 2.1f), // Sala
                new Vector3(6.0f, 2.70f, 2.1f), // Comedor
                new Vector3(9.2f, 2.70f, 2.1f)  // Cocina
            };
            fills = new Light[roomCenters.Length + 2];
            for (int i = 0; i < roomCenters.Length; i++)
            {
                Spawn(house.CeilingBulb, roomCenters[i], Quaternion.identity, lightsRoot);
                var fl = new GameObject("Fill_" + i);
                fl.transform.SetParent(lightsRoot, false);
                fl.transform.position = roomCenters[i] - new Vector3(0f, 0.35f, 0f);
                var l = fl.AddComponent<Light>();
                l.type = LightType.Point; l.range = 8.4f;
                l.intensity = (i >= 3) ? 2.90f : 2.35f;
                l.color = new Color(1.0f, 0.93f, 0.82f);
                l.shadows = LightShadows.None;
                fills[i] = l;
            }

            // 1 spotlight suave en Comedor por ventana Sur (sombra #2, <= 4)
            var winSpot = new GameObject("Spot_Comedor_SunBounce");
            winSpot.transform.SetParent(lightsRoot, false);
            winSpot.transform.position = new Vector3(5.9f, 1.85f, -0.4f);
            winSpot.transform.LookAt(new Vector3(6.0f, 0.75f, 2.1f));
            var sl = winSpot.AddComponent<Light>();
            sl.type = LightType.Spot; sl.spotAngle = 68f; sl.range = 8.5f; sl.intensity = 3.8f;
            sl.color = new Color(1.0f, 0.88f, 0.68f); sl.shadows = LightShadows.Soft;
            fills[roomCenters.Length] = null; // keep slot clean, won't overwrite Soft on winSpot

            // Foco del pasillo con parpadeo motivado (sin sombras para respetar límite <= 4)
            var hallBulb = Spawn(house.CeilingBulb, new Vector3(5.5f, 2.70f, 4.8f), Quaternion.identity, lightsRoot);
            var hbGo = new GameObject("Hallway_Flicker_Light");
            hbGo.transform.SetParent(lightsRoot, false);
            hbGo.transform.position = new Vector3(5.5f, 2.40f, 4.8f);
            hallwayBulb = hbGo.AddComponent<Light>();
            hallwayBulb.type = LightType.Point; hallwayBulb.range = 6.8f; hallwayBulb.intensity = 1.65f;
            hallwayBulb.color = new Color(1.0f, 0.86f, 0.64f);
            Transform bt = hallBulb.transform.Find("Visual/Bulb");
            hallwayBulbRend = bt != null ? bt.GetComponent<Renderer>() : null;
        }

        private static void AddWindowSunlight(
            Transform parent, PrefabFactory_Props.PropsPrefabLibrary props,
            Vector3 shaftPos, Vector3 shaftEuler, Vector3 dustPos)
        {
            GameObject sharedShaft = AssetDatabase.LoadAssetAtPath<GameObject>(PrologueArtStyleBuilder.SharedVfxDir + "/PF_VFX_Shared_SunShaft.prefab");
            GameObject sharedDust = AssetDatabase.LoadAssetAtPath<GameObject>(PrologueArtStyleBuilder.SharedVfxDir + "/PF_VFX_Shared_DustMotes_Pixel.prefab");
            Spawn(sharedShaft != null ? sharedShaft : props.SunShaftMorning, shaftPos, Quaternion.Euler(shaftEuler), parent);
            Spawn(sharedDust != null ? sharedDust : props.DustMotes, dustPos, Quaternion.identity, parent);
        }

        private static GameObject Spawn(GameObject prefab, Vector3 pos, Quaternion rot, Transform parent)
        {
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.transform.SetParent(parent, false);
            inst.transform.SetPositionAndRotation(pos, rot);
            return inst;
        }

        private static void BuildExteriorVista(MaterialFactory.MaterialLibrary mats, PrefabFactory_Props.PropsPrefabLibrary props)
        {
            Transform vista = new GameObject("Exterior_Sonora_Vista").transform;

            // Franjas de terracería alrededor de la propiedad (sin traslapar piso/patio ni agregar colliders internos)
            AddGroundStrip("Dirt_North", new Vector3(10f, -0.06f, 69f), new Vector3(220f, 0.10f, 120f), mats.PatioDirt, vista);
            AddGroundStrip("Dirt_South", new Vector3(10f, -0.06f, -60.5f), new Vector3(220f, 0.10f, 120f), mats.PatioDirt, vista);
            AddGroundStrip("Dirt_West", new Vector3(-60f, -0.06f, 4.25f), new Vector3(120f, 0.10f, 9.5f), mats.PatioDirt, vista);
            AddGroundStrip("Dirt_East", new Vector3(80.6f, -0.06f, 4.25f), new Vector3(120f, 0.10f, 9.5f), mats.PatioDirt, vista);

            // Cerros lejanos en el horizonte (fuera de las casas vecinas del barrio)
            Spawn(props.SonoraHorizon, new Vector3(10f, 0f, 62f), Quaternion.identity, vista);
            Spawn(props.SonoraHorizon, new Vector3(10f, 0f, -52f), Quaternion.Euler(0f, 180f, 0f), vista);
            Spawn(props.SonoraHorizon, new Vector3(68f, 0f, 4f), Quaternion.Euler(0f, 90f, 0f), vista);
            Spawn(props.SonoraHorizon, new Vector3(-48f, 0f, 4f), Quaternion.Euler(0f, -90f, 0f), vista);

            // Vegetación y postes fuera del predio (sin invadir la calle asfaltada X=22.8..30.2 / Z=-11.2..-4.4)
            Spawn(props.Saguaro, new Vector3(-4.2f, 0f, -2.5f), Quaternion.Euler(0f, 20f, 0f), vista);
            Spawn(props.Mesquite, new Vector3(-4.8f, 0f, -13.5f), Quaternion.Euler(0f, 45f, 0f), vista);
            Spawn(props.Saguaro, new Vector3(4.8f, 0f, 15.2f), Quaternion.Euler(0f, -35f, 0f), vista);
            Spawn(props.Mesquite, new Vector3(10.8f, 0f, 15.6f), Quaternion.Euler(0f, 120f, 0f), vista);
            Spawn(props.Saguaro, new Vector3(33.4f, 0f, 4.2f), Quaternion.Euler(0f, 65f, 0f), vista);
            Spawn(props.DesertBush, new Vector3(-2.5f, 0f, -3.2f), Quaternion.identity, vista);
            Spawn(props.DesertBush, new Vector3(4.5f, 0f, 11.2f), Quaternion.Euler(0f, 40f, 0f), vista);
        }

        private static void AddGroundStrip(string name, Vector3 pos, Vector3 size, Material mat, Transform parent)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = size;
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }
}
#endif
