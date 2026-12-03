# MUUKIA — Plan de estabilización antes de CH02

**Estado:** Sprint 1 ejecutado y verificado; S2 no iniciado. Corte documental: 3 de diciembre de 2026. SCRIPT_MONTAJE_CH01.md es la fuente única: §§1–7 canon; §8 propuestas pendientes. Nombres actuales de escenas/build son pre-estabilización.

## Resumen del triage

- El orden canónico es MainMenu → PR01–PR03 → MONTAGE_01 → siete escenas CH01 → CH01_End. BuildSettings actual alcanza PR03→CH01_Casa y omite el Montaje.
- PROLOGUE_BLOCKOUT_AUDIT registra PASS para cápsulas/rutas básicas; ART_STYLE_GUIDE aún marca subfases 5D–5G pendientes.
- El builder del Prólogo ahora activa el gate narrativo: HasMirror + MirrorGivenToSofi + despedida liberan la salida. E2E PR01→PR02 y cadena hasta CH01 verificados. Falta el artefacto final 5G.
- MAP_AUDIT inicial enumeraba 15 hallazgos. Tres ya no se reproducían en la escena regenerada (cama individual, cama doble y sofá); los 12 restantes se corrigieron. La auditoría actual queda en PASS, 0 hallazgos.
- Clinica, Road, Obregon y Crypts se nombran en código o canon, pero no existen en disco/build; Crash, Pursuit y CH01_End tampoco existen.
- verify_asmdefs.ps1 no aparece en el árbol. Se autorizó reemplazarlo por tools/verify_compile.ps1 y crear tools/run_audits.ps1.
- S1 autorizado: arreglar el acceso al sedán, validar E2E del Prólogo/compuerta y corregir los 15 hallazgos de CH01, con regeneración y verificación en Unity cerrada.

## Tabla de pendientes

Esfuerzo estimado en días-persona de un desarrollador familiarizado con builders. Se conserva el reporte como fuente hasta reauditar; correcciones previas mencionadas en el informe no implican que escena generada actualmente haya sido regenerada.

