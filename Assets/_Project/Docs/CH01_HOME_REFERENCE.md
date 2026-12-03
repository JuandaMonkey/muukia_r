# MUUKIA — Estándar de Referencia V1 (`CH01_HOME_REFERENCE.md`)

**Escena de referencia:** `CH01_01_Home` (`Assets/_Project/Scenes/Chapter1/CH01_01_Home/CH01_01_Home.unity`)  
**Capturas comparadas:** V0 ([SCREENSHOT_QA V0](file:///c:/Users/USER/muukia/Assets/_Project/Docs/captures/2026-12-03_v0/SCREENSHOT_QA.md)) → V1c ([SCREENSHOT_QA V1c](file:///c:/Users/USER/muukia/Assets/_Project/Docs/captures/2026-12-03_v1c/SCREENSHOT_QA.md))

---

## 1. Comparativa Antes vs Después (`CH01_01_Home`)

| Métrica / Auditoría | V0 (Antes) | V1c (Después) | Referencia (`PR01_Casa` / `MainMenu`) |
|---|---:|---:|---|
| **Veredicto `ScreenshotQA`** | **FAIL** (`PLANA, LAVADA, SIN_GRANO`) | **PASS (`OK`)** | `REFERENCIA` (`PR01_Casa` / `MainMenu`) |
| **Luminancia media (`Lum`)** | `0.022` (casi negro) | **`0.203`** | `0.295` (`PR01_Casa`) / `0.029` (`MainMenu`) |
| **Rango dinámico (`P95-P05`)** | `0.088` | **`0.448`** | `0.307` (`PR01_Casa`) |
| **Contraste RMS** | `0.044` | **`0.144`** | `0.094` (`PR01_Casa`) |
| **% Píxeles planos** | `92.4%` | **`47.2%`** | `51.9%` (`PR01_Casa`) |
| **Caída de viñeta** | `0.041` | **`0.185`** | `0.031` / `0.098` |
| **Energía de grano** | `0.0047` | **`0.0317`** | `0.0177` (`PR01_Casa`) |
| **Presupuesto escena** | `110,904` tris / `2` sombras | **`152,392` tris / `637` rends / `2` sombras** | `< 250k` tris / `<= 4` sombras |
| **`MAP_AUDIT.md`** | — | **PASS (`0` hallazgos críticos, `519` celdas, `8/8` cuartos, `18` interactuables `<=2.20m`)** | PASS |
| **`EditMode` / `PlayMode`** | — | **`14/14` PASS / `5/5` PASS** | PASS |
| **Compilación (`V1c_Build.log`)** | — | **`0` errores, `0` warnings de código MUUKIA** | `0` |

### Capturas clave Antes (`2026-12-03_v0`) / Después (`2026-12-03_v1c`)
- **Recámara Gustavo:** [V0](file:///c:/Users/USER/muukia/Assets/_Project/Docs/captures/2026-12-03_v0/CH01_01_Home/01_Bedroom_Gustavo.png) → [V1c](file:///c:/Users/USER/muukia/Assets/_Project/Docs/captures/2026-12-03_v1c/CH01_01_Home/01_Bedroom_Gustavo.png) (equipo de reportero: laptop, grabadora, credencial sin marcas reales, persianas + haces solares + polvo cuadrado).
- **Comedor y Mamá:** [V0](file:///c:/Users/USER/muukia/Assets/_Project/Docs/captures/2026-12-03_v0/CH01_01_Home/06_Dining_Mother.png) → [V1c](file:///c:/Users/USER/muukia/Assets/_Project/Docs/captures/2026-12-03_v1c/CH01_01_Home/06_Dining_Mother.png) (Mamá visible y sentada en pose cansada con mallas persistidas, hule en la mesa, pastillero semanal, café frío, medicamentos ficticios, tarjeta de cita).
- **Pasillo y Puerta de Sofi:** [V0](file:///c:/Users/USER/muukia/Assets/_Project/Docs/captures/2026-12-03_v0/CH01_01_Home/04_Hallway_WestToEast.png) → [V1c](file:///c:/Users/USER/muukia/Assets/_Project/Docs/captures/2026-12-03_v1c/CH01_01_Home/04_Hallway_WestToEast.png) (tapete corredor, vigas, notas, puerta cerrada `Door_CuartoSofi_Locked` con lazo conmemorativo).
- **Patio y Sedán:** [V0](file:///c:/Users/USER/muukia/Assets/_Project/Docs/captures/2026-12-03_v0/CH01_01_Home/08_Patio_Sedan.png) → [V1c](file:///c:/Users/USER/muukia/Assets/_Project/Docs/captures/2026-12-03_v1c/CH01_01_Home/08_Patio_Sedan.png) (winding de tapas `MeshBuilderUtil.AddExtrudedProfile` corregido; carrocería sólida).
- **Barrio exterior Hermosillo:** [V0](file:///c:/Users/USER/muukia/Assets/_Project/Docs/captures/2026-12-03_v0/CH01_01_Home/10_Exterior_Horizon.png) → [V1c](file:///c:/Users/USER/muukia/Assets/_Project/Docs/captures/2026-12-03_v1c/CH01_01_Home/10_Exterior_Horizon.png) (calle asfaltada, banquetas, casas vecinas con tinacos, naranjos, palmeras, postes con cables aéreos, auto vecino estacionado).

---

## 2. Qué se implementó en gameplay y narrativa (`CH01_01_Home`)

- **Guion canon literal §4 ([ScriptableObjectFactory.cs](file:///c:/Users/USER/muukia/Assets/_Project/Scripts/Editor/Build/ScriptableObjectFactory.cs)):** diálogo exacto línea por línea desde `"¿Cuántos días vas a estar fuera?"` hasta `"Voy a regresar, mamá."` → silencio `2.5 s` con **audio ducking** de ambiente (`CH01CasaDirector`: `audio_duck_silence` / `audio_restore_silence`) → `"Siempre regreso."`.
- **Flujo completo de interacciones:** equipaje (`5` objetos con detalles de reportero) → hablar con Mamá (`DialogueSequenceSO` con `LookDown` y respiración/manos) → **acomodar medicamentos manteniendo `[E]`** (`MedicineTableInteractable` implementando `IHoldInteractable` + `HoldPromptUI` en `Panel_HoldBar`, sin dosis ni marcas reales) → **tomar llaves** (`KeysInteractable` con llavero en `Sala` bloqueando `CarExitInteractable` hasta recogerlas) → salir al sedán.
- **Notas coleccionables y diario (`10` pistas con `DiaryEntrySO`):** Calendario de cocina, Receta médica genérica, Tarjeta de cita clínica ficticia (`Clínica San Agustín`), Lista de pendientes de Mamá, Recorte de prensa local, Recibo de farmacia ficticia (`Farmacia Pitic`), Libreta de cobertura de Gustavo, Fotografía familiar (alcanzable sobre soporte en `Recámara Mamá`), Reloj del padre con veladora encendida, Estampa religiosa junto al cuarto cerrado de Sofi.

---

## 3. Estándar técnico y assets reutilizables para Fase V2

1. **Materiales base ([PrologueMaterialLibraryBuilder.cs](file:///c:/Users/USER/muukia/Assets/_Project/Scripts/Editor/Build/Prologue/PrologueMaterialLibraryBuilder.cs)):** usar `PrologueMaterialLibrarySO` (`BrickAdobePlaster`, `TileFloor`, `WoodDarkWorn`, `AsphaltRoad`, `SonoraDirtStone`, `PedestalConcrete`, `PaintedMetalRust`, `FabricCanvas`, `DryOilStain`, `GlassDirty`, `MirrorReflective`) para evitar superficies planas o saturaciones artificiales; ajustar `DecayProfileSO` a valores sutiles en interiores vivos.
2. **Iluminación y cielo ([LightingSetup.cs](file:///c:/Users/USER/muukia/Assets/_Project/Scripts/Editor/Build/LightingSetup.cs)):**
   - Usar `CreateDaylightSkyMat()` (`M_Sky_SonoraDaylight.mat`) en escenas diurnas de Sonora (conservando `M_Sky_SonoraMorning.mat` para `MainMenu`).
   - Desactivar `bakedGI` cuando no hay horneado GPU activo (`-nographics`) para evitar `LightProbes`/indirecto en negro, mantener luces `Realtime`/`Mixed` consistentes (`<= 4` luces con sombra) y `AmbientMode.Trilight` cálido.
   - Post-proceso uniforme URP (`VP_MainMenu` / `VP_PR_DayInterior` / `VP_CH01_Casa`: `Tonemapping.ACES`, contraste `+14..18`, desaturación cálida `-12..-18`, `FilmGrain Thin1`, `Vignette 0.30..0.38`, `Bloom`).
3. **VFX ambientales compartidos:** `PF_VFX_Shared_SunShaft` + `PF_VFX_Shared_DustMotes_Pixel` en toda ventana exterior con persianas (`PF_ENV_WindowBlindsSet`).
4. **Arquitectura de builders visuales sin colliders:** todo pase artístico (`CH01HomeArtPassBuilder`, `CH01NeighborhoodBuilder`, y los builders V2) coloca geometría bajo prefijos `Visual_*` sin colliders para enriquecer siluetas, zoclos, vigas, desgaste y exterior cada `2–3 m` sin interferir con `CapsuleCast` / `NavMesh`.
5. **Mallas procedimentales persistidas ([MeshBuilderUtil.cs](file:///c:/Users/USER/muukia/Assets/_Project/Scripts/Editor/Build/MeshBuilderUtil.cs) & [CharacterFactory.cs](file:///c:/Users/USER/muukia/Assets/_Project/Scripts/Editor/Build/CharacterFactory.cs)):** persistir mallas en `.asset` (`PersistMeshAsset`) y mantener winding positivo (`AddExtrudedProfile`) para que ningún prefab serialice `m_Mesh: {fileID: 0}` o caras invertidas.
