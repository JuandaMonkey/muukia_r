# MUUKIA — Guía de Estilo Visual (`ART_STYLE_GUIDE.md`)

> **Biblia visual única:** extraída íntegramente de la escena `Assets/_Project/Scenes/MainMenu/MainMenu.unity` y sus builders asociados (`MainMenuSceneBuilder.cs`, `LightingSetup.cs`, `MaterialFactory.cs`, `TextureFactory.cs`, `MeshFactory.cs`, `PrefabFactory_House.cs`, `PrefabFactory_Props.cs`, `UIBuilderUtil.cs`, `MainMenuCinematicCamera.cs`).
> Ninguna sub-fase del Prólogo (5A–5G) puede romper medidas, colliders, rutas jugables (`CapsuleCast`), triggers o flujo lineal (`PR01 → PR02 → PR03 → CH01`).

---

## 1. Identidad Visual Global (Outlast 2 + `MainMenu`)

- **Estética general:** *found-footage* granuloso en primera persona con estética survival horror de alto contraste, sombras profundas marrón-azuladas casi negras, luz dura direccional de mañana sonorense entrando en ángulos bajos, haces volumétricos falsos por ventanas con persianas y motas de polvo en suspensión.
- **Atmósfera narrativa:** México rural (Sonora — carretera desértica y hogar modesto y cuidado en el flashback). Sin gore explícito ni cuerpos visibles; la tensión nace de luz, contraste, encuadre, sonido e insinuación sobrenatural.
- **Lenguaje de contraste:** paleta cálida desaturada (ocre, ámbar, ladrillo/adobe y marrón quemado) reservando acentos fríos únicamente para penumbra/cielo cenital/ruido ambiental y rojo emisivo intenso para el clímax sobrenatural (ojos del Danzante Yaqui).

---

## 2. Paleta Cromática Oficial

| Token en `MUUKIA_StyleProfile` | Color sRGB (`Color`) | Hex aprox. | Uso canon |
| :--- | :--- | :--- | :--- |
| `warmAmberLight` | `(1.00, 0.76, 0.50, 1.00)` | `#FFC280` | Sol direccional bajo entrando por ventanas/persianas |
| `ochrePlaster` | `(0.84, 0.80, 0.72, 1.00)` | `#D6CCB8` | Enlucido exterior/interior principal (`M_Arch_PlasterOchre`) |
| `burntBrownShadow` | `(0.39, 0.25, 0.15, 1.00)` | `#634026` | Madera gastada, sombras cálidas interiores (`TEX_Wood_Worn`) |
| `shadowLiftTint` | `(0.48, 0.49, 0.53, 1.00)` | `#7A7D87` | Matiz marrón-azulado de sombras en `LiftGammaGain` |
| `desertSand` | `(0.44, 0.34, 0.23, 1.00)` | `#70573B` | Tierra/arena de Sonora (`M_Arch_PatioDirt`) |
| `creamUiText` | `(0.88, 0.84, 0.78, 0.96)` | `#E0D6C7` | Títulos, subtítulos y prompts HUD |
| `selectionAmberAccent` | `(0.95, 0.74, 0.36, 1.00)` | `#F2BD5C` | Contorno redondeado activo en menús e indicadores clave |
| `coolNoiseAccent` | `(0.11, 0.15, 0.22, 1.00)` | `#1C2638` | Cenit del cielo y sombras ambientales frías (`_ZenithColor`) |
| `supernaturalRedEyes` | `(1.00, 0.12, 0.10, 1.00)` | `#FF1F1A` | Emisión ocular del Danzante Yaqui (clímax PR03) |
| `fogBaseColor` | `(0.24, 0.21, 0.19, 1.00)` | `#3D3630` | Neblina atmosférica compartida en `MainMenu`, `PR01`, `PR02` |
| `fogWreckColor` | `(0.31, 0.24, 0.18, 1.00)` | `#4F3D2E` | Neblina/polvo denso anaranjado tras el choque en `PR03` |

---

## 3. Shaders, Texturas y Materiales Base Extraídos del `MainMenu`

