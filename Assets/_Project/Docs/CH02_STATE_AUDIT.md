# MUUKIA — Auditoría de estado para preparar el Capítulo 2

**Corte:** 3 de diciembre de 2026. Lectura estática del repositorio, documentos e informes. No se ejecutó Unity, no se regeneraron escenas y no se corrieron pruebas. El estado describe archivos e informes disponibles; requiere validación final en Unity.

## 1. Escenas, Build Settings y continuidad

| Escena | En disco | Build Settings | Flujo/checkpoint | Evidencia |
|---|---|---:|---|---|
| Bootstrap | Sí | 0 | Arranque, no checkpoint | Presente |
| MainMenu | Sí | 1 | Nueva partida → PR01 | Presente |
| PR01_Casa | Sí | 2 | PR01→PR02; checkpoint | Blockout PASS |
| PR02_Autobus | Sí | 3 | PR02→PR03; checkpoint | Blockout PASS |
| PR03_Restos | Sí | 4 | PR03→CH01_Casa; checkpoint | Blockout PASS |
| MT01–MT03 | No | — | Sin flujo/checkpoints | Ausentes |
| CH01_Casa | Sí | 5 | Checkpoint | MAP_AUDIT FAIL |
| CH01_Clinica | No | — | Referida por flujo y checkpoints | Ausente |
| CH01_Carretera | No | — | Referida por flujo y checkpoints | Ausente |
| CH01_Obregon | No | — | Referida por flujo y checkpoints | Ausente |
| CH01_Criptas | No | — | Referida por flujo y checkpoints | Ausente |
| CH01_End | No | — | Sin constante ni flujo | Ausente |
| ART_ScaleTest | Sí | — | Prueba, no checkpoint | Presente en disco |

Orden actual de Build Settings: Bootstrap → MainMenu → PR01_Casa → PR02_Autobus → PR03_Restos → CH01_Casa.

SceneTransitionManager codifica MainMenu → PR01_Casa → PR02_Autobus → PR03_Restos → CH01_Casa → CH01_Clinica → CH01_Carretera → CH01_Obregon → CH01_Criptas → MainMenu. Las cuatro escenas CH01 posteriores a Casa no existen en disco ni están en Build Settings. GameSession.FirstChapterScene apunta a PR01_Casa. ContinueGame valida el guardado y la escena incluida en Build Settings antes de cargarla.

SaveSystem.CheckpointScenes contiene PR01_Casa, PR02_Autobus, PR03_Restos, CH01_Casa, CH01_Clinica, CH01_Carretera, CH01_Obregon y CH01_Criptas. El guardado v2 incluye escena/spawn, flags narrativas, objetivos y pistas. Montaje y final no tienen checkpoint. CH02 necesitará registrar sus escenas tanto en flujo/build como en checkpoints para reanudación.

## 2. Estado por bloque

| Bloque | Estado | Base documental |
|---|---|---|
| Prólogo PR01–PR03 | **Parcial** | PROLOGUE_BLOCKOUT_AUDIT.md del 03-12-2026 informa PASS y 0 hallazgos de blockout/rutas. ART_STYLE_GUIDE.md presenta 5A–5C completas, pero 5D–5G (iluminación/bake/VFX, animación/cutscenes, audio/mezcla y QA final) pendientes. El PASS no certifica el pase visual final. |
| Montaje MT01–MT03 | **Ausente** | No hay escenas, entrada de build, flujo, checkpoint ni reporte. El guion “Lo que quedó” existe como intención narrativa, no como implementación verificable. |
| Capítulo 1 | **Parcial** | Existe solo CH01_Casa. MAP_AUDIT.md del 02-12-2026 registra FAIL y 15 hallazgos críticos. LEVEL_DESIGN_CH01.md define layouts para clínica y escenas 3–5, no prueba de implementación. BUILD_PROGRESS.md marca M0–M9/M9+ hechos, pero deja pendiente ejecutar Construir TODO, Validar y Test Runner en Unity; la evidencia espacial FAIL y las escenas faltantes pesan más que ese checklist. |

## 3. Sistemas reutilizables y huecos

