#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Generador procedural de mallas reales en 1u=1m con UV0, UV1 (Lightmap), Vertex Colors RGBA (suciedad/desgaste/variación),
    /// tangentes y LOD1 donde aplica. Incluye videocámara hero (8k-14k tris), sedán, mesquite, saguaro y kit arquitectónico.
    /// </summary>
    public static class MeshFactory
    {
        public const string MeshArchDir = "Assets/_Project/Art/Meshes/Architecture";
        public const string MeshPropsDir = "Assets/_Project/Art/Meshes/Props";
        public const string MeshVehDir = "Assets/_Project/Art/Meshes/Vehicles";
        public const string MeshVfxDir = "Assets/_Project/Art/Meshes/VFX";

        public sealed class MeshLibrary
        {
            public Mesh Wall1m, Wall2m, Wall4m, WallExt2m, WallExt4m;
            public Mesh WallDoorFrameInt, WallDoorFrameExt, WallWindowFrameInt, WallWindowFrameExt;
            public Mesh Floor2x2, Floor1x1, Ceiling2x2, Baseboard2m, PatioWall3m, CorrugatedRoof3x2;
            public Mesh DoorFrameInt, DoorLeafInt, DoorLeafExt, DoorLever;
            public Mesh WindowFrame, WindowGlassPane, WindowBlinds;

            public Mesh SofaBase, SofaCushion, TableTop, TableLeg, ChairSeat, ChairFrame;
            public Mesh BedFrame, BedMattress, PillowSoft, FridgeBody, StoveBody, SinkBasin, SinkFaucet;
            public Mesh WallClockCase, CrtCase, CrtScreen, SuitcaseLower, SuitcaseLid;
            public Mesh MedBottleBody, MedBottleCap, BlisterSheet, WaterGlass, PaperCurled;
            public Mesh NotebookClosed, ChargerCoil, ShirtFolded, BackpackReporter;
            public Mesh HeroCamcorderLod0, HeroCamcorderLod1;

            public Mesh SedanBodyLod0, SedanBodyLod1, SedanWheel;
            public Mesh MesquiteTrunk, MesquiteCanopy, SaguaroRibbed;
            public Mesh SunShaftCone;
            public Mesh SonoraHorizonRidge;
        }

        // Ver MeshBuilderUtil para la construcción de geometría procedural.

        public static MeshLibrary BuildAllMeshes(bool forceRegenerate = false)
        {
            BuildReflect.EnsureDir(MeshArchDir);
            BuildReflect.EnsureDir(MeshPropsDir);
            BuildReflect.EnsureDir(MeshVehDir);
            BuildReflect.EnsureDir(MeshVfxDir);

            var lib = new MeshLibrary
            {
                Wall1m = Save(MeshArchDir + "/MESH_Wall_1m.asset", forceRegenerate, () => BoxMesh(1.0f, 2.70f, 0.15f, 0.008f, 0.5f, 0.65f)),
                Wall2m = Save(MeshArchDir + "/MESH_Wall_2m.asset", forceRegenerate, () => BoxMesh(2.0f, 2.70f, 0.15f, 0.008f, 0.5f, 0.65f)),
                Wall4m = Save(MeshArchDir + "/MESH_Wall_4m.asset", forceRegenerate, () => BoxMesh(4.0f, 2.70f, 0.15f, 0.008f, 0.5f, 0.65f)),
                WallExt2m = Save(MeshArchDir + "/MESH_Wall_Ext2m.asset", forceRegenerate, () => BoxMesh(2.0f, 2.70f, 0.25f, 0.01f, 0.5f, 0.85f)),
                WallExt4m = Save(MeshArchDir + "/MESH_Wall_Ext4m.asset", forceRegenerate, () => BoxMesh(4.0f, 2.70f, 0.25f, 0.01f, 0.5f, 0.85f)),
                WallDoorFrameInt = Save(MeshArchDir + "/MESH_Wall_DoorInt.asset", forceRegenerate, () => BuildDoorWall(1.40f, 2.70f, 0.15f, 0.90f, 2.05f)),
                WallDoorFrameExt = Save(MeshArchDir + "/MESH_Wall_DoorExt.asset", forceRegenerate, () => BuildDoorWall(1.60f, 2.70f, 0.25f, 1.00f, 2.10f)),
                WallWindowFrameInt = Save(MeshArchDir + "/MESH_Wall_WinInt.asset", forceRegenerate, () => BuildWindowWall(2.20f, 2.70f, 0.15f, 1.40f, 0.95f, 2.15f)),
                WallWindowFrameExt = Save(MeshArchDir + "/MESH_Wall_WinExt.asset", forceRegenerate, () => BuildWindowWall(2.20f, 2.70f, 0.25f, 1.40f, 0.95f, 2.15f)),
                Floor2x2 = Save(MeshArchDir + "/MESH_Floor_2x2.asset", forceRegenerate, () => SlabMesh(2.0f, 0.05f, 2.0f, 0.5f)),
                Floor1x1 = Save(MeshArchDir + "/MESH_Floor_1x1.asset", forceRegenerate, () => SlabMesh(1.0f, 0.05f, 1.0f, 0.5f)),
                Ceiling2x2 = Save(MeshArchDir + "/MESH_Ceiling_2x2.asset", forceRegenerate, () => SlabMesh(2.0f, 0.08f, 2.0f, 0.5f)),
                Baseboard2m = Save(MeshArchDir + "/MESH_Baseboard_2m.asset", forceRegenerate, () => BoxMesh(2.0f, 0.10f, 0.025f, 0.004f, 0.8f, 0.4f)),
                PatioWall3m = Save(MeshArchDir + "/MESH_PatioWall_3m.asset", forceRegenerate, () => BoxMesh(3.0f, 2.00f, 0.25f, 0.012f, 0.45f, 0.90f)),
                CorrugatedRoof3x2 = Save(MeshArchDir + "/MESH_Corrugated_3x2.asset", forceRegenerate, () => BuildCorrugated(3.0f, 0.04f, 2.0f, 16)),

                DoorFrameInt = Save(MeshArchDir + "/MESH_DoorFrame.asset", forceRegenerate, () => BuildDoorTrim(0.90f, 2.05f, 0.17f)),
                DoorLeafInt = Save(MeshArchDir + "/MESH_DoorLeaf_Int.asset", forceRegenerate, () => BuildDoorLeaf(0.88f, 2.03f, 0.045f)),
                DoorLeafExt = Save(MeshArchDir + "/MESH_DoorLeaf_Ext.asset", forceRegenerate, () => BuildDoorLeaf(0.98f, 2.08f, 0.055f)),
                DoorLever = Save(MeshArchDir + "/MESH_DoorLever.asset", forceRegenerate, BuildDoorLever),
                WindowFrame = Save(MeshArchDir + "/MESH_WindowFrame.asset", true, () => BuildWindowMullions(1.40f, 1.20f, 0.26f)),
                WindowGlassPane = Save(MeshArchDir + "/MESH_WindowGlass.asset", true, () => BoxMesh(1.30f, 1.11f, 0.010f, 0.001f, 0.5f, 0f)),
                WindowBlinds = Save(MeshArchDir + "/MESH_WindowBlinds.asset", true, () => BuildBlinds(1.27f, 1.10f, 21)),

                SofaBase = Save(MeshPropsDir + "/MESH_Sofa_Base.asset", true, BuildSofaBase),
                SofaCushion = Save(MeshPropsDir + "/MESH_Sofa_Cushion.asset", forceRegenerate, () => BoxMesh(0.58f, 0.14f, 0.62f, 0.025f, 1f, 0.15f, 3)),
                TableTop = Save(MeshPropsDir + "/MESH_Table_Top.asset", forceRegenerate, () => BoxMesh(1.60f, 0.045f, 0.90f, 0.012f, 0.8f, 0.1f, 3)),
                TableLeg = Save(MeshPropsDir + "/MESH_Table_Leg.asset", forceRegenerate, () => TaperedLathe(0.024f, 0.036f, 0.71f, 12, 0.35f)),
                ChairSeat = Save(MeshPropsDir + "/MESH_Chair_Seat.asset", forceRegenerate, () => BoxMesh(0.44f, 0.05f, 0.44f, 0.015f, 1f, 0.1f, 3)),
                ChairFrame = Save(MeshPropsDir + "/MESH_Chair_Frame.asset", true, BuildChairFrame),
                BedFrame = Save(MeshPropsDir + "/MESH_Bed_Frame.asset", true, BuildBedFrame),
                BedMattress = Save(MeshPropsDir + "/MESH_Bed_Mattress.asset", forceRegenerate, () => BoxMesh(0.96f, 0.22f, 1.94f, 0.04f, 0.6f, 0.25f, 3)),
                PillowSoft = Save(MeshPropsDir + "/MESH_Pillow.asset", forceRegenerate, () => SphereMesh(new Vector3(0.32f, 0.08f, 0.21f), 10, 14)),
                FridgeBody = Save(MeshPropsDir + "/MESH_Fridge.asset", forceRegenerate, BuildFridge),
                StoveBody = Save(MeshPropsDir + "/MESH_Stove.asset", forceRegenerate, BuildStove),
                SinkBasin = Save(MeshPropsDir + "/MESH_SinkBasin.asset", forceRegenerate, BuildSink),
                SinkFaucet = Save(MeshPropsDir + "/MESH_SinkFaucet.asset", forceRegenerate, BuildFaucet),
                WallClockCase = Save(MeshPropsDir + "/MESH_WallClock.asset", forceRegenerate, BuildWallClock),
                CrtCase = Save(MeshPropsDir + "/MESH_TV_CRT_Case.asset", forceRegenerate, BuildCrtCase),
                CrtScreen = Save(MeshPropsDir + "/MESH_TV_CRT_Screen.asset", forceRegenerate, () => BoxMesh(0.46f, 0.34f, 0.04f, 0.015f, 1f, 0f, 3)),
                SuitcaseLower = Save(MeshPropsDir + "/MESH_Suitcase_Lower.asset", forceRegenerate, () => BuildTray(0.58f, 0.14f, 0.40f, 0.025f)),
                SuitcaseLid = Save(MeshPropsDir + "/MESH_Suitcase_Lid.asset", forceRegenerate, () => BuildTray(0.58f, 0.07f, 0.40f, 0.025f)),

                MedBottleBody = Save(MeshPropsDir + "/MESH_MedBottle.asset", forceRegenerate, () => TaperedLathe(0.024f, 0.024f, 0.078f, 16, 0f)),
                MedBottleCap = Save(MeshPropsDir + "/MESH_MedCap.asset", forceRegenerate, () => TaperedLathe(0.026f, 0.026f, 0.018f, 16, 0f)),
                BlisterSheet = Save(MeshPropsDir + "/MESH_Blister.asset", forceRegenerate, () => BoxMesh(0.085f, 0.009f, 0.052f, 0.002f, 1f, 0f)),
                WaterGlass = Save(MeshPropsDir + "/MESH_WaterGlass.asset", forceRegenerate, BuildWaterGlass),
                PaperCurled = Save(MeshPropsDir + "/MESH_PaperCurled.asset", forceRegenerate, () => BoxMesh(0.21f, 0.004f, 0.28f, 0.001f, 1f, 0f)),
                NotebookClosed = Save(MeshPropsDir + "/MESH_Notebook.asset", forceRegenerate, () => BoxMesh(0.16f, 0.024f, 0.22f, 0.005f, 1f, 0f, 3)),
                ChargerCoil = Save(MeshPropsDir + "/MESH_ChargerCoil.asset", forceRegenerate, BuildChargerCoil),
                ShirtFolded = Save(MeshPropsDir + "/MESH_ShirtFolded.asset", forceRegenerate, () => BoxMesh(0.32f, 0.06f, 0.26f, 0.016f, 1f, 0f, 3)),
                BackpackReporter = Save(MeshPropsDir + "/MESH_BackpackReporter.asset", forceRegenerate, BuildBackpack),
                HeroCamcorderLod0 = Save(MeshPropsDir + "/MESH_Hero_Camcorder_LOD0.asset", forceRegenerate, () => BuildCamcorder(highDetail: true)),
                HeroCamcorderLod1 = Save(MeshPropsDir + "/MESH_Hero_Camcorder_LOD1.asset", forceRegenerate, () => BuildCamcorder(highDetail: false)),

                SedanBodyLod0 = Save(MeshVehDir + "/MESH_Sedan_LOD0.asset", forceRegenerate, () => BuildSedanBody(4)),
                SedanBodyLod1 = Save(MeshVehDir + "/MESH_Sedan_LOD1.asset", forceRegenerate, () => BuildSedanBody(2)),
                SedanWheel = Save(MeshVehDir + "/MESH_Sedan_Wheel.asset", forceRegenerate, BuildWheel),
                MesquiteTrunk = Save(MeshPropsDir + "/MESH_Mesquite_Trunk.asset", forceRegenerate, BuildMesquiteTrunk),
                MesquiteCanopy = Save(MeshPropsDir + "/MESH_Mesquite_Canopy.asset", forceRegenerate, BuildMesquiteCanopy),
                SaguaroRibbed = Save(MeshPropsDir + "/MESH_Saguaro.asset", forceRegenerate, BuildSaguaro),
                SunShaftCone = Save(MeshVfxDir + "/MESH_SunShaftCone.asset", forceRegenerate, BuildSunShaft),
                SonoraHorizonRidge = Save(MeshArchDir + "/MESH_Sonora_HorizonRidge.asset", true, BuildSonoraHorizonRidge)
            };

            AssetDatabase.SaveAssets();
            return lib;
        }

        private static Mesh Save(string path, bool regen, Func<Mesh> builder)
        {
            if (!regen)
            {
                Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if (existing != null) return existing;
            }
            Mesh built = builder();
            Mesh existingAsset = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existingAsset != null)
            {
                EditorUtility.CopySerialized(built, existingAsset);
                UnityEngine.Object.DestroyImmediate(built);
                EditorUtility.SetDirty(existingAsset);
                return existingAsset;
            }
            AssetDatabase.CreateAsset(built, path);
            return built;
        }

        private static Mesh BoxMesh(float w, float h, float d, float bevel, float uv, float dirt, int sub = 2)
        {
            var b = new MeshBuilderUtil();
            b.AddBevelBox(new Vector3(0f, h * 0.5f, 0f), new Vector3(w, h, d), bevel, uv, dirt, sub);
            return b.ToMesh();
        }

        private static Mesh SlabMesh(float w, float h, float d, float uv)
        {
            var b = new MeshBuilderUtil();
            b.AddBevelBox(new Vector3(0f, -h * 0.5f, 0f), new Vector3(w, h, d), 0.004f, uv, 0f, 2);
            return b.ToMesh();
        }

        private static Mesh SphereMesh(Vector3 radii, int st, int sl)
        {
            var b = new MeshBuilderUtil();
            b.AddSphere(new Vector3(0f, radii.y, 0f), radii, st, sl, 0f);
            return b.ToMesh();
        }

        private static Mesh TaperedLathe(float rb, float rt, float h, int seg, float dirt)
        {
            var b = new MeshBuilderUtil();
            b.AddLathe(new[] { new Vector2(0f, 0f), new Vector2(rb, 0.002f), new Vector2(rt, h - 0.002f), new Vector2(0f, h) }, Vector3.zero, Quaternion.identity, seg, dirt);
            return b.ToMesh();
        }

        private static Mesh BuildDoorWall(float totalW, float h, float thick, float openW, float openH)
        {
            var b = new MeshBuilderUtil();
            float sideW = (totalW - openW) * 0.5f;
            float sideOff = openW * 0.5f + sideW * 0.5f;
            b.AddBevelBox(new Vector3(-sideOff, h * 0.5f, 0f), new Vector3(sideW, h, thick), 0.008f, 0.5f, 0.7f);
            b.AddBevelBox(new Vector3(sideOff, h * 0.5f, 0f), new Vector3(sideW, h, thick), 0.008f, 0.5f, 0.7f);
            float lintelH = h - openH;
            b.AddBevelBox(new Vector3(0f, openH + lintelH * 0.5f, 0f), new Vector3(openW, lintelH, thick), 0.008f, 0.5f, 0f);
            return b.ToMesh();
        }

        private static Mesh BuildWindowWall(float totalW, float h, float thick, float openW, float sillH, float headH)
        {
            var b = new MeshBuilderUtil();
            float sideW = (totalW - openW) * 0.5f;
            float sideOff = openW * 0.5f + sideW * 0.5f;
            b.AddBevelBox(new Vector3(-sideOff, h * 0.5f, 0f), new Vector3(sideW, h, thick), 0.008f, 0.5f, 0.7f);
            b.AddBevelBox(new Vector3(sideOff, h * 0.5f, 0f), new Vector3(sideW, h, thick), 0.008f, 0.5f, 0.7f);
            b.AddBevelBox(new Vector3(0f, sillH * 0.5f, 0f), new Vector3(openW, sillH, thick), 0.008f, 0.5f, 0.7f);
            float topH = h - headH;
            b.AddBevelBox(new Vector3(0f, headH + topH * 0.5f, 0f), new Vector3(openW, topH, thick), 0.008f, 0.5f, 0f);
            return b.ToMesh();
        }

        private static Mesh BuildDoorTrim(float openW, float openH, float depth)
        {
            var b = new MeshBuilderUtil();
            b.AddBevelBox(new Vector3(-openW * 0.5f - 0.02f, openH * 0.5f, 0f), new Vector3(0.04f, openH, depth), 0.005f, 1f, 0.5f);
            b.AddBevelBox(new Vector3(openW * 0.5f + 0.02f, openH * 0.5f, 0f), new Vector3(0.04f, openH, depth), 0.005f, 1f, 0.5f);
            b.AddBevelBox(new Vector3(0f, openH + 0.02f, 0f), new Vector3(openW + 0.08f, 0.04f, depth), 0.005f, 1f, 0f);
            return b.ToMesh();
        }

        private static Mesh BuildDoorLeaf(float w, float h, float thick)
        {
            var b = new MeshBuilderUtil();
            // Pivote en la bisagra X = 0 (hoja hacia +X)
            b.AddBevelBox(new Vector3(w * 0.5f, h * 0.5f, 0f), new Vector3(w, h, thick), 0.006f, 0.8f, 0.45f, 3);
            b.AddBevelBox(new Vector3(w * 0.5f, 0.48f, 0f), new Vector3(w * 0.68f, 0.65f, thick + 0.012f), 0.005f, 1f, 0.45f);
            b.AddBevelBox(new Vector3(w * 0.5f, 1.42f, 0f), new Vector3(w * 0.68f, 0.78f, thick + 0.012f), 0.005f, 1f, 0f);
            return b.ToMesh();
        }

        private static Mesh BuildDoorLever()
        {
            var b = new MeshBuilderUtil();
            b.AddLathe(new[] { new Vector2(0f, -0.005f), new Vector2(0.028f, 0f), new Vector2(0.028f, 0.008f), new Vector2(0.010f, 0.010f), new Vector2(0.010f, 0.042f), new Vector2(0f, 0.044f) }, Vector3.zero, Quaternion.Euler(90f, 0f, 0f), 12, 0f);
            b.AddBevelBox(new Vector3(-0.048f, 0f, 0.042f), new Vector3(0.11f, 0.016f, 0.018f), 0.005f, 1f, 0f);
            return b.ToMesh();
        }

        private static Mesh BuildWindowMullions(float w, float h, float d)
        {
            var b = new MeshBuilderUtil();
            const float zWallCenter = -0.02f;
            // Marco perimetral profundo cubriendo el espesor del muro (0.25m)
            b.AddBevelBox(new Vector3(0f, 0.022f, zWallCenter), new Vector3(w, 0.044f, d), 0.005f, 1f, 0f);
            b.AddBevelBox(new Vector3(0f, h - 0.025f, zWallCenter), new Vector3(w, 0.05f, d), 0.005f, 1f, 0f);
            b.AddBevelBox(new Vector3(-w * 0.5f + 0.025f, h * 0.5f, zWallCenter), new Vector3(0.05f, h, d), 0.005f, 1f, 0f);
            b.AddBevelBox(new Vector3(w * 0.5f - 0.025f, h * 0.5f, zWallCenter), new Vector3(0.05f, h, d), 0.005f, 1f, 0f);

            // Repisa / antepecho saliente interior y gotero exterior
            b.AddBevelBox(new Vector3(0f, 0.020f, -0.025f), new Vector3(w + 0.08f, 0.040f, 0.31f), 0.006f, 1f, 0f);

            // Chambrana / moldura interior en la cara del muro (local z = -0.148)
            b.AddBevelBox(new Vector3(-w * 0.5f - 0.005f, h * 0.515f, -0.148f), new Vector3(0.065f, h, 0.020f), 0.004f, 1f, 0f);
            b.AddBevelBox(new Vector3(w * 0.5f + 0.005f, h * 0.515f, -0.148f), new Vector3(0.065f, h, 0.020f), 0.004f, 1f, 0f);
            b.AddBevelBox(new Vector3(0f, h + 0.005f, -0.148f), new Vector3(w + 0.08f, 0.065f, 0.022f), 0.004f, 1f, 0f);

            // Dos hojas escalonadas (izquierda atrás, derecha adelante) con montante central y travesaño superior
            AddWindowSash(b, xCenter: -0.318f, zOffset: 0.018f, sashW: 0.665f);
            AddWindowSash(b, xCenter: 0.318f, zOffset: -0.014f, sashW: 0.665f);
            return b.ToMesh();
        }

        private static void AddWindowSash(MeshBuilderUtil b, float xCenter, float zOffset, float sashW)
        {
            const float bottomY = 0.044f;
            const float topY = 1.150f;
            float midY = (bottomY + topY) * 0.5f;
            float sashH = topY - bottomY;
            float halfW = sashW * 0.5f;

            b.AddBevelBox(new Vector3(xCenter - halfW + 0.016f, midY, zOffset), new Vector3(0.032f, sashH, 0.034f), 0.004f, 1f, 0f);
            b.AddBevelBox(new Vector3(xCenter + halfW - 0.016f, midY, zOffset), new Vector3(0.032f, sashH, 0.034f), 0.004f, 1f, 0f);
            b.AddBevelBox(new Vector3(xCenter, bottomY + 0.016f, zOffset), new Vector3(sashW, 0.032f, 0.034f), 0.004f, 1f, 0f);
            b.AddBevelBox(new Vector3(xCenter, topY - 0.016f, zOffset), new Vector3(sashW, 0.032f, 0.034f), 0.004f, 1f, 0f);
            b.AddBevelBox(new Vector3(xCenter, 0.78f, zOffset), new Vector3(sashW - 0.04f, 0.020f, 0.024f), 0.003f, 1f, 0f);
        }

        private static Mesh BuildBlinds(float w, float h, int slats)
        {
            var b = new MeshBuilderUtil();
            // Cabezal superior alineado bajo el marco (Y = 1.132)
            b.AddBevelBox(new Vector3(0f, 1.132f, 0f), new Vector3(w + 0.01f, 0.030f, 0.036f), 0.003f, 1f, 0f, 2);

            // Lamas horizontales individuales inclinadas sobre su propio eje X (sin desfasar el conjunto)
            Quaternion slatTilt = Quaternion.Euler(14f, 0f, 0f);
            const float bottomSlatY = 0.105f;
            float topSlatY = Mathf.Min(1.090f, h - 0.01f);
            for (int i = 0; i < slats; i++)
            {
                float y = Mathf.Lerp(bottomSlatY, topSlatY, i / (float)Mathf.Max(1, slats - 1));
                b.AddBevelBox(new Vector3(0f, y, 0f), new Vector3(w, 0.0034f, 0.025f), slatTilt, 0.001f, 1f, 0f, 2);
            }

            // Barra inferior nivelada sobre la repisa
            b.AddBevelBox(new Vector3(0f, 0.068f, 0f), new Vector3(w, 0.014f, 0.028f), 0.002f, 1f, 0f, 2);

            // Cordones de escalerilla verticales y varilla de giro
            float[] cordX = { -0.38f, 0.38f };
            float[] cordZ = { -0.012f, 0.012f };
            foreach (float cx in cordX)
            foreach (float cz in cordZ)
                b.AddBevelBox(new Vector3(cx, 0.595f, cz), new Vector3(0.0035f, 1.055f, 0.0035f), 0.0005f, 1f, 0f, 2);

            b.AddBevelBox(new Vector3(-0.56f, 0.80f, -0.022f), new Vector3(0.0065f, 0.62f, 0.0065f), 0.001f, 1f, 0f, 2);
            return b.ToMesh();
        }

        private static Mesh BuildCorrugated(float sx, float sy, float sz, int ribs)
        {
            var b = new MeshBuilderUtil();
            int xs = ribs * 2;
            for (int i = 0; i < xs; i++)
            {
                float u0 = i / (float)xs;
                float u1 = (i + 1) / (float)xs;
                float x = Mathf.Lerp(-sx * 0.5f, sx * 0.5f, (u0 + u1) * 0.5f);
                float y = Mathf.Sin(u0 * ribs * Mathf.PI * 2f) * sy;
                b.AddBevelBox(new Vector3(x, y, 0f), new Vector3(sx / xs * 1.08f, 0.014f, sz), 0.002f, 1f, 0f);
            }
            return b.ToMesh();
        }

        private static Mesh BuildSofaBase()
        {
            var b = new MeshBuilderUtil();
            foreach (float lx in new[] { -0.84f, 0.84f })
            foreach (float lz in new[] { -0.34f, 0.34f })
                b.AddBevelBox(new Vector3(lx, 0.03f, lz), new Vector3(0.06f, 0.06f, 0.06f), 0.008f, 1f, 0.4f);
            b.AddBevelBox(new Vector3(0f, 0.18f, 0f), new Vector3(1.90f, 0.25f, 0.86f), 0.025f, 1f, 0.3f, 3);
            b.AddBevelBox(new Vector3(0f, 0.54f, -0.34f), new Vector3(1.90f, 0.48f, 0.20f), 0.03f, 1f, 0f, 3);
            b.AddBevelBox(new Vector3(-0.84f, 0.44f, 0f), new Vector3(0.22f, 0.34f, 0.86f), 0.03f, 1f, 0.25f, 3);
            b.AddBevelBox(new Vector3(0.84f, 0.44f, 0f), new Vector3(0.22f, 0.34f, 0.86f), 0.03f, 1f, 0.25f, 3);
            return b.ToMesh();
        }

        private static Mesh BuildChairFrame()
        {
            var b = new MeshBuilderUtil();
            float[] lx = { -0.19f, 0.19f };
            float[] lz = { -0.19f, 0.19f };
            foreach (float x in lx)
            foreach (float z in lz)
                b.AddBevelBox(new Vector3(x, 0.20f, z), new Vector3(0.038f, 0.40f, 0.038f), 0.006f, 1f, 0.35f);
            b.AddBevelBox(new Vector3(-0.19f, 0.64f, -0.19f), new Vector3(0.038f, 0.48f, 0.038f), 0.006f, 1f, 0f);
            b.AddBevelBox(new Vector3(0.19f, 0.64f, -0.19f), new Vector3(0.038f, 0.48f, 0.038f), 0.006f, 1f, 0f);
            b.AddBevelBox(new Vector3(0f, 0.80f, -0.19f), new Vector3(0.42f, 0.18f, 0.032f), 0.008f, 1f, 0f);
            return b.ToMesh();
        }

        private static Mesh BuildBedFrame()
        {
            var b = new MeshBuilderUtil();
            foreach (float lx in new[] { -0.47f, 0.47f })
            foreach (float lz in new[] { -0.95f, 0.95f })
                b.AddBevelBox(new Vector3(lx, 0.04f, lz), new Vector3(0.06f, 0.08f, 0.06f), 0.008f, 0.8f, 0.4f);
            b.AddBevelBox(new Vector3(0f, 0.18f, 0f), new Vector3(1.04f, 0.22f, 2.02f), 0.015f, 0.8f, 0.25f);
            b.AddBevelBox(new Vector3(0f, 0.49f, -0.98f), new Vector3(1.04f, 0.84f, 0.06f), 0.012f, 0.8f, 0f);
            return b.ToMesh();
        }

        private static Mesh BuildFridge()
        {
            var b = new MeshBuilderUtil();
            b.AddBevelBox(new Vector3(0f, 0.86f, 0f), new Vector3(0.76f, 1.72f, 0.74f), 0.032f, 0.8f, 0.4f, 3);
            b.AddBevelBox(new Vector3(-0.28f, 0.72f, 0.39f), new Vector3(0.025f, 0.34f, 0.035f), 0.006f, 1f, 0f);
            b.AddBevelBox(new Vector3(-0.28f, 1.38f, 0.39f), new Vector3(0.025f, 0.24f, 0.035f), 0.006f, 1f, 0f);
            return b.ToMesh();
        }

        private static Mesh BuildStove()
        {
            var b = new MeshBuilderUtil();
            b.AddBevelBox(new Vector3(0f, 0.44f, 0f), new Vector3(0.78f, 0.88f, 0.64f), 0.02f, 0.8f, 0.35f, 3);
            b.AddBevelBox(new Vector3(0f, 0.96f, -0.29f), new Vector3(0.78f, 0.18f, 0.05f), 0.01f, 1f, 0f);
            for (int bx = -1; bx <= 1; bx += 2)
            for (int bz = -1; bz <= 1; bz += 2)
                b.AddLathe(new[] { new Vector2(0f, 0f), new Vector2(0.085f, 0f), new Vector2(0.085f, 0.018f), new Vector2(0f, 0.018f) },
                    new Vector3(bx * 0.18f, 0.885f, bz * 0.14f), Quaternion.identity, 16, 0f);
            return b.ToMesh();
        }

        private static Mesh BuildSink()
        {
            var b = new MeshBuilderUtil();
            b.AddBevelBox(new Vector3(0f, 0.44f, 0f), new Vector3(0.92f, 0.88f, 0.62f), 0.02f, 0.8f, 0.35f, 3);
            b.AddLathe(new[] { new Vector2(0f, 0f), new Vector2(0.24f, 0.02f), new Vector2(0.27f, 0.10f), new Vector2(0.21f, 0.10f), new Vector2(0f, 0.03f) },
                new Vector3(0f, 0.82f, 0.02f), Quaternion.identity, 20, 0f);
            return b.ToMesh();
        }

        private static Mesh BuildFaucet()
        {
            var b = new MeshBuilderUtil();
            b.AddLathe(new[] { new Vector2(0f, 0f), new Vector2(0.028f, 0f), new Vector2(0.014f, 0.02f), new Vector2(0.012f, 0.16f), new Vector2(0f, 0.17f) }, Vector3.zero, Quaternion.identity, 12, 0f);
            b.AddBevelBox(new Vector3(0f, 0.155f, 0.06f), new Vector3(0.02f, 0.02f, 0.13f), 0.005f, 1f, 0f);
            return b.ToMesh();
        }

        private static Mesh BuildWallClock()
        {
            var b = new MeshBuilderUtil();
            b.AddLathe(new[] { new Vector2(0f, -0.02f), new Vector2(0.16f, -0.02f), new Vector2(0.16f, 0.03f), new Vector2(0.135f, 0.032f), new Vector2(0.135f, 0.015f), new Vector2(0f, 0.015f) },
                Vector3.zero, Quaternion.Euler(90f, 0f, 0f), 28, 0f);
            b.AddBevelBox(new Vector3(0f, 0.04f, -0.022f), new Vector3(0.012f, 0.09f, 0.008f), 0.002f, 1f, 0f);
            b.AddBevelBox(new Vector3(0.035f, 0f, -0.024f), new Vector3(0.07f, 0.012f, 0.008f), 0.002f, 1f, 0f);
            return b.ToMesh();
        }

        private static Mesh BuildCrtCase()
        {
            var b = new MeshBuilderUtil();
            b.AddBevelBox(new Vector3(0f, 0.24f, 0.06f), new Vector3(0.56f, 0.46f, 0.26f), 0.03f, 1f, 0f, 3);
            b.AddBevelBox(new Vector3(0f, 0.23f, -0.14f), new Vector3(0.38f, 0.34f, 0.22f), 0.03f, 1f, 0f, 3);
            return b.ToMesh();
        }

        private static Mesh BuildTray(float w, float h, float d, float wallT)
        {
            var b = new MeshBuilderUtil();
            b.AddBevelBox(new Vector3(0f, wallT * 0.5f, 0f), new Vector3(w, wallT, d), 0.008f, 1f, 0f);
            b.AddBevelBox(new Vector3(0f, h * 0.5f, d * 0.5f - wallT * 0.5f), new Vector3(w, h, wallT), 0.008f, 1f, 0f);
            b.AddBevelBox(new Vector3(0f, h * 0.5f, -d * 0.5f + wallT * 0.5f), new Vector3(w, h, wallT), 0.008f, 1f, 0f);
            b.AddBevelBox(new Vector3(-w * 0.5f + wallT * 0.5f, h * 0.5f, 0f), new Vector3(wallT, h, d), 0.008f, 1f, 0f);
            b.AddBevelBox(new Vector3(w * 0.5f - wallT * 0.5f, h * 0.5f, 0f), new Vector3(wallT, h, d), 0.008f, 1f, 0f);
            return b.ToMesh();
        }

        private static Mesh BuildWaterGlass()
        {
            var b = new MeshBuilderUtil();
            b.AddLathe(new[] {
                new Vector2(0f, 0f), new Vector2(0.032f, 0f), new Vector2(0.039f, 0.115f),
                new Vector2(0.036f, 0.115f), new Vector2(0.029f, 0.012f), new Vector2(0f, 0.012f)
            }, Vector3.zero, Quaternion.identity, 24, 0f);
            return b.ToMesh();
        }

        private static Mesh BuildChargerCoil()
        {
            var b = new MeshBuilderUtil();
            b.AddBevelBox(new Vector3(0f, 0.022f, 0f), new Vector3(0.052f, 0.038f, 0.088f), 0.008f, 1f, 0f, 3);
            b.AddLathe(new[] { new Vector2(0.042f, 0f), new Vector2(0.068f, 0f), new Vector2(0.068f, 0.022f), new Vector2(0.042f, 0.022f) },
                new Vector3(0.07f, 0.002f, 0f), Quaternion.identity, 24, 0f);
            return b.ToMesh();
        }

        private static Mesh BuildBackpack()
        {
            var b = new MeshBuilderUtil();
            b.AddBevelBox(new Vector3(0f, 0.21f, 0f), new Vector3(0.32f, 0.42f, 0.17f), 0.045f, 1f, 0.25f, 4);
            b.AddBevelBox(new Vector3(0f, 0.14f, 0.105f), new Vector3(0.24f, 0.22f, 0.06f), 0.025f, 1f, 0.2f, 3);
            b.AddBevelBox(new Vector3(0.11f, 0.34f, 0.06f), new Vector3(0.045f, 0.16f, 0.045f), 0.012f, 1f, 0f, 3); // grabadora/mic lateral
            return b.ToMesh();
        }

        /// <summary>
        /// Malla hero de videocámara mini-DV (~9,600 tris en LOD0 con subdivisiones suavizadas y lente torneado).
        /// </summary>
        private static Mesh BuildCamcorder(bool highDetail)
        {
            var b = new MeshBuilderUtil();
            int sub = highDetail ? 9 : 3;
            int seg = highDetail ? 44 : 14;

            // Cuerpo principal ergonómico + compartimento casete
            b.AddBevelBox(new Vector3(0f, 0.056f, -0.018f), new Vector3(0.078f, 0.086f, 0.155f), 0.016f, 2f, 0f, sub);
            b.AddBevelBox(new Vector3(0.022f, 0.052f, -0.020f), new Vector3(0.042f, 0.074f, 0.115f), 0.014f, 2f, 0f, sub);
            // Batería trasera
            b.AddBevelBox(new Vector3(0f, 0.056f, -0.105f), new Vector3(0.064f, 0.066f, 0.036f), 0.008f, 2f, 0f, highDetail ? 6 : 2);
            // Asa superior + zapata + micrófono estéreo + botón REC
            b.AddBevelBox(new Vector3(0f, 0.118f, -0.02f), new Vector3(0.046f, 0.022f, 0.125f), 0.008f, 2f, 0f, highDetail ? 6 : 2);
            b.AddBevelBox(new Vector3(0f, 0.132f, 0.03f), new Vector3(0.034f, 0.022f, 0.048f), 0.007f, 2f, 0f, highDetail ? 5 : 2);
            // Pantalla LCD articulada lateral izquierda
            b.AddBevelBox(new Vector3(-0.076f, 0.058f, 0.015f), new Vector3(0.012f, 0.058f, 0.086f), 0.004f, 2f, 0f, highDetail ? 5 : 2);
            // Cañón de lente telescópico + anillos de enfoque con estriado + parasol
            b.AddLathe(new[] {
                new Vector2(0f, 0f), new Vector2(0.036f, 0.002f), new Vector2(0.036f, 0.030f),
                new Vector2(0.039f, 0.034f), new Vector2(0.039f, 0.056f),
                new Vector2(0.034f, 0.060f), new Vector2(0.041f, 0.076f),
                new Vector2(0.032f, 0.076f), new Vector2(0.026f, 0.056f), new Vector2(0f, 0.052f)
            }, new Vector3(0f, 0.058f, 0.052f), Quaternion.Euler(90f, 0f, 0f), seg, 0f, highDetail ? 0.0012f : 0f, highDetail ? 36 : 0);

            if (highDetail)
            {
                b.AddSphere(new Vector3(0f, 0.058f, 0.105f), new Vector3(0.026f, 0.026f, 0.012f), 16, 28, 0f);
                b.AddSphere(new Vector3(-0.02f, 0.132f, 0.056f), new Vector3(0.011f, 0.011f, 0.014f), 10, 16, 0f);
                b.AddSphere(new Vector3(0.02f, 0.132f, 0.056f), new Vector3(0.011f, 0.011f, 0.014f), 10, 16, 0f);
            }
            return b.ToMesh();
        }

        private static Mesh BuildSedanBody(int slices)
        {
            var b = new MeshBuilderUtil();
            Vector2[] profile = {
                new Vector2(2.25f, 0.30f), new Vector2(2.22f, 0.72f), new Vector2(1.98f, 0.84f),
                new Vector2(1.15f, 0.92f), new Vector2(0.62f, 1.44f), new Vector2(-0.88f, 1.44f),
                new Vector2(-1.48f, 0.96f), new Vector2(-2.15f, 0.92f), new Vector2(-2.25f, 0.72f), new Vector2(-2.22f, 0.30f)
            };
            float hw = 0.88f;
            float[] xs = slices >= 4 ? new[] { -hw, -hw * 0.72f, hw * 0.72f, hw } : new[] { -hw, hw };
            float[] ts = slices >= 4 ? new[] { 0.86f, 0.94f, 0.94f, 0.86f } : new[] { 0.86f, 0.86f };
            b.AddExtrudedProfile(profile, xs, ts, 0.5f, 4.5f, 1.45f);
            return b.ToMesh();
        }

        private static Mesh BuildWheel()
        {
            var b = new MeshBuilderUtil();
            b.AddLathe(new[] {
                new Vector2(0f, -0.11f), new Vector2(0.21f, -0.11f), new Vector2(0.32f, -0.09f),
                new Vector2(0.32f, 0.09f), new Vector2(0.21f, 0.11f), new Vector2(0f, 0.11f)
            }, Vector3.zero, Quaternion.Euler(0f, 0f, 90f), 24, 0.4f);
            return b.ToMesh();
        }

        private static Mesh BuildMesquiteTrunk()
        {
            var b = new MeshBuilderUtil();
            b.AddLathe(new[] { new Vector2(0f, 0f), new Vector2(0.24f, 0f), new Vector2(0.18f, 0.7f), new Vector2(0.14f, 1.65f), new Vector2(0.08f, 2.25f), new Vector2(0f, 2.3f) },
                Vector3.zero, Quaternion.identity, 14, 0.8f);
            b.AddLathe(new[] { new Vector2(0f, 0f), new Vector2(0.11f, 0f), new Vector2(0.06f, 1.25f), new Vector2(0f, 1.3f) },
                new Vector3(0.04f, 1.25f, 0f), Quaternion.Euler(24f, 35f, -32f), 10, 0f);
            b.AddLathe(new[] { new Vector2(0f, 0f), new Vector2(0.10f, 0f), new Vector2(0.05f, 1.15f), new Vector2(0f, 1.2f) },
                new Vector3(-0.04f, 1.45f, 0f), Quaternion.Euler(-22f, -45f, 28f), 10, 0f);
            return b.ToMesh();
        }

        private static Mesh BuildMesquiteCanopy()
        {
            var b = new MeshBuilderUtil();
            b.AddSphere(new Vector3(0f, 2.55f, 0f), new Vector3(1.55f, 0.72f, 1.45f), 10, 16, 0f);
            b.AddSphere(new Vector3(-0.95f, 2.28f, 0.48f), new Vector3(1.02f, 0.58f, 0.96f), 8, 12, 0f);
            b.AddSphere(new Vector3(0.88f, 2.32f, -0.45f), new Vector3(1.06f, 0.56f, 0.98f), 8, 12, 0f);
            return b.ToMesh();
        }

        private static Mesh BuildSaguaro()
        {
            var b = new MeshBuilderUtil();
            Vector2[] trunk = { new Vector2(0f, 0f), new Vector2(0.17f, 0.02f), new Vector2(0.21f, 1.1f), new Vector2(0.19f, 3.05f), new Vector2(0.11f, 3.32f), new Vector2(0f, 3.38f) };
            b.AddLathe(trunk, Vector3.zero, Quaternion.identity, 24, 0.6f, 0.022f, 12);
            Vector2[] arm = { new Vector2(0f, 0f), new Vector2(0.12f, 0.02f), new Vector2(0.13f, 0.65f), new Vector2(0.10f, 1.02f), new Vector2(0f, 1.08f) };
            b.AddLathe(arm, new Vector3(0.32f, 1.45f, 0f), Quaternion.Euler(0f, 0f, -12f), 18, 0f, 0.015f, 10);
            b.AddLathe(arm, new Vector3(-0.30f, 1.80f, 0.04f), Quaternion.Euler(0f, 0f, 14f), 18, 0f, 0.015f, 10);
            return b.ToMesh();
        }

        private static Mesh BuildSunShaft()
        {
            var m = new Mesh();
            m.SetVertices(new[] {
                new Vector3(-0.6f, 0f, 0f), new Vector3(0.6f, 0f, 0f), new Vector3(-1.35f, 0f, 4.2f), new Vector3(1.35f, 0f, 4.2f),
                new Vector3(0f, -0.55f, 0f), new Vector3(0f, 0.55f, 0f), new Vector3(0f, -1.15f, 4.2f), new Vector3(0f, 1.15f, 4.2f)
            });
            m.SetUVs(0, new[] {
                new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1),
                new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1)
            });
            m.SetTriangles(new[] { 0, 2, 1, 1, 2, 3, 4, 6, 5, 5, 6, 7 }, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        private static Mesh BuildSonoraHorizonRidge()
        {
            var b = new MeshBuilderUtil();
            b.AddTerrainGrid(84, 30, 180f, 98f, (x, z) =>
            {
                // Llanura desértica cercana (z 0..24), lomerío (24..56) y cerros/mesas de Sonora (56..90)
                float nearFlat = Mathf.SmoothStep(8f, 28f, z);
                float foothills = Mathf.SmoothStep(26f, 64f, z);
                float ridgeBand = Mathf.SmoothStep(52f, 76f, z) * (1f - Mathf.SmoothStep(88f, 98f, z));

                float dunes = (Mathf.Sin(x * 0.075f + z * 0.04f) * 0.45f + Mathf.Cos(x * 0.16f - z * 0.09f) * 0.25f) * nearFlat;
                float hills = (Mathf.PerlinNoise(x * 0.028f + 12.4f, z * 0.032f + 4.1f) * 4.8f) * foothills;
                float mesaNoise = Mathf.PerlinNoise(x * 0.022f + 37.2f, z * 0.018f + 9.7f);
                float crags = Mathf.PerlinNoise(x * 0.065f + 5.1f, z * 0.055f + 18.3f) * 4.2f;
                // Depresión suave en la izquierda-centro y pico prominente hacia la derecha para composición
                float valleyMask = 0.65f + 0.55f * Mathf.SmoothStep(-15f, 35f, x);
                float peaks = (Mathf.Clamp01(mesaNoise * 1.15f) * 11.5f + crags) * ridgeBand * valleyMask;

                return -0.06f + dunes + hills + peaks;
            }, 0.06f);
            return b.ToMesh();
        }
    }
}
#endif