| ID | Bloque | Pendiente | Severidad | Archivos / fuente afectados | Riesgo | Esfuerzo | Dependencias |
|---|---|---|---|---|---|---:|---|
| PR-P0-01 | Prólogo | **RESUELTO S1:** ejecutar recorrido MainMenu→PR01→PR02→PR03→CH01 y verificar transiciones/build final. | P0 bloqueante | ProjectSettings/EditorBuildSettings.asset; SceneTransitionManager.cs; builders PR; BuildAll/Validator | No llegar al siguiente bloque o estado de jugador/control inconsistente | 0.5 d | BuildAll/Validator y PlayMode E2E PASS |
| PR-P0-02 | Prólogo | **RESUELTO S1:** activar el gate de PR01 y probar espejo, Mamá/Sofi, flags HasMirror/MirrorGivenToSofi, despedida, desbloqueo y abordaje sin softlock. | P0 bloqueante | PrologueScene1Director.cs; InventoryFlags.cs; PrologueMirrorInteractable.cs; DoorLock.cs; builder PR01; tests | Gate que nunca abre, flag perdida o autobús no abordable | 0.5–1 d | PlayMode E2E PASS |
| PR-P1-01 | Prólogo | Cerrar subfase 5D: lighting, bake y VFX en PR01–PR03. | P1 importante | ART_STYLE_GUIDE.md; PrologueArtStyleBuilder.cs; LightingSetup.cs; builders de escenas | Atmósfera/render no conforme, arte no final | 2–4 d | Blockout PASS; validar presupuesto y visual en Unity |
| PR-P1-02 | Prólogo | Cerrar 5E: animaciones y cutscenes/head sway/impacto, manteniendo movimiento y recuperando control. | P1 importante | ART_STYLE_GUIDE.md; PrologueEffectsController.cs; PrologueHeadBob.cs; builders/assets de animación | Incoherencia de cámara, mareo o control retenido | 3–5 d | PR-P0-01 y 5D |
| PR-P1-03 | Prólogo | Cerrar 5F: audio, mezcla y legibilidad narrativa de ambientes, bus, tenábaris y silencio. | P1 importante | PrologueAudioFactory.cs; AudioSettingsService.cs; builders PR; mixer | Indicaciones inaudibles o mezcla no accesible | 2–4 d | Definición de audio; 5E |
| PR-P1-04 | Prólogo | Cerrar 5G: informe final de arte, rendimiento, referencias, missing scripts/materiales rosas y ejecución de QA. | P1 importante | ART_STYLE_GUIDE.md; PROLOGUE_ART_PASS_REPORT.md (por generar); auditor/Validator; assemblies | Marcar bloque terminado sin evidencia | 2–3 d | 5D–5F; herramienta estricta |
| PR-P2-01 | Prólogo | Actualizar estado documental: PROLOGUE_MAP_ANALYSIS aún declara Fase 2 “en curso”, aunque Blockout Audit es PASS y código de Fase 3 existe. | P2 pulido | PROLOGUE_MAP_ANALYSIS.md; reportes de fases | Ambigüedad sobre qué fase está aprobada | 0.25 d | Confirmar auditoría Unity actual |
| MT-P1-01 | Montaje | Implementar una escena única MONTAGE_01, predominantemente cinematográfica con transiciones jugables y duración canon objetivo 85 s, usando los beats §3. | P1 importante | Nuevo builder MONTAGE_01; ScriptableObjects; Timeline/sets; SCRIPT_MONTAJE_CH01.md | Montaje fuera de canon, duración que no permita leer imágenes/textos | 2–4 d | S1; preservar literalmente el guion §3 |
| MT-P1-02 | Montaje | Integrar MONTAGE_01 entre PR03 y Home, con checkpoint solo al terminar e iniciar Home. | P1 importante | SceneTransitionManager.cs; GameSession.cs; SaveSystem.cs; BuildSettings; tests | Montaje omitido, repetido o imposible de reanudar | 1–2 d | MT-P1-01; decisión de alias de nombres §8 |
| MT-P1-03 | Montaje | Implementar transiciones de época, subtítulos/textos y audio melancólico sin diálogos extensos, mostrando los beats literales. | P1 importante | Builder/Timeline; audio; tablas de texto; UI/subtítulos | Pérdida de contenido literal o tono | 2–4 d | MT-P1-01; assets y tiempos aprobados |
| MT-P1-04 | Montaje | Validar contenido respetuoso y continuidad: sin cuerpos/gore; habitación intacta de Sofi; espejo nunca reaparece; entrega a Home adulto. | P1 importante | Builder MONTAGE_01; reportes de auditoría; tests | Se contradice origen del juego o política de tono | 1–2 d | MT-P1-01–03 |
| CH-P0-01 | CH01 | **RESUELTO S1:** corregir la ruta al sedán. El punto inicial (13.2, 0, 3.2) quedaba dentro de la huella del coche; el punto libre de aproximación es (12.2, 0, 3.2). | P0 bloqueante | CH01CasaLayoutBuilder.cs; CH01CasaSceneBuilder.cs; MapAuditor.cs; MAP_AUDIT.md | Softlock: no alcanzar el auto, cierre funcional de CH01_Casa | 0.5–1 d | MapAuditor PASS y alcance interactuable validado |
| CH-P0-02 | CH01 | Implementar destino Home→Clinic. El flujo actual usa CH01_Casa→CH01_Clinica, pero Clínica no existe. Resolver alias/nombres conforme al canon CH01_01_Home/CH01_02_Clinic. | P0 bloqueante | SceneTransitionManager.cs; GameSession.cs; BuildSettings; SaveSystem.cs; builders Home/Clinic | Fallo de carga o fin prematuro | 2–5 d | S2; decisión §8 de convención de nombres |
| CH-P0-03 | CH01 | Completar el flujo canon hasta CH01_End; faltan Road, Obregon, Crash, Pursuit, Crypts y End en disco/build (**las seis escenas están pendientes de guion del autor**). | P0 bloqueante | SceneTransitionManager.cs; GameSession.cs; SaveSystem.cs; BuildSettings; builders nuevos | Flujo CH01 no termina ni guarda/reanuda | 6–12 d | Guiones de autor; S3/S4 |
| CH-P1-01a | CH01 | **RESUELTO S1:** agregar collider al agave de arquitectura en (11.65,0,6.10). | P1 importante | CH01CasaLayoutBuilder.cs; PrefabFactory_Props.cs; MAP_AUDIT.md | Traspaso a través de decoración | 0.25 d | MapAuditor PASS |
| CH-P1-01b | CH01 | **RESUELTO S1:** agregar collider al agave de prop en (0.50,0,0.55). | P1 importante | CH01CasaSceneBuilder.cs; PrefabFactory_Props.cs; MAP_AUDIT.md | Traspaso a través de decoración | 0.25 d | MapAuditor PASS |
| CH-P1-01c | CH01 | **RESUELTO S1:** agregar collider al agave de prop en (4.80,0,0.55). | P1 importante | CH01CasaSceneBuilder.cs; PrefabFactory_Props.cs; MAP_AUDIT.md | Traspaso a través de decoración | 0.25 d | MapAuditor PASS |
| CH-P1-02 | CH01 | **RESUELTO antes de S1:** la cama individual ya no aparece flotante en la auditoría actual. | P1 importante | CH01CasaSceneBuilder.cs; prefab de cama; auditor | Ruptura visual y contacto con suelo | 0.25 d | MAP_AUDIT PASS |
| CH-P1-03 | CH01 | **RESUELTO S1:** elevar la maleta enterrada minY=-0.050 (1.68,0,7.45). | P1 importante | CH01CasaSceneBuilder.cs; PrefabFactory_Props.cs; auditor | Objeto parcialmente oculto/interactuable confuso | 0.25 d | MAP_AUDIT PASS |
| CH-P1-04 | CH01 | **RESUELTO S1:** elevar el inodoro enterrado minY=-0.200 (4.25,0,8.10). | P1 importante | CH01CasaSceneBuilder.cs; PrefabFactory_Props.cs; auditor | Defecto visual/colisión potencial | 0.25 d | MAP_AUDIT PASS |
| CH-P1-05 | CH01 | **RESUELTO S1:** elevar el lavabo enterrado minY=-0.360 (5.55,0,8.20). | P1 importante | CH01CasaSceneBuilder.cs; PrefabFactory_Props.cs; auditor | Defecto visual/colisión potencial | 0.25 d | MAP_AUDIT PASS |
| CH-P1-06 | CH01 | **RESUELTO antes de S1:** la cama doble ya no aparece flotante en la auditoría actual. | P1 importante | CH01CasaSceneBuilder.cs; prefab de cama; auditor | Ruptura visual | 0.25 d | MAP_AUDIT PASS |
| CH-P1-07 | CH01 | **RESUELTO S1:** colocar FamilyPhoto obligatoria sobre soporte; mostrar a Gustavo, Sofi y Mamá antes del accidente. No bloquea progreso. | P1 importante | CH01CasaSceneBuilder.cs; clue prefab; auditor | Se pierde contraste familiar; defecto visual | 0.25 d | MAP_AUDIT PASS |
| CH-P1-08 | CH01 | **RESUELTO antes de S1:** el sofá ya no aparece flotante en la auditoría actual. | P1 importante | CH01CasaSceneBuilder.cs; prefab sofá; auditor | Ruptura visual | 0.25 d | MAP_AUDIT PASS |
| CH-P1-09 | CH01 | **RESUELTO S1:** separar Pack_Camara y Pack_Libretas sin solapamiento. | P1 importante | CH01CasaSceneBuilder.cs; MAP_AUDIT.md | Interacción/lectura de objeto ambigua | 0.25–0.5 d | MAP_AUDIT PASS |
| CH-P1-10 | CH01 | **RESUELTO S1:** separar Pack_Cargadores y Pack_Libretas sin solapamiento. | P1 importante | CH01CasaSceneBuilder.cs; MAP_AUDIT.md | Interacción/lectura de objeto ambigua | 0.25–0.5 d | MAP_AUDIT PASS |
| CH-P1-11 | CH01 | **RESUELTO S1:** hacer alcanzable y conservar como espacio narrativo obligatorio la Recámara de Mamá (7.6,0,6.4). No es gate de progreso y no se retira. | P1 importante | CH01CasaLayoutBuilder.cs; CH01CasaSceneBuilder.cs; auditor | Se pierden señales narrativas aprobadas; no bloquea avanzar | 0.5–1 d | CapsuleCast y MapAuditor PASS |
| CH-P1-12 | CH01 | **RESUELTO S1:** FamilyPhoto queda dentro del radio de interacción de 2.20 m; es obligatoria sin gate de progreso. | P1 importante | CH01CasaSceneBuilder.cs; PlayerInteraction.cs; auditor | Se pierde un beat familiar del guion | 0.25–0.5 d | MAP_AUDIT PASS |
| CH-P1-13 | CH01 | Crear y auditar CH01_03_Road, CH01_04_Obregon y CH01_07_Crypts. **Pendiente de guion del autor**; no inventar contenido narrativo. | P1 importante | SceneTransitionManager.cs; builders nuevos; SaveSystem.cs; BuildSettings | Discrepancia entre el recorrido documentado y escenas inexistentes | 4–8 d | Guion del autor; CH-P0-02 |
| CH-P1-14 | CH01 | Crear CH01_End y conectarlo con el cierre canon. **Pendiente de guion del autor**. | P1 importante | builder/end scene; SceneTransitionManager.cs; GameSession.cs; SaveSystem.cs | Sin cierre narrativo implementado | 1–3 d | Guion del autor |
| QA-P0-01 | Transversal | Compilar seis assemblies por referencias explícitas y auditar BuildAll/Validator/consola Unity. S1 ejecutó `tools/verify_compile.ps1`: seis assemblies compilados, 217 advertencias CS0649/CS0169 en Roslyn por campos serializados/no usados; la compilación de Unity concluyó sin warnings ni errores. | P0 bloqueante para cierre de Sprint 1 | tools/verify_compile.ps1; tools/run_audits.ps1; asmdefs; Logs/S1_*.log | Los warnings de Roslyn no son evidencia de fallo en Unity; revisar los campos realmente no usados en QA futura | 0.5–1 d | Mantener compilación por asmdefs; no silenciar diagnósticos |
| QA-P1-01 | Transversal | Ejecutar EditMode, PlayMode, BuildAll, Validator y auditorías espaciales tras correcciones. | P1 importante | Tests/Editor; Tests/Runtime; Validator; MapAuditor; PrologueBlockoutAuditor | Regresión de ruta/flags/checkpoints no detectada | 1–2 d | Fases implementadas; Unity Editor |
| QA-P2-01 | Transversal | Reducir archivos >500 líneas conforme AGENTS.md, en cambios acotados y con ensamblados correctos. | P2 pulido | VideoCameraRig.cs (541); Chapter1GameDirector.cs (620); MeshFactory.cs (513); CameraRecordingHUD.cs (916); PlayerHUD.cs (941) | Mantenimiento y cambios futuros con mayor riesgo | 2–5 d | No mezclar con los fixes P0; tests/regresión |

