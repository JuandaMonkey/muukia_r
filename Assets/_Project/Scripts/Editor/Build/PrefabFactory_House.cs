#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye todos los prefabs de arquitectura modular, puertas con bisagra e interactuabilidad,
    /// luminarias de techo y mobiliario interior bajo la regla Raíz (Y=0) → Visual.
    /// </summary>
    public static class PrefabFactory_House
    {
        public const string EnvDir = "Assets/_Project/Prefabs/Environment";
        public const string PropsDir = "Assets/_Project/Prefabs/Props";
        public const string InteractDir = "Assets/_Project/Prefabs/Interactables";

        public sealed class HousePrefabLibrary
        {
            public GameObject Wall1m, Wall2m, Wall4m, WallExt2m, WallExt4m;
            public GameObject WallDoorInt, WallDoorExt, WallWinInt, WallWinExt;
            public GameObject Floor2x2, Ceiling2x2, PatioWall3m, CarportRoof3x2, WindowBlindsSet;
            public GameObject DoorFrameInt, DoorLeafInt, DoorFrameExt, DoorLeafExt;

            public GameObject CeilingBulb, WallClock, DiningTable, DiningChair, Sofa, CoffeeTable;
            public GameObject DeskGustavo, BedSingle, BedDouble, Refrigerator, KitchenStove, KitchenSink;
            public GameObject KitchenCupboard, Closet, Wardrobe, Nightstand, BathToilet, BathSink, CrtTv, Credenza, Rug;
        }

        public static HousePrefabLibrary BuildAllHousePrefabs(
            MeshFactory.MeshLibrary meshes,
            MaterialFactory.MaterialLibrary mats,
            AudioFactory.AudioLibrary audio)
        {
            BuildReflect.EnsureDir(EnvDir);
            BuildReflect.EnsureDir(PropsDir);
            BuildReflect.EnsureDir(InteractDir);

            var lib = new HousePrefabLibrary
            {
                Wall1m = BuildArchPrefab(EnvDir + "/PF_ARCH_Wall_1m.prefab", meshes.Wall1m, mats.PlasterOchre, new Vector3(1.0f, 2.70f, 0.15f), true),
                Wall2m = BuildArchPrefab(EnvDir + "/PF_ARCH_Wall_2m.prefab", meshes.Wall2m, mats.PlasterOchre, new Vector3(2.0f, 2.70f, 0.15f), true),
                Wall4m = BuildArchPrefab(EnvDir + "/PF_ARCH_Wall_4m.prefab", meshes.Wall4m, mats.PlasterOchre, new Vector3(4.0f, 2.70f, 0.15f), true),
                WallExt2m = BuildArchPrefab(EnvDir + "/PF_ARCH_Wall_Ext2m.prefab", meshes.WallExt2m, mats.ConcreteBlock, new Vector3(2.0f, 2.70f, 0.25f), true),
                WallExt4m = BuildArchPrefab(EnvDir + "/PF_ARCH_Wall_Ext4m.prefab", meshes.WallExt4m, mats.ConcreteBlock, new Vector3(4.0f, 2.70f, 0.25f), true),
                WallDoorInt = BuildDoorWallPrefab(EnvDir + "/PF_ARCH_Wall_DoorInt.prefab", meshes.WallDoorFrameInt, mats.PlasterOchre, 1.40f, 2.70f, 0.15f, 0.90f, 2.05f),
                WallDoorExt = BuildDoorWallPrefab(EnvDir + "/PF_ARCH_Wall_DoorExt.prefab", meshes.WallDoorFrameExt, mats.ConcreteBlock, 1.60f, 2.70f, 0.25f, 1.00f, 2.10f),
                WallWinInt = BuildWinWallPrefab(EnvDir + "/PF_ARCH_Wall_WinInt.prefab", meshes.WallWindowFrameInt, mats.PlasterOchre, 2.20f, 2.70f, 0.15f, 1.40f, 0.95f, 2.15f),
                WallWinExt = BuildWinWallPrefab(EnvDir + "/PF_ARCH_Wall_WinExt.prefab", meshes.WallWindowFrameExt, mats.ConcreteBlock, 2.20f, 2.70f, 0.25f, 1.40f, 0.95f, 2.15f),
                Floor2x2 = BuildSlabPrefab(EnvDir + "/PF_ARCH_Floor_2x2.prefab", meshes.Floor2x2, mats.TileFloor, new Vector3(2.0f, 0.05f, 2.0f)),
                Ceiling2x2 = BuildSlabPrefab(EnvDir + "/PF_ARCH_Ceiling_2x2.prefab", meshes.Ceiling2x2, mats.PlasterOchre, new Vector3(2.0f, 0.08f, 2.0f)),
                PatioWall3m = BuildArchPrefab(EnvDir + "/PF_ARCH_PatioWall_3m.prefab", meshes.PatioWall3m, mats.ConcreteBlock, new Vector3(3.0f, 2.00f, 0.25f), false),
                CarportRoof3x2 = BuildCarportRoof(meshes, mats),
                WindowBlindsSet = BuildWindowBlindsSet(meshes, mats),

                DoorFrameInt = BuildStaticPartPrefab(EnvDir + "/PF_ENV_DoorFrame_Int.prefab", meshes.DoorFrameInt, mats.WoodDark),
                DoorFrameExt = BuildStaticPartPrefab(EnvDir + "/PF_ENV_DoorFrame_Ext.prefab", meshes.DoorFrameInt, mats.WoodDark),
                DoorLeafInt = BuildDoorLeafPrefab(InteractDir + "/PF_INT_DoorLeaf_Int.prefab", meshes.DoorLeafInt, meshes.DoorLever, mats.WoodDoor, mats.MetalBrushed, mats.InteractableOutline, audio, 0.88f, 2.03f, 0.045f),
                DoorLeafExt = BuildDoorLeafPrefab(InteractDir + "/PF_INT_DoorLeaf_Ext.prefab", meshes.DoorLeafExt, meshes.DoorLever, mats.WoodDoor, mats.MetalBrushed, mats.InteractableOutline, audio, 0.98f, 2.08f, 0.055f),

                CeilingBulb = BuildCeilingBulb(meshes, mats),
                WallClock = BuildWallClock(meshes, mats, audio),
                DiningTable = BuildDiningTable(meshes, mats),
                DiningChair = BuildDiningChair(meshes, mats),
                Sofa = BuildSofa(meshes, mats),
                CoffeeTable = BuildSimpleFurniture(PropsDir + "/PF_PROP_CoffeeTable.prefab", new Vector3(0.95f, 0.44f, 0.55f), mats.WoodDark),
                DeskGustavo = BuildDesk(mats),
                BedSingle = BuildBed(PropsDir + "/PF_PROP_Bed_Single.prefab", meshes, mats, 1.04f),
                BedDouble = BuildBed(PropsDir + "/PF_PROP_Bed_Double.prefab", meshes, mats, 1.48f),
                Refrigerator = BuildFridge(meshes, mats, audio),
                KitchenStove = BuildMeshFurniture(PropsDir + "/PF_PROP_Stove.prefab", meshes.StoveBody, mats.CeramicWhite, new Vector3(0.78f, 0.90f, 0.64f)),
                KitchenSink = BuildSinkPrefab(meshes, mats),
                KitchenCupboard = BuildSimpleFurniture(PropsDir + "/PF_PROP_Cupboard.prefab", new Vector3(1.10f, 0.72f, 0.36f), mats.WoodDark),
                Closet = BuildSimpleFurniture(PropsDir + "/PF_PROP_Closet.prefab", new Vector3(1.20f, 2.05f, 0.58f), mats.WoodDoor),
                Wardrobe = BuildSimpleFurniture(PropsDir + "/PF_PROP_Wardrobe.prefab", new Vector3(1.05f, 1.92f, 0.55f), mats.WoodDark),
                Nightstand = BuildSimpleFurniture(PropsDir + "/PF_PROP_Nightstand.prefab", new Vector3(0.48f, 0.56f, 0.42f), mats.WoodDark),
                BathToilet = BuildToilet(mats),
                BathSink = BuildBathSink(meshes, mats),
                CrtTv = BuildCrtTv(meshes, mats),
                Credenza = BuildSimpleFurniture(PropsDir + "/PF_PROP_Credenza.prefab", new Vector3(1.15f, 0.62f, 0.44f), mats.WoodDark),
                Rug = BuildRug(mats)
            };

            AssetDatabase.SaveAssets();
            return lib;
        }

        private static GameObject BuildArchPrefab(string path, Mesh m, Material mat, Vector3 size, bool addBaseboard)
        {
            var root = new GameObject(System.IO.Path.GetFileNameWithoutExtension(path));
            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, size.y * 0.5f, 0f);
            col.size = size;

            var vis = NewVisual(root);
            AddMeshChild("Mesh", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, m, mat);
            if (addBaseboard)
            {
                var bbF = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.DestroyImmediate(bbF.GetComponent<Collider>());
                bbF.name = "Baseboard_Front";
                bbF.transform.SetParent(vis.transform, false);
                bbF.transform.localPosition = new Vector3(0f, 0.05f, size.z * 0.5f + 0.008f);
                bbF.transform.localScale = new Vector3(size.x, 0.10f, 0.018f);
                bbF.GetComponent<Renderer>().sharedMaterial = mat;
            }
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, path);
        }

        private static GameObject BuildDoorWallPrefab(string path, Mesh m, Material mat, float totalW, float h, float thick, float openW, float openH)
        {
            var root = new GameObject(System.IO.Path.GetFileNameWithoutExtension(path));
            float sideW = (totalW - openW) * 0.5f;
            float sideOff = openW * 0.5f + sideW * 0.5f;
            AddBoxCol(root, new Vector3(-sideOff, h * 0.5f, 0f), new Vector3(sideW, h, thick));
            AddBoxCol(root, new Vector3(sideOff, h * 0.5f, 0f), new Vector3(sideW, h, thick));
            AddBoxCol(root, new Vector3(0f, openH + (h - openH) * 0.5f, 0f), new Vector3(openW, h - openH, thick));

            var vis = NewVisual(root);
            AddMeshChild("Mesh", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, m, mat);
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, path);
        }

        private static GameObject BuildWinWallPrefab(string path, Mesh m, Material mat, float totalW, float h, float thick, float openW, float sill, float head)
        {
            var root = new GameObject(System.IO.Path.GetFileNameWithoutExtension(path));
            float sideW = (totalW - openW) * 0.5f;
            float sideOff = openW * 0.5f + sideW * 0.5f;
            AddBoxCol(root, new Vector3(-sideOff, h * 0.5f, 0f), new Vector3(sideW, h, thick));
            AddBoxCol(root, new Vector3(sideOff, h * 0.5f, 0f), new Vector3(sideW, h, thick));
            AddBoxCol(root, new Vector3(0f, sill * 0.5f, 0f), new Vector3(openW, sill, thick));
            AddBoxCol(root, new Vector3(0f, head + (h - head) * 0.5f, 0f), new Vector3(openW, h - head, thick));

            var vis = NewVisual(root);
            AddMeshChild("Mesh", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, m, mat);
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, path);
        }

        private static GameObject BuildSlabPrefab(string path, Mesh m, Material mat, Vector3 size)
        {
            var root = new GameObject(System.IO.Path.GetFileNameWithoutExtension(path));
            AddBoxCol(root, new Vector3(0f, -size.y * 0.5f, 0f), size);
            var vis = NewVisual(root);
            AddMeshChild("Mesh", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, m, mat);
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, path);
        }

        private static GameObject BuildCarportRoof(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_ENV_CarportRoof");
            AddBoxCol(root, new Vector3(0f, 2.55f, 0f), new Vector3(3.1f, 0.08f, 4.0f));
            var vis = NewVisual(root);
            AddMeshChild("Sheet_1", vis.transform, new Vector3(0f, 2.55f, -1.0f), Vector3.zero, Vector3.one, meshes.CorrugatedRoof3x2, mats.MetalRustCorrugated);
            AddMeshChild("Sheet_2", vis.transform, new Vector3(0f, 2.55f,  1.0f), Vector3.zero, Vector3.one, meshes.CorrugatedRoof3x2, mats.MetalRustCorrugated);
            AddMeshChild("Post_FrontL", vis.transform, new Vector3(-1.4f, 1.25f, -1.8f), Vector3.zero, new Vector3(0.08f, 2.50f, 0.08f), PrimitiveType.Cylinder, mats.MetalBrushed);
            AddMeshChild("Post_FrontR", vis.transform, new Vector3( 1.4f, 1.25f, -1.8f), Vector3.zero, new Vector3(0.08f, 2.50f, 0.08f), PrimitiveType.Cylinder, mats.MetalBrushed);
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, EnvDir + "/PF_ENV_CarportRoof.prefab");
        }

        private static GameObject BuildWindowBlindsSet(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_ENV_WindowBlindsSet");
            var vis = NewVisual(root);
            AddMeshChild("Frame", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.WindowFrame, mats.WoodDark);
            AddMeshChild("Latch", vis.transform, new Vector3(0.008f, 0.56f, -0.035f), Vector3.zero, new Vector3(0.024f, 0.065f, 0.018f), PrimitiveType.Cube, mats.MetalBrushed);
            AddMeshChild("Glass", vis.transform, new Vector3(0f, 0.044f, 0.005f), Vector3.zero, Vector3.one, meshes.WindowGlassPane, mats.WindowGlass).GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            AddMeshChild("Blinds", vis.transform, new Vector3(0f, 0f, -0.072f), Vector3.zero, Vector3.one, meshes.WindowBlinds, mats.WindowBlinds);
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, EnvDir + "/PF_ENV_WindowBlindsSet.prefab");
        }

        private static GameObject BuildStaticPartPrefab(string path, Mesh m, Material mat)
        {
            var root = new GameObject(System.IO.Path.GetFileNameWithoutExtension(path));
            var vis = NewVisual(root);
            AddMeshChild("Mesh", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, m, mat);
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, path);
        }

        private static GameObject BuildDoorLeafPrefab(
            string path, Mesh leafMesh, Mesh leverMesh,
            Material woodMat, Material metalMat, Material outlineMat, AudioFactory.AudioLibrary audio,
            float w, float h, float t)
        {
            var root = new GameObject(System.IO.Path.GetFileNameWithoutExtension(path));
            AddBoxCol(root, new Vector3(w * 0.5f, h * 0.5f, 0f), new Vector3(w, h, t));

            var src = root.AddComponent<AudioSource>();
            src.playOnAwake = false; src.spatialBlend = 1f; src.maxDistance = 12f;
            var ch = BuildReflect.AddComp(root, "MUUKIA.AudioChannel");
            BuildReflect.SetEnum(ch, "channel", 1);

            var door = BuildReflect.AddComp(root, "MUUKIA.InteractiveDoor");
            BuildReflect.SetObj(door, "audioSource", src);
            BuildReflect.SetObj(door, "openClip", audio.DoorOpen);
            BuildReflect.SetObj(door, "closeClip", audio.DoorClose);

            var outline = BuildReflect.AddComp(root, "InteractableOutline");
            BuildReflect.SetObj(outline, "outlineMaterial", outlineMat);

            var vis = NewVisual(root);
            AddMeshChild("Leaf", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, leafMesh, woodMat);
            AddMeshChild("LeverFront", vis.transform, new Vector3(w - 0.07f, 1.00f, t * 0.5f), Vector3.zero, Vector3.one, leverMesh, metalMat);
            AddMeshChild("LeverBack", vis.transform, new Vector3(w - 0.07f, 1.00f, -t * 0.5f), new Vector3(0f, 180f, 0f), Vector3.one, leverMesh, metalMat);
            return BuildReflect.SavePrefab(root, path);
        }

        private static GameObject BuildCeilingBulb(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_PROP_CeilingBulb");
            var vis = NewVisual(root);
            AddMeshChild("Socket", vis.transform, new Vector3(0f, -0.02f, 0f), Vector3.zero, new Vector3(0.09f, 0.04f, 0.09f), PrimitiveType.Cylinder, mats.CeramicWhite);
            AddMeshChild("Cord", vis.transform, new Vector3(0f, -0.10f, 0f), Vector3.zero, new Vector3(0.012f, 0.10f, 0.012f), PrimitiveType.Cylinder, mats.CarRubber);
            AddMeshChild("Bulb", vis.transform, new Vector3(0f, -0.22f, 0f), Vector3.zero, new Vector3(0.065f, 0.085f, 0.065f), PrimitiveType.Sphere, mats.EmissiveBulb);
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_PROP_CeilingBulb.prefab");
        }

        private static GameObject BuildWallClock(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats, AudioFactory.AudioLibrary audio)
        {
            var root = new GameObject("PF_PROP_WallClock");
            var src = root.AddComponent<AudioSource>();
            src.clip = audio.ClockTickLoop; src.loop = true; src.playOnAwake = true; src.spatialBlend = 1f; src.volume = 0.22f; src.maxDistance = 8.5f;
            var ch = BuildReflect.AddComp(root, "MUUKIA.AudioChannel");
            BuildReflect.SetEnum(ch, "channel", 2); // Ambience

            var vis = NewVisual(root);
            AddMeshChild("ClockBody", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.WallClockCase, mats.WoodDark);
            AddMeshChild("Face", vis.transform, new Vector3(0f, 0f, -0.015f), new Vector3(90f, 0f, 0f), new Vector3(0.24f, 0.004f, 0.24f), PrimitiveType.Cylinder, mats.PaperPrinted);
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_PROP_WallClock.prefab");
        }

        private static GameObject BuildDiningTable(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_PROP_DiningTable");
            AddBoxCol(root, new Vector3(0f, 0.3775f, 0f), new Vector3(1.60f, 0.755f, 0.90f));
            var vis = NewVisual(root);
            AddMeshChild("TableTop", vis.transform, new Vector3(0f, 0.71f, 0f), Vector3.zero, Vector3.one, meshes.TableTop, mats.WoodDark);
            float[] lx = { -0.70f, 0.70f };
            float[] lz = { -0.36f, 0.36f };
            int idx = 0;
            foreach (float x in lx)
            foreach (float z in lz)
                AddMeshChild("Leg_" + (++idx), vis.transform, new Vector3(x, 0f, z), Vector3.zero, Vector3.one, meshes.TableLeg, mats.WoodDark);
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_PROP_DiningTable.prefab");
        }

        private static GameObject BuildDiningChair(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_PROP_DiningChair");
            AddBoxCol(root, new Vector3(0f, 0.44f, 0f), new Vector3(0.46f, 0.88f, 0.46f));
            var vis = NewVisual(root);
            AddMeshChild("Frame", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.ChairFrame, mats.WoodDark);
            AddMeshChild("Seat", vis.transform, new Vector3(0f, 0.40f, 0f), Vector3.zero, Vector3.one, meshes.ChairSeat, mats.FabricSofa);
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_PROP_DiningChair.prefab");
        }

        private static GameObject BuildSofa(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_PROP_Sofa");
            AddBoxCol(root, new Vector3(0f, 0.40f, 0f), new Vector3(1.94f, 0.80f, 0.90f));
            var vis = NewVisual(root);
            AddMeshChild("Base", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.SofaBase, mats.FabricSofa);
            for (int i = -1; i <= 1; i++)
                AddMeshChild("Cushion_" + (i + 2), vis.transform, new Vector3(i * 0.59f, 0.30f, 0.04f), Vector3.zero, Vector3.one, meshes.SofaCushion, mats.FabricSofa);
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_PROP_Sofa.prefab");
        }

        private static GameObject BuildDesk(MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_PROP_Desk_Gustavo");
            AddBoxCol(root, new Vector3(0f, 0.37f, 0f), new Vector3(1.25f, 0.74f, 0.62f));
            var vis = NewVisual(root);
            AddMeshChild("Top", vis.transform, new Vector3(0f, 0.72f, 0f), Vector3.zero, new Vector3(1.25f, 0.04f, 0.62f), PrimitiveType.Cube, mats.WoodDark);
            AddMeshChild("DrawerPedestal", vis.transform, new Vector3(0.40f, 0.35f, 0f), Vector3.zero, new Vector3(0.40f, 0.70f, 0.56f), PrimitiveType.Cube, mats.WoodDoor);
            AddMeshChild("LegL", vis.transform, new Vector3(-0.58f, 0.35f, -0.26f), Vector3.zero, new Vector3(0.04f, 0.70f, 0.04f), PrimitiveType.Cube, mats.WoodDark);
            AddMeshChild("LegL2", vis.transform, new Vector3(-0.58f, 0.35f, 0.26f), Vector3.zero, new Vector3(0.04f, 0.70f, 0.04f), PrimitiveType.Cube, mats.WoodDark);
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_PROP_Desk_Gustavo.prefab");
        }

        private static GameObject BuildBed(string path, MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats, float widthScale)
        {
            var root = new GameObject(System.IO.Path.GetFileNameWithoutExtension(path));
            AddBoxCol(root, new Vector3(0f, 0.25f, 0f), new Vector3(widthScale, 0.50f, 2.04f));
            var vis = NewVisual(root);
            float s = widthScale / 1.04f;
            AddMeshChild("Frame", vis.transform, Vector3.zero, Vector3.zero, new Vector3(s, 1f, 1f), meshes.BedFrame, mats.WoodDark);
            AddMeshChild("Mattress", vis.transform, new Vector3(0f, 0.28f, 0f), Vector3.zero, new Vector3(s, 1f, 1f), meshes.BedMattress, mats.FabricSheet);
            AddMeshChild("Pillow", vis.transform, new Vector3(0f, 0.50f, -0.72f), Vector3.zero, Vector3.one, meshes.PillowSoft, mats.FabricSheet);
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, path);
        }

        private static GameObject BuildFridge(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats, AudioFactory.AudioLibrary audio)
        {
            var root = new GameObject("PF_PROP_Refrigerator");
            AddBoxCol(root, new Vector3(0f, 0.86f, 0f), new Vector3(0.76f, 1.72f, 0.74f));
            var src = root.AddComponent<AudioSource>();
            src.clip = audio.FridgeHumLoop; src.loop = true; src.playOnAwake = true; src.spatialBlend = 1f; src.volume = 0.26f; src.maxDistance = 7.5f;
            var ch = BuildReflect.AddComp(root, "MUUKIA.AudioChannel");
            BuildReflect.SetEnum(ch, "channel", 2);

            var vis = NewVisual(root);
            AddMeshChild("Body", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.FridgeBody, mats.CeramicWhite);
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_PROP_Refrigerator.prefab");
        }

        private static GameObject BuildSinkPrefab(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_PROP_KitchenSink");
            AddBoxCol(root, new Vector3(0f, 0.44f, 0f), new Vector3(0.92f, 0.88f, 0.62f));
            var vis = NewVisual(root);
            AddMeshChild("Basin", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.SinkBasin, mats.CeramicWhite);
            AddMeshChild("Faucet", vis.transform, new Vector3(0f, 0.88f, -0.22f), Vector3.zero, Vector3.one, meshes.SinkFaucet, mats.MetalBrushed);
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_PROP_KitchenSink.prefab");
        }

        private static GameObject BuildBathSink(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_PROP_BathSink");
            AddBoxCol(root, new Vector3(0f, 0.42f, 0f), new Vector3(0.54f, 0.84f, 0.45f));
            var vis = NewVisual(root);
            AddMeshChild("Bowl", vis.transform, new Vector3(0f, 0.72f, 0f), Vector3.zero, new Vector3(0.55f, 0.18f, 0.72f), meshes.SinkBasin, mats.CeramicWhite);
            AddMeshChild("Pedestal", vis.transform, new Vector3(0f, 0.36f, 0f), Vector3.zero, new Vector3(0.16f, 0.72f, 0.16f), PrimitiveType.Cylinder, mats.CeramicWhite);
            AddMeshChild("Faucet", vis.transform, new Vector3(0f, 0.82f, -0.14f), Vector3.zero, Vector3.one, meshes.SinkFaucet, mats.MetalBrushed);
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_PROP_BathSink.prefab");
        }

        private static GameObject BuildToilet(MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_PROP_BathToilet");
            AddBoxCol(root, new Vector3(0f, 0.38f, 0f), new Vector3(0.42f, 0.76f, 0.68f));
            var vis = NewVisual(root);
            AddMeshChild("Base", vis.transform, new Vector3(0f, 0.20f, 0.06f), Vector3.zero, new Vector3(0.36f, 0.40f, 0.48f), PrimitiveType.Cylinder, mats.CeramicWhite);
            AddMeshChild("Tank", vis.transform, new Vector3(0f, 0.56f, -0.22f), Vector3.zero, new Vector3(0.40f, 0.42f, 0.20f), PrimitiveType.Cube, mats.CeramicWhite);
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_PROP_BathToilet.prefab");
        }

        private static GameObject BuildCrtTv(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_PROP_CRT_TV");
            AddBoxCol(root, new Vector3(0f, 0.24f, 0f), new Vector3(0.58f, 0.48f, 0.44f));
            var vis = NewVisual(root);
            AddMeshChild("Case", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.CrtCase, mats.CarRubber);
            AddMeshChild("Screen", vis.transform, new Vector3(0f, 0.24f, 0.18f), Vector3.zero, Vector3.one, meshes.CrtScreen, mats.CRTGlass);
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_PROP_CRT_TV.prefab");
        }

        private static GameObject BuildRug(MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_PROP_Rug");
            var vis = NewVisual(root);
            var g = AddMeshChild("Mat", vis.transform, new Vector3(0f, 0.008f, 0f), Vector3.zero, new Vector3(1.80f, 0.015f, 1.25f), PrimitiveType.Cube, mats.FabricSofa);
            Object.DestroyImmediate(g.GetComponent<Collider>());
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_PROP_Rug.prefab");
        }

        private static GameObject BuildMeshFurniture(string path, Mesh m, Material mat, Vector3 colSize)
        {
            var root = new GameObject(System.IO.Path.GetFileNameWithoutExtension(path));
            AddBoxCol(root, new Vector3(0f, colSize.y * 0.5f, 0f), colSize);
            var vis = NewVisual(root);
            AddMeshChild("Mesh", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, m, mat);
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, path);
        }

        private static GameObject BuildSimpleFurniture(string path, Vector3 size, Material mat)
        {
            var root = new GameObject(System.IO.Path.GetFileNameWithoutExtension(path));
            AddBoxCol(root, new Vector3(0f, size.y * 0.5f, 0f), size);
            var vis = NewVisual(root);
            var c = AddMeshChild("Mesh", vis.transform, new Vector3(0f, size.y * 0.5f, 0f), Vector3.zero, size, PrimitiveType.Cube, mat);
            Object.DestroyImmediate(c.GetComponent<Collider>());
            MarkStatic(root);
            return BuildReflect.SavePrefab(root, path);
        }

        private static GameObject NewVisual(GameObject root)
        {
            var v = new GameObject("Visual");
            v.transform.SetParent(root.transform, false);
            return v;
        }

        private static void AddBoxCol(GameObject root, Vector3 center, Vector3 size)
        {
            var col = root.AddComponent<BoxCollider>();
            col.center = center;
            col.size = size;
        }

        private static GameObject AddMeshChild(string name, Transform parent, Vector3 pos, Vector3 rot, Vector3 scale, Mesh m, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = rot;
            go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = m;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        private static GameObject AddMeshChild(string name, Transform parent, Vector3 pos, Vector3 rot, Vector3 scale, PrimitiveType prim, Material mat)
        {
            var go = GameObject.CreatePrimitive(prim);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = rot;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static void MarkStatic(GameObject go)
        {
            StaticEditorFlags flags = StaticEditorFlags.ContributeGI | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic;
            GameObjectUtility.SetStaticEditorFlags(go, flags);
            foreach (Transform t in go.transform) GameObjectUtility.SetStaticEditorFlags(t.gameObject, flags);
        }
    }
}
#endif
