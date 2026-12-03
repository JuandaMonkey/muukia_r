#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>Objetivos y placeholder de guion para Road y Obregón.</summary>
    public static class Chapter1S3SoFactory
    {
        public const string RoadDir = CH01OutdoorSceneBuilder.RoadDir;
        public const string ObregonDir = CH01OutdoorSceneBuilder.ObregonDir;
        public const string ObregonConfigPath = ObregonDir + "/SO_CH01_04_ObregonConfig.asset";
        public sealed class SoSet
        {
            public ObjectiveDefinitionSO RoadObjective;
            public ObjectiveDefinitionSO ObregonObjective;
            public DialogueSequenceSO NeighborDialogue;
        }

        public static SoSet BuildAll(TextTableSO table)
        {
            BuildReflect.EnsureDir(RoadDir); BuildReflect.EnsureDir(ObregonDir);
            var entries = new List<(string key, string es)>
            {
                ("obj.ch01.s3.road.title", "Continuar el viaje a Ciudad Obregón"),
                ("obj.ch01.s3.road.desc", "Avanza por el tramo de carretera y continúa el recorrido."),
                ("obj.ch01.s4.obregon.title", "Documentar la escena del crimen"),
                ("obj.ch01.s4.obregon.desc", "Registra con la videocámara los elementos visibles del lugar."),
                ("ch01.s4.location", "Fernando Montes de Oca · Ciudad Obregón"),
                ("ch01.s4.victim.pending", "Víctima: [PENDIENTE DE GUION]"),
                ("dlg.ch01.s4.neighbor.pending", "[PENDIENTE DE GUION]"),
                ("speaker.ch01.s4.neighbor.pending", "VECINO [PENDIENTE DE GUION]"),
                ("ui.prompt.continue_scene", "Continuar [E]")
            };
            Chapter1SoFactory.UpsertTextEntries(table, entries);
            var road = Chapter1SoFactory.MakeObjective(RoadDir + "/SO_Objective_CH01_S3_Road.asset",
                "ch01_s3_road_continue", "obj.ch01.s3.road.title", "obj.ch01.s3.road.desc", null, table) as ObjectiveDefinitionSO;
            var obregon = Chapter1SoFactory.MakeObjective(ObregonDir + "/SO_Objective_CH01_S4_Evidence.asset",
                "ch01_s4_document_scene", "obj.ch01.s4.obregon.title", "obj.ch01.s4.obregon.desc", null, table) as ObjectiveDefinitionSO;
            var dialogue = BuildNeighborDialogue(table);
            var config = BuildReflect.LoadOrCreateSO(ObregonConfigPath, "MUUKIA.ObregonSceneConfigSO");
            BuildReflect.SetBool(config, "showVictimPlaceholder", false);
            BuildReflect.SetBool(config, "crimeSiteAccessible", true);
            BuildReflect.SetStr(config, "victimLabelKey", "ch01.s4.victim.pending");
            BuildReflect.SetStr(config, "siteNameKey", "ch01.s4.location");
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssets();
            return new SoSet { RoadObjective = road, ObregonObjective = obregon, NeighborDialogue = dialogue };
        }

        private static DialogueSequenceSO BuildNeighborDialogue(TextTableSO table)
        {
            var dlg = BuildReflect.LoadOrCreateSO(ObregonDir + "/SO_Dialogue_CH01_S4_NeighborPending.asset", "MUUKIA.DialogueSequenceSO") as DialogueSequenceSO;
            dlg.sequenceId = "ch01_s4_neighbor_pending";
            dlg.textTable = table;
            dlg.steps.Clear();
            dlg.steps.Add(new DialogueStep
            {
                stepType = DialogueStepType.Line,
                speakerKey = "speaker.ch01.s4.neighbor.pending",
                textKey = "dlg.ch01.s4.neighbor.pending",
                fallbackSpeaker = "VECINO [PENDIENTE DE GUION]",
                fallbackText = "[PENDIENTE DE GUION]",
                autoAdvance = false
            });
            EditorUtility.SetDirty(dlg);
            return dlg;
        }
    }
}
#endif
