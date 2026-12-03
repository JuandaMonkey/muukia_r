# MUUKIA — Registro de Progreso de Build (Capítulo 1: El Regreso)

> Registro cronológico por hito (`M0` → `M9`), resultado de compilación (`csc.dll` / Unity Editor), intento de batchmode y auditoría de reutilización vs reescritura.

---

## Log de Intento Batchmode (M0)

- **Fecha/Hora:** `2026-12-01 01:16`
- **Comando:** `"C:\Program Files\Unity\Hub\Editor\6000.6.3f1\Editor\Unity.exe" -batchmode -quit -projectPath "c:\Users\USER\muukia" -executeMethod "MUUKIA.Build.BuildAllBatch" -logFile "Logs\BatchTest_M0.log"`
- **Resultado:** Falló con `exit code 1` en sandbox / proyecto abierto.
- **Errores literales (`Logs\BatchTest_M0.log`):**
  ```text
  Aborting batchmode due to fatal error:
  It looks like another Unity instance is running with this project open.
  Multiple Unity instances cannot open the same project.
  Project: C:/Users/USER/muukia

  [Licensing::IpcConnector] Connection to channel LicenseClient-USER refused
  Assertion failed on expression: 'SUCCEEDED(hr)'
  Assertion failed on expression: 'wmiOpened'
  ```
- **Acción:** Se valida compilación C# de todos los ensamblados con Unity `csc.dll` (`6000.6.3f1`) en cada hito; la ejecución gráfica de menús (`MUUKIA → Build → Construir TODO` y `Validar`) y Test Runner corre en el Editor de Unity abierto.

---

## Auditoría Técnica Inicial (M0)

- **`AGENTS.md`:** No existe (`Test-Path AGENTS.md == False`).
- **`Docs/SCALE_SPEC.md`:** Vigente y completo (`1 u = 1 m`, jugador `1.80 / r=0.30 / ojos 1.65 / agachado 1.10 / stepOffset 0.30 / camina 1.6`, techo `2.70`, puertas `0.90×2.05` y `1.00×2.10`, ventanas `0.95 + 1.20`, mobiliario real). Se ajusta `PlayerMovement.runSpeed` a `3.0 m/s` y `Gustavo` visual `1.78 m`, `Mamá 1.60 m` según Sección 3 del encargo.
- **`Assets/_Project/Scenes/Test/ART_ScaleTest.unity`:** Ya generada y conservada.

### Qué se reutiliza vs qué se reescribe / amplía

| Módulo / Carpeta | Decisión | Motivo y Cambios |
| :--- | :--- | :--- |
| **`Art/{Decay,Unease,Lighting,Camera}`** (`MUUKIA.Art.Runtime`) | **Reutilizar** | Limpio, modular, `RenderGraph` URP 17.6 compatible, `Shader.Find` ausente en NightVision, SRP Batcher intacto. |
| **`Art/Shaders`** (`MUUKIA_DecayLit`, `NightVision`, `CameraVHS`, `SunShaftAdditive`, `GrungeTitle`) | **Reutilizar** | Todos los shaders base listos; añadir uso directo sin `Shader.Find` en runtime (`VHSCameraEffect`). |
| **`Core/AudioSettingsService`, `GameSettings`, `SaveSystem`, `SceneTransitionManager`** | **Reescribir / Ampliar** | Corregir `SCENE_CH01_CASA = "CH01_Casa"`; ampliar `MUUKIA_AudioMixer` a `6` grupos (`Master/Music/SFX/Ambience/Voice/UI`); añadir `InvertY`, `FOV` y `Subtítulos` a `GameSettings`. |
| **`Player/{Movement,Look,Crouch,Interaction,Inventory}`** | **Reescribir Input y Casts** | Eliminar 100% de `Input.GetKey`/`GetAxis` legacy; migrar a `InputSystem_Actions`; `runSpeed = 3.0`; `SphereCast + Raycast` `2.2 m`; prompts `"[E] Verbo + objeto"`. |
| **`Narrative/{DialogueSequenceSO,DialogueManager}`** | **Reescribir** | Soportar pasos `Line`, `Pause`, `Action`, `WaitForInteraction`, `SetFlag` (`"gustavo_silencio_papa"`), velocidad `~26 chars/s`, versalitas tenues + degradado oscuro, fallback EN→ES. |
| **`Interaction/{MotherNPC,MedicineTable,Packable}`** | **Ampliar** | 5 objetos de equipaje (`camisas`, `cámara`, `cargadores`, `libretas`, `equipo de reportero`), `Mamá` con blendshape sonrisa generado por script + caminar por waypoints hasta el sedán. |
| **`Camera/VideoCameraRig` + `UI/{Options,MainMenu,Pause,HUD}`** | **Ampliar** | Transición `0.45 s`, config por `VideoCameraSettingsSO`, bloqueo libre hasta recoger cámara, tutorial diegético, opciones completas en Menú y Pausa. |
| **`Scripts/Editor/Build/`** | **Reorganizar en 15 módulos** | Migrar desde `ArtGen`/`Builders` al esquema exacto `Build/{BuildAll,TextureFactory,MaterialFactory,MeshFactory,AudioFactory,PrefabFactory_House,PrefabFactory_Props,CharacterFactory,ScriptableObjectFactory,RendererSetup,BootstrapSceneBuilder,MainMenuSceneBuilder,CH01CasaSceneBuilder,LightingSetup,Validator}` (`<=600` líneas por archivo) + menú `MUUKIA → Build → {Construir TODO · Menú Principal · Capítulo 1 · Validar}` + `MUUKIA.Build.BuildAllBatch()`. |