### 3.1 Shaders personalizados (`Assets/_Project/Art/Shaders/`)
| Shader Name | Archivo | Pipeline / Uso |
| :--- | :--- | :--- |
| `MUUKIA/Art/DecaySurface` | `MUUKIA_DecayLit.shader` | URP Forward+ Lit + `MaskMap` (`R:Metal G:AO B:Height A:Smooth`) + `DecayMask` (`R:Dirt G:Rust B:Mold`) + `Triplanar Grunge` + `_EMISSION` + GPU Instancing / SRP Batcher |
| `MUUKIA/VFX/SunShaftAdditive` | `MUUKIA_SunShaftAdditive.shader` | Haz solar volumétrico falso (`Blend SrcAlpha One`, `Cull Off`, `ZWrite Off`, deriva vertical con `_ScrollSpeed`) |
| `MUUKIA/Env/SonoraSky` | `MUUKIA_SonoraSky.shader` | Skybox procedural con gradiente zenit-horizonte empatado con fog (`_FogMatchColor`), halo solar (`_MainLightPosition`) y nubes FBM |
| `MUUKIA/UI/GrungeTitle` | `MUUKIA_GrungeTitle.shader` | Título erosionado `MUUKIA` sobre TMP SDF |
| `MUUKIA/UI/InteractableOutline` | `MUUKIA_InteractableOutline.shader` | Borde Fresnel sutil para objetos interactuables |

### 3.2 Materiales base reutilizados desde `MaterialFactory`
| Material | Ruta `.mat` | Color Base | Metallic | Smoothness | Tiling |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `PlasterOchre` | `Assets/_Project/Art/Materials/Architecture/M_Arch_PlasterOchre.mat` | `(0.84, 0.80, 0.72)` | `0.00` | `0.22` | `2 × 2` |
| `ConcreteBlock` | `Assets/_Project/Art/Materials/Architecture/M_Arch_ConcreteBlock.mat` | `(0.78, 0.74, 0.68)` | `0.00` | `0.24` | `2 × 2` |
| `TileFloor` | `Assets/_Project/Art/Materials/Architecture/M_Arch_TileFloor.mat` | `(0.82, 0.78, 0.72)` | `0.00` | `0.50` | `3 × 3` |
| `WoodDoor` | `Assets/_Project/Art/Materials/Architecture/M_Arch_WoodDoor.mat` | `(0.72, 0.58, 0.44)` | `0.00` | `0.42` | `1 × 1` |
| `WoodDark` | `Assets/_Project/Art/Materials/Props/M_Prop_WoodDark.mat` | `(0.55, 0.42, 0.30)` | `0.00` | `0.38` | `1 × 1` |
| `MetalRustCorrugated` | `Assets/_Project/Art/Materials/Architecture/M_Arch_MetalRust.mat` | `(0.68, 0.62, 0.56)` | `1.0 (0.60)` | `0.32` | `3 × 2` |
| `PatioDirt` | `Assets/_Project/Art/Materials/Architecture/M_Arch_PatioDirt.mat` | `(0.82, 0.76, 0.68)` | `0.00` | `0.10` | `5 × 5` |
| `ConcretePatio` | `Assets/_Project/Art/Materials/Architecture/M_Arch_ConcretePatio.mat` | `(0.80, 0.78, 0.73)` | `0.00` | `0.24` | `3 × 3` |
| `WindowGlass` | `Assets/_Project/Art/Materials/Architecture/M_Arch_WindowGlass.mat` | `(0.84, 0.88, 0.87, 0.22)` | `0.00` | `0.92` | `1 × 1` |
| `WindowBlinds` | `Assets/_Project/Art/Materials/Props/M_Prop_WindowBlinds.mat` | `(0.80, 0.78, 0.73)` | `0.00` | `0.54` | `1 × 1` |
| `FoliageDesert` | `Assets/_Project/Art/Materials/Props/M_Prop_AgaveDesert.mat` | `(0.32, 0.42, 0.28)` | `0.00` | `0.24` | `1 × 1` |
| `MesquiteBark` | `Assets/_Project/Art/Materials/Props/M_Prop_MesquiteBark.mat` | `(0.38, 0.30, 0.22)` | `0.00` | `0.18` | `2 × 2` |
| `DesertRidge` | `Assets/_Project/Art/Materials/Architecture/M_Arch_DesertRidge.mat` | `(0.62, 0.54, 0.45)` | `0.00` | `0.08` | `18 × 10` |
| `EmissiveBulb` | `Assets/_Project/Art/Materials/Props/M_Prop_EmissiveBulb.mat` | `(0.95, 0.84, 0.62)` + Emisivo `(2.20, 1.76, 1.06)` | `0.00` | `0.65` | — |
| `EmissiveRedLED` | `Assets/_Project/Art/Materials/Props/M_Prop_RedLED.mat` | `(0.75, 0.08, 0.08)` + Emisivo `(3.00, 0.36, 0.30)` | `0.00` | `0.65` | — |

