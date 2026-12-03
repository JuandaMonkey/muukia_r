# MUUKIA — Reglas del proyecto para agentes

## Contexto
Juego de terror en primera persona (Unity, URP, New Input System, Timeline), jugabilidad tipo Outlast 2, ambientado en Sonora. Estructura: MainMenu → Prólogo (PR01–PR03) → Montaje (MONTAGE_01) → CH01 (CH01_01_Home, CH01_02_Clinic, CH01_03_Road, CH01_04_Obregon, CH01_05_Crash, CH01_06_Pursuit, CH01_07_Crypts, CH01_End) → Capítulo 2. La estética de referencia es la escena MainMenu (ver Assets/_Project/Docs/ART_STYLE_GUIDE.md y MUUKIA_StyleProfile).

Fuente narrativa única: Assets/_Project/Docs/SCRIPT_MONTAJE_CH01.md; §§1–7 son canon y §8 son propuestas pendientes.

## Reglas inviolables
1. Todo es REGENERABLE por código con builders en MUUKIA.Editor.Build. Nunca edites escenas, prefabs ni assets a mano: si hay que cambiar algo, cambia el builder y regenera.
2. Máximo 500 líneas por archivo. Respeta los límites entre .asmdef (Game.Runtime no referencia Editor). Compila estricto con tools/verify_compile.ps1 después de cada cambio.
3. Todo asset generado cumple name == nombre de archivo; usa el helper común de guardado. Actualiza assets existentes preservando el GUID.
4. Consola limpia: 0 errores y 0 warnings de código MUUKIA tras BuildAll. Prohibido silenciar mensajes (#pragma warning disable, LogAssert.ignore, filtros de consola).
5. Datos narrativos y de balance en ScriptableObjects; flujo con máquinas de estados y eventos tipados; referencias serializadas (no FindObjectOfType en runtime); interfaces para interactuables; sin singletons nuevos.
6. Unidades en metros (1 unidad = 1 m). Cada escena tiene REF_Cube_1m y REF_Mannequin_1p50m. Mallas visuales separadas de colliders. 0 Missing Scripts, 0 materiales rosas.
7. Perfiles de personaje: Gustavo niño r=0.24, skin 0.04, H=1.48, ojos 1.36; Gustavo adulto según SCALE_SPEC.md (H=1.80, ojos 1.65, r=0.30). Eje cardinal único: +Z norte, +X este.
8. Todo recorrido jugable tiene prueba de ALCANZABILIDAD en el auditor (CapsuleCast por waypoints, desniveles <= 0.30 m, DoorLock con hook de flujo).
9. Sin gore explícito ni cuerpos. Cultura yaqui y sonorense con respeto (el antagonista no demoniza a un pueblo real). Salud mental sin estigma ni caricatura. Sin marcas ni logotipos reales; datos ficticios.
10. Presupuesto por escena: < 250k tris, < 300 draw calls, 60 FPS en PC medio.

## Cómo verificar (Windows / PowerShell)
- Compilación por assemblies: `./tools/verify_compile.ps1`
- Unity NO se puede ejecutar en batch si el Editor está abierto con este proyecto (Temp/UnityLockfile). Si el Editor está abierto, NO intentes lanzar Unity: dime qué menú debo ejecutar y espera mi salida.
- Con el Editor cerrado, verifica assemblies y luego ejecuta las auditorías: `pwsh -NoProfile -File tools/verify_compile.ps1` y `pwsh -NoProfile -File tools/run_audits.ps1 -UnityExe "<RUTA_UNITY>\\Editor\\Unity.exe"`.
- `tools/run_audits.ps1` ejecuta `MUUKIA.Build.BuildAllBatch`, auditoría CH01, y pruebas EditMode/PlayMode; conserva logs en `Logs/S1_*`.
- Lee Logs/*.log y reporta errores y warnings con archivo y línea.

## Flujo de trabajo
- Trabaja por fases; al terminar cada una, resume cambios, archivos tocados y resultados de verificación. Solo continúa sin confirmación si el usuario ha autorizado expresamente un sprint autónomo.
- Antes de cambiar nada en una fase nueva, lee la fuente narrativa única y los docs pertinentes de Assets/_Project/Docs/ y reporta el estado.
- No avances sobre bases rotas: si algo previo falla, avísame y propón el orden.
- Prefiere cambios pequeños y revisables; no refactorices fuera del alcance de la tarea.
- Cada fase termina con: compilación OK, pruebas EditMode/PlayMode relevantes, auditores en PASS y un reporte en Assets/_Project/Docs/.

## Definición de terminado
Compila sin errores, consola limpia, auditores y Validar en PASS, pruebas pasando, reporte entregado y sin cambios de diseño no aprobados.
