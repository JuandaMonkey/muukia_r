# MUUKIA — Reporte Integral de Calidad del Capítulo 1 (`CH01_QUALITY_REPORT.md`)

**Fecha:** `2026-12-03`  
**Rama:** `feat/ch01-quality`  
**Capturas finales:** [2026-12-03_v2d/SCREENSHOT_QA.md](file:///c:/Users/USER/muukia/Assets/_Project/Docs/captures/2026-12-03_v2d/SCREENSHOT_QA.md)  
**Referencia de Home (V1):** [CH01_HOME_REFERENCE.md](file:///c:/Users/USER/muukia/Assets/_Project/Docs/CH01_HOME_REFERENCE.md)  
**Diagnóstico inicial (V0):** [CH01_VISUAL_DIAGNOSIS.md](file:///c:/Users/USER/muukia/Assets/_Project/Docs/CH01_VISUAL_DIAGNOSIS.md)

---

## 1. Resumen Ejecutivo

Todas las escenas jugables y cinemáticas del Capítulo 1 (`MONTAGE_01` y `CH01_01_Home` .. `CH01_End`) cumplen la compuerta automatizada `ScreenshotQA` en verde (**PASS**, `0` banderas), los auditores geométricos y de alcanzabilidad por `CapsuleCast` (`MAP_AUDIT`, `CH01_SCENES_AUDIT`, `PROLOGUE_BLOCKOUT_AUDIT`), la validación integral (`Validator`), la compilación estricta por ensamblado (`verify_compile.ps1`) y las suites `EditMode` (`14/14`) y `PlayMode` (`5/5`), con **`0` errores y `0` warnings de compilación de scripts MUUKIA** en los logs de Unity y presupuesto por escena por debajo de `250k` tris y `<= 2` luces con sombra.

## 2. Comparativa Cuantitativa V0 → V2d (`ScreenshotQA`)

| Escena | V0 Tris | V0 % Plano | V0 Veredicto | V2d Tris | V2d Renderers | V2d Sombras | V2d Lum | V2d Rango | V2d Contraste | V2d % Plano | V2d Grano | V2d Veredicto |
|---|---:|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|---|
| `MainMenu` *(Ref)* | 30,224 | 95.8% | REFERENCIA | 30,224 | 171 | 1 | 0.029 | 0.151 | 0.060 | 92.7% | 0.0067 | **REFERENCIA (OK)** |
| `PR01_Casa` *(Ref)* | 63,416 | 51.9% | REFERENCIA | 63,416 | 491 | 1 | 0.295 | 0.307 | 0.094 | 51.9% | 0.0177 | **REFERENCIA (OK)** |
| `PR03_Restos` *(Ref)* | 65,432 | 70.3% | REFERENCIA | 65,432 | 479 | 1 | 0.303 | 0.382 | 0.127 | 70.3% | 0.0169 | **REFERENCIA (OK)** |
| `MONTAGE_01` | 3,852 | 93.5% | FAIL (`PLANA, SIN_GRANO, SIN_VINETA`) | 24,476 | 86 | 1 | 0.084 | 0.256 | 0.084 | 67.1% | 0.0147 | **PASS (OK)** |
| `CH01_01_Home` | 110,904 | 92.4% | FAIL (`PLANA, LAVADA, SIN_GRANO`) | 152,392 | 637 | 2 | 0.203 | 0.448 | 0.144 | 47.2% | 0.0317 | **PASS (OK)** |
| `CH01_02_Clinic` | 3,164 | 90.4% | FAIL (`PLANA, SIN_GRANO, SIN_VINETA`) | 18,048 | 124 | 1 | 0.195 | 0.429 | 0.139 | 55.1% | 0.0215 | **PASS (OK)** |
| `CH01_03_Road` | 1,204 | 90.1% | FAIL (`PLANA`) | 13,240 | 114 | 1 | 0.207 | 0.555 | 0.178 | 63.2% | 0.0148 | **PASS (OK)** |
| `CH01_04_Obregon` | 2,012 | 95.1% | FAIL (`PLANA, SIN_GRANO, SIN_VINETA`) | 11,760 | 93 | 1 | 0.177 | 0.521 | 0.176 | 66.4% | 0.0144 | **PASS (OK)** |
| `CH01_05_Crash` | 1,136 | 94.3% | FAIL (`PLANA, SIN_GRANO, SIN_VINETA`) | 11,406 | 53 | 1 | 0.089 | 0.274 | 0.089 | 71.5% | 0.0106 | **PASS (OK)** |
| `CH01_06_Pursuit` | 1,976 | 95.8% | FAIL (`PLANA, SIN_GRANO, SIN_VINETA`) | 15,456 | 75 | 1 | 0.108 | 0.295 | 0.099 | 66.1% | 0.0154 | **PASS (OK)** |
| `CH01_07_Crypts` | 1,168 | 90.7% | FAIL (`PLANA`) | 6,804 | 94 | 0 | 0.080 | 0.267 | 0.099 | 63.2% | 0.0144 | **PASS (OK)** |
| `CH01_End` | 880 | 97.6% | Exenta en V0 *(sin mérito)* | 5,284 | 47 | 0 | 0.069 | 0.255 | 0.098 | 70.9% | 0.0115 | **PASS (OK, sin exención)** |

## 3. Cambios Clave por Fase y Escena (Regenerables por Código)

- **V0 (Diagnóstico y QA automatizado):** `CaptureTool.cs` (cámaras a 1.65 m, FOV 70°), `ScreenshotQA.cs` y `Tools/capture_scenes.ps1` (sin `-nographics` para renderizado URP real).
- **V1 (`CH01_01_Home`):** Guion literal de `SCRIPT_MONTAJE_CH01.md §4` con pausa y audio ducking en `"Siempre regreso."`, pastillero semanal + mantener `[E]`, `KeysInteractable`, 10 pistas con `DiaryEntrySO`, puerta cerrada del cuarto de Sofi, memorial del padre con veladora, `FamilyPhoto` alcanzable, barrio exterior de Hermosillo, sedán y mallas de personaje persistidas (`CH01CasaSceneBuilder`, `CH01CasaLayoutBuilder`, `CH01HomeArtPassBuilder`, `CH01NeighborhoodBuilder`).
- **V2 (`MONTAGE_01` y `CH01_02`..`CH01_End`):**
  - Nuevos helpers compartidos `CH01V2EnvHelper.cs`, `CH01V2ClinicAndMontageArtPass.cs` y `CH01V2RoadAndS4ArtPass.cs` integrados en `MontageSceneBuilder`, `CH01ClinicSceneBuilder`, `CH01OutdoorSceneBuilder` y `CH01S4SceneBuilder` (todos por debajo de `500` líneas).
  - **Defectos críticos corregidos tras inspección de PNGs V2/V2b/V2c:**
    - `CH01_04_Obregon`: corregida `localPosition` de `BlockoutVolume_Visual` dentro de `Location_Castillo_PLACEHOLDER` (estaba desplazando el volumen `11×7×13` al origen `(0, 3.5, 0)` y bloqueando a `Vecino`), más vestido arquitectónico, patrulla, palmeras, conos, cables y topes urbanos.
    - `CH01_05_Crash` y `CH01_06_Pursuit`: eliminados `MeshRenderer`/`MeshFilter` en volúmenes trigger (`Box(..., mat: null, trigger: true)` en `CH01OutdoorSceneBuilder`) que tapaban la estatua y el corredor con muros grises/beige; añadidos arcos con dintel, faroles cálidos, techumbre de gasolinera, bomba, tambos, marcas de derrape y muro de ruina de cierre.
    - `CH01_07_Crypts` y `CH01_End`: sellado hermético de bóveda y testeros sur/norte (`0` filtraciones solares ni vista directa al disco solar en el fondo), costillas pétreas, rodapiés, rejas de hierro forjado, manchas de humedad, apliques cálidos de pared y partícula de polvo compartida; retirada la exención temporal de `CH01_End` en `ScreenshotQA.cs`.

## 4. Verificaciones Ejecutadas (Última Corrida `V2d`)

- `Tools/verify_compile.ps1`: **PASS (exit 0)** — los 6 assemblies (`MUUKIA.Art.Runtime`, `MUUKIA.Game.Runtime`, `MUUKIA.Art.Editor`, `MUUKIA.Editor.Build`, `MUUKIA.Tests.EditMode`, `MUUKIA.Tests.PlayMode`) compilan con referencias explícitas y sin `Assembly-CSharp`.
- `Tools/run_audits.ps1 -LogPrefix V2d`: **PASS (exit 0)**:
  - `Logs/V2d_Build.log`: `Validator` **STATUS: PASS (0 errores)**; `0` errores o warnings de scripts `Assets/_Project/`.
  - [PROLOGUE_BLOCKOUT_AUDIT.md](file:///c:/Users/USER/muukia/Assets/_Project/Docs/PROLOGUE_BLOCKOUT_AUDIT.md): **PASS (0 hallazgos)**.
  - [MAP_AUDIT.md](file:///c:/Users/USER/muukia/Assets/_Project/Docs/MAP_AUDIT.md): **PASS (0 hallazgos críticos)** (`519` celdas libres, `8/8` cuartos alcanzables, `18` interactuables al alcance, `13` luces, `2/4` sombras).
  - [CH01_SCENES_AUDIT.md](file:///c:/Users/USER/muukia/Assets/_Project/Docs/CH01_SCENES_AUDIT.md): **PASS (0 hallazgos)** (Timeline `85.0s`, rutas `CapsuleCast` despejadas `maxDeltaY <= 0.050m`, `NavMeshPath` completo en Pursuit, `<= 1/4` sombras por escena).
  - `Logs/V2d_EditMode_results.xml`: **Passed (`14/14`, `0 failed`, `0 skipped`)**.
  - `Logs/V2d_PlayMode_results.xml`: **Passed (`5/5`, `0 failed`, `0 skipped`)**.
- `Tools/capture_scenes.ps1 -Tag 2026-12-03_v2d`: **PASS (exit 0)** — `12/12` escenas evaluadas sin banderas en `ScreenshotQA` (`100% PASS` en las 9 escenas de CH01/Montage + 3 referencias).

## 5. Guion Pendiente del Autor (`ScriptCompleteness`) y Decisiones Abiertas

Según [SCRIPT_COMPLETENESS.md](file:///c:/Users/USER/muukia/Assets/_Project/Docs/SCRIPT_COMPLETENESS.md), permanecen `6` marcadores `[PENDIENTE DE GUION]` (válidos en desarrollo; bloquearán builds release hasta completarse):
1. `ui.prompt.talk_neighbor` (`Hablar con vecino [PENDIENTE DE GUION]`)
2. `ch01.s4.victim.pending` (`Víctima: [PENDIENTE DE GUION]`)
3. `dlg.ch01.s4.neighbor.pending` + `SO_Dialogue_CH01_S4_NeighborPending.asset` paso `#0`
4. `speaker.ch01.s4.neighbor.pending` (`VECINO [PENDIENTE DE GUION]`)
5. `SO_Dialogue_CH01_End_SofiPending.asset` paso `#0` (`dlg.ch01.end.sofi.pending`)

**Decisiones abiertas para el autor:**
- Definir identidad de la víctima, acceso definitivo del sitio y arquitectura final de `Location_Castillo_PLACEHOLDER` en `CH01_04_Obregon` (§8 pendiente).
- Escribir el diálogo del `Vecino` (`Obregon`) y la línea final de voz de Sofi (`CH01_End`), y sustituir los clips placeholder de voz/tenábaris.
- Confirmar qué assets de [ASSET_NEEDS.md](file:///c:/Users/USER/muukia/Assets/_Project/Docs/ASSET_NEEDS.md) priorizar con modelos CC0 o hechos a medida antes de pulido final.