### Clasificación de los 15 hallazgos MAP_AUDIT

| Hallazgo | Severidad | ID del plan |
|---|---|---|
| Agave de arquitectura (11.65,0,6.10) sin collider | P1 | CH-P1-01a |
| Agave de prop (0.50,0,0.55) sin collider | P1 | CH-P1-01b |
| Agave de prop (4.80,0,0.55) sin collider | P1 | CH-P1-01c |
| Cama individual +0.040 m | P1 | CH-P1-02 |
| Maleta minY=-0.050 m | P1 | CH-P1-03 |
| Inodoro minY=-0.200 m | P1 | CH-P1-04 |
| Lavabo minY=-0.360 m | P1 | CH-P1-05 |
| Cama doble +0.040 m | P1 | CH-P1-06 |
| FamilyPhoto flotante +0.427 m | P1 | CH-P1-07 |
| Sofá +0.040 m | P1 | CH-P1-08 |
| Solape cámara/libretas | P1 | CH-P1-09 |
| Solape cargadores/libretas | P1 | CH-P1-10 |
| Recámara Mamá inaccesible | P1 (obligatoria narrativamente, no gate) | CH-P1-11 |
| Patio/sedán inaccesible | **P0** | CH-P0-01 |
| FamilyPhoto a 2.62 m, mayor que 2.20 m | P1 | CH-P1-12 |

