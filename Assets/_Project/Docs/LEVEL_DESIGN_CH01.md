# MUUKIA — Diseño de Nivel y Arquitectura Narrativa (`Capítulo 1: El Regreso`)

> Documento maestro de diseño espacial para **Escena 1 (Hermosillo, completa)** y **layouts explorables de Escenas 2–5**.  
> Escala rigurosa `1 u = 1 m` conforme a [SCALE_SPEC.md](file:///c:/Users/USER/muukia/Assets/_Project/Docs/SCALE_SPEC.md).  
> Todo diálogo mostrado en Escena 1 corresponde al **guion canon**. Las pistas opcionales, revelaciones de cámara y mutaciones `Unease` son propuestas sujetas a aprobación en [NARRATIVE_PROPOSALS.md](file:///c:/Users/USER/muukia/Assets/_Project/Docs/NARRATIVE_PROPOSALS.md).

---

## Parte I — Escena 1: `CH01_Casa` ("Una despedida cotidiana" · Hermosillo · Mañana)

### 1. Identidad Visual, Atmosférica y Sonora
- **Referencia tonal:** Realismo sucio vernáculo del noroeste de México (muros enjarrados/block, loseta doméstica gastada, madera oscura, lámina galvanizada/oxidada en el patio, tierra desértica y sol duro de Sonora entrando por ventanas este y sur con partículas de polvo en el aire).
- **Contraste de luz:** Exterior matutino intenso entrando en haces oblicuos por ventanas con persianas; rincones internos y pasillo en penumbra profunda. Máximo **3 luces con sombra simultáneas** (Sol direccional/spot de ventana este + spot suave en corredor/comedor + foco cálido focal).
- **Paisaje sonoro 3D (Mixer `SFX`/`Ambience`):**
  1. **Reloj de pared** (`tick` constante en Comedor/Cocina, punto focal de calma cotidiana).
  2. **Refrigerador** (`hum` de compresor en Cocina, `1.70 × 0.65 × 0.65 m`).
  3. **Tránsito lejano matutino** (ventanas Sur/Este de Sala/Comedor hacia la calle).
- **Tono de horror:** *"La calma — algo no cuadra"* (`GlobalDecay ≈ 0.00–0.05`, techo máximo `0.08`, **cero sustos/jump scares**).

---

### 2. Planta Arquitectónica Acotada (`1 u = 1 m`)

- **Sistema de coordenadas interiores de la casa:** `X ∈ [0.00, 9.60]` (Oeste → Este, `9.60 m`), `Z ∈ [0.00, 9.00]` (Sur → Norte, `9.00 m`).
- **Patio / Cochera Oeste:** `X ∈ [-4.60, -0.25]`, `Z ∈ [-0.25, 9.00]` (`4.35 × 9.25 m`), separado por el muro exterior Oeste (`X = -0.25..0.00`, espesor `0.25 m`).
- **Espesores:** muros exteriores `0.25 m` (`-0.25..0.00`, `9.60..9.85`, `-0.25..0.00`, `9.00..9.25`); muros interiores `0.15 m`. Altura libre interior `2.70 m`.

```text
         Norte (+Z = 9.00, muro ext 0.25)
    -4.60         -0.25|0.00        3.50|3.65   4.75|4.90   5.65|5.80             9.60|+0.25
      +-------------+--+------------+--+---------+----+------+--+-------------------+
      |             |  |            |  |  BAÑO   |           |  |                   | 9.00
      |   PATIO     |  | RECÁMARA   |  | 2.00 x  |  (Clóset  |  |    RECÁMARA       |
      |   OESTE     |V |   MAMÁ     |  |  2.80   |   paso)   |  |    GUSTAVO        |
      |  (tierra y  |  | 3.50x3.80  |  +---[P2]--+-----------+  |   3.80 x 3.80     | V (Sol
      |   macetas)  |  |   [Cama]   |  | Alcoba  |              |  [Cama 0.50m]     |   mañana)
      |             |  +-----[P1]---+--+  1.10m  +-----[P3]-----+  [Escritorio]     |
      + - - - - - - +===[MURO 0.15m]================================================+ 5.20/5.05
      |             | [Pext 1.00x2.10]                                              |
      |  COCHERA    |  PASILLO (ancho libre 1.20 m, X=0..5.80)          SALA        |
      |  TECHADA    |===[MURO 0.15m]=============+                   3.15 x 5.05    | V (Sol
      |   [SEDÁN]   |                            |     COMEDOR                      |   mañana)
      | 4.50 x 1.80 |    COCINA                  |   2.95 x 3.70    [Sofá 0.42m]    |
      |   x 1.45    |  3.35 x 3.70    Paso 1.40m |  [Mesa 0.75m]    [TV / Repisa]   |
      |   (Mira     | [Refri 1.70]      abierto  |  [Mamá + Meds]                   |
      |    hacia    | [Reloj]                    |                                  |
      |    Sur)     +----------[V]---------------+-------[V]------------+---[V]-----+ 0.00/-0.25
                                                Calle / Tránsito lejano (Sur -Z)
```

#### Desglose exacto por habitación (8 espacios requeridos)

| # | Espacio | Coordenadas (m) | Dimensión Libre | Puertas / Vanos (`m`) | Ventanas (`0.95` + `1.20 m`) | Landmarks y Rol Funcional |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 1 | **Recámara de Gustavo** | `X: 5.80..9.60`, `Z: 5.20..9.00` | `3.80 × 3.80 m` | `[P3]` `0.90 × 2.05` al Pasillo/Sala (`Z=5.05..5.20`, `X=6.20..7.10`) | Este `X=9.60`, `Z=6.30..7.90` (`1.60 m`) | Punto de inicio probable. Cama (`0.50 m`), maleta abierta, **camisas**, escritorio (`0.75 m`) con **cargadores** y **libretas**. |
| 2 | **Pasillo** | `X: 0.00..5.80`, `Z: 3.85..5.05` (+ alcoba `X: 3.65..4.75`, `Z: 5.05..6.20`) | **`1.20 m`** principal / **`1.10 m`** alcoba | Puerta ext `[Pext]` `1.00 × 2.10` (`X=0.00, Z=3.95..4.95`); conecta `[P1]` y `[P3]` | Cristal superior/lateral en puerta `[Pext]` | Eje vertebral de la casa. Enmarca la salida al Sedán al Oeste y el comedor al Sureste. Marcos familiares + foco tenue. |
| 3 | **Recámara de Mamá** | `X: 0.00..3.50`, `Z: 5.20..9.00` | `3.50 × 3.80 m` | `[P1]` `0.90 × 2.05` (`Z=5.05..5.20`, `X=2.20..3.10`) | Oeste `X=0.00`, `Z=6.40..7.80` (`1.40 m`) | Cama ordenada (`0.50 m`), buró con lámpara apagada, estampa religiosa, objetos opcionales del papá / recetas previas (`PROPUESTA`). |
| 4 | **Baño** | `X: 3.65..5.65`, `Z: 6.20..9.00` | `2.00 × 2.80 m` | `[P2]` `0.90 × 2.05` (`Z=6.05..6.20`, `X=3.75..4.65`) | Ventilación alta (`> 1.80 m`) | Espejo sobre lavabo, grifo que no gotea todavía, botiquín vacío (las medicinas ya están en el comedor). |
| 5 | **Sala** | `X: 6.45..9.60`, `Z: 0.00..5.05` | `3.15 × 5.05 m` | Abierta al Comedor y Pasillo (`X=5.80..9.60`) | Este `Z=1.50..3.30` (`1.80 m`); Sur `Z=0.00, X=7.20..8.60` | Sofá (`0.42 m`), mesa de centro, credenza/TV CRT, **videocámara** de Gustavo sobre mueble, álbum/calendario opcional (`PROPUESTA`). |
| 6 | **Comedor** | `X: 3.50..6.45`, `Z: 0.00..3.70` | `2.95 × 3.70 m` | Abierto al Este hacia Sala y al Oeste paso `1.40 m` a Cocina (`X=3.35..3.50`) | Sur `Z=0.00, X=4.20..5.80` (`1.60 m`) | **Mamá sentada** en silla (`0.45 m`) junto a mesa (`0.75 m`) con **medicamentos**, **recetas** y **vaso con agua**. Luz matutina oblicua. |
| 7 | **Cocina** | `X: 0.00..3.35`, `Z: 0.00..3.70` | `3.35 × 3.70 m` | Paso abierto `1.40 m` hacia Comedor (`X=3.35, Z=0.70..2.10`) | Sur `Z=0.00, X=1.20..2.40` (`1.20 m`) | Refrigerador (`1.70 × 0.65 × 0.65 m`) en `(0.45, 0, 0.45)` con zumbido 3D, reloj en muro norte (`3.65`), fregadero, tarja y calendario de tienda. |
| 8 | **Patio / Cochera** | `X: -4.60..-0.25`, `Z: -0.25..9.00` | `4.35 × 9.25 m` | Acceso desde `[Pext]` (`X=0.00, Z=4.45`); portón sur abierto | Exterior abierto / cochera techada `2.70 m` | **Sedán (`4.50 × 1.80 × 1.45 m`)** estacionado en `( -2.40, 0, 2.30 )` mirando al Sur (`-Z`), suelo de concreto agrietado + tierra, plantas desérticas y reja. |

---

### 3. Líneas de Visión y Puntos de Referencia (Landmarks)
1. **Desde Recámara de Gustavo → Sala/Comedor:** Al cruzar la puerta `[P3]` (`0.90 × 2.05`), la vista apunta en diagonal Sureste hacia el haz de sol en la **Sala** y la silueta de **Mamá sentada en el Comedor** observando cómo Gustavo termina de empacar.
2. **Desde Sala → Comedor:** Línea limpia sin muros intermedios; el sofá (`0.42 m`) no tapa la mesa (`0.75 m`) ni a Mamá sentada (`1.12 m` ojos), manteniendo su presencia en la periferia mientras exploras.
3. **Desde Comedor → Cocina:** El vano de `1.40 m` deja ver el refrigerador (`1.70 m`) y escuchar el reloj + compresor con atenuación espacial coherente.
4. **Desde Pasillo → Cochera:** Al mirar hacia el Oeste por el corredor de `1.20 m`, el cristal superior de `[Pext]` encuadra el costado y techo del **Sedán** esperando bajo la cochera.

---

### 4. Exploración NO Lineal, Objetivos y `ClueSystem`

El jugador **no es guiado por pasillos cerrados ni puertas bloqueadas arbitrariamente**: desde el inicio puede recorrer las 8 áreas en cualquier orden. El sistema de objetivos (`ObjectiveSystem`) revela y registra metas dinámicamente según lo que Gustavo inspecciona:

#### Objetivos Principales (`ObjectiveSystem`)
| Clave (`objectiveId`) | Desencadenante | Naturaleza | Descripción funcional |
| :--- | :--- | :--- | :--- |
| `ch01_s1_pack_gear` | Inicio / primera inspección de maleta o equipo | **No lineal (checklist interno vía `NarrativeFlags`)** | Empacar en cualquier orden: **camisas** (`packed_shirts`), **cámara** (`packed_camera`), **cargadores** (`packed_chargers`) y **libretas** (`packed_notebooks`). Al empacar la cámara se habilita la flag `camera_packed` (desbloquea `VideoCameraRig`). |
| `ch01_s1_arrange_meds` | Acercarse a mesa de comedor o completar equipaje | Progresivo | Revisar las recetas/vaso de agua y **acomodar los medicamentos** de Mamá sobre la mesa (mañana y noche). |
| `ch01_s1_talk_mother` | Al completar equipaje + medicinas (o al interactuar con Mamá tras preparar cosas) | Canónico | Secuencia de diálogo **literal del guion** con Mamá en el comedor. |
| `ch01_s1_go_to_car` | Al terminar el diálogo canon (`"Bueno… tengo que llevarte a tu cita."`) | Cierre de escena | Salir por `[Pext]` al Patio/Cochera e interactuar con el **Sedán** → fade a negro y transición a Escena 2 (`CheckpointSystem` guarda avance). |

#### Flag Narrativo Persistente (`NarrativeFlags`)
- Al reproducirse la línea canónica de Mamá:  
  > *MAMÁ: Eres igualito a tu papá cuando te pones así.*  
  seguida por el silencio medido de Gustavo (`~2.2–2.8 s` sin UI ni interrupciones, antes de *"Bueno… tengo que llevarte a tu cita."*), `DialogueManager` / director registra en `NarrativeFlags`:
  - **`ch01_s1_dad_resemblance_silence = true`** (persistido en `SaveSystem` v2 para ser consultado en escenas posteriores del Capítulo 1).

#### Pistas Opcionales (`ClueSystem`) y Uso Sugerido de Videocámara
- Objetos opcionales distribuibles por la casa (fotos, recetas médicas, calendario de tienda, notas domésticas, objetos del papá): todos detallados como **`PROPUESTA`** en [NARRATIVE_PROPOSALS.md](file:///c:/Users/USER/muukia/Assets/_Project/Docs/NARRATIVE_PROPOSALS.md).
- **Propuesta de mecánica de videocámara (`VideoCameraRig`):** ver propuesta `P-07` en [NARRATIVE_PROPOSALS.md](file:///c:/Users/USER/muukia/Assets/_Project/Docs/NARRATIVE_PROPOSALS.md) (cómo el visor / Night Vision revela detalles invisibles a simple vista manteniendo la calma cotidiana).

#### Eventos de `Unease` Disparados por PROGRESO (CERO Timers)
- Ningún evento se dispara por tiempo transcurrido. Todos se condicionan a **flags de progreso** (`packed_count >= 2`, `rooms_visited >= 4`, `clues_examined >= 2`, `ch01_s1_meds_arranged`), **siempre fuera de vista (`RequirePlayerNotLooking = true`, `CancelIfPlayerLooksDuringTransition = true`)**, y respetando el techo **`MaxAllowedDecayInStage = 0.08`** (Escena 1 oscila en `0.00 → 0.045`). Catálogo propuesto en [NARRATIVE_PROPOSALS.md](file:///c:/Users/USER/muukia/Assets/_Project/Docs/NARRATIVE_PROPOSALS.md).

---

## Parte II — Esquema Exploratorio de Escenas 2–5 (Solo Layout y Objetivos Genéricos)

> **Regla estricta:** Sin diálogos inventados ni giros argumentales hasta recibir el guion canon de cada escena. Todos los interiores usan `1 u = 1 m` (`techo 2.70 m` residencial/clínica, `pasillos >= 1.20 m`, `puertas 0.90 × 2.05` / `1.00 × 2.10`).

### Escena 2: `CH01_Clinica` — *La cita (consultorio / clínica de mamá)*
- **Layout explorable (~18 × 14 m):**
  - **Estacionamiento exterior / acceso (`8 × 10 m`):** Sedán (`4.50 × 1.80 × 1.45 m`) detenido frente a rampa (`stepOffset <= 0.30 m`) y entrada `1.00 × 2.10 m`.
  - **Recepción y sala de espera (`6.00 × 5.50 m`):** mostrador (`h = 1.05 m`), hileras de sillas (`0.45 m`), revistas/carteles clínicos (pistas genéricas opcionales), puerta vaivén hacia corredor médico.
  - **Pasillo de consultorios (`1.40 m` ancho libre × `11.0 m` largo, altura `2.70 m`):** 3 puertas de consultorios (`0.90 × 2.05 m`), baños, vitrina cerrada y salida lateral al patio de servicio.
  - **Consultorio asignado (`4.00 × 3.80 m`):** escritorio médico (`0.75 m`), camilla de exploración (`0.70 m` alt), lavabo y ventana con persiana cerrada.
- **Objetivos genéricos (`ObjectiveSystem`):**
  1. `ch01_s2_enter_clinic`: Acompañar / ingresar al área de recepción desde el estacionamiento.
  2. `ch01_s2_explore_waiting`: Explorar sala de espera / pasillo mientras transcurre el trámite.
  3. `ch01_s2_reach_office_exit`: Completar registro en consultorio y regresar al vehículo hacia carretera.

### Escena 3: `CH01_Carretera` — *La carretera (Hermosillo → Ciudad Obregón)*
- **Layout explorable (`~140 × 45 m` tramo jugable acotado + interior/alrededores):**
  - **Tramo carretero desértico (`12 m` ancho calzada + acotamientos `2.5 m`):** asfalto seco sonorense, postes eléctricos, matorrales y vista lejana de monte.
  - **Paradero / acotamiento lateral (`24 × 18 m`):** parada de tierra compacta con techo de lámina, tambos, caseta cerrada o poste kilometraje donde el **Sedán (`4.50 × 1.80 × 1.45 m`)** puede estacionarse y el jugador descender a pie para explorar en escala real.
- **Objetivos genéricos (`ObjectiveSystem`):**
  1. `ch01_s3_drive_route`: Recorrer el tramo de carretera hacia el sur en el sedán.
  2. `ch01_s3_inspect_stop`: Inspeccionar el paradero / punto de detención y verificar estado de entorno/vehículo.
  3. `ch01_s3_resume_trip`: Reincorporarse a la ruta hacia Ciudad Obregón.

### Escena 4: `CH01_Obregon` — *Ciudad Obregón*
- **Layout explorable (~38 × 32 m manzana/predio urbano-suburbano):**
  - **Calle de acceso y banqueta (`38 × 8 m`):** estacionamiento para sedán (`4.50 × 1.80 × 1.45 m`), alumbrado público escaso, fachada de block/ladrillo y negocios cerrados.
  - **Patio / acceso a inmueble asignado (`14 × 12 m`):** portón metálico (`1.00 × 2.10 m` peatonal), patio lateral de grava (`pasillo exterior 1.20 m`).
  - **Interior planta baja del inmueble (`12 × 10 m`, techo `2.70 m`, muros `0.15/0.25 m`):** vestíbulo, pasillo `1.20 m`, 3 cuartos interconectados (`3.5 × 3.5 m` aprox.) con escritorio (`0.75 m`) y archivo para cubrir la nota periodística.
- **Objetivos genéricos (`ObjectiveSystem`):**
  1. `ch01_s4_locate_site`: Llegar al inmueble/dirección asignada para la cobertura en Obregón.
  2. `ch01_s4_document_area`: Recorrer estancias del inmueble y registrar indicios/material con el equipo de reportero (`ClueSystem`).
  3. `ch01_s4_depart`: Encontrar la ruta hacia el siguiente destino / salida del sector.

### Escena 5: `CH01_Criptas` — *Las criptas*
- **Layout explorable (complejo subterráneo en 2 niveles conectados, ~26 × 22 m):**
  - **Acceso superior / descenso:** escalinata con peldaños válidos (`<= 0.30 m` para `stepOffset`) y puerta pesada (`1.00 × 2.10 m`).
  - **Galerías principales y secundarias:** corredores angostos de `1.10 – 1.20 m` ancho libre (techo abovedado o losa `2.50–2.70 m`), nichos laterales profundos, bifurcaciones que cierran líneas de visión cada `6–8 m` (pensadas para uso real de **Night Vision** a oscuras).
  - **Cámara central y salida alterna (`6.5 × 6.5 m`):** espacio amplio con pilares para cobertura y ruta de retorno/evacuación.
- **Objetivos genéricos (`ObjectiveSystem`):**
  1. `ch01_s5_descend`: Ingresar a las galerías subterráneas.
  2. `ch01_s5_investigate_chambers`: Explorar los corredores/cámaras inferiores y documentar hallazgos (`ClueSystem`).
  3. `ch01_s5_escape`: Localizar la salida de regreso a la superficie.