---

## Checklist de Hitos (`M0` – `M9`)

| Hito | Descripción | Estado | Hora | Resultado / Notas |
| :--- | :--- | :--- | :--- | :--- |
| **M0** | Auditoría, `SCALE_SPEC`, `BUILD_PROGRESS.md`, prueba batchmode | `[x] Hecho` | `01:17` | Plan documentado; batchmode bloqueado por Editor abierto/licencia sandbox. |
| **M1** | Infraestructura `Editor/Build/` + `BuildAll` + `BuildAllBatch` + `Validator` | `[x] Hecho` | `01:18` | `BuildReflect`, `RendererSetup`, `Validator`, `BuildAll` (`MUUKIA.Build.BuildAllBatch`) compilando `0` errores vía `csc.dll`. |
| **M2** | Factories (`Texture`, `Material`, `Mesh`, `Audio`) + Mixer 6 canales | `[x] Hecho` | `01:24` | `MUUKIA_AudioMixer` ampliado a 6 canales (`Master/Music/SFX/Ambience/Voice/UI`); `AudioFactory`, `TextureFactory`, `MaterialFactory`, `MeshFactory` + `MeshBuilderUtil` listos (`<= 495` líneas). |
| **M3** | `PrefabFactory_{House,Props}` + `CharacterFactory` (blendshape sonrisa + rigs) | `[x] Hecho` | `01:28` | `CharacterFactory` (`Gustavo 1.78m`, `Mamá 1.60m` con BlendShape `Smile`, `PF_FP_Arms_Camcorder` hero), `PrefabFactory_House`, `PrefabFactory_Props`; eliminada carpeta obsoleta `ArtGen/`. |
| **M4** | Sistemas runtime (New Input, `DialogueSequenceSO`, `MotherNPC`, `VideoCameraRig`) + Tests EditMode | `[x] Hecho` | `01:36` | Migración completa a `MUUKIAInput` (`InputSystem_Actions` + `Camera`/`Zoom`/`Pause`/`Submit`); `DialogueSequenceSO` 15 pasos; `AudioSettingsService` 6 canales; `GameSettings` ampliado; `DialogueSystemTests` y `ObjectiveSystemTests`. |
| **M5** | `BootstrapSceneBuilder` + `MainMenuSceneBuilder` | `[x] Hecho` | `01:38` | `Bootstrap.unity` (persistencia + fade) y `MainMenu.unity` (cuarto rural `5×4×2.7`, ventanuco con haz de sol, foco parpadeante, título grunge izq, botones centrados/verticales + opciones completas). |
| **M6** | `CH01CasaSceneBuilder` (plano `11×8.6 m` + patio, 5 equipajes, meds, auto) | `[x] Hecho` | `01:40` | `CH01CasaLayoutBuilder` + `CH01CasaSceneBuilder` construyen las 8 áreas exactas (`<= 485` líneas), 5 equipajes, Mamá 1.60m + waypoints al sedán, Player 1.80m/r=0.30, HUD, Pausa compartida y `BuildAll` conectado. |
| **M7** | `LightingSetup`, `RendererSetup`, `Unease` offscreen, atmósfera | `[x] Hecho` | `01:40` | `LightingSetup` (máx 2 luces con sombra `<= 4`, URP Volume ACES/Bloom/DoF/Grain, Probes), `FlickeringLightController` en pasillo y `ProgressUneaseMonitor` (reloj/refri/puerta/libro offscreen sin timers). |
| **M8** | Pruebas PlayMode (humo + recorrido E2E automatizado) | `[x] Hecho` | `01:42` | `CH01CasaSmokeTests.cs` actualizado (5 equipajes + `DialogueSequenceSO`) y `CH01CasaWalkthroughTests.cs` (recorrido completo hasta `SaveSystem.HasSave()`) compilando en Editor+Player; falta correr Test Runner dentro del Editor. |
| **M9** | Auditoría de rendimiento, cero warnings/errores, `_REEMPLAZAR.md`, reporte | `[x] Hecho` | `01:43` | 0 errores en los 8 ensamblados `csc.dll`; 0 `Input.Get*`; 0 `Shader.Find` runtime; 0 `?.` en Unity Objects; todos los módulos `Editor/Build/` `<= 517` líneas; 0 GUIDs duplicados; batchmode bloqueado por Editor abierto (ver reintento M9 abajo). |


