# MUUKIA — Propuestas Narrativas y Ambientales (`PENDIENTES DE APROBACIÓN`)

> **Aviso estricto de canon:** Todo lo listado en este documento es **PROPUESTA** de diseño para enriquecer la exploración no lineal, el `ClueSystem`, la mecánica de videocámara y `UneaseManager` en la Escena 1 (`CH01_Casa`). **Nada de esto se considera canon ni se implementará como texto cerrado sin tu aprobación explícita.**

---

## 1. Canon Verificado (Inamovible)
- El único texto hablado y acción escénica aprobada en Escena 1 es el guion literal proporcionado:
  - Gustavo (28 años) empacando camisas, cámara, cargadores, libretas y equipo de reportero en su casa de Hermosillo por la mañana.
  - Mesa con medicamentos, recetas y vaso con agua; reloj, refrigerador y tránsito lejano.
  - Diálogo exacto con Mamá en el comedor hasta:  
    *MAMÁ: "Eres igualito a tu papá cuando te pones así."* → silencio de Gustavo → *GUSTAVO: "Bueno… tengo que llevarte a tu cita."*
- Escenas 2–5 **no tienen guion aprobado aún**: únicamente layout explorable y objetivos genéricos.

---

## 2. Propuestas de Pistas Opcionales en Escena 1 (`ClueSystem`) — **[PROPUESTA]**

Todas serían opcionales (`countsTowardProgress = true` únicamente para conteo de colección/progreso de ambiente; no bloquean el flujo principal). Se almacenarían como `ClueDefinitionSO` + `TextTableSO`:

| ID Propuesta | Ubicación sugerida | `ClueType` | Descripción de la propuesta |
| :--- | :--- | :--- | :--- |
| **`PROPUESTA P-01`**<br>`CLUE_CH01_S1_Calendar` | Cocina (muro cerca del refri) | `EnvironmentalNote` / `Photo` | Calendario de abarrotes/tienda de barrio del mes en curso con la fecha del viaje y de la cita médica de mamá encerradas con pluma roja; varios días anteriores tachados con trazos irregulares. |
| **`PROPUESTA P-02`**<br>`CLUE_CH01_S1_Prescription` | Comedor (mesa junto a las pastillas) | `Document` | Receta médica doblada a nombre de la madre con dosis de mañana/noche y nota escrita por Gustavo recordando tomar con agua; sugiere agotamiento reciente sin dramatismo exagerado. |
| **`PROPUESTA P-03`**<br>`CLUE_CH01_S1_FamilyPhoto` | Pasillo / Credenza de Sala | `Photo` | Fotografía doméstica ligeramente amarillenta (Gustavo más joven junto a sus padres). El rostro del padre queda parcialmente sombreado por el ángulo de la ventana / vidrio del marco. |
| **`PROPUESTA P-04`**<br>`CLUE_CH01_S1_FatherWatchNote` | Recámara de Mamá (buró) o caja en Sala | `EnvironmentalNote` | Objeto cotidiano del padre (p. ej., reloj de pulso detenido o libreta vieja de bolsillo con una dirección antigua tachada en el sur de Sonora). Refuerza el peso de la frase *"Eres igualito a tu papá"*. |
| **`PROPUESTA P-05`**<br>`CLUE_CH01_S1_ReporterNotebook` | Recámara de Gustavo / Escritorio | `Document` | Libreta de notas de trabajo de Gustavo: borrador seco de las notas asignadas en Ciudad Obregón (fechas, contactos, horario del traslado). Mantiene el realismo periodístico previo al terror. |
| **`PROPUESTA P-06`**<br>`CLUE_CH01_S1_ReligiousStamp` | Recámara de Mamá / Pasillo | `EnvironmentalNote` | Estampa religiosa cotidiana doblada junto a unas llaves o rosario en la mesita; ancla cultural realista del noroeste mexicano sin caricatura. |

---

## 3. Propuesta de Mecánica de Videocámara (`VideoCameraRig`) — **[PROPUESTA]**