El reporte enumera 15 hallazgos; se conservan separados para que cada objeto y solape tenga seguimiento individual.

## Sprints autorizados, gates y paralelismo

| Sprint | Alcance | Criterio de salida | Gate |
|---|---|---|---|
| S1 — Desbloquear y estabilizar | CH-P0-01; E2E del Prólogo; compuerta/transición de flujo; los 15 hallazgos MAP_AUDIT. | **PASS:** builders regenerados; BuildAll/Validator; auditorías PASS; E2E espejo→Mamá→Sofi→despedida→PR02→recorrido de autobús→PR03→encuentro→CH01; compilación de seis assemblies; EditMode 10/10 y PlayMode 3/3; Unity 0 warnings/0 errores. | Sprint autorizado y completado. S2 requiere aprobación posterior. |
| S2 — MONTAGE_01 + Home + Clinic | Una escena de montaje de ~85 s; CH01_01_Home y CH01_02_Clinic con guion literal §3–4, objetivos/transiciones y checkpoint. | Montaje aparece una vez entre PR03 y Home; Home/Clinic recorren beats canon, guardan/reanudan y terminan en el destino correcto. | Esperar aprobación de S1 antes de S2. |
| S3 — Road + Obregon | CH01_03_Road y CH01_04_Obregon; solo estructura técnica genérica hasta recibir guion. | Escenas alcanzables y conectadas; ningún diálogo/personaje/beat inventado. | Guion del autor pendiente para ambas escenas. |
| S4 — Crash + Pursuit + Crypts + End | CH01_05_Crash, CH01_06_Pursuit, CH01_07_Crypts y CH01_End. | Ruta/checkpoints completos; End usa voz de Sofi, negro, tenábaris y créditos conforme al canon. | Guion del autor pendiente para las seis escenas declaradas pendientes en §§2/5. |
| QA final | BuildAll/Validator, asmdefs, EditMode/PlayMode, auditores, rendimiento y regresión. | Cero errores/advertencias MUUKIA; pruebas y reportes PASS. | Confirmación antes de abrir CH02. |

