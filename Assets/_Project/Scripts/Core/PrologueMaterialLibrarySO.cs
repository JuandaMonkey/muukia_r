using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Librería central de materiales PBR procedurales para el Prólogo (Sub-fase 5B).
    /// Incluye materiales base para PR01/PR02 y variantes dañadas/ceniza para PR03_Restos,
    /// además de vidrios, espejo portátil, mancha seca de aceite y emisión sobrenatural.
    /// </summary>
    [CreateAssetMenu(fileName = "Prologue_MaterialLibrary", menuName = "MUUKIA/Art/Prologue Material Library")]
    public sealed class PrologueMaterialLibrarySO : ScriptableObject
    {
        [Header("Materiales Base Prólogo (PR01/PR02)")]
        [SerializeField] private Material brickAdobePlaster;
        [SerializeField] private Material tileFloor;
        [SerializeField] private Material woodDarkWorn;
        [SerializeField] private Material paintedMetalRust;
        [SerializeField] private Material busVinylSeat;
        [SerializeField] private Material busRubberFloor;
        [SerializeField] private Material asphaltRoad;
        [SerializeField] private Material sonoraDirtStone;
        [SerializeField] private Material gasStationSheet;
        [SerializeField] private Material pedestalConcrete;
        [SerializeField] private Material yaquiStatueStone;
        [SerializeField] private Material fabricCanvas;
        [SerializeField] private Material yaquiCeremonialCloth;

        [Header("Variantes Dañadas / Ceniza (PR03_Restos)")]
        [SerializeField] private Material brickAdobePlasterDamaged;
        [SerializeField] private Material tileFloorDamaged;
        [SerializeField] private Material woodDarkWornDamaged;
        [SerializeField] private Material paintedMetalRustDamaged;
        [SerializeField] private Material busVinylSeatDamaged;
        [SerializeField] private Material busRubberFloorDamaged;
        [SerializeField] private Material asphaltRoadDamaged;
        [SerializeField] private Material sonoraDirtStoneDamaged;
        [SerializeField] private Material gasStationSheetDamaged;
        [SerializeField] private Material pedestalConcreteDamaged;
        [SerializeField] private Material yaquiStatueStoneDamaged;
        [SerializeField] private Material fabricCanvasDamaged;
        [SerializeField] private Material yaquiCeremonialClothDamaged;

        [Header("Vidrios, Espejo y Detalles Especiales")]
        [SerializeField] private Material glassClean;
        [SerializeField] private Material glassDirty;
        [SerializeField] private Material glassShattered;
        [SerializeField] private Material mirrorReflective;
        [SerializeField] private Material dryOilStain;
        [SerializeField] private Material dancerRedEyesEmissive;

        public Material BrickAdobePlaster => brickAdobePlaster;
        public Material TileFloor => tileFloor;
        public Material WoodDarkWorn => woodDarkWorn;
        public Material PaintedMetalRust => paintedMetalRust;
        public Material BusVinylSeat => busVinylSeat;
        public Material BusRubberFloor => busRubberFloor;
        public Material AsphaltRoad => asphaltRoad;
        public Material SonoraDirtStone => sonoraDirtStone;
        public Material GasStationSheet => gasStationSheet;
        public Material PedestalConcrete => pedestalConcrete;
        public Material YaquiStatueStone => yaquiStatueStone;
        public Material FabricCanvas => fabricCanvas;
        public Material YaquiCeremonialCloth => yaquiCeremonialCloth;

        public Material BrickAdobePlasterDamaged => brickAdobePlasterDamaged;
        public Material TileFloorDamaged => tileFloorDamaged;
        public Material WoodDarkWornDamaged => woodDarkWornDamaged;
        public Material PaintedMetalRustDamaged => paintedMetalRustDamaged;
        public Material BusVinylSeatDamaged => busVinylSeatDamaged;
        public Material BusRubberFloorDamaged => busRubberFloorDamaged;
        public Material AsphaltRoadDamaged => asphaltRoadDamaged;
        public Material SonoraDirtStoneDamaged => sonoraDirtStoneDamaged;
        public Material GasStationSheetDamaged => gasStationSheetDamaged;
        public Material PedestalConcreteDamaged => pedestalConcreteDamaged;
        public Material YaquiStatueStoneDamaged => yaquiStatueStoneDamaged;
        public Material FabricCanvasDamaged => fabricCanvasDamaged;
        public Material YaquiCeremonialClothDamaged => yaquiCeremonialClothDamaged;

        public Material GlassClean => glassClean;
        public Material GlassDirty => glassDirty;
        public Material GlassShattered => glassShattered;
        public Material MirrorReflective => mirrorReflective;
        public Material DryOilStain => dryOilStain;
        public Material DancerRedEyesEmissive => dancerRedEyesEmissive;

        public void AssignAll(
            Material brick, Material brickDmg,
            Material tile, Material tileDmg,
            Material wood, Material woodDmg,
            Material metal, Material metalDmg,
            Material vinyl, Material vinylDmg,
            Material rubber, Material rubberDmg,
            Material asphalt, Material asphaltDmg,
            Material dirt, Material dirtDmg,
            Material sheet, Material sheetDmg,
            Material pedestal, Material pedestalDmg,
            Material statue, Material statueDmg,
            Material canvas, Material canvasDmg,
            Material cloth, Material clothDmg,
            Material gClean, Material gDirty, Material gShattered,
            Material mirror, Material oil, Material redEyes)
        {
            brickAdobePlaster = brick; brickAdobePlasterDamaged = brickDmg;
            tileFloor = tile; tileFloorDamaged = tileDmg;
            woodDarkWorn = wood; woodDarkWornDamaged = woodDmg;
            paintedMetalRust = metal; paintedMetalRustDamaged = metalDmg;
            busVinylSeat = vinyl; busVinylSeatDamaged = vinylDmg;
            busRubberFloor = rubber; busRubberFloorDamaged = rubberDmg;
            asphaltRoad = asphalt; asphaltRoadDamaged = asphaltDmg;
            sonoraDirtStone = dirt; sonoraDirtStoneDamaged = dirtDmg;
            gasStationSheet = sheet; gasStationSheetDamaged = sheetDmg;
            pedestalConcrete = pedestal; pedestalConcreteDamaged = pedestalDmg;
            yaquiStatueStone = statue; yaquiStatueStoneDamaged = statueDmg;
            fabricCanvas = canvas; fabricCanvasDamaged = canvasDmg;
            yaquiCeremonialCloth = cloth; yaquiCeremonialClothDamaged = clothDmg;
            glassClean = gClean; glassDirty = gDirty; glassShattered = gShattered;
            mirrorReflective = mirror; dryOilStain = oil; dancerRedEyesEmissive = redEyes;
        }

        /// <summary>
        /// Devuelve la variante dañada/ceniza para PR03 correspondiente a un material base.
        /// </summary>
        public Material GetDamagedVariant(Material baseMat)
        {
            if (baseMat == null) return null;
            if (baseMat == brickAdobePlaster) return brickAdobePlasterDamaged;
            if (baseMat == tileFloor) return tileFloorDamaged;
            if (baseMat == woodDarkWorn) return woodDarkWornDamaged;
            if (baseMat == paintedMetalRust) return paintedMetalRustDamaged;
            if (baseMat == busVinylSeat) return busVinylSeatDamaged;
            if (baseMat == busRubberFloor) return busRubberFloorDamaged;
            if (baseMat == asphaltRoad) return asphaltRoadDamaged;
            if (baseMat == sonoraDirtStone) return sonoraDirtStoneDamaged;
            if (baseMat == gasStationSheet) return gasStationSheetDamaged;
            if (baseMat == pedestalConcrete) return pedestalConcreteDamaged;
            if (baseMat == yaquiStatueStone) return yaquiStatueStoneDamaged;
            if (baseMat == fabricCanvas) return fabricCanvasDamaged;
            if (baseMat == yaquiCeremonialCloth) return yaquiCeremonialClothDamaged;
            if (baseMat == glassClean || baseMat == glassDirty) return glassShattered;
            return baseMat;
        }

        /// <summary>
        /// Lista todos los slots declarados para auditoría automática de materiales nulos o rosas.
        /// </summary>
        public List<Material> GetAllMaterials()
        {
            return new List<Material>(32)
            {
                brickAdobePlaster, brickAdobePlasterDamaged,
                tileFloor, tileFloorDamaged,
                woodDarkWorn, woodDarkWornDamaged,
                paintedMetalRust, paintedMetalRustDamaged,
                busVinylSeat, busVinylSeatDamaged,
                busRubberFloor, busRubberFloorDamaged,
                asphaltRoad, asphaltRoadDamaged,
                sonoraDirtStone, sonoraDirtStoneDamaged,
                gasStationSheet, gasStationSheetDamaged,
                pedestalConcrete, pedestalConcreteDamaged,
                yaquiStatueStone, yaquiStatueStoneDamaged,
                fabricCanvas, fabricCanvasDamaged,
                yaquiCeremonialCloth, yaquiCeremonialClothDamaged,
                glassClean, glassDirty, glassShattered,
                mirrorReflective, dryOilStain, dancerRedEyesEmissive
            };
        }
    }
}