### 3.3 Estándar PBR y Librería del Prólogo (Sub-fase 5B)
- **Canales base:** `Albedo` (`sRGB`, PNG `512×512`), `Normal` (Tangent Space `TextureImporterType.NormalMap`), `MaskMap` (`Linear`: `R=Metallic`, `G=AO`, `B=Height`, `A=Smoothness`), `DecayMask` (`Linear`: `R=Dirt`, `G=Rust`, `B=Mold`).
- **Variación anti-repetición:** `TEX_PR_TriplanarGrunge.png` en `_GrungeMap` (muestreo world-space triplanar en `MUUKIA/Art/DecaySurface`) + `GPU Instancing` activado (`enableInstancing = true`) + compatibilidad SRP Batcher.
- **Librería centralizada:** `Assets/_Project/Settings/Art/Prologue_MaterialLibrary.asset` ([PrologueMaterialLibrarySO.cs](file:///c:/Users/USER/muukia/Assets/_Project/Scripts/Core/PrologueMaterialLibrarySO.cs)), enlazada en `MUUKIA_StyleProfile`:
  - **13 pares Base (PR01/PR02) + Variante Dañada/Ceniza (PR03):** `BrickAdobePlaster`, `TileFloor`, `WoodDarkWorn`, `PaintedMetalRust`, `BusVinylSeat`, `BusRubberFloor`, `AsphaltRoad`, `SonoraDirtStone`, `GasStationSheet`, `PedestalConcrete`, `YaquiStatueStone`, `FabricCanvas`, `YaquiCeremonialCloth`.
  - **6 materiales especiales:** `Glass_Clean`, `Glass_Dirty`, `Glass_Shattered` (telaraña radial + normal map), `Mirror_Reflective` (`Metallic 0.98`, `Smoothness 0.96`), `DryOilStain` (aceite/combustible seco sin sangre) y `Dancer_RedEyes` (`_EMISSION` rojo intenso `4.0x`).

---

## 4. Iluminación, Skybox y Post-Proceso (URP Volume Profiles)

### 4.1 Configuración base del `MainMenu` (`LightingSetup.ApplyMenuLighting`)
- **Skybox:** `Assets/_Project/Art/Materials/M_Sky_SonoraMorning.mat` (`MUUKIA/Env/SonoraSky`, `_ZenithColor (0.11, 0.15, 0.22)`, `_HorizonColor (0.62, 0.46, 0.31)`, `_FogMatchColor (0.24, 0.21, 0.19)`, `_SunTint (1.0, 0.78, 0.48)`).
- **Luz ambiental (`AmbientMode.Trilight`):** Sky `(0.038, 0.042, 0.048)`, Equator `(0.028, 0.024, 0.020)`, Ground `(0.016, 0.013, 0.011)`.
- **Niebla:** `ExponentialSquared`, color `(0.24, 0.21, 0.19)`, densidad `0.016` (`0.011` en interior amplio).
- **Sol Direccional (`Sun_Sonora_Morning`):** rot `(24°, 192°, 0°)` en MainMenu, color `(1.00, 0.76, 0.50)`, intensidad `2.4`, `LightShadows.Soft`, `shadowStrength = 0.92`, `shadowBias = 0.02`, `shadowNormalBias = 0.25`.
- **Probes y Lightmapping (`MUUKIA_Casa_LightingSettings.asset`):** `bakedGI = true`, `realtimeGI = false`, `lightmapResolution = 12`, `ao = true`; `ReflectionProbe` en `Realtime / OnAwake`, `boxProjection = true`, `intensity = 0.55–0.65`; `LightProbeGroup` distribuidos en malla `0.45 m / 2.05 m`.
- **Dirección solar del Prólogo (Sub-fase 5D):** mañana temprana en `PR01_Casa` / `PR02_Autobus` con elevación `~22°` y azimut `~105°` para proyectar franjas largas por ventanas/persianas; `PR03_Restos` con bruma naranja-ceniza más densa (`~0.019`).

### 4.2 Perfiles URP (`VolumeProfile`) — Sub-assets persistidos con `AssetDatabase.AddObjectToAsset`
> **Nota técnica:** se corrigió `LightingSetup.CreateVolume` para persistir los `VolumeComponent` dentro del `.asset` de `VP_MainMenu.asset` (evitando referencias nulas).

| Perfil | Ruta `.asset` | PostExposure | Contrast | Saturation | Vignette | FilmGrain | Bloom | DoF / Chromatic / MotionBlur |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `VP_MainMenu` | `Assets/_Project/Settings/Lighting/VP_MainMenu.asset` | `0.05` | `+14` | `-14` | `0.44` | `Thin1` `0.36` | `0.28` @ `1.05` | Bokeh `3.1m` `f/4.2` `42mm` |
| `VP_PR_DayInterior` | `Assets/_Project/Settings/Rendering/Prologue/VP_PR_DayInterior.asset` | `0.06` | `+14` | `-14` | `0.34` | `Thin1` `0.26` | `0.24` @ `1.05` | DoF off, Chrom `0.02`, MB `0.15` |
| `VP_PR_HighwayDay` | `Assets/_Project/Settings/Rendering/Prologue/VP_PR_HighwayDay.asset` | `0.08` | `+16` | `-12` | `0.35` | `Thin1` `0.24` | `0.26` @ `1.05` | DoF off (activo en choque), Chrom `0.03`, MB `0.18` |
| `VP_PR_WreckDust` | `Assets/_Project/Settings/Rendering/Prologue/VP_PR_WreckDust.asset` | `-0.04` | `+18` | `-24` | `0.38` | `Medium1` `0.30` | `0.30` @ `1.02` | DoF off (activo al despertar), Chrom `0.04`, MB `0.16` |
| `VP_PR_SupernaturalEvent` | `Assets/_Project/Settings/Rendering/Prologue/VP_PR_SupernaturalEvent.asset` | `-0.18` | `+24` | `-58` | `0.58` | `Medium1` `0.42` | `0.38` @ `0.95` | Gaussian DoF ON, Chrom `0.48`, MB `0.22` |

Todos incluyen `TonemappingMode.ACES` y `LiftGammaGain` cálido-marronoso en sombras (`lift ≈ (-0.02, -0.015, 0.01, -0.02)`).

---

## 5. VFX Compartidos Extraídos del `MainMenu`

1. **Haz de luz volumétrico falso (`PF_VFX_Shared_SunShaft.prefab`):**
   - Malla: `MESH_SunShaftCone.asset` (dos quads cruzados longitudinalmente, sección inicial `1.20 × 1.10 m` → final `2.70 × 2.30 m`, alcance `4.20 m`).
   - Material: `M_VFX_SunShaft.mat` (`MUUKIA/VFX/SunShaftAdditive`, tint `(0.98, 0.86, 0.64, 0.15)`, `_Softness = 1.85`, `_ScrollSpeed = 0.025`). Sin sombras ni colliders.
2. **Partículas de polvo cuadrado/pixelado (`PF_VFX_Shared_DustMotes_Pixel.prefab`):**
   - Derivado de `PF_VFX_DustMotes.prefab` del menú (`ParticleSystem`: `Box (2.2, 1.8, 2.2)`, `maxParticles = 60`, `startLifetime = 8 s`, `startSpeed = 0.04 m/s`, `startSize = 0.018–0.032 m`, color `(1.0, 0.92, 0.76, 0.34)`).
   - Textura propia `TEX_VFX_DustMote_Square.png` (`16 × 16`, `FilterMode.Point`) con material aditivo `M_VFX_DustMote_Square.mat` (`URP/Particles/Unlit`), conservando silueta cuadrada retro PS2/found-footage del menú.

---

## 6. Tipografía, UI y Cámara

- **Títulos / Capítulos:** `Assets/_Project/Art/Materials/Fonts/CrimsonText-Regular SDF.asset` (serif + `M_UI_GrungeTitle` en `MainMenu`). Tamaño menú: `72 pt`, tracking `14`, color `(0.88, 0.84, 0.78, 0.96)`.
- **UI, Botones y Subtítulos:** `Assets/_Project/Art/Materials/Fonts/RobotoMono-Regular SDF.asset` (monoespaciada crema `#E0D6C7`, sombra negra `0.85` alfa para legibilidad, marcos `TEX_UI_RoundedFrame` 9-slice en botones/Opciones).
- **Canvas:** `ScreenSpaceOverlay`, `CanvasScaler.ScaleWithScreenSize` (`1280 × 720`, `matchWidthOrHeight = 0.5`).
- **Cámara Menú:** `FOV 44°`, `MainMenuCinematicCamera` (`translationAmount = 0.04`, `rotationAmount = 0.6`, variación solar `2.0–2.4`).
- **Cámara Gameplay Prólogo:** `FOV 60°` normal, head bob y sway sutiles (`PrologueHeadBob` / animación en 5E), FOV dinámico y shake en impacto (`PrologueEffectsController`), camcorder deshabilitado en todo el Prólogo.

---

## 7. Escalas Métricas, Cultura y Presupuestos de Rendimiento

- **Escala oficial:** `1 u = 1 m` (altura Gustavo joven `1.48 m`, ojos `1.36 m`, agachado `0.90 m`, gateo `0.64 m`, radio cápsula `0.24 m`, piso interior casa `Y = 0.35 m`, ancho bus `2.60 m`).
- **Representación cultural (Danzante Yaqui del Venado):** tratamiento digno, fiel y no caricaturesco. Silueta ceremonial (`6.50 m` sobre pedestal `2.0 × 1.2 × 2.0` en `PR02` con pivote de caída en `(6.20, 1.20, 300)` y figura distante viva en `PR03`): cabeza de venado sobre la cabeza, pañuelo cubriendo el rostro, torso con cinta cruzada, falda blanca, coyoleras/tenábaris en piernas y sonajas (*sena*) en manos; legibilidad de alto contraste a `300 m`.
- **Presupuestos por escena (`60 FPS` en PC medio):**
  - Triángulos visibles: **`< 250,000`**
  - Draw calls: **`< 300`**
  - `MUUKIA/Art/DecaySurface` con `enableInstancing = true`, compatibilidad SRP Batcher, LOD en props complejos, Occlusion Culling en interiores/carretera, `0` materiales rosas y `0` Missing Scripts.

---

## 8. Assets Centralizados en Sub-fase 5A

- Guía visual: `Assets/_Project/Docs/ART_STYLE_GUIDE.md`
- Perfil maestro Runtime: `Assets/_Project/Scripts/Core/MUUKIA_StyleProfile.cs` → `Assets/_Project/Settings/Art/MUUKIA_StyleProfile.asset`
- Builder de estilo compartido: `Assets/_Project/Scripts/Editor/Build/Prologue/PrologueArtStyleBuilder.cs`
- Perfiles URP Prólogo: `Assets/_Project/Settings/Rendering/Prologue/VP_PR_*.asset`
- VFX compartidos: `Assets/_Project/Prefabs/VFX/Shared/PF_VFX_Shared_SunShaft.prefab` y `PF_VFX_Shared_DustMotes_Pixel.prefab`

- Librería PBR Prólogo (5B): `Assets/_Project/Settings/Art/Prologue_MaterialLibrary.asset` (`32` materiales, `13` pares base/ceniza + `6` especiales)
- Builders 3D visuales (5C): `PrologueArtPassUtil.cs`, `PrologueBusVisualBuilder.cs`, `PrologueYaquiDancerVisualBuilder.cs`, `PrologueArtPassScene1Builder.cs`, `PrologueArtPassScene2And3Builder.cs` (integrados en `MUUKIA/Build/Construir Juego`, todo visual en `Visual_*` sin colliders ni alterar rutas de blockout)

### Hoja de ruta de sub-fases
`[5A Completada]` → `[5B Completada]` → `[5C Completada]` → `5D Iluminación, bake y VFX` → `5E Animaciones y cutscenes` → `5F Audio y mezcla` → `5G QA Final y PROLOGUE_ART_PASS_REPORT.md`