**Paralelo:** durante S1 se pueden preparar checklists para S2–S4 y referencias visuales, sin tocar los mismos builders. En S2, montaje y Home/Clinic pueden desarrollarse en builders separados; integrar SaveSystem/BuildSettings/flujo en secuencia. En S3, Road y Obregon pueden blockoutearse en paralelo con archivos separados una vez recibido el guion. S4 puede prototipar escenas separadas tras guion; integración y E2E son secuenciales.

## Correcciones y ejecución de Sprint 1

Autorización de usuario: ejecutar S1 sin confirmaciones entre sus pasos. Unity Editor está cerrado según el usuario. Se puede usar la ruta encontrada en BUILD_PROGRESS/instalación del proyecto: C:/Program Files/Unity/Hub/Editor/6000.6.3f1/Editor/Unity.exe. Antes de batchmode, tools/run_audits.ps1 volverá a comprobar que Temp/UnityLockfile no exista.

S1 incluye CH-P0-01, E2E del Prólogo, compuerta/flujo y los 15 hallazgos de CH01. Resultado: PASS; los 3 hallazgos ya corregidos antes del Sprint siguen correctos y los 12 restantes se resolvieron en builders/auditor. `MAP_AUDIT.md` y `PROLOGUE_BLOCKOUT_AUDIT.md` reportan 0 hallazgos; Validator reporta 0 errores; PlayMode ejecuta diálogo/interacciones, abre el gate, reproduce los 23.5 s de PR02, llega a PR03, valida el cierre y termina en CH01. EditMode=10/10, PlayMode=3/3. Logs y XML están en `Logs/S1_*`. El compilador Roslyn directo emitió 217 warnings CS0649/CS0169 (principalmente campos serializados asignados por Unity o builders); BuildAll/test runners de Unity registraron 0 warnings y 0 errores. No se suprimieron warnings. No iniciar S2 hasta aprobación.

## Decisiones que faltan

### Montaje — canon establecido y conflictos §8

Canon: una escena MONTAGE_01, mixta pero predominantemente cinematográfica, 85 s, tres beats/guion §3; entra después de PR03 y guarda al finalizar y comenzar Home. Sin checkpoint intermedio.

Conflictos aún por decidir, §8 marcado como propuesta: ubicación de carpetas Assets/Scenes frente a Assets/_Project/Scenes; si 85 s admite extensión hasta ~120 s; uso de Timeline/sets aditivos. La escena sigue siendo una sola independientemente de la herramienta.

### CH01 — canon establecido y conflictos §8

Canon: siete escenas más CH01_End. Home y Clinic tienen guion literal. Clínica breve jugable. Recámara de Mamá es alcanzable y obligatoria narrativamente, pero no bloquea el progreso. FamilyPhoto es obligatoria y accesible, pero no gate. CH01_End reproduce voz de Sofi, negro, tenábaris y créditos.

Road, Obregon, Crash, Pursuit, Crypts y End están marcadas como **pendientes de guion del autor**; se puede preparar infraestructura genérica sin inventar diálogos/personajes/giros.

Conflictos §8 pendientes: nombres actuales (CH01_Casa, CH01_Clinica, etc.) frente a convención CH01_01_Home…CH01_07_Crypts; carpetas Assets/_Project/Scenes frente a Assets/Scenes. Resolver la estatua (pedestal vacío del Prólogo vs caída de estatua en Crash), definir “castillo” y función del vecino. Las notas son propuestas, no canon.

### CH02

Decisiones narrativas, víctima, vínculo del asesinato, criptas y final de capítulo quedan en pausa. No se usarán para alterar alcance de estabilización.

