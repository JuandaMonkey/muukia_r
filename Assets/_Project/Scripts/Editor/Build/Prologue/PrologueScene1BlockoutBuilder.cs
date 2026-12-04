#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye PR01_Casa: arquitectura con primitivas sobre rasante continua HouseBaseY=0.35 m (sin desnivel en vano),
    /// escalones continuos de 0.175 m sin solapes y puerta de salida gobernada por flags narrativos,
    /// bus sobre casco e iluminación legible.
    /// </summary>
    public static class PrologueScene1BlockoutBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Prologue/PR01_Casa.unity";
        public const float HouseBaseY = 0.35f;

        public static void Build()
        {
            BuildReflect.EnsureDir("Assets/_Project/Scenes/Prologue");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var pal = PrologueBlockoutUtil.CreatePalette();
            var audio = PrologueAudioFactory.BuildAll();
            var so = PrologueSoFactory.BuildAll();
            ScriptableObject[] notes = PrologueNotesFactory.BuildAll(so.TextTable);
            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Project/Settings/Input/InputSystem_Actions.inputactions");
            UIBuilderUtil.EnsureInputSystemEventSystem(actions);

            // Sol azimut ~105°, elevación 22° + luces de relleno suaves para ver vano, umbral y porche con claridad
            PrologueBlockoutUtil.SetupPrologueLighting(22f, 105f, 0.0025f, new Color(0.55f, 0.48f, 0.40f));

            var env = new GameObject("[PR01] Blockout_CasaYParada").transform;
            BuildFillLights(env);

            var dirGo = new GameObject("[PR01] PrologueScene1Director");
            var director = dirGo.AddComponent<PrologueScene1Director>();
            var guideGo = new GameObject("GuideLight_Subtle");
            guideGo.transform.SetParent(dirGo.transform, false);
            var guideLight = guideGo.AddComponent<Light>();
            guideLight.type = LightType.Point;
            guideLight.color = new Color(1.0f, 0.85f, 0.60f);
            guideLight.intensity = 0.85f;
            guideLight.range = 3.2f;
            guideLight.shadows = LightShadows.None;

            InteractiveDoor frontDoor = BuildHouseGeometry(env, pal, out DoorLock doorLock);
            BuildFurnitureAndNarrativeMarkers(env, pal, audio, so, director, out Transform mamaT, out GameObject sofiIn);
            GameObject sofiStop = BuildPorchYardAndBusStop(env, pal, director);

            PrologueBlockoutUtil.CreateReferenceGauges(env, new Vector3(-1.50f, 0f, -3.50f), pal);
            GameObject player = PrologueBlockoutUtil.CreateYoungGustavoPlayer(new Vector3(1.80f, HouseBaseY, 6.00f), 170f, actions);
            Camera mainCam = player.GetComponentInChildren<Camera>();

            CanvasGroup fadeOverlay = PrologueHudBuilder.BuildHUD(audio);
            PrologueHudBuilder.BuildEffects(mainCam, fadeOverlay);

            director.Configure(
                so.TextTable as TextTableSO,
                so.DlgMomIntro as DialogueSequenceSO,
                so.DlgSofiMirror as DialogueSequenceSO,
                so.DlgMomFarewell as DialogueSequenceSO,
                so.ObjMirror as ObjectiveDefinitionSO,
                so.ObjMom as ObjectiveDefinitionSO,
                so.ObjSofi as ObjectiveDefinitionSO,
                so.ObjFarewell as ObjectiveDefinitionSO,
                so.ObjBoardBus as ObjectiveDefinitionSO,
                mamaT, sofiIn, sofiStop, frontDoor, guideLight, doorLock);
            BuildReflect.SetBool(director, "enforcePhase3DoorLock", true);

            PrologueArtPassScene1Builder.Apply();
            AddCollectibleNotes(env, notes, pal);
            BuildReflect.AssignSceneAudioMixerGroups();
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
        }

        private static void AddCollectibleNotes(Transform env, ScriptableObject[] notes, PrologueBlockoutUtil.BlockoutPalette pal)
        {
            Transform props = env.Find("Furniture_And_Markers");
            if (props == null || notes == null) return;

            Material paper = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Materials/Props/M_Prop_PaperPrinted.mat");
            if (paper == null) paper = pal.Wall;
            Vector3[] positions =
            {
                new Vector3(7.39f, 1.45f, 5.30f), new Vector3(2.74f, 0.705f, 7.13f),
                new Vector3(3.58f, 1.28f, 4.40f), new Vector3(3.18f, 0.705f, 7.28f),
                new Vector3(5.30f, 0.765f, 2.02f), new Vector3(5.95f, 1.42f, 4.40f),
                new Vector3(7.39f, 1.18f, 2.20f), new Vector3(6.65f, 1.20f, 7.88f)
            };

            for (int i = 0; i < notes.Length && i < positions.Length; i++)
            {
                if (notes[i] == null) continue;
                bool eastWall = i == 0 || i == 6;
                bool wallMounted = eastWall || i == 2 || i == 5 || i == 7;
                GameObject card = PrologueBlockoutUtil.CreateBox(props, "INT_PR01_Note_" + (i + 1), positions[i],
                    wallMounted
                        ? (eastWall ? new Vector3(0.008f, 0.18f, 0.24f) : new Vector3(0.24f, 0.18f, 0.008f))
                        : new Vector3(0.24f, 0.008f, 0.18f), paper, true, false);
                var noteCol = card.GetComponent<BoxCollider>();
                if (noteCol != null)
                {
                    noteCol.size = wallMounted
                        ? (eastWall ? new Vector3(0.18f, 0.30f, 0.34f) : new Vector3(0.34f, 0.30f, 0.18f))
                        : new Vector3(0.36f, 0.16f, 0.30f);
                }
                var outline = card.AddComponent<InteractableOutline>();
                var interactable = card.AddComponent<ClueInteractable>();
                BuildReflect.SetObj(interactable, "clueDefinition", notes[i]);
                BuildReflect.SetBool(interactable, "interactOnce", false);
                BuildReflect.SetBool(interactable, "openInDocumentViewer", true);
                if (outline == null) Debug.LogError("[MUUKIA Build] No se pudo añadir el contorno de nota coleccionable.");
            }
        }

        private static void BuildFillLights(Transform env)
        {
            var fillHouse = new GameObject("FillLight_HouseInterior");
            fillHouse.transform.SetParent(env, false);
            fillHouse.transform.localPosition = new Vector3(3.75f, HouseBaseY + 2.30f, 3.60f);
            var lh = fillHouse.AddComponent<Light>();
            lh.type = LightType.Point;
            lh.color = new Color(1.0f, 0.94f, 0.85f);
            lh.intensity = 2.2f;
            lh.range = 12f;
            lh.shadows = LightShadows.None;

            var fillPorch = new GameObject("FillLight_DoorwayPorch");
            fillPorch.transform.SetParent(env, false);
            fillPorch.transform.localPosition = new Vector3(3.75f, HouseBaseY + 2.05f, -0.55f);
            var lp = fillPorch.AddComponent<Light>();
            lp.type = LightType.Point;
            lp.color = new Color(1.0f, 0.95f, 0.86f);
            lp.intensity = 2.0f;
            lp.range = 8f;
            lp.shadows = LightShadows.None;
        }

        private static InteractiveDoor BuildHouseGeometry(Transform env, PrologueBlockoutUtil.BlockoutPalette pal, out DoorLock doorLock)
        {
            var house = new GameObject("House_7p5x8p0_H2p50").transform;
            house.SetParent(env, false);
            house.localPosition = new Vector3(0f, HouseBaseY, 0f);

            // Losa sólida hasta Y=0.350 m al ras exacto del porche (sin umbral ni salto vertical en el vano)
            PrologueBlockoutUtil.CreateBox(house, "House_Floor", new Vector3(3.75f, -0.175f, 4.025f), new Vector3(7.60f, 0.35f, 8.05f), pal.Floor);
            PrologueBlockoutUtil.CreateBox(house, "House_Ceiling_2p50m", new Vector3(3.75f, 2.56f, 4.025f), new Vector3(7.60f, 0.12f, 8.05f), pal.Wall);

            PrologueBlockoutUtil.CreateBox(house, "Wall_West", new Vector3(0f, 1.25f, 4.0f), new Vector3(0.20f, 2.50f, 8.0f), pal.Wall);
            PrologueBlockoutUtil.CreateBox(house, "Wall_North", new Vector3(3.75f, 1.25f, 8.0f), new Vector3(7.50f, 2.50f, 0.20f), pal.Wall);
            PrologueBlockoutUtil.CreateWallWithOpening(house, "Wall_East_Window", new Vector3(7.50f, 0f, 2.25f), 90f, 4.50f, 0.20f, 2.50f, 1.40f, 0.95f, 1.15f, pal.Wall);
            PrologueBlockoutUtil.CreateBox(house, "Wall_East_North", new Vector3(7.50f, 1.25f, 6.25f), new Vector3(0.20f, 2.50f, 3.50f), pal.Wall);
            PrologueBlockoutUtil.CreateWallWithOpening(house, "Wall_South_FrontDoor", new Vector3(3.75f, 0f, 0f), 0f, 7.50f, 0.20f, 2.50f, 0.90f, 0f, 2.10f, pal.Wall);

            PrologueBlockoutUtil.CreateWallWithOpening(house, "Wall_Bedroom_South", new Vector3(2.25f, 0f, 4.50f), 0f, 4.50f, 0.15f, 2.50f, 0.90f, 0f, 2.10f, pal.Wall);
            PrologueBlockoutUtil.CreateBox(house, "Wall_Bath_West", new Vector3(4.50f, 1.25f, 6.25f), new Vector3(0.15f, 2.50f, 3.50f), pal.Wall);
            PrologueBlockoutUtil.CreateWallWithOpening(house, "Wall_Bath_South", new Vector3(6.00f, 0f, 4.50f), 0f, 3.00f, 0.15f, 2.50f, 0.90f, 0f, 2.10f, pal.Wall);
            PrologueBlockoutUtil.CreateWallWithOpening(house, "Wall_Living_Arch", new Vector3(4.50f, 0f, 1.65f), 90f, 3.30f, 0.15f, 2.50f, 1.30f, 0f, 2.15f, pal.Wall);

            // Hoja visual cerrada en 0° y bisagra configurada para abrir hacia afuera (+95° al porche, sin collider obstructivo)
            var hinge = new GameObject("FrontExitDoor_Hinge");
            hinge.transform.SetParent(house, false);
            hinge.transform.localPosition = new Vector3(3.30f, 0f, 0f);
            hinge.transform.localEulerAngles = Vector3.zero;
            var doorLeaf = PrologueBlockoutUtil.CreateBox(hinge.transform, "INT_FrontExitDoor", new Vector3(0.45f, 1.04f, 0f), new Vector3(0.88f, 2.08f, 0.06f), pal.Interactive, addCol: false, isStatic: false);
            PrologueBlockoutUtil.CreateLabel(doorLeaf.transform, new Vector3(0f, 1.15f, 0.15f), "PUERTA SALIDA\n(0.90x2.10)", pal.LabelFont, 0.05f);

            var doorSrc = PrologueHudBuilder.AddAudioSource(hinge, 1, null, false, false, 0.7f, 1f);
            var doorComp = hinge.AddComponent<InteractiveDoor>();
            BuildReflect.SetBool(doorComp, "isOpen", false);
            BuildReflect.SetBool(doorComp, "isLocked", false);
            BuildReflect.SetFloat(doorComp, "openAngle", 95f);
            BuildReflect.SetObj(doorComp, "audioSource", doorSrc);

            // Bloqueador físico separado: requiere completar espejo, entrega a Sofi y despedida.
            var blocker = new GameObject("Door_Exterior_Blocker");
            blocker.transform.SetParent(house, false);
            blocker.transform.localPosition = new Vector3(3.75f, 1.05f, 0f);
            var blockerCol = blocker.AddComponent<BoxCollider>();
            blockerCol.size = new Vector3(0.90f, 2.10f, 0.08f);
            blockerCol.isTrigger = false;
            doorLock = blocker.AddComponent<DoorLock>();
            doorLock.Configure(lockOnStart: true, debugUnlock: false);

            // Trigger de apertura automática al acercarse para salir (Z ∈ [-0.50, +0.80])
            var autoOpenGo = new GameObject("Trigger_AutoOpenFrontDoor");
            autoOpenGo.transform.SetParent(house, false);
            autoOpenGo.transform.localPosition = new Vector3(3.75f, 1.05f, 0.15f);
            var autoOpenCol = autoOpenGo.AddComponent<BoxCollider>();
            autoOpenCol.size = new Vector3(1.10f, 2.10f, 1.30f);
            autoOpenCol.isTrigger = true;
            var autoOpenComp = autoOpenGo.AddComponent<PrologueDoorAutoOpen>();
            autoOpenComp.Configure(doorComp, doorLock);

            return doorComp;
        }

        private static void BuildFurnitureAndNarrativeMarkers(
            Transform env, PrologueBlockoutUtil.BlockoutPalette pal, PrologueAudioFactory.PrologueAudioLibrary audio,
            PrologueSoFactory.PrologueSoLibrary so, PrologueScene1Director director,
            out Transform mamaTransform, out GameObject sofiInside)
        {
            var props = new GameObject("Furniture_And_Markers").transform;
            props.SetParent(env, false);
            props.localPosition = new Vector3(0f, HouseBaseY, 0f);

            PrologueBlockoutUtil.CreateBox(props, "Bed_Gustavo", new Vector3(1.00f, 0.25f, 6.95f), new Vector3(1.05f, 0.50f, 1.95f), pal.BusSeat);
            PrologueBlockoutUtil.CreateBox(props, "Desk_Gustavo_0p69m", new Vector3(3.00f, 0.345f, 7.30f), new Vector3(1.20f, 0.69f, 0.65f), pal.Accent);

            var bag = new GameObject("INT_MochilaYEspejo_HasMirror");
            bag.transform.SetParent(props, false);
            bag.transform.localPosition = new Vector3(3.00f, 0.69f, 7.30f);
            var bagCol = bag.AddComponent<BoxCollider>();
            bagCol.center = new Vector3(0.08f, 0.21f, 0f);
            bagCol.size = new Vector3(0.56f, 0.42f, 0.36f);
            PrologueBlockoutUtil.CreateBox(bag.transform, "Blockout_Bag", new Vector3(0f, 0.18f, 0f), new Vector3(0.36f, 0.36f, 0.24f), pal.Interactive, false, false);
            var mirrorVis = new GameObject("Mirror_Visual");
            mirrorVis.transform.SetParent(bag.transform, false);
            mirrorVis.transform.localPosition = new Vector3(0.28f, 0.008f, -0.04f);
            PrologueBlockoutUtil.CreateBox(mirrorVis.transform, "Blockout_Mirror", Vector3.zero, new Vector3(0.11f, 0.014f, 0.15f), pal.Wall, false, false);
            var bagSrc = PrologueHudBuilder.AddAudioSource(bag, 1, null, false, false, 0.8f, 1f);
            var mirrorComp = bag.AddComponent<PrologueMirrorInteractable>();
            BuildReflect.SetObj(mirrorComp, "director", director);
            BuildReflect.SetObj(mirrorComp, "mirrorVisual", mirrorVis);
            BuildReflect.SetObj(mirrorComp, "sfxSource", bagSrc);
            BuildReflect.SetObj(mirrorComp, "pickupClip", audio.MirrorPick);
            BuildReflect.SetObj(mirrorComp, "textTable", so.TextTable);
            PrologueBlockoutUtil.CreateLabel(bag.transform, new Vector3(0f, 0.56f, 0f), "[E] MOCHILA / ESPEJO\n(Flag: HasMirror)", pal.LabelFont, 0.05f);

            PrologueBlockoutUtil.CreateBox(props, "Sofa_Sala", new Vector3(1.10f, 0.38f, 1.80f), new Vector3(0.90f, 0.76f, 1.90f), pal.BusSeat);
            PrologueBlockoutUtil.CreateBox(props, "DiningTable_0p75m", new Vector3(5.80f, 0.375f, 2.00f), new Vector3(1.40f, 0.75f, 0.90f), pal.Accent);

            var mamaGo = PrologueBlockoutUtil.CreateCharacterMannequin(props, "NPC_Mama_1p64", new Vector3(5.60f, 0f, 2.40f), -135f, PrologueMetrics.PrologueMotherHeight, pal.Character, pal.LabelFont, "Mamá (1.64 m)", false, true);
            var mamaNpc = mamaGo.AddComponent<PrologueNpcInteractable>();
            BuildReflect.SetEnum(mamaNpc, "role", (int)PrologueNpcRole.Mother);
            BuildReflect.SetObj(mamaNpc, "director", director);
            BuildReflect.SetObj(mamaNpc, "textTable", so.TextTable);
            mamaTransform = mamaGo.transform;

            sofiInside = PrologueBlockoutUtil.CreateCharacterMannequin(props, "NPC_Sofi_1p32", new Vector3(2.65f, 0f, 1.75f), 25f, 1.32f, pal.Character, pal.LabelFont, "Sofi (1.32m)\n(MirrorGivenToSofi)", false, true);
            var sofiNpc = sofiInside.AddComponent<PrologueNpcInteractable>();
            BuildReflect.SetEnum(sofiNpc, "role", (int)PrologueNpcRole.Sofi);
            BuildReflect.SetObj(sofiNpc, "director", director);
            BuildReflect.SetObj(sofiNpc, "textTable", so.TextTable);
        }

        private static GameObject BuildPorchYardAndBusStop(Transform env, PrologueBlockoutUtil.BlockoutPalette pal, PrologueScene1Director director)
        {
            var ext = new GameObject("Porch_And_BusStop").transform;
            ext.SetParent(env, false);

            // Terreno sin solapar House_Floor (Z: -22..0) + Porche (Z: -1.60..0, Y=0.35) + Peldaños 0.175 m continuos
            PrologueBlockoutUtil.CreateBox(ext, "Ground_YardAndStreet", new Vector3(3.75f, -0.05f, -11.0f), new Vector3(36.0f, 0.10f, 22.0f), pal.Desert);
            PrologueBlockoutUtil.CreateBox(ext, "Porch_Elevated_0p35m", new Vector3(3.75f, 0.175f, -0.80f), new Vector3(4.20f, 0.35f, 1.60f), pal.Floor);
            PrologueBlockoutUtil.CreateBox(ext, "Step_2_0p350m", new Vector3(3.75f, 0.175f, -1.75f), new Vector3(1.80f, 0.35f, 0.30f), pal.Floor);
            PrologueBlockoutUtil.CreateBox(ext, "Step_1_0p175m", new Vector3(3.75f, 0.0875f, -2.075f), new Vector3(1.80f, 0.175f, 0.35f), pal.Floor);

            PrologueBlockoutUtil.CreateBox(ext, "Sidewalk_Z-7p5", new Vector3(4.50f, 0.02f, -7.50f), new Vector3(18.0f, 0.04f, 2.00f), pal.Shoulder);
            PrologueBlockoutUtil.CreateBox(ext, "RuralRoad_Asphalt", new Vector3(6.50f, 0.005f, -12.00f), new Vector3(26.0f, 0.01f, 7.00f), pal.Asphalt);

            PrologueBlockoutUtil.BuildBusBlockout(ext, "Bus_Stop_Parked", new Vector3(6.50f, 0f, -9.90f), new Vector3(0f, -90f, 0f), pal, wreckedMode: false, includeOccupants: false);
            PrologueBlockoutUtil.CreateCharacterMannequin(ext, "NPC_Driver_Parked", new Vector3(2.35f, 1.00f, -10.65f), -90f, 1.75f, pal.Character, pal.LabelFont, "Conductor (1.75m)", true);

            PrologueBlockoutUtil.CreateCharacterMannequin(ext, "NPC_Kike_Stop", new Vector3(1.55f, 0f, -7.85f), 160f, 1.52f, pal.Character, pal.LabelFont, "Kike (1.52m)");
            PrologueBlockoutUtil.CreateCharacterMannequin(ext, "NPC_Carlitos_Stop", new Vector3(2.25f, 0f, -7.65f), 175f, 1.44f, pal.Character, pal.LabelFont, "Carlitos (1.44m)");
            GameObject sofiStop = PrologueBlockoutUtil.CreateCharacterMannequin(ext, "NPC_Sofi_Stop", new Vector3(2.95f, 0f, -7.95f), -170f, 1.32f, pal.Character, pal.LabelFont, "Sofi (1.32m)");
            PrologueBlockoutUtil.CreateCharacterMannequin(ext, "NPC_Alexito_Stop", new Vector3(3.60f, 0f, -7.80f), -160f, 1.38f, pal.Character, pal.LabelFont, "Alexito (1.38m)");
            PrologueBlockoutUtil.CreateCharacterMannequin(ext, "NPC_Juanda_Stop", new Vector3(4.30f, 0f, -8.05f), -150f, 1.50f, pal.Character, pal.LabelFont, "Juanda (1.50m)");

            var trg = PrologueBlockoutUtil.CreateBox(ext, "Trigger_BoardBus_ExitPR01", new Vector3(2.30f, 0.90f, -8.35f), new Vector3(1.10f, 1.80f, 0.90f), pal.Trigger, true, false);
            trg.GetComponent<BoxCollider>().isTrigger = true;
            var exitComp = trg.AddComponent<PrologueSceneExitTrigger>();
            BuildReflect.SetEnum(exitComp, "requiredState", (int)PrologueState.Scene1_BoardBus);
            UnityEventTools.AddVoidPersistentListener(exitComp.onValidatedEnter, director.TryBoardBusExit);
            UnityEventTools.AddVoidPersistentListener(exitComp.onBlockedEnter, director.ShowExitBlockedNotice);
            EditorUtility.SetDirty(exitComp);
            PrologueBlockoutUtil.CreateLabel(trg.transform, new Vector3(0f, 1.25f, 0f), "TRIGGER -> PR02_Autobus", pal.LabelFont, 0.06f);

            return sofiStop;
        }
    }
}
#endif
