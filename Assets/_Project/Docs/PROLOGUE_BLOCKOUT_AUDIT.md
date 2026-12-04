# MUUKIA — Auditoría Blockout Prólogo (Fase 2)

- **Fecha:** `2026-12-03 23:10:12`
- **Estado:** PASS (0 hallazgos)

- PR01_Casa: Gustavo es solo primera persona; CharacterController=1.48 m, ojos=1.36 m (sin renderer corporal en el builder).
- PR01_Casa · Mamá: esperada=1.64 m, bounds Renderer=1.671 m, base vs pivote=0.000 m.
- PR01_Casa · Mamá: coronilla=1.998 m, línea de ojos de Gustavo=1.710 m.
- PR01_Casa · Sofi interior: esperada=1.32 m, bounds Renderer=1.345 m, base vs pivote=0.000 m.
- PR01_Casa · Sofi parada: esperada=1.32 m, bounds Renderer=1.345 m, base vs pivote=0.000 m.
- PR01_Casa · Kike: esperada=1.52 m, bounds Renderer=1.549 m, base vs pivote=0.000 m.
- PR01_Casa · Carlitos: esperada=1.44 m, bounds Renderer=1.467 m, base vs pivote=0.000 m.
- PR01_Casa · Alexito: esperada=1.38 m, bounds Renderer=1.406 m, base vs pivote=0.000 m.
- PR01_Casa · Juanda: esperada=1.50 m, bounds Renderer=1.530 m, base vs pivote=0.000 m.
- PR01_Casa · Conductor sentado: esperada=1.75 m, bounds Renderer=1.377 m (postura sentada), base vs pivote=-0.029 m.
- PR01_Casa: puerta salida inicia cerrada (yaw=0.0°) y abre hacia afuera (openAngle=95.0°).
- PR01_Casa: puerta bus alineada al casco (hull Z=-8.60, trigger Z=-8.35).
- PR01_Casa: Door_Exterior_Blocker OK (startsLocked=True, debugUnlock=False, colliderEnabled=True); se prueba la ruta con el bloqueador temporalmente retirado como estado posterior al desbloqueo.
- PR01_Casa: barrido CapsuleCast tras desbloqueo (r=0.24, H=1.48) completo Spawn->PuertaExterior->Trigger_BoardBus_ExitPR01 (maxStepDelta=0.175 m <= 0.185 m).
- PR02_Autobus: curva=23.50s, Z_ini=6.75m, dist=290.75m, impactoZ=297.50m.
- PR02_Autobus: vista despejada (150m=True, 285m=True), pivote X=6.20 m.
- PR02_Autobus: secuencia sentada sin movimiento libre; clamp yaw=[-85°, 85°], pitch=[-28°, 35°].
- PR03_Restos: BusWreck_Root pose pos=(1.20, -0.15, 300.00), yaw=-22.0°.
- PR03_Restos: gateo unificado=0.64m < hueco=0.96m, abolladura+pedestal vacío OK.
- PR03_Restos: distancia Punto C -> Danzante = 13.7 m (despejada=True).
- PR03_Restos: CapsuleCast vertical PhysX (rEff=0.265m, crawlEff=0.690m, crouchBlocked=True) Punto A -> gateo -> Obs2 -> rampa -> Punto B -> Punto C OK (maxDelta=0.084 m <= 0.30 m).

## Hallazgos
- Ninguno (0).