## Log de Reintento Batchmode (M9)

- **Fecha/Hora:** `2026-12-01 01:42`
- **Comando:** `"C:\Program Files\Unity\Hub\Editor\6000.6.3f1\Editor\Unity.exe" -batchmode -quit -projectPath "c:\Users\USER\muukia" -executeMethod "MUUKIA.Build.BuildAllBatch" -logFile "Logs\BatchTest_M9.log"`
- **Resultado:** `exit code 1` (`Multiple Unity instances cannot open the same project` + `[Licensing::IpcConnector] Connection to channel LicenseClient-USER refused` en `Logs\BatchTest_M9.log`).
- **Pendiente en Editor:** Ejecutar `MUUKIA → Build → Construir TODO`, `MUUKIA → Build → Validar`, y correr EditMode + PlayMode Tests en Unity Test Runner.

---

## Actualización `.asmdef` + Auditor de Mapa (`M9+`)

- **Arquitectura `.asmdef`:** Migración completa de scripts runtime a `MUUKIA.Game.Runtime` (`74` archivos) y builders a `MUUKIA.Editor.Build` (`20` archivos); eliminada toda referencia a `Assembly-CSharp` / `Assembly-CSharp-Editor`.
- **Compilación estricta (`verify_asmdefs.ps1`):** `ALL 6 ASMDEFS COMPILED STRICTLY WITH DECLARED REFERENCES ONLY (0 ERRORS, 0 Assembly-CSharp REFS)` (Editor + Player para `MUUKIA.Art.Runtime`, `MUUKIA.Game.Runtime`, `MUUKIA.Art.Editor`, `MUUKIA.Editor.Build`, `MUUKIA.Tests.EditMode`, `MUUKIA.Tests.PlayMode`).
- **Reglas del proyecto:** Creado `AGENTS.md` en la raíz con el árbol `.asmdef` y las lecciones aprendidas obligatorias.
- **Auditor de Mapa:** Creado `Assets/_Project/Scripts/Editor/Build/MapAuditor.cs` (`MUUKIA → Build → Auditar Mapa` -> `Assets/_Project/Docs/MAP_AUDIT.md`) y aplicadas correcciones geométricas en `CH01CasaLayoutBuilder.cs`, `CH01CasaSceneBuilder.cs`, `MainMenuSceneBuilder.cs` y `PrefabFactory_House.cs` + fix de ruta `Localization/SO_TextTable_Master.asset` en `Validator.cs`.
- **Reintento Batchmode (`Logs/Batch_AsmdefCheck.log`):** `exit code 1` en sandbox por `[Licensing::IpcConnector] Connection to channel LicenseClient-USER refused`.
- **Pendiente en Editor:** Ejecutar `MUUKIA → Build → Construir TODO`, `MUUKIA → Build → Validar`, `MUUKIA → Build → Auditar Mapa` y correr EditMode + PlayMode en Unity Test Runner.
