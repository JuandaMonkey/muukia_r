# MUUKIA — Diagnóstico Visual V0 del Capítulo 1 (`CH01_VISUAL_DIAGNOSIS.md`)

**Fecha:** 2026-12-03  
**Tag de capturas:** `2026-12-03_v0` ([SCREENSHOT_QA.md](file:///c:/Users/USER/muukia/Assets/_Project/Docs/captures/2026-12-03_v0/SCREENSHOT_QA.md))  
**Referencias visuales:** `MainMenu`, `PR01_Casa`, `PR03_Restos`  
**Rama / Estado Git previo al arranque:** rama `rebuild-realista`, último commit `f881b6b` (S4 sobre `8ccf4e1` S1 → `ae34239` S2 → `d715488` S3), `0` GUIDs duplicados en `Assets/**/*.meta`, `Temp/UnityLockfile` ausente.

---

## 1. Contradicciones entre documentos y fuente que prevalece

Al revisar todos los `.md` en `Assets/_Project/Docs/`, se encontraron cinco contradicciones:

1. **Nombres y carpetas de escenas (`SCRIPT_MONTAJE_CH01.md` §6 + `LEVEL_DESIGN_CH01.md` vs `CANON_DECISIONS.md`)**  
   - *Contradicción:* Docs previos listaban `Assets/Scenes/` o nombres antiguos (`MONTAJE_01..03`, `PR03_Carretera`, `CH01_Casa_Morning`, `CH01_Clinica_Entrada`, `CH01_S2_*`).  
   - *Prevalece:* `CANON_DECISIONS.md` + `SCRIPT_MONTAJE_CH01.md` §§1–7: estructura `Assets/_Project/Scenes/<Capítulo>/<Escena>/` con `MONTAGE_01` (1 escena con 3 beats), `CH01_01_Home`, `CH01_02_Clinic`, `CH01_03_Road`, `CH01_04_Obregon`, `CH01_05_Crash`, `CH01_06_Pursuit`, `CH01_07_Crypts`, `CH01_End`.
2. **Alcance de Capítulo 1 vs Capítulo 2 (`CH02_DESIGN.md` vs `SCRIPT_MONTAJE_CH01.md` §§1–2)**  
   - *Contradicción:* `CH02_DESIGN.md` asignaba Obregón, Castillo, Crash, Persecución y Criptas al Capítulo 2.  
   - *Prevalece:* `SCRIPT_MONTAJE_CH01.md` §§1–2: todos pertenecen a **CH01**; CH02 queda pospuesto.
3. **Guion literal y layout de `CH01_01_Home` (`LEVEL_DESIGN_CH01.md` / `ScriptableObjectFactory.cs` vs `SCRIPT_MONTAJE_CH01.md` §4 + `MAP_AUDIT.md`)**  
   - *Contradicción:* `ScriptableObjectFactory.cs` tiene texto antiguo (`"No sé, mamá..."`, `"Eres igualito a tu papá..."`, `"Bueno… tengo que llevarte a tu cita."`) que no coincide con el guion canon.  
   - *Prevalece:* `SCRIPT_MONTAJE_CH01.md` §4 es literal y obligatorio (`"Unos tres o cuatro. Me mandaron a Obregón por trabajo."` → `"Aquí están tus pastillas..."` → `"¿Y si no regresas pronto?"` → `"Voy a regresar, mamá."` → silencio → `"Siempre regreso."`), conservando el layout de `11 × 8.6 m` + patio este (`Recámara de Mamá` y `FamilyPhoto` alcanzables sin bloquear avance).
4. **Nombres no canon en escenas S3/S4 (`CH02_DESIGN.md` vs `SCRIPT_MONTAJE_CH01.md` §5 + `CANON_DECISIONS.md`)**  
   - *Contradicción:* `CH02_DESIGN.md` propone nombres propios (`Maderos`, `Granjas Micas`, `Tomás Leiva`) para escenas aún en §8 / pendientes de guion.  
   - *Prevalece:* `CANON_DECISIONS.md` y reglas del sprint: prohibido inventar nombres, diálogos o giros en `CH01_03_Road`..`CH01_End`; usar `[PENDIENTE DE GUION]`, `Location_Castillo_PLACEHOLDER` y NPC `Vecino` placeholder.
5. **Reportes de estado obsoletos (`PROLOGUE_MAP_ANALYSIS.md`, `ART_STYLE_GUIDE.md` secciones 5D–5G, `CH02_STATE_AUDIT.md`)**  
   - *Prevalece:* `PROLOGUE_BLOCKOUT_AUDIT.md`, `MAP_AUDIT.md`, `CH01_SCENES_AUDIT.md` y `SPRINT_1..3_REPORT.md` más la evidencia actual de capturas V0.

---

## 2. Métricas de referencia y resultados globales de `ScreenshotQA` V0

| Escena | Rol | Tris | Renderers | Sombras | Lum | Rango | Contraste | % Plano | Viñeta | Grano | Veredicto V0 |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|
| `MainMenu` | Ref | 30,224 | 171 | 1 | 0.012 | 0.070 | 0.045 | 95.8% | 0.048 | 0.0050 | **REFERENCIA** |
| `PR01_Casa` | Ref | 63,416 | 491 | 1 | 0.295 | 0.307 | 0.094 | 51.9% | 0.031 | 0.0177 | **REFERENCIA** |
| `PR03_Restos` | Ref | 65,432 | 479 | 1 | 0.303 | 0.382 | 0.127 | 70.3% | 0.042 | 0.0169 | **REFERENCIA** |
| `MONTAGE_01` | Eval | 3,852 | 45 | 1 | 0.226 | 0.491 | 0.158 | 93.5% | -0.063 | 0.0032 | **FAIL** (`PLANA, SIN_GRANO, SIN_VINETA`) |
| `CH01_01_Home` | Eval | 110,904 | 385 | 2 | 0.022 | 0.088 | 0.044 | 92.4% | 0.041 | 0.0047 | **FAIL** (`PLANA, LAVADA, SIN_GRANO`) |
| `CH01_02_Clinic` | Eval | 3,164 | 46 | 1 | 0.215 | 0.361 | 0.122 | 90.4% | -0.077 | 0.0051 | **FAIL** (`PLANA, SIN_GRANO, SIN_VINETA`) |
| `CH01_03_Road` | Eval | 1,204 | 32 | 1 | 0.384 | 0.621 | 0.178 | 90.1% | 0.085 | 0.0081 | **FAIL** (`PLANA`) |
| `CH01_04_Obregon` | Eval | 2,012 | 31 | 1 | 0.287 | 0.488 | 0.166 | 95.1% | -0.003 | 0.0044 | **FAIL** (`PLANA, SIN_GRANO, SIN_VINETA`) |
| `CH01_05_Crash` | Eval | 1,136 | 15 | 1 | 0.375 | 0.595 | 0.207 | 94.3% | 0.001 | 0.0040 | **FAIL** (`PLANA, SIN_GRANO, SIN_VINETA`) |
| `CH01_06_Pursuit` | Eval | 1,976 | 28 | 1 | 0.223 | 0.575 | 0.212 | 95.8% | -0.004 | 0.0052 | **FAIL** (`PLANA, SIN_GRANO, SIN_VINETA`) |
| `CH01_07_Crypts` | Eval | 1,168 | 29 | 1 | 0.152 | 0.516 | 0.162 | 90.7% | 0.041 | 0.0086 | **FAIL** (`PLANA`) |
| `CH01_End` | Eval | 880 | 5 | 1 | 0.291 | 0.637 | 0.236 | 97.6% | 0.113 | 0.0032 | **PASS** *(exención temporal en `ScreenshotQA.cs` L161)* |

> **Comparativa visual frente a referencias:**  
> `PR01_Casa` tiene iluminación interior cálida y legible (`Lum 0.295`, `% Plano 51.9%`), materiales de yeso envejecido con variación tonal, marcos biselados, props cada 1.5–2 m, franjas de sol con `PF_VFX_Shared_SunShaft` + `DustMotes_Pixel`, y exterior de barrio con casas vecinas, árboles orgánicos y atmósfera calimosa de Sonora. `PR03_Restos` mantiene cielo de Sonora coherente, vegetación desértica natural (`% Plano 70.3%`, `Grano 0.0169`), detalle en asfalto/terracería y siluetas limpias. En contraste, TODAS las escenas actuales de `CH01` y `MONTAGE_01` fallan la calidad visual.

---

## 3. Causas raíz sistémicas compartidas

1. **Sin pase de iluminación horneada (`LightingSetup.ApplyLightingSettings`):** configura `bakedGI = true, autoGenerate = false`, pero el pipeline nunca ejecuta `Lightmapping.Bake()`, ni coloca `LightProbeGroup` / `ReflectionProbe` suficientes. Resultado: en `CH01_01_Home` el rebote indirecto es `0`, dejando recámaras y sala en negro total (`Lum 0.003–0.025`).
2. **Sol matutino y ambiente de madrugada (`LightingSetup`):** `Sun_Sonora_Morning` con rotación `(26°, 54°, 0°)` + `AmbientSkyColor (0.11, 0.10, 0.085)` hacen que el patio y calle de `CH01_01_Home` parezcan medianoche/crepúsculo en vez de mañana en Hermosillo (`Exterior_Front Lum 0.057`).
3. **Bug de normales invertidas en extrusiones (`MeshBuilderUtil.AddExtrudedProfile` L207–208):** `AddCap(..., true)` en `-hw` y `AddCap(..., false)` en `+hw` generan caras laterales apuntando hacia adentro. El sedán (`MESH_Sedan_LOD0/LOD1`) aparece semitransparente/hueco desde el exterior en `08_Patio_Sedan.png`.
4. **Material destructivo en paredes interiores (`MUUKIA_DecayLit`):** en `CH01_01_Home` produce manchas rojas/naranja exageradas bajo las bombillas (`04_Hallway_WestToEast.png`, `06_Dining_Mother.png`) en lugar de desgaste sutil del `PrologueMaterialLibrarySO` usado en `PR01_Casa`.
5. **Ausencia de `VolumeProfile` y `PrologueMaterialLibrarySO` en S2–S4:** `MONTAGE_01`, `CH01_02_Clinic`..`CH01_07_Crypts` y `CH01_End` se construyeron como blockouts de primitivas `CreatePrimitive` con materiales planos, sin `VolumeProfile` (de ahí `SIN_GRANO`, `SIN_VINETA`, `% Plano > 90%`), sin `M_Sky_SonoraMorning` y sin pase artístico ni `ArtPassBuilder`.
6. **Cielo abierto en interiores subterráneos (`CH01_07_Crypts`):** la cripta carece de techo cerrado y entra luz diurna directa por la parte superior (`02_Crypts_Corridor1.png`), rompiendo la necesidad jugable de visión nocturna y baterías.
7. **Guion desincronizado en `ScriptableObjectFactory.cs`:** los diálogos actuales de `CH01_01_Home` no coinciden literalmente con `SCRIPT_MONTAJE_CH01.md §4` y faltan las notas coleccionables y el `HoldInteraction` sobre medicamentos.

---

## 4. Evaluación por escena (Rúbrica `0–3` por criterio)

**Criterios (0 = ausente/roto, 1 = blockout crudo, 2 = funcional pero pobre/inconsistente, 3 = nivel `MainMenu` / `PR01` / `PR03`):**  
`E`: Escala/Proporciones | `M`: Materiales/Variedad | `I`: Iluminación/Rebote/Haces | `P`: Post-proceso Menú | `D`: Densidad props 2–3 m | `S`: Siluetas/Biseles | `W`: Suciedad/Desgaste | `V`: Vegetación/Exterior | `C`: Cielo/Sol (+Z N) | `G`: Geometría limpia/Límites/Perf

| Escena | E | M | I | P | D | S | W | V | C | G | Promedio | Estado V0 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|
| `CH01_01_Home` | 2 | 1 | 0 | 2 | 1 | 1 | 1 | 1 | 1 | 1 | **1.1 / 3** | Oscura, manchas naranja, sedán roto, lote vacío |
| `MONTAGE_01` | 2 | 1 | 1 | 0 | 1 | 0 | 0 | 0 | 1 | 2 | **0.8 / 3** | 3 cuartos de cubos sin techo ni post-proceso |
| `CH01_02_Clinic` | 2 | 1 | 1 | 0 | 1 | 0 | 0 | 1 | 1 | 2 | **0.9 / 3** | Caja gris plana, sin ambiente ni post-proceso |
| `CH01_03_Road` | 2 | 1 | 1 | 1 | 0 | 0 | 0 | 1 | 1 | 1 | **0.8 / 3** | Tira desierta sin desierto ni señalética real |
| `CH01_04_Obregon` | 2 | 1 | 1 | 0 | 1 | 0 | 0 | 0 | 1 | 1 | **0.7 / 3** | Losa plana con cubos; `Neighbor_Spot` pegado a cubo |
| `CH01_05_Crash` | 2 | 1 | 1 | 0 | 1 | 0 | 0 | 0 | 1 | 1 | **0.7 / 3** | No reutiliza `PR03_Restos`, cajas crudas |
| `CH01_06_Pursuit` | 2 | 1 | 1 | 0 | 1 | 0 | 0 | 1 | 1 | 1 | **0.8 / 3** | Pasillo de cubos planos sobre suelo plano |
| `CH01_07_Crypts` | 2 | 1 | 0 | 1 | 1 | 0 | 0 | 0 | 0 | 1 | **0.6 / 3** | Cripta sin bóveda/techo: entra sol directo |
| `CH01_End` | 2 | 0 | 1 | 0 | 0 | 0 | 0 | 0 | 1 | 1 | **0.5 / 3** | 5 renderers, pasa QA solo por exención temporal |

---

## 5. Defectos, causa raíz y corrección por escena

### `CH01_01_Home`
- **Lo observado en V0 (`01`..`10`):** recámaras (`Bedroom_Mama`, `LivingRoom`, `Kitchen`) casi totalmente negras (`Lum 0.003–0.025`); manchas rojizas/naranja sobre paredes del pasillo/comedor; árbol exterior hecho de esfera sobre cilindro; sedán en el patio con costados transparentes/huecos (`08_Patio_Sedan.png`); lote exterior vacío con horizonte negro; comedor con muy pocos props y sin calendario/foto familiar bien escenificada/6–8 notas coleccionables; diálogo distinto a §4.
- **Causa raíz:** falta de `Lightmapping.Bake()` y `LightProbeGroup`; `MUUKIA_DecayLit` con tinción agresiva; `Sun_Sonora_Morning` con elevación/ambiente nocturnos; bug de winding en `MeshBuilderUtil.AddExtrudedProfile`; ausencia de `CH01HomeArtPassBuilder` usando `PrologueMaterialLibrarySO`, marcos biselados, `PF_VFX_Shared_SunShaft` en todas las ventanas y barrio alrededor.
- **Corrección (V1):** corregir `AddExtrudedProfile`, reemplazar diálogo al literal §4 manteniendo flags de walkthrough + audio ducking en `"Siempre regreso."`, crear `CH01HomeArtPassBuilder` (materiales `PrologueMaterialLibrarySO`, muebles y hule, medicamentos genéricos/pastillero, calendario, foto del padre con veladora, `FamilyPhoto` alcanzable, recámara de Mamá vestida, puerta cerrada de Sofi como hook, 6–8 notas coleccionables con `DiarySystem`, haces + motas de polvo en cada ventana con persiana, entorno real de barrio de Hermosillo, horneado GI + probes + `VP_PR_DayInterior`).

### `MONTAGE_01`
- **Lo observado en V0:** los 3 beats (patio escolar, recámara juvenil, sala adulta) son cubos simples de colores planos sin techos completos ni ventanas con persianas/luz volumétrica ni `VolumeProfile` (`% Plano 93.5%`, `SIN_GRANO`, `SIN_VINETA`).
- **Causa raíz:** `CH01S4SceneBuilder` creó blockout sin `VolumeProfile` ni pase de materiales/props.
- **Corrección (V2):** cerrar habitaciones, aplicar `PrologueMaterialLibrarySO`, `VolumeProfile` de memoria/interior (`VP_PR_InteriorFade` o equivalente), haces de luz, mobiliario creíble de cada época y cielos exteriores coherentes.

### `CH01_02_Clinic`
- **Lo observado en V0:** clínica es un prisma liso verde/gris con cubos oscuros como ventanas (`01_Spawn_Sedan`, `03_Clinic_Facade`), estacionamiento vacío, recepción desnuda (`Lobby_Interior` % plano `93.8%`), sin `VolumeProfile` (`Grano 0.0051`, `Viñeta -0.077`), cielo genérico plano.
- **Causa raíz:** `CH01ClinicSceneBuilder` usa solo primitivas sin librería de materiales, sin detalles arquitectónicos ni `CH01ClinicArtPassBuilder`.
- **Corrección (V2):** aplicar sedán corregido, fachada digna y luminosa (pórtico con sombra, rampa con barandal, jardineras con buganvilias/naranjos/palmeras, bancas, señalética ficticia, personas/siluetas a lo lejos), recepción limpia con mostrador, sillas, cartelera y plantas, `M_Sky_SonoraMorning`, `VolumeProfile` de día en Sonora, GI horneada y props cada 2–3 m.

### `CH01_03_Road`
- **Lo observado en V0:** franja gris recta en planicie beige (`01_Road_Spawn`), sin cunetas, sin relieve desértico, sin postes/alambrado/arbustos de Sonora ni horizonte creíble (`1,204` tris, `% Plano 90.1%`).
- **Causa raíz:** `CH01OutdoorSceneBuilder` generó una sola carretera plana con 4 postes simples sin pase de entorno ni `VolumeProfile`.
- **Corrección (V2):** carretera con acotamientos, líneas viales desgastadas, guardarraíles, postes eléctricos con cables, kilómetros de desierto sonorense con cerros lejanos en el horizonte, sahuaros/arbustos desérticos, señalética ficticia hacia Cd. Obregón, calima cálida (`M_Sky_SonoraMorning` + `VolumeProfile`).

### `CH01_04_Obregon`
- **Lo observado en V0:** calle urbana de cubos crudos sin aceras detalladas, fachada de lugar del crimen genérica, `Neighbor_Spot` con `% Plano 99.3%` y `Lum 0.161` (cámara pegada a pared/NPC cúbico), `Location_Castillo_PLACEHOLDER` sin volumen diferenciado ni señalización, cero vegetación ni `VolumeProfile`.
- **Causa raíz:** blockout minimalista sin arte urbano ni calibración de cámara/iluminación.
- **Corrección (V2):** banqueta con guarnición, cinta policial y conos detallados, marcadores de evidencia, fachadas vecinas con textura `PrologueMaterialLibrarySO`, vegetación de traspatio, NPC Vecino con postura/cabeza/brazos reconocibles (`[PENDIENTE DE GUION]`), volumen `Location_Castillo_PLACEHOLDER` legible a distancia, `M_Sky_SonoraMorning` + `VolumeProfile`, y reubicar cámara `Neighbor_Spot` con vista limpia al diálogo.

### `CH01_05_Crash`
- **Lo observado en V0:** tramo plano con cubos en lugar de reutilizar la escena/assets del prólogo (`PR03_Restos`), `1,136` tris totales, sin `VolumeProfile` (`Grano 0.0040`), sin gasolinera ni pedestal/estatua trabajados (`02_Crash_RoadCenter`, `Statue_Close`).
- **Causa raíz:** `CH01S4SceneBuilder` no reutilizó los builders/prefabs de `PrologueArtPassScene2And3Builder` / `PR03_Restos`.
- **Corrección (V2):** reutilizar/adaptar entorno de `PR03_Restos` (paradero, gasolinera deteriorada 20 años después, matorrales del desierto, poste de luz, carretera agrietada, pedestal con `StatuePresentStateSO` y caída física de la estatua), `M_Sky_SonoraMorning` y `VolumeProfile`.

### `CH01_06_Pursuit`
- **Lo observado en V0:** túnel de muros lisos sobre suelo plano sin rocas, maleza ni iluminación nocturna/crepuscular dramática; `1,976` tris, `% Plano 95.8%`, `SIN_GRANO`, `SIN_VINETA`.
- **Causa raíz:** blockout puro de `CH01S4SceneBuilder` sin ambientación de ruinas/arroyo/desierto ni atmósfera.
- **Corrección (V2):** ruta guiada justa con bardas derruidas, arcos, pilotes, vegetación espinosa seca, faroles/luces de contraste que marquen los 3 checkpoints sin oscuridad injusta, siluetas legibles del danzante con tenábaris respetuosos, `VolumeProfile` nocturno/crepúsculo y verificación `CapsuleCast` en todos los tramos.

### `CH01_07_Crypts`
- **Lo observado en V0:** entra luz solar directa por arriba de la cripta porque no tiene losa de techo ni bóveda (`02_Crypts_Corridor1.png`), muros lisos sin nichos detallados ni veladoras/humedad, `1,168` tris.
- **Causa raíz:** faltan techos cerrados en el builder y falta iluminación de interior subterráneo con `VolumeProfile` oscuro.
- **Corrección (V2):** cerrar 100% los techos con bóvedas/losas y vigas de piedra, nichos con lápidas/veladoras ficticias y humedad/desgaste, polvo en suspensión, ambientación oscura real que obligue a usar `CamcorderController` (visión nocturna) + baterías recogibles, `VP_PR_Basement` o perfil subterráneo dedicado, y `CapsuleCast` completo.

### `CH01_End`
- **Lo observado en V0:** solo `880` tris y `5` renderers; `ScreenshotQA` la marcó `PASS` únicamente por una exención temporal (`ScreenshotQA.cs` L161).
- **Causa raíz:** escena creada solo como placeholder mínimo de secuencia final.
- **Corrección (V2):** umbral subterráneo de salida/cierre con arco de piedra, escalinata, atmósfera oscura con `VolumeProfile`, silueta/sonido de tenábaris y secuencia de créditos limpia; **retirar la exención temporal** en `ScreenshotQA.cs` y hacer que pase por mérito propio o perfil oscuro coherente con `MainMenu`.

---

## 6. Nota sobre necesidad de assets (`ASSET_NEEDS`)

La geometría arquitectónica, utilería cotidiana de casa, clínica, carretera y criptas puede elevarse al estándar de `PR01_Casa` y `PR03_Restos` mediante builders modulares, biseles, `MeshFactory` y `PrologueMaterialLibrarySO`. Si al cerrar V1/V2 el nivel de realismo en personajes humanos (Mamá, Vecino, Danzante), vehículos o follaje de Sonora requiere mallas orgánicas dedicadas, se documentarán candidatos CC0 (sin descargarlos) en `Assets/_Project/Docs/ASSET_NEEDS.md`.
