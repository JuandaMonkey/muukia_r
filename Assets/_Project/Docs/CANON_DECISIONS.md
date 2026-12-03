# MUUKIA — Decisiones Canónicas de Estructura, Nombres y Placeholders

> Registro oficial de decisiones aprobadas para la cadena **S1 → S2 → S3 → S4** sobre [SCRIPT_MONTAJE_CH01.md](file:///c:/Users/USER/muukia/Assets/_Project/Docs/SCRIPT_MONTAJE_CH01.md) (§1–§7 canon).

## 1. Mapeo de Carpetas y Nombres Canónicos de Escenas

Se conserva la raíz `Assets/_Project/Scenes/<Capítulo>/<Escena>/` (sin migrar a `Assets/Scenes/` y sin mover innecesariamente `Bootstrap`, `MainMenu` ni el Prólogo `PR01`–`PR03`). Cada escena nueva o migrada mantiene sus recursos dedicados dentro de su propia carpeta.

| Nombre previo / Alias | Nombre canon | Ruta oficial en el proyecto | Notas de migración |
|---|---|---|---|
| `Bootstrap` | `Bootstrap` | `Assets/_Project/Scenes/Bootstrap/Bootstrap.unity` | Sin cambios |
| `MainMenu` | `MainMenu` | `Assets/_Project/Scenes/MainMenu/MainMenu.unity` | Sin cambios |
| `PR01_Casa` | `PR01_Casa` | `Assets/_Project/Scenes/Prologue/PR01_Casa.unity` | Sin cambios |
| `PR02_Autobus` | `PR02_Autobus` | `Assets/_Project/Scenes/Prologue/PR02_Autobus.unity` | Sin cambios |
| `PR03_Restos` | `PR03_Restos` | `Assets/_Project/Scenes/Prologue/PR03_Restos.unity` | Destino actualizado a `MONTAGE_01` |
| *(Nuevo)* | `MONTAGE_01` | `Assets/_Project/Scenes/Montage/MONTAGE_01/MONTAGE_01.unity` | Montaje único (3 beats, 85 s objetivo / hasta 120 s) |
| `CH01_Casa` | `CH01_01_Home` | `Assets/_Project/Scenes/Chapter1/CH01_01_Home/CH01_01_Home.unity` | Migrada vía `AssetDatabase.MoveAsset` conservando GUID |
| `CH01_Clinica` | `CH01_02_Clinic` | `Assets/_Project/Scenes/Chapter1/CH01_02_Clinic/CH01_02_Clinic.unity` | Escena breve jugable + mensaje de Ramírez |
| `CH01_Carretera` | `CH01_03_Road` | `Assets/_Project/Scenes/Chapter1/CH01_03_Road/CH01_03_Road.unity` | Viaje Hermosillo → Obregón (`[PENDIENTE DE GUION]`) |
| `CH01_Obregon` | `CH01_04_Obregon` | `Assets/_Project/Scenes/Chapter1/CH01_04_Obregon/CH01_04_Obregon.unity` | Sitio configurable, Castillo y Vecino placeholder |
| *(Nuevo)* | `CH01_05_Crash` | `Assets/_Project/Scenes/Chapter1/CH01_05_Crash/CH01_05_Crash.unity` | Regreso al lugar del accidente y caída de estatua |
| *(Nuevo)* | `CH01_06_Pursuit` | `Assets/_Project/Scenes/Chapter1/CH01_06_Pursuit/CH01_06_Pursuit.unity` | Persecución guiada y justa del danzante |
| `CH01_Criptas` | `CH01_07_Crypts` | `Assets/_Project/Scenes/Chapter1/CH01_07_Crypts/CH01_07_Crypts.unity` | Exploración de criptas y entrada subterránea |
| *(Nuevo)* | `CH01_End` | `Assets/_Project/Scenes/Chapter1/CH01_End/CH01_End.unity` | Voz de Sofi (placeholder), negro, tenábaris, créditos |

## 2. Decisiones Técnicas y Narrativas Aprobadas (S2–S4)
- **Checkpoints de Montaje:** guardado al terminar `PR03_Restos` y al entrar en `CH01_01_Home`; **cero checkpoints intermedios** dentro de `MONTAGE_01`.
- **Duración de `MONTAGE_01`:** objetivo `85 s` (`25 / 25 / 35 s` por beat), tolerancia ajustable hasta `120 s` directamente en `TL_MONTAGE_01.playable` sin recompilar.
- **Estatua en el presente (`StatuePresentStateSO`):** estado provisional por defecto `RestoredNewStatue` (estatua repuesta sobre el pedestal del prólogo, que cae en `CH01_05_Crash`), configurable vía ScriptableObject sin rehacer la escena.
- **"Castillo" y Vecino en `CH01_04_Obregon`:** se usa el volumen de blockout `Location_Castillo_PLACEHOLDER` y un NPC `Vecino` con `DialogueSequenceSO` marcado `[PENDIENTE DE GUION]`, sin inventar lore ni nombres propios no aprobados.
- **Escenas sin guion literal (`CH01_03_Road` a `CH01_End`):** toda línea o texto no canon usa `[PENDIENTE DE GUION]` y claves de localización verificadas por `ScriptCompletenessValidator`.
