# MUUKIA — Sprint 3 (Road + Obregón)

- **Fecha:** 2026-12-03
- **Estado:** PASS
- **Escenas:** `CH01_03_Road`, `CH01_04_Obregon`

## Entregado

- Generadores reproducibles de ambas escenas en `Assets/_Project/Scenes/Chapter1/<escena>/`.
- Road: bloque de carretera sonorense con spawn adulto, objetivo de avance, salida interactiva y checkpoint a Obregón.
- Obregón: calle y fachadas de blockout, perímetro del crimen sin cuerpo/gore, evidencia grabable, Vecino con diálogo y localización `[PENDIENTE DE GUION]`, zona `Location_Castillo_PLACEHOLDER` sustituible y salida/checkpoint.
- El activo `ObregonSceneConfigSO` ahora controla de verdad el acceso al sitio y la visibilidad del marcador de víctima sin cuerpo.
- El auditor verifica ambas escenas, componentes mínimos, evidencia y recorridos CapsuleCast. Los waypoints terminan antes de las zonas interactivas; estas permanecen alcanzables.
- Evité reescribir el PNG generado del polvo cuando los bytes generados coinciden; esto elimina una colisión de archivo mapeado durante regeneraciones consecutivas.

## Verificación final

- `tools/verify_compile.ps1`: PASS, 6/6 assemblies con referencias explícitas. El compilador Roslyn muestra advertencias CS0649 preexistentes de campos serializados opcionales; no hubo errores.
- Unity `BuildAll + Validator`: PASS, `STATUS: PASS (0 errores)`.
- Auditoría `MapAuditor` + `Chapter1SceneAuditor`: PASS, cero hallazgos; rutas CapsuleCast limpias en clínica, carretera y Obregón.
- EditMode: PASS, 14/14.
- PlayMode: PASS, 5/5.
- `ScriptCompleteness`: cinco textos pendientes intencionales de Vecino/placeholder; el build de desarrollo los lista. El build release debe continuar fallando mientras exista texto pendiente.
- GUIDs: 1,298 `.meta` examinados, cero GUIDs duplicados.

## Pendiente de autor

- Completar el guion literal del Vecino y decidir, desde `ObregonSceneConfigSO`, si el acceso al sitio queda abierto y si se muestra el marcador de víctima. No se fija víctima ni contenido de crimen en este sprint.

## Notas del entorno

- Unity ejecutó correctamente las validaciones batch. El log del cliente de licencias presenta respuestas 404 de entitlement en el entorno, pero no impidió BuildAll, auditorías ni tests.
- `Assets/_Recovery/0.unity` y su carpeta de recuperación no se editaron ni se incluyen en el commit.