| Sistema | Disponible | Hueco para CH02 |
|---|---|---|
| Diálogo | DialogueSequenceSO/DialogueManager, pasos de línea, pausa, acción, espera y flag; texto localizado | Añadir Ramírez/testigos con canon aprobado; interrupción/control de cámara y subtítulos universales por verificar. |
| Interacción [E] | PlayerInteraction con Input System, SphereCast/Raycast, IInteractable, prompt y distancia 2.2 m | Evidencia, cámara y escondites necesitan interacciones específicas. Verificar alcance y colisiones. |
| Notas/diario | ClueSystem/ClueDefinitionSO, DocumentViewerUI, IDs de pistas | No hay diario periodístico con clasificación de evidencia/corroboración; asegurar persistencia y relectura. |
| Objetivos | ObjectiveSystem, ObjectiveDefinitionSO, ObjectiveHUD, estado activo/completado y snapshot | Añadir metas de reportaje, separar opcionales de gates y restaurar tras checkpoint. |
| DoorLock | Disponible, con startsLocked/debugUnlockInBlockout | No usar desbloqueo de blockout en entrega; revisar cada salida y bloqueo injusto. |
| Checkpoints | CheckpointSystem y SaveSystem JSON v2 | No incluye CH02. Definir cuándo conservar batería, evidencia y flags; migración si se amplía esquema. |
| PhoneMessageUI | No encontrado | Releer mensaje de Ramírez con UI accesible y localizable, evitando convertir textos no aprobados en canon. |
| CinematicCameraRig | No encontrado como rig general; existe MainMenuCinematicCamera | Fades/cutscenes necesitan devolver control/input de forma segura. |
| Subtítulos | Panel_Subtitles en CH01 y diálogo con UI de texto | No se encontró servicio universal independiente; verificar legibilidad, timing y opciones. |
| AudioMixer | AudioSettingsService con Master/Music/SFX/Ambience/Voice/UI | Enrutar todas las escenas nuevas; no hay pruebas auditivas documentadas de prioridad/mono. |
| Camcorder | VideoCameraRig/VideoCameraSettingsSO/HUD: zoom, visión nocturna, batería y detección de objetivos; hook en CH01 | No está conectado a evidencia periodística/diario. Reglas de captura, batería recargable e integración con checkpoints faltan por validar. |
| Enemigo/IA | Existe AI/EnemyAI.cs | No se verificó FSM formal, NavMesh bake por escena ni cobertura de persecución. La amenaza nunca debe representar al pueblo Yaqui. |

## 4. Deuda técnica y pruebas

- MAP_AUDIT registra agaves sin collider; cama y sofá flotantes; maletas, lavabo e inodoro enterrados; foto flotante y fuera de alcance; solapes de equipaje; zonas inaccesibles (recámara de Mamá y patio del sedán). Solo 6/8 cuartos alcanzables.
- ART_STYLE_GUIDE deja 5D–5G pendientes. BUILD_PROGRESS documenta batchmode fallido porque Unity ya estaba abierto y por rechazo de LicenseClient; advierte que csc no equivale a la consola Unity. También deja pendiente ejecutar pruebas dentro del Test Runner.
- Archivos C# >500 líneas en el árbol actual: VideoCameraRig.cs (541), Chapter1GameDirector.cs (620), MeshFactory.cs (513), CameraRecordingHUD.cs (916), PlayerHUD.cs (941). La regla de AGENTS.md exige máximo 500 líneas.
- Búsqueda estática TODO/FIXME/HACK/NotImplementedException no halló TODOs activos inequívocos; las coincidencias fueron comentarios/documentación o aserciones.
- Hay pruebas EditMode de diálogo, objetivos, prólogo y Unease; PlayMode para smoke/walkthrough de CH01_Casa. BUILD_PROGRESS dice que falta correrlas en Unity. No hay tests CH02 para evidencia, visión nocturna/baterías, escondites, sigilo, NavMesh, persecución o reanudación.
- El repositorio presenta estado Git ampliamente modificado/no versionado (más de mil entradas); esta auditoría no atribuye ni limpia esos cambios.

## 5. Orden requerido antes de comenzar CH02

1. Terminar fases visuales/sonoras 5D–5G del Prólogo y validar en Unity el flujo PR01→PR03; mantener intacto el contenido narrativo.
2. Corregir los 15 hallazgos MAP_AUDIT, regenerar CH01_Casa desde builder y repetir auditoría espacial, alcance e interacción.
3. Construir el Montaje MT01–MT03 e integrarlo entre PR03 y Capítulo 1 con transición/checkpoint aprobados.
4. Completar escenas canónicas del Capítulo 1, reparar referencias BuildSettings/flujo, probar guardado y dejar auditorías/test runner PASS.
5. Resolver la contradicción editorial: el guion ubica asesinato y repetición del accidente después de CH01, pero titula ese final “FIN DEL CAPÍTULO 1”.
6. Una vez aprobadas estas dependencias, implementar CH02. Este documento no constituye aprobación de implementación.

