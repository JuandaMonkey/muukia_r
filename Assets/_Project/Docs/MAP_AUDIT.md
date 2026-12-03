# MUUKIA — Auditoría Espacial y Geométrica de `CH01_Casa`

- **Fecha de ejecución en Editor:** `2026-12-03 02:35:08`
- **Estado:** PASS (0 hallazgos críticos)

## Correcciones Aplicadas Previamente en Builders (Antes → Después)
| Área / Prefab | Problema detectado | Corrección en Builder |
| :--- | :--- | :--- |
| `CH01CasaLayoutBuilder` (Puerta Este patio) | Bisagra en `Z=5.29` con rot `(0,-90,0)` proyectaba hoja hacia `+Z` dentro del muro norte (`5.29..6.27`). | Rotación corregida a `Euler(0, 90, 0)` para cubrir el vano `[4.31..5.29]` y `openAngle = -90°`. |
| `CH01CasaLayoutBuilder` (Puertas interiores) | `openAngle = +90°` abría las hojas hacia el pasillo estrecho de `1.20 m`. | `openAngle = -90°` abriendo hacia el interior de cada habitación. |
| `CH01CasaLayoutBuilder` (Muros y Losas) | Losas Este (`10.0`) y juntas de `Wall4m`/`Wall1m` en muro Norte/Oeste solapaban `0.10–0.50 m`. | Remates recolocados a `X=10.5` (`scale.x=0.5`), `Z=8.30` (`scale.z=0.30`) y juntas exactas sin superposición. |
| `CH01CasaSceneBuilder` (Recámara Gustavo) | `Closet` solapaba `0.32 m` con `BedSingle`; `Pack_Camisas` flotaba a `Y=0.52` sobre colchón de `0.50 m`. | Cama en `Z=7.42`, Closet a `scale.x=0.75`, collider de cama ajustado a `0.50 m` y `Pack_Camisas` a `Y=0.500 m`. |
| `CH01CasaSceneBuilder` (Comedor + Mamá) | Cápsula de Mamá (`1.44`) compartía collider exacto de silla (`1.42`) e iba directo sobre la mesa. | Retirado collider redundante en la silla ocupada + waypoints rodeando la mesa (`WP1_ClearChair → WP5_SedanSide`). |

## Métricas de Auditoría en Escena
- Revisados 54 objetos de mobiliario/props y 42 segmentos de muro.
- Vanos de puertas verificados: 5.
- Rejilla de cápsula (0.40m): 504 celdas libres; 8/8 cuartos alcanzables desde spawn.
- Spawns verificados: Player=(1.80, 0.05, 6.80), Mamá=(6.00, 0.00, 1.44).
- Interactuables clave verificados al alcance (<= 2.20m): 12.
- Luces activas: 12 totales, 2 con sombra (máx permitido 4).

## Hallazgos Críticos
- Ninguno (0).
