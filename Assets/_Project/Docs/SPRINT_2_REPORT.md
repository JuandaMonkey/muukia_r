# MUUKIA — Reporte de Sprint 2 (Montaje + Home + Clinic)

- **Fecha:** 2026-12-03
- **Estado:** PASS — integrado y validado en el proyecto original
- **Rama:** `rebuild-realista`

## Alcance preparado

- Builder para `MONTAGE_01`, con una escena, Timeline de tres beats configurados a 25/25/35 s y duración editable hasta 120 s.
- Builder de `CH01_02_Clinic`, con el ingreso de Mamá, objetivo de acompañarla, mensaje literal de Ramírez y salida al sedán.
- Migración de `CH01_Casa` a `CH01_01_Home` mediante `AssetDatabase.MoveAsset` y actualización parcial del flujo, guardado y BuildSettings.
- ScriptableObjects de objetivos, mensaje, estado provisional de la estatua; extensión de batería, evidencia y diario en los datos de checkpoint.
- Pruebas EditMode de referencias de BuildSettings y PlayMode para montaje y clínica.

## Verificación

- **`tools/verify_compile.ps1`: PASS**, los seis assemblies compilaron con sus referencias declaradas. Se corrigió el acceso del validador de completitud a claves que `ClueDefinitionSO` no exponía.
- **Proyecto original, Unity 6000.6.3f1:** BuildAll + Validator PASS (0 errores); MapAuditor PASS (0 hallazgos); auditor S2 PASS (MONTAGE_01 85 s, clínica 4 waypoints CapsuleCast despejados); EditMode 14/14 PASS; PlayMode 5/5 PASS; `tools/verify_compile.ps1` PASS (6/6 assemblies).
- `AssetDatabase.MoveAsset` migró `CH01_Casa` a `CH01_01_Home`; la escena nueva conserva el GUID original `807020630dd743440a6bf25d2d5b1458` y el archivo legacy ya no existe.
- Comprobado que las rutas de escena activas de BuildSettings existen y que los GUID de `.meta` del proyecto no están duplicados.
- El primer intento de BuildAll en el proyecto original se detuvo por el lock anterior; tras desaparecer `Temp/UnityLockfile`, se ejecutó el runner completo en el repo y todas las validaciones pasaron.

## Próximo paso para reanudar

El Sprint 2 está cerrado. `Assets/_Recovery/0.unity` permanece intacto.
