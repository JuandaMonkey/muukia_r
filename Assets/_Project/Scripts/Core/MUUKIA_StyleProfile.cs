using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace MUUKIA
{
    /// <summary>
    /// Perfil maestro de estilo visual de MUUKIA extraído de MainMenu.unity.
    /// Centraliza paleta, fuentes, Skybox, Lighting, Volume Profiles URP, VFX compartidos,
    /// materiales base reutilizables y presupuestos de rendimiento para las sub-fases 5A-5G.
    /// </summary>
    [CreateAssetMenu(fileName = "MUUKIA_StyleProfile", menuName = "MUUKIA/Art/Style Profile")]
    public sealed class MUUKIA_StyleProfile : ScriptableObject
    {
        [Header("Paleta Cromática (Outlast 2 + MainMenu)")]
        [SerializeField] private Color warmAmberLight = new Color(1.00f, 0.76f, 0.50f, 1.00f);
        [SerializeField] private Color ochrePlaster = new Color(0.84f, 0.80f, 0.72f, 1.00f);
        [SerializeField] private Color burntBrownShadow = new Color(0.39f, 0.25f, 0.15f, 1.00f);
        [SerializeField] private Color shadowLiftTint = new Color(0.48f, 0.49f, 0.53f, 1.00f);
        [SerializeField] private Color desertSand = new Color(0.44f, 0.34f, 0.23f, 1.00f);
        [SerializeField] private Color creamUiText = new Color(0.88f, 0.84f, 0.78f, 0.96f);
        [SerializeField] private Color selectionAmberAccent = new Color(0.95f, 0.74f, 0.36f, 1.00f);
        [SerializeField] private Color coolNoiseAccent = new Color(0.11f, 0.15f, 0.22f, 1.00f);
        [SerializeField] private Color supernaturalRedEyes = new Color(1.00f, 0.12f, 0.10f, 1.00f);
        [SerializeField] private Color fogBaseColor = new Color(0.24f, 0.21f, 0.19f, 1.00f);
        [SerializeField] private Color fogWreckColor = new Color(0.31f, 0.24f, 0.18f, 1.00f);

        [Header("Tipografía y UI")]
        [SerializeField] private TMP_FontAsset titleFont;
        [SerializeField] private TMP_FontAsset bodyFont;
        [SerializeField] private Sprite roundedFrameSprite;
        [SerializeField] private Material uiGrungeTitleMaterial;
        [SerializeField] private Material interactableOutlineMaterial;

        [Header("Iluminación Base y Skybox")]
        [SerializeField] private Material sonoraSkyMaterial;
        [SerializeField] private string sharedLightingSettingsPath = "Assets/_Project/Settings/MUUKIA_Casa_LightingSettings.asset";
        [SerializeField] private Color ambientSkyMenu = new Color(0.038f, 0.042f, 0.048f, 1f);
        [SerializeField] private Color ambientEquatorMenu = new Color(0.028f, 0.024f, 0.020f, 1f);
        [SerializeField] private Color ambientGroundMenu = new Color(0.016f, 0.013f, 0.011f, 1f);
        [SerializeField] private Color sunColorMorning = new Color(1.00f, 0.76f, 0.50f, 1f);
        [SerializeField] private float sunIntensityMenu = 2.4f;
        [SerializeField] private float prologueSunAzimuthDeg = 105f;
        [SerializeField] private float prologueSunElevationDeg = 22f;
        [SerializeField] private float bakedLightmapResolution = 12f;
        [SerializeField] private bool bakedAmbientOcclusion = true;

        [Header("Post-Proceso URP (Volume Profiles Compartidos)")]
        [SerializeField] private VolumeProfile mainMenuVolume;
        [SerializeField] private VolumeProfile prologueDayInteriorVolume;
        [SerializeField] private VolumeProfile prologueHighwayVolume;
        [SerializeField] private VolumeProfile prologueWreckVolume;
        [SerializeField] private VolumeProfile supernaturalEventVolume;

        [Header("Librería de Materiales PBR del Prólogo (5B)")]
        [SerializeField] private PrologueMaterialLibrarySO prologueMaterials;

        [Header("VFX Compartidos")]
        [SerializeField] private GameObject sunShaftPrefab;
        [SerializeField] private GameObject dustMotesMenuPrefab;
        [SerializeField] private GameObject dustMotesPixelPrefab;
        [SerializeField] private Material sunShaftMaterial;
        [SerializeField] private Material dustMotesMenuMaterial;
        [SerializeField] private Material dustMotesPixelMaterial;

        [Header("Materiales Base Compartidos del MainMenu")]
        [SerializeField] private Material plasterOchre;
        [SerializeField] private Material concreteBlock;
        [SerializeField] private Material tileFloor;
        [SerializeField] private Material woodDoor;
        [SerializeField] private Material woodDark;
        [SerializeField] private Material metalRust;
        [SerializeField] private Material patioDirt;
        [SerializeField] private Material concretePatio;
        [SerializeField] private Material windowGlass;
        [SerializeField] private Material windowBlinds;
        [SerializeField] private Material foliageDesert;
        [SerializeField] private Material mesquiteBark;
        [SerializeField] private Material desertRidge;
        [SerializeField] private Material emissiveBulb;
        [SerializeField] private Material emissiveRedLed;

        [Header("Cámara y Presupuestos de Rendimiento")]
        [SerializeField] private float menuCameraFov = 44f;
        [SerializeField] private float gameplayCameraFov = 60f;
        [SerializeField] private int targetFps = 60;
        [SerializeField] private int maxVisibleTrianglesBudget = 250000;
        [SerializeField] private int maxDrawCallsBudget = 300;

        public Color WarmAmberLight => warmAmberLight;
        public Color OchrePlaster => ochrePlaster;
        public Color BurntBrownShadow => burntBrownShadow;
        public Color ShadowLiftTint => shadowLiftTint;
        public Color DesertSand => desertSand;
        public Color CreamUiText => creamUiText;
        public Color SelectionAmberAccent => selectionAmberAccent;
        public Color CoolNoiseAccent => coolNoiseAccent;
        public Color SupernaturalRedEyes => supernaturalRedEyes;
        public Color FogBaseColor => fogBaseColor;
        public Color FogWreckColor => fogWreckColor;

        public TMP_FontAsset TitleFont => titleFont;
        public TMP_FontAsset BodyFont => bodyFont;
        public Sprite RoundedFrameSprite => roundedFrameSprite;
        public Material UiGrungeTitleMaterial => uiGrungeTitleMaterial;
        public Material InteractableOutlineMaterial => interactableOutlineMaterial;

        public Material SonoraSkyMaterial => sonoraSkyMaterial;
        public string SharedLightingSettingsPath => sharedLightingSettingsPath;
        public Color AmbientSkyMenu => ambientSkyMenu;
        public Color AmbientEquatorMenu => ambientEquatorMenu;
        public Color AmbientGroundMenu => ambientGroundMenu;
        public Color SunColorMorning => sunColorMorning;
        public float SunIntensityMenu => sunIntensityMenu;
        public float PrologueSunAzimuthDeg => prologueSunAzimuthDeg;
        public float PrologueSunElevationDeg => prologueSunElevationDeg;
        public float BakedLightmapResolution => bakedLightmapResolution;
        public bool BakedAmbientOcclusion => bakedAmbientOcclusion;

        public VolumeProfile MainMenuVolume => mainMenuVolume;
        public VolumeProfile PrologueDayInteriorVolume => prologueDayInteriorVolume;
        public VolumeProfile PrologueHighwayVolume => prologueHighwayVolume;
        public VolumeProfile PrologueWreckVolume => prologueWreckVolume;
        public VolumeProfile SupernaturalEventVolume => supernaturalEventVolume;
        public PrologueMaterialLibrarySO PrologueMaterials => prologueMaterials;

        public GameObject SunShaftPrefab => sunShaftPrefab;
        public GameObject DustMotesMenuPrefab => dustMotesMenuPrefab;
        public GameObject DustMotesPixelPrefab => dustMotesPixelPrefab;
        public Material SunShaftMaterial => sunShaftMaterial;
        public Material DustMotesMenuMaterial => dustMotesMenuMaterial;
        public Material DustMotesPixelMaterial => dustMotesPixelMaterial;

        public Material PlasterOchre => plasterOchre;
        public Material ConcreteBlock => concreteBlock;
        public Material TileFloor => tileFloor;
        public Material WoodDoor => woodDoor;
        public Material WoodDark => woodDark;
        public Material MetalRust => metalRust;
        public Material PatioDirt => patioDirt;
        public Material ConcretePatio => concretePatio;
        public Material WindowGlass => windowGlass;
        public Material WindowBlinds => windowBlinds;
        public Material FoliageDesert => foliageDesert;
        public Material MesquiteBark => mesquiteBark;
        public Material DesertRidge => desertRidge;
        public Material EmissiveBulb => emissiveBulb;
        public Material EmissiveRedLed => emissiveRedLed;

        public float MenuCameraFov => menuCameraFov;
        public float GameplayCameraFov => gameplayCameraFov;
        public int TargetFps => targetFps;
        public int MaxVisibleTrianglesBudget => maxVisibleTrianglesBudget;
        public int MaxDrawCallsBudget => maxDrawCallsBudget;

        public void SetTypographyAndUi(
            TMP_FontAsset title, TMP_FontAsset body, Sprite frame, Material grungeTitle, Material outlineMat)
        {
            titleFont = title;
            bodyFont = body;
            roundedFrameSprite = frame;
            uiGrungeTitleMaterial = grungeTitle;
            interactableOutlineMaterial = outlineMat;
        }

        public void SetLightingAndVolumes(
            Material skyMat, string lightingSettingsAssetPath,
            VolumeProfile menuVol, VolumeProfile dayInteriorVol, VolumeProfile highwayVol,
            VolumeProfile wreckVol, VolumeProfile supernaturalVol)
        {
            sonoraSkyMaterial = skyMat;
            if (!string.IsNullOrEmpty(lightingSettingsAssetPath))
                sharedLightingSettingsPath = lightingSettingsAssetPath;
            mainMenuVolume = menuVol;
            prologueDayInteriorVolume = dayInteriorVol;
            prologueHighwayVolume = highwayVol;
            prologueWreckVolume = wreckVol;
            supernaturalEventVolume = supernaturalVol;
        }

        public void SetSharedVfx(
            GameObject sunShaft, GameObject dustMenu, GameObject dustPixel,
            Material shaftMat, Material dustMenuMat, Material dustPixelMat)
        {
            sunShaftPrefab = sunShaft;
            dustMotesMenuPrefab = dustMenu;
            dustMotesPixelPrefab = dustPixel;
            sunShaftMaterial = shaftMat;
            dustMotesMenuMaterial = dustMenuMat;
            dustMotesPixelMaterial = dustPixelMat;
        }

        public void SetBaseMaterials(
            Material plaster, Material block, Material tile, Material doorWood, Material darkWood,
            Material rust, Material dirt, Material patio, Material glass, Material blinds,
            Material foliage, Material bark, Material ridge, Material bulb, Material redLed)
        {
            plasterOchre = plaster;
            concreteBlock = block;
            tileFloor = tile;
            woodDoor = doorWood;
            woodDark = darkWood;
            metalRust = rust;
            patioDirt = dirt;
            concretePatio = patio;
            windowGlass = glass;
            windowBlinds = blinds;
            foliageDesert = foliage;
            mesquiteBark = bark;
            desertRidge = ridge;
            emissiveBulb = bulb;
            emissiveRedLed = redLed;
        }

        public void SetPrologueMaterialLibrary(PrologueMaterialLibrarySO lib)
        {
            prologueMaterials = lib;
        }
    }
}