### **`PROPUESTA P-07` — "Lo que el visor y el IR sí alcanzan a registrar"**
Para dar peso mecánico a la videocámara desde la Escena 1 sin romper la calma ni meter *jump scares*:
1. **Contraste de iluminación en interior:** Al usar el zoom (`ZoomNormalized`) o Night Vision (`F`) en rincones profundos de la casa (pasillo sin sol directo, parte trasera del clóset o vidrio de ventana con reflejo), el sensor IR / compensación de exposición del visor permite distinguir **detalles muy sutiles invisibles a simple vista** en la penumbra natural:
   - Un rastro leve de **humedad/polvo marcado** en la esquina inferior del zoclo del pasillo (`Decal` DBuffer sutil activable o detalle de textura solo legible bajo ganancia IR / zoom).
   - **Línea de enfoque / encuadre:** Al encuadrar un objeto alterado por `Unease` (`DisplacePose` o marco ligeramente inclinado) con la cámara en `REC`, el medidor de enfoque/visor muestra un micro-ajuste óptico silencioso y una leve interferencia VHS (sin sonido estridente), registrando silenciosamente una pista ambiental o flag de observación (`observed_unease_via_camera`).
   - En Escena 1 esto **no muestra monstruos ni fantasmas**; solo prepara al jugador orgánicamente para aprender que **la cámara ve lo que el ojo pasa por alto en la sombra**, herramienta clave para Escenas 4 y 5.

---

## 4. Propuestas de Eventos `Unease` por Progreso (Escena 1) — **[PROPUESTA]**

> Reglas aplicadas a todas las propuestas de `Unease`:  
> - **Disparador exclusivamente por PROGRESO** (`NarrativeFlags` / `ObjectiveSystem` / habitaciones visitadas), **nunca por timers**.  
> - `RequirePlayerNotLooking = true` y `CancelIfPlayerLooksDuringTransition = true`.  
> - Techo máximo en Escena 1: `Decay <= 0.08` (apenas perceptible; *"algo no cuadra"*).  
> - Cero sonidos fuertes ni aparición de entidades.

| ID Propuesta | Condición de Progreso (`NarrativeFlags` / `ObjectiveSystem`) | Mutación fuera de vista (`UneaseAnchor`) | Efecto psicológico esperado |
| :--- | :--- | :--- | :--- |
| **`PROPUESTA P-08`**<br>`UE_S1_BedroomDoorAjar` | Al salir de Recámara de Gustavo y revisar 2+ cuartos (`rooms_visited >= 3`) | La puerta de Recámara de Mamá o del Baño (que el jugador no tocó) pasa suavemente de cerrada a entreabierta unos `18°` (`OpenDoorAjar`). | Sensación de corriente de aire o de que alguien ya pasó por el pasillo un instante antes. |
| **`PROPUESTA P-09`**<br>`UE_S1_ChairAngleShift` | Tras empacar >= 2 objetos del equipo (`packed_count >= 2`) y entrar en Cocina/Recámara | Una silla del comedor opuesta a Mamá aparece levemente girada `15–20°` como si alguien se acabara de levantar (`DisplacePose` sutil). | Rompe imperceptiblemente la simetría cotidiana de la mesa. |
| **`PROPUESTA P-10`**<br>`UE_S1_HallPhotoTilt` | Al haber completado todo el equipaje (`ch01_s1_pack_gear` completo) | Un cuadro pequeño del pasillo se inclina `5°` (`DisplacePose`) y aparece una mancha mínima de humedad seca casi imperceptible (`RevealDecal` opacidad `0.20`). | Incomodidad silenciosa al volver por el pasillo de `1.20 m`. |
| **`PROPUESTA P-11`**<br>`UE_S1_HallwayBulbDip` | Tras el diálogo con Mamá (`gustavo_silencio_papa == true`), camino hacia puerta patio / cochera | El foco tenue del pasillo ejecuta un parpadeo eléctrico sutil (`FlickerProfileSO`). | Subraya el peso emocional del silencio antes de salir al auto. |

---

## 5. Pensamientos Internos Opcionales (`PackableItemInteractable`) — **[PROPUESTA APAGADA POR DEFECTO]**

| ID Propuesta | Flag / Activación | Clave en `SO_TextTable_Master` | Estado por defecto |
| :--- | :--- | :--- | :--- |
| **`PROPUESTA P-12`** | `showOptionalThoughts = false` en `PackableItemInteractable` | `ch01.s1.thought.{shirts,camcorder,chargers,notebooks,reporter_kit,car_not_ready}` | **Apagado por defecto** (`false`); solo se muestran pensamientos internos si se aprueban explícitamente. |
