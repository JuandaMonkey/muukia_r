#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye la clínica psiquiátrica de 2 niveles (26 × 12 m, centro en (0, 0, 24), altura 8 m):
    /// aplanado suave ocre y blanco cálido, zócalo 0.9 m, ventanas con celosías/persianas, marquesina,
    /// rótulo genérico "CLÍNICA DE SALUD MENTAL", vestíbulo visible sin paso, puertas dobles de vidrio con DoorLock,
    /// rampa accesible (≤ 8%), pasamanos 0.90 m, escalones alternativos 0.16 m y banqueta podotáctil.
    /// </summary>
    public static class ClinicBuildingBuilder
    {
        public struct ClinicBuildingRefs
        {
            public Transform DoorLeafLeft;
            public Transform DoorLeafRight;
            public DoorLock EntranceDoorLock;
            public Transform StaffDeskAnchor;
            public Transform EntranceWaitAnchor;
            public Transform LobbyInsideTarget;
        }

        public static ClinicBuildingRefs BuildClinicAndRamp(
            Transform parent,
            ClinicMeshAndMaterialKit.ClinicMaterialSet mats,
            Material woodDark,
            TextTableSO textTable)
        {
            var root = new GameObject("Clinic_Building_2Level").transform;
            root.SetParent(parent, false);

            // Base de acceso: descanso (4.4 × 2.3 m, top Y=0.60), escalones centrales 0.16 m y rampa ADA (<=8%, X=-9.8..-2.0, Z=15.0)
            var concTag = ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Clinic_Landing_Concrete", "MESH_Cli_Landing",
                new Vector3(0f, 0.30f, 16.95f), Vector3.zero, new Vector3(4.8f, 0.60f, 2.30f), 0.02f, 1.5f, mats.ConcreteSidewalk, true, true, 0.86f);
            concTag.AddComponent<SurfaceTag>().Configure(SurfaceType.Concrete);

            for (int s = 0; s < 3; s++)
            {
                float h = 0.16f * (s + 1);
                float z = 14.35f + s * 0.50f;
                var step = ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"Clinic_AltStep_{s}", $"MESH_Cli_Step_{s}",
                    new Vector3(0f, h * 0.5f, z), Vector3.zero, new Vector3(3.4f, h, 0.54f), 0.015f, 1f, mats.ConcreteSidewalk, true, true, 0.85f);
                step.AddComponent<SurfaceTag>().Configure(SurfaceType.Concrete);
            }

            // Rampa accesible 1.25 m ancho, sube 0.52 m en 7.6 m (~6.8% <= 8%), colinda al ras con banqueta Y=0.08 y descanso Y=0.60
            var rampSlope = ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Clinic_Ramp_Concrete", "MESH_Cli_Ramp",
                new Vector3(-5.9f, 0.29f, 15.0f), new Vector3(0f, 0f, 3.92f), new Vector3(7.8f, 0.14f, 1.40f), 0.015f, 1.5f, mats.ConcreteSidewalk, true, true, 0.88f);
            rampSlope.AddComponent<SurfaceTag>().Configure(SurfaceType.Concrete);

            var rampApron = ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Clinic_RampTop_Apron", "MESH_Cli_Apron",
                new Vector3(-2.1f, 0.30f, 15.0f), Vector3.zero, new Vector3(1.1f, 0.60f, 1.65f), 0.015f, 1.2f, mats.ConcreteSidewalk, true, true, 0.88f);
            rampApron.AddComponent<SurfaceTag>().Configure(SurfaceType.Concrete);

            // Pasamanos a 0.90 m sobre la rampa y laterales del descanso (sin obstruir entrada ni rampa)
            BuildHandrails(root, mats.HandrailSteel);

            // Edificio 26 × 12 m centrado en (0, 0, 24), piso Y=0.60, dos niveles de 3.4 m + parapeto 1.2 m (total H=8.0 m sobre base)
            var lobbyFloor = ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Lobby_Floor_Tile", "MESH_Cli_LobbyFlr",
                new Vector3(0f, 0.30f, 24.0f), Vector3.zero, new Vector3(25.8f, 0.60f, 12.0f), 0.01f, 0.5f, mats.LobbyTile, true, true, 0.94f);
            lobbyFloor.AddComponent<SurfaceTag>().Configure(SurfaceType.Tile);

            // Fachada sur (Z=18.0) con vano central 1.80 × 2.20 m (X=-0.9..+0.9, Y=0.60..2.80)
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Facade_South_W", "MESH_Cli_FacSW", new Vector3(-6.95f, 4.60f, 18.0f), Vector3.zero, new Vector3(12.1f, 8.0f, 0.32f), 0.03f, 1.75f, mats.StuccoWarmWhite);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Facade_South_E", "MESH_Cli_FacSE", new Vector3(6.95f, 4.60f, 18.0f), Vector3.zero, new Vector3(12.1f, 8.0f, 0.32f), 0.03f, 1.75f, mats.StuccoWarmWhite);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Facade_South_OverDoor", "MESH_Cli_FacOver", new Vector3(0f, 5.70f, 18.0f), Vector3.zero, new Vector3(1.82f, 5.80f, 0.32f), 0.03f, 1.75f, mats.StuccoOchre);

            // Muros norte, este, oeste y entrepisos
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Facade_North", "MESH_Cli_FacN", new Vector3(0f, 4.60f, 29.85f), Vector3.zero, new Vector3(26.0f, 8.0f, 0.32f), 0.03f, 1.75f, mats.StuccoOchre);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Facade_West", "MESH_Cli_FacW", new Vector3(-12.85f, 4.60f, 24.0f), Vector3.zero, new Vector3(0.32f, 8.0f, 12.0f), 0.03f, 1.75f, mats.StuccoOchre);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Facade_East", "MESH_Cli_FacE", new Vector3(12.85f, 4.60f, 24.0f), Vector3.zero, new Vector3(0.32f, 8.0f, 12.0f), 0.03f, 1.75f, mats.StuccoOchre);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Clinic_SecondFloorSlab", "MESH_Cli_Slab2", new Vector3(0f, 4.00f, 24.0f), Vector3.zero, new Vector3(25.6f, 0.24f, 11.6f), 0.02f, 2.0f, mats.StuccoWarmWhite, true, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Clinic_RoofDeck", "MESH_Cli_Roof", new Vector3(0f, 7.60f, 24.0f), Vector3.zero, new Vector3(25.8f, 0.30f, 11.8f), 0.02f, 2.0f, mats.ConcreteSidewalk, true, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Clinic_RoofParapet_N", "MESH_Cli_ParaN", new Vector3(0f, 8.20f, 29.8f), Vector3.zero, new Vector3(26.2f, 0.80f, 0.36f), 0.03f, 1.5f, mats.StuccoOchre, true, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Clinic_RoofParapet_S", "MESH_Cli_ParaS", new Vector3(0f, 8.20f, 18.02f), Vector3.zero, new Vector3(26.2f, 0.80f, 0.36f), 0.03f, 1.5f, mats.StuccoOchre, true, false);

            // Zócalo 0.90 m en fachada sur y moldura media
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Plinth_South_W", "MESH_Cli_PlinthW", new Vector3(-6.95f, 0.95f, 17.82f), Vector3.zero, new Vector3(12.1f, 0.90f, 0.06f), 0.015f, 1.5f, mats.PlinthDark, true, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Plinth_South_E", "MESH_Cli_PlinthE", new Vector3(6.95f, 0.95f, 17.82f), Vector3.zero, new Vector3(12.1f, 0.90f, 0.06f), 0.015f, 1.5f, mats.PlinthDark, true, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "BeltCourse_Mid", "MESH_Cli_Belt", new Vector3(0f, 4.02f, 17.80f), Vector3.zero, new Vector3(26.2f, 0.22f, 0.14f), 0.02f, 1.5f, mats.StuccoOchre, true, false);

            // Marquesina de entrada (alto 3.20 m sobre descanso Y=0.60 -> Y=3.80, vuelo 2.50 m -> Z=15.5..18.0)
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Entrance_Canopy", "MESH_Cli_Canopy", new Vector3(0f, 3.80f, 16.75f), Vector3.zero, new Vector3(5.2f, 0.22f, 2.50f), 0.03f, 1.5f, mats.CanopyMetal, true, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Canopy_Col_L", "MESH_Cli_CanCol", new Vector3(-2.30f, 2.15f, 15.85f), Vector3.zero, new Vector3(0.22f, 3.25f, 0.22f), 0.02f, 1f, mats.StuccoWarmWhite, true, true);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Canopy_Col_R", "MESH_Cli_CanCol", new Vector3(2.30f, 2.15f, 15.85f), Vector3.zero, new Vector3(0.22f, 3.25f, 0.22f), 0.02f, 1f, mats.StuccoWarmWhite, true, true);

            // Rótulo genérico sin logotipo: "CLÍNICA DE SALUD MENTAL"
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Clinic_MainSign_Plate", "MESH_Cli_SignPl", new Vector3(0f, 4.52f, 17.78f), Vector3.zero, new Vector3(6.8f, 0.72f, 0.08f), 0.02f, 1f, mats.SignClinic, true, false);
            AddWorldLabel(root, "Txt_ClinicSign", new Vector3(0f, 4.52f, 17.73f), "CLÍNICA DE SALUD MENTAL", 3.4f, new Color(0.92f, 0.89f, 0.83f), true);

            // Ventanas con alféizar 0.95 m + persianas/celosías en planta baja y segundo piso + equipos AA de ventana
            BuildWindowsAndRooftopProps(root, mats);

            // Puerta doble de vidrio (1.80 × 2.20 m, dos hojas de 0.90 m) + marco metálico + letrero "Acceso con cita" + DoorLock
            ClinicBuildingRefs refs = BuildDoubleGlassEntrance(root, mats, woodDark, textTable);
            return refs;
        }

        private static ClinicBuildingRefs BuildDoubleGlassEntrance(
            Transform root, ClinicMeshAndMaterialKit.ClinicMaterialSet mats, Material woodDark, TextTableSO table)
        {
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "DoorFrame_L", "MESH_Cli_DFrameV", new Vector3(-0.94f, 1.70f, 17.98f), Vector3.zero, new Vector3(0.08f, 2.24f, 0.36f), 0.01f, 1f, mats.DoorFrameMetal, true, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "DoorFrame_R", "MESH_Cli_DFrameV", new Vector3(0.94f, 1.70f, 17.98f), Vector3.zero, new Vector3(0.08f, 2.24f, 0.36f), 0.01f, 1f, mats.DoorFrameMetal, true, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "DoorFrame_Top", "MESH_Cli_DFrameH", new Vector3(0f, 2.84f, 17.98f), Vector3.zero, new Vector3(1.96f, 0.08f, 0.36f), 0.01f, 1f, mats.DoorFrameMetal, true, false);

            var hingeL = new GameObject("DoorLeaf_Left_Hinge").transform;
            hingeL.SetParent(root, false); hingeL.localPosition = new Vector3(-0.90f, 0.60f, 18.00f);
            BuildDoorLeafVisual(hingeL, 1f, mats);

            var hingeR = new GameObject("DoorLeaf_Right_Hinge").transform;
            hingeR.SetParent(root, false); hingeR.localPosition = new Vector3(0.90f, 0.60f, 18.00f);
            BuildDoorLeafVisual(hingeR, -1f, mats);

            // Letrero "Acceso con cita" sobre la puerta derecha + collider DoorLock (bloqueado para Gustavo tras entrar Mamá)
            ClinicMeshAndMaterialKit.SpawnWorldBox(hingeR, "DoorPlaque_Bg", "MESH_Cli_Plaque", new Vector3(-0.45f, 1.48f, -0.045f), Vector3.zero, new Vector3(0.38f, 0.16f, 0.02f), 0.004f, 1f, mats.SignDoorPlaque, false, false);
            AddWorldLabel(hingeR, "Txt_DoorPlaque", new Vector3(-0.45f, 1.48f, -0.058f), "Acceso con cita", 0.55f, new Color(0.94f, 0.92f, 0.88f), false);

            var lockGo = new GameObject("ClinicEntrance_DoorLock");
            lockGo.transform.SetParent(root, false);
            lockGo.transform.localPosition = new Vector3(0f, 1.70f, 18.02f);
            var lockCol = lockGo.AddComponent<BoxCollider>();
            lockCol.size = new Vector3(1.84f, 2.24f, 0.25f);
            var dLock = lockGo.AddComponent<DoorLock>();
            dLock.Configure(lockOnStart: true, debugUnlock: false);
            var lockedInter = lockGo.AddComponent<ClinicLockedDoorInteractable>();
            lockedInter.Configure(table);

            // Extintor exterior y cámara de seguridad decorativa bajo marquesina
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Ext_ExtinguisherBox", "MESH_Cli_ExtBox", new Vector3(1.45f, 1.55f, 17.80f), Vector3.zero, new Vector3(0.32f, 0.68f, 0.16f), 0.015f, 1f, mats.RedAccent, true, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Ext_SecCamBody", "MESH_Cli_CamDec", new Vector3(-1.85f, 3.46f, 17.55f), new Vector3(24f, 22f, 0f), new Vector3(0.12f, 0.11f, 0.28f), 0.01f, 1f, mats.DoorFrameMetal, true, false);

            // Vestíbulo visible a través del vidrio (mostrador, silla y luz fría interior, sin paso)
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Lobby_ReceptionDesk", "MESH_Cli_RecDesk", new Vector3(2.2f, 1.15f, 22.8f), Vector3.zero, new Vector3(3.2f, 1.10f, 0.80f), 0.03f, 1.2f, woodDark, true, true);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Lobby_DeskCounterTop", "MESH_Cli_RecTop", new Vector3(2.2f, 1.72f, 22.8f), Vector3.zero, new Vector3(3.35f, 0.06f, 0.90f), 0.015f, 1f, mats.StuccoWarmWhite, true, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Lobby_Monitor", "MESH_Cli_RecMon", new Vector3(1.8f, 2.00f, 22.85f), new Vector3(0f, 15f, 0f), new Vector3(0.50f, 0.34f, 0.05f), 0.01f, 1f, mats.Asphalt, true, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Lobby_ChairSeat", "MESH_Cli_LChair", new Vector3(-3.0f, 1.05f, 21.4f), new Vector3(0f, 20f, 0f), new Vector3(0.56f, 0.12f, 0.54f), 0.02f, 1f, mats.WoodBench, true, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Lobby_ChairBack", "MESH_Cli_LChairB", new Vector3(-3.0f, 1.38f, 21.64f), new Vector3(0f, 20f, 0f), new Vector3(0.54f, 0.56f, 0.10f), 0.02f, 1f, mats.WoodBench, true, false);

            var lobbyLightGo = new GameObject("Light_ClinicLobby_Cool");
            lobbyLightGo.transform.SetParent(root, false);
            lobbyLightGo.transform.localPosition = new Vector3(0f, 3.25f, 21.5f);
            var l = lobbyLightGo.AddComponent<Light>();
            l.type = LightType.Point; l.range = 11f; l.intensity = 2.6f; l.color = new Color(0.84f, 0.92f, 0.98f); l.shadows = LightShadows.None;

            var staffDesk = new GameObject("Lobby_StaffAnchor").transform;
            staffDesk.SetParent(root, false); staffDesk.localPosition = new Vector3(2.2f, 0.60f, 23.65f);

            var waitAnchor = new GameObject("Clinic_WaitLandingAnchor").transform;
            waitAnchor.SetParent(root, false); waitAnchor.localPosition = new Vector3(0f, 0.60f, 16.55f);

            var insideTarget = new GameObject("Clinic_LobbyInsideAnchor").transform;
            insideTarget.SetParent(root, false); insideTarget.localPosition = new Vector3(-0.3f, 0.60f, 20.6f);

            return new ClinicBuildingRefs
            {
                DoorLeafLeft = hingeL,
                DoorLeafRight = hingeR,
                EntranceDoorLock = dLock,
                StaffDeskAnchor = staffDesk,
                EntranceWaitAnchor = waitAnchor,
                LobbyInsideTarget = insideTarget
            };
        }

        private static void BuildDoorLeafVisual(Transform hinge, float dirSign, ClinicMeshAndMaterialKit.ClinicMaterialSet mats)
        {
            float midX = dirSign * 0.45f;
            ClinicMeshAndMaterialKit.SpawnWorldBox(hinge, "DoorGlass", "MESH_Cli_DLeafGl", new Vector3(midX, 1.10f, 0f), Vector3.zero, new Vector3(0.78f, 1.98f, 0.03f), 0.005f, 1f, mats.GlassDoor, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(hinge, "Stile_Outer", "MESH_Cli_DStile", new Vector3(dirSign * 0.04f, 1.10f, 0f), Vector3.zero, new Vector3(0.08f, 2.18f, 0.055f), 0.006f, 1f, mats.DoorFrameMetal, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(hinge, "Stile_Inner", "MESH_Cli_DStile", new Vector3(dirSign * 0.86f, 1.10f, 0f), Vector3.zero, new Vector3(0.08f, 2.18f, 0.055f), 0.006f, 1f, mats.DoorFrameMetal, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(hinge, "Rail_Bot", "MESH_Cli_DRail", new Vector3(midX, 0.10f, 0f), Vector3.zero, new Vector3(0.88f, 0.18f, 0.055f), 0.006f, 1f, mats.DoorFrameMetal, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(hinge, "Rail_Top", "MESH_Cli_DRail", new Vector3(midX, 2.12f, 0f), Vector3.zero, new Vector3(0.88f, 0.12f, 0.055f), 0.006f, 1f, mats.DoorFrameMetal, false, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(hinge, "PushBar_Ext", "MESH_Cli_PushBar", new Vector3(dirSign * 0.72f, 1.05f, -0.055f), Vector3.zero, new Vector3(0.04f, 0.42f, 0.04f), 0.006f, 1f, mats.HandrailSteel, false, false);
        }

        private static void BuildHandrails(Transform root, Material railMat)
        {
            // Barandal frontal exterior de rampa (Z=14.26) y bordes del descanso
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "RampRail_Top", "MESH_Cli_Rail", new Vector3(-5.9f, 1.18f, 14.32f), new Vector3(0f, 0f, 3.92f), new Vector3(7.6f, 0.045f, 0.045f), 0.008f, 1f, railMat, true, false);
            for (int p = 0; p < 4; p++)
            {
                float px = -9.4f + p * 2.3f;
                float groundY = Mathf.Lerp(0.08f, 0.56f, p / 3f);
                ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"RampPost_{p}", "MESH_Cli_RPost", new Vector3(px, groundY + 0.45f, 14.32f), Vector3.zero, new Vector3(0.045f, 0.90f, 0.045f), 0.006f, 1f, railMat, true, false);
            }
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "LandingRail_East", "MESH_Cli_ERail", new Vector3(2.34f, 1.05f, 16.95f), Vector3.zero, new Vector3(0.045f, 0.90f, 2.20f), 0.008f, 1f, railMat, true, false);
        }

        private static void BuildWindowsAndRooftopProps(Transform root, ClinicMeshAndMaterialKit.ClinicMaterialSet mats)
        {
            float[] winXs = { -10.0f, -6.5f, -3.5f, 3.5f, 6.5f, 10.0f };
            for (int f = 0; f < 2; f++)
            {
                float sillY = (f == 0 ? 0.60f : 4.00f) + 0.95f;
                float centerY = sillY + 0.72f;
                for (int i = 0; i < winXs.Length; i++)
                {
                    float wx = winXs[i];
                    ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"WinFrame_{f}_{i}", "MESH_Cli_WFrame", new Vector3(wx, centerY, 17.81f), Vector3.zero, new Vector3(1.85f, 1.50f, 0.10f), 0.015f, 1f, mats.DoorFrameMetal, true, false);
                    ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"WinGlass_{f}_{i}", "MESH_Cli_WGlass", new Vector3(wx, centerY, 17.78f), Vector3.zero, new Vector3(1.68f, 1.32f, 0.03f), 0.005f, 1f, mats.GlassLobbyWindow, true, false);
                    ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"WinSill_{f}_{i}", "MESH_Cli_WSill", new Vector3(wx, sillY - 0.04f, 17.74f), Vector3.zero, new Vector3(1.98f, 0.09f, 0.22f), 0.015f, 1f, mats.StuccoOchre, true, false);
                    for (int l = 0; l < 3; l++)
                        ClinicMeshAndMaterialKit.SpawnWorldBox(root, $"WinLouver_{f}_{i}_{l}", "MESH_Cli_Louver", new Vector3(wx, centerY - 0.36f + l * 0.36f, 17.75f), new Vector3(22f, 0f, 0f), new Vector3(1.62f, 0.06f, 0.07f), 0.005f, 1f, mats.StuccoWarmWhite, true, false);
                }
            }

            // Aires acondicionados de ventana, tinacos en azotea y cableado eléctrico exterior
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "AC_Unit_W", "MESH_Cli_AC", new Vector3(-8.2f, 5.12f, 17.64f), Vector3.zero, new Vector3(0.75f, 0.48f, 0.55f), 0.02f, 1f, mats.ConcreteSidewalk, true, false);
            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "AC_Unit_E", "MESH_Cli_AC", new Vector3(8.2f, 5.12f, 17.64f), Vector3.zero, new Vector3(0.75f, 0.48f, 0.55f), 0.02f, 1f, mats.ConcreteSidewalk, true, false);

            for (int t = 0; t < 2; t++)
            {
                var tank = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                tank.name = $"Roof_Tinaco_{t}";
                tank.transform.SetParent(root, false);
                tank.transform.localPosition = new Vector3(-5.5f + t * 11.0f, 8.45f, 25.5f);
                tank.transform.localScale = new Vector3(1.15f, 0.72f, 1.15f);
                tank.isStatic = true;
                Object.DestroyImmediate(tank.GetComponent<Collider>());
                tank.GetComponent<Renderer>().sharedMaterial = mats.PlinthDark;
            }

            ClinicMeshAndMaterialKit.SpawnWorldBox(root, "Roof_ConduitPipe", "MESH_Cli_Cond", new Vector3(-12.70f, 4.4f, 18.6f), Vector3.zero, new Vector3(0.06f, 7.6f, 0.06f), 0.01f, 1f, mats.CanopyMetal, true, false);
        }

        public static void AddWorldLabel(Transform parent, string name, Vector3 localPos, string text, float fontSize, Color color, bool isSerif)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var tmp = go.AddComponent<TextMeshPro>();
            tmp.font = isSerif ? UIBuilderUtil.LoadTitleFont() : UIBuilderUtil.LoadBodyFont();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.rectTransform.sizeDelta = new Vector2(6.5f, 1.2f);
        }
    }
}
#endif
