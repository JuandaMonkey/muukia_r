# MUUKIA — Prólogo: Análisis de Mapa, Coherencia Espacial y Medidas (Fase 1 — Revisión Aprobada)

> **Estado:** Fase 1 **aprobada con las 9 correcciones aplicadas** → Fase 2 en curso (Blockout con primitivas).  
> **Unidad base:** `1 unidad de Unity = 1.00 metro` (`Y-up`).  
> **Pipeline:** Unity `6000.6.3f1` / URP `17.6.0` / New Input System `1.20.0` / Timeline `6.6.0` (rig procedural de cámara nativo sin Cinemachine).

---

## 1. Parámetros Base y Correcciones Aplicadas (1–9)

| # | Ajuste Aprobado | Valor Exacto Implementado (`[SerializeField]` parametrizable) |
| :-: | :--- | :--- |
| **1** | Pose final exacta del autobús chocado (`PR03_Restos`) | `BusWreck_Root` en **`(1.20, -0.15, 300.00)`**, rotación **`Euler(+7.5°, -22.0°, +3.5°)`** (la caída de la estatua desde `+X → -X` empuja e inclina el casco hacia `-X`). Todos los obstáculos interiores y Punto A/B se calculan desde el espacio local del casco real (`TransformPoint`). |
| **2** | Altura del piso del autobús y salida realista | Piso interior del autobús a **`local Y = 1.00 m`** sobre el suelo (chasis + ruedas `r=0.48 m`). En `PR03_Restos`, el hundimiento frontal (`pitch = +7.5°` en la cuneta) baja el frente/parabrisas a **`Y ≈ +0.15 m`** y una **rampa de parabrisas/cofre** (`pendiente ~13°`, ancho `1.20 m`) conecta suavemente hasta el suelo (`Y = 0.00 m`). En `PR01/PR02`, escalera delantera de `4` peldaños (`0.175 m` cada paso) hasta `1.00 m`. |
| **3** | Puerta del autobús en `PR01_Casa` sobre el casco | Autobús estacionado en **`(6.50, 0.00, -9.90)`** con **`yaw = -90°`** (frente hacia `-X`, costado derecho hacia `+Z` frente a la banqueta `Z = -8.50`). La puerta delantera (`0.85 m` de ancho, `local X = +1.25, Z ∈ [+3.78, +4.62]`) queda **exactamente sobre el casco** en **`(2.30, 0.00, -8.60)`**. |
| **4** | Ancho exterior del autobús y `2+2` asientos + pasillo `0.64 m` | Ancho exterior **`2.60 m`** (`2 × 0.10 m` muros = `2.40 m` interior): izquierda `0.04 m` moldura + `2 × 0.42 m` asientos (`0.88 m`) + **pasillo `0.64 m`** + derecha `2 × 0.42 m` + `0.04 m` (`0.88 m`) = **`2.60 m` exactos**. Largo `10.60 m`, alto `3.20 m` (techo interior a `3.05 m`, libre `2.05 m`). |
| **5** | Curva de velocidad de Escena 2 integrada (`23.5 s`) | Curva lineal por tramos en **`23.5 s`** integrada hacia atrás desde el impacto (`Z = 297.50 m` en `t = 21.5 s`): `Z_inicial = +6.75 m` (`293.25 m` de la estatua). `0–9 s`: `16 m/s` (`144.00 m`) → `9–18 s`: `16→10 m/s` (`117.00 m`) → `18–21.5 s`: `10→7 m/s` (`29.75 m`) → `21.5–22.3 s`: choque `7→0 m/s` (`2.80 m`) → `22.3–23.5 s`: silencio y corte a negro. |
| **6** | Pedestal `2.0 m` y pivote en borde real (`X = +6.20 m`) | Pedestal **`2.00 × 1.20 × 2.00 m`** centrado en **`(7.20, 0.00, 300.00)`** (`X ∈ [+6.20, +8.20]`, separado `0.45 m` del acotamiento `X = +5.75`). **`Pivot_StatueFall`** exactamente en el borde oeste **`(6.20, 1.20, 300.00)`**. Al caer `+85°` en `Z`, la figura de `6.50 m` barre **`X = +6.20 → -0.28 m`**, cortando todo el acotamiento y el carril del autobús. |
| **7** | Conductor (destino en E3) + alturas/posiciones de amigos | **Conductor (`1.75 m`)**: maneja en E1/E2; en **E3 está ausente** (asiento vacío, cinturón colgando, gorra caída en el tablero, sin gore explícito — refuerza la desaparición total junto con los niños). **Sofi (`1.32 m`)**, **Kike (`1.52 m`)**, **Carlitos (`1.44 m`)**, **Alexito (`1.38 m`)**, **Juanda (`1.50 m`)** con coordenadas exactas en §2. |
| **8** | Flags y orden estricto de diálogos en Escena 1 | Flags: **`HasMirror`** y **`MirrorGivenToSofi`**. Orden lineal: `Recámara (mochila/espejo → HasMirror)` → `Mamá ("¡Gustavo! No te me separes...")` → `Sofi ("¡Ya vámonos!" / "Gus… creo que me manché.")` → `Gustavo entrega espejo (MirrorGivenToSofi)` → `Sofi sale corriendo` → `Mamá se despide ("Cuida mucho a tu hermanita.")` → `Puerta principal abierta`. |
| **9** | Radio de jugador `0.24 m`, gateo unificado `0.64 m` y cero hacks | Gustavo niño/adolescente: **`radius = 0.24 m`** (`<= 0.28 m`), **`skinWidth = 0.025 m`** (ancho efectivo `0.53 m`), `height = 1.48 m`, ojos `1.36 m`, agachado `0.90 / 0.80 m`, **gateo unificado `0.64 m` (ojos `0.54 m`, altura efectiva PhysX `0.690 m`)**. Atraviesa el pasillo real de `0.64 m` sin recortar colliders y gatea con **`+0.09 m` de margen** bajo hueco `0.78 m` locales (`~0.737 m` vertical real en mundo `>= 0.70 m`). |

---

## 2. Layout Top-Down con Coordenadas `(x, z)` en Metros

### 2.1 Escena 1 — `PR01_Casa` (Mañana — Sol azimut `105°`, elev. `22°`, rasante casa `Y = +0.35 m`)

```text
          -X (Oeste)                                           +X (Este)
       0.0         3.5         4.5         7.5                     +Z (Norte)
        |           |           |           |
  +8.0  +-----------+-----------+-----------+
        | Recámara Gustavo      | Baño/Serv.|
        | Spawn (1.8, 0.35, 6.0)|           |
        | Cama (1.0, 7.0)       |           |
        | Escritorio+Mochila/   |           |
        | Espejo (3.0, 7.3)     |           |
  +4.5  +-----[Pta 0.9x2.1]-----+-----------+
        | Pasillo libre 1.20 m (Z = 3.3..4.5, Y=0.35)
  +3.3  +-----------+-[Arco 1.3m]-----------+
        | Sala / Estancia       | Cocina/Comedor
        | Sofá (1.1, 1.8)       | Mesa 0.75m (5.8, 2.0)
        | Sofi (2.65, 1.75)     | Mamá 1.60m (5.6, 2.4)
        |           |           | Ventana +X (alféizar 0.95m)
   0.0  +-----------+-[Pta Ext 0.9x2.1 (X=3.75, Door_Exterior_Blocker)]-+ (Y=+0.35m)
                    | Porche (Y=+0.35m, Z=-1.6..0) |
  -1.6/-2.25        +-[Step2(0.35) -> Step1(0.175)]+ (Bajada continua a Y=0.00m)
                    | Jardín / Patio     |
  -6.5  ============+====================+======================  Banqueta (Z = -6.5..-8.5)
  -7.9   Kike(1.55) Carlitos(2.25) Sofi(2.95) Alexito(3.60) Juanda(4.30)
  -8.6  +-------[PUERTA BUS EN CASCO (X=2.30, Z=-8.60, W=0.85m)]-----------+
        |  AUTOBÚS (Centro X=6.50, Z=-9.90, yaw=-90°, 10.6×2.6×3.2m)       |
        |  Conductor 1.75m (X=2.35, Y=1.00, Z=-10.65)                      |
 -11.2  +------------------------------------------------------------------+
                                                                    -Z (Sur)
```

| Entidad / Elemento (`PR01_Casa`) | Coordenadas `(x, y, z)` | Altura / Dimensiones | Notas |
| :--- | :--- | :--- | :--- |
| **Spawn Gustavo** | `(1.80, 0.35, 6.00)` | `H=1.48, r=0.24`, ojos `1.36` | Recámara Gustavo sobre losa enrasada a `Y = +0.35 m` |
| **Mochila + Espejo (`HasMirror`)** | `(3.00, 1.10, 7.30)` | Escritorio `1.20×0.75×0.65` | Sobre mesa `0.75 m` (`0.35 + 0.75`); interactuable `[E]` |
| **Mamá** | `(5.60, 0.35, 2.40)` → `(4.30, 0.35, 1.35)` | `1.60 m` | Diálogo 1 en cocina/comedor; despedida junto a entrada |
| **Sofi** | `(2.65, 0.35, 1.75)` → `(2.95, 0.00, -7.95)` | `1.32 m` | Recibe espejo (`MirrorGivenToSofi`) y deja libre el corredor hacia `X=3.75` |
| **Puerta Principal + `Door_Exterior_Blocker`** | `(3.75, 0.35, 0.00)` | Vano `0.90 × 2.10 m` | Sin umbral; `DoorLock` abierto en Fase 2 (`startsLocked=false`, `debugUnlockInBlockout=true`) |
| **Porche + Escalones Continuos** | `(3.75, 0.35 → 0.175 → 0.00, -1.60..-2.25)` | `Step_2 (0.35)` + `Step_1 (0.175)` | Saltos `<= 0.175 m` sin solapes (`Ground_YardAndStreet` en `Z <= 0.00`) |
| **Autobús Estacionado** | `(6.50, 0.00, -9.90)`, `yaw=-90°` | `10.60 × 3.20 × 2.60 m` | Piso `Y=1.00 m`, casco `X ∈ [1.20..11.80]`, `Z ∈ [-11.20..-8.60]` |
| **Puerta Delantera Autobús** | `(2.30, 0.00, -8.60)` | `0.85 × 2.05 m` + 4 escalones | **Sobre el casco derecho (`Z = -8.60`)**; trigger fin E1 → E2 |
| **Conductor (en cabina)** | `(2.35, 1.00, -10.65)` | `1.75 m` (sentado) | Detrás del volante |
| **Amigos (Parada)** | Kike `(1.55,0,-7.85)` · Carlitos `(2.25,0,-7.65)` · Alexito `(3.60,0,-7.80)` · Juanda `(4.30,0,-8.05)` | `1.52 / 1.44 / 1.38 / 1.50 m` | Esperando junto a la puerta del autobús |

---

### 2.2 Escena 2 — `PR02_Autobus` (Día — Sol `+X`, elev. `34°`, viaje hacia `+Z`)

- **Carretera (`Z ∈ [-40, +380]`):** 2 carriles de `3.50 m` (`X ∈ [-3.50, +3.50]`) + 2 acotamientos de `2.25 m` (`X ∈ [-5.75, +5.75]`, total `11.50 m`).
- **Autobús en movimiento (`X = +1.75`, `Z: +6.75 → 297.50` a impacto, arrastre final `300.30`):** `10.60 × 2.60 × 3.20 m`, piso `local Y = 1.00 m`, `2+2` asientos de `0.42 m` + pasillo `0.64 m` (10 filas, paso `0.78 m`, respaldo `1.00 m`, alféizar `1.00 m` sobre piso = `2.00 m` sobre suelo).
- **Ocupantes dentro del autobús (coordenadas locales respecto a `Bus_Root`):**
  - **Conductor (`1.75 m`):** `(-0.75, 1.00, +4.15)`
  - **Gustavo (`1.48 m`, jugador sentado, ojos a `local Y = 2.16 m`):** Fila 3 derecha ventana `(+0.96, 1.00, +1.29)` (clamp cámara yaw `[-85°, +85°]`, pitch `[-28°, +35°]`)
  - **Sofi (`1.32 m`):** Fila 3 derecha pasillo `(+0.54, 1.00, +1.29)`
  - **Kike (`1.52 m`) / Carlitos (`1.44 m`):** Fila 2 izquierda `(-0.54, 1.00, +2.07)` / `(-0.96, 1.00, +2.07)`
  - **Alexito (`1.38 m`) / Juanda (`1.50 m`):** Fila 4 izquierda `(-0.54, 1.00, +0.51)` / `(-0.96, 1.00, +0.51)`
- **Gasolinera (`+X`):** Marquesina `(14.0, 0, 315.0)` (`8 × 4.8 × 14 m`), islas bombas `1.5 m` alto en `X = 12.0` y `16.0`, tienda en `(23.5, 0, 315.0)`, tótem `8.5 m` en `(8.8, 0, 294.0)` — **legibles a `150–300 m`**.
- **Estatua Danzante Yaqui:** Pedestal `2.0 × 1.2 × 2.0 m` en `(7.20, 0.00, 300.00)`, **`Pivot_StatueFall` en `(6.20, 1.20, 300.00)`**, figura `6.50 m` (total `7.70 m`). Al rotar `+85°` en `Z` hacia `-X`, la punta llega a **`X = -0.28 m`**, cruzando el acotamiento y todo el carril del autobús en `Z = 300.0 m`.
- **Curva de velocidad integrada (`23.5 s` exactos):** `Z_inicial = 297.50 - 290.75 = +6.75 m` (`293.25 m` de distancia inicial a la estatua). Tramo lineal `0–9 s`: `16 m/s` (`144.00 m`, `Z: 6.75→150.75`) → `9–18 s`: `16→10 m/s` (`117.00 m`, `Z: 150.75→267.75`) → `18–21.5 s`: estatua cae (`t = 17.8 s`) y desacelera `10→7 m/s` (`29.75 m`, `Z: 267.75→297.50`) → `21.5–22.3 s`: impacto + arrastre hacia `-X` `7→0 m/s` (`2.80 m`) → `22.3–23.5 s`: silencio y corte a negro.

---

### 2.3 Escena 3 — `PR03_Restos` (Día con humo/polvo — Sol `+X`, elev. `36°`)

- **Pose exacta del casco chocado (`BusWreck_Root`):**
  - Posición: **`(1.20, -0.15, 300.00)`** (`X` desplazado a `-X` respecto al carril `+1.75` tras el golpe lateral desde `+X`).
  - Rotación: **`Euler(pitch = +7.5°, yaw = -22.0°, roll = +3.5°)`** (cola desviada hacia `+X` / frente girado hacia `-X` y hundido en la cuneta oeste/interior; piso cae de `Y = 1.21 m` atrás hasta `Y = 0.24 m` en el parabrisas roto).
  - **Destino de la estatua en `PR03_Restos` (Decisión de diseño):** **Desaparición intencional sobrenatural con evidencia física del impacto** — pedestal fracturado y vacío en `(7.20, 0.00, 300.00)` (`Pedestal_Shattered_Empty`), sin restos del cuerpo monumental tirado en la carretera, **abolladura profunda visible en el costado derecho del casco (`Wall_Right_Dent_Impact`, `local Z ∈ [+1.20, +3.60]`, flanco `+X`)** y **marcas de arrastre en asfalto hacia `-X` (`SkidMark_Impact`)**. El jugador reconoce dónde golpeó la estatua antes de descubrirla intacta observándolo a distancia en `Z = 354.0 m`.
  - **Conductor y niños:** **Ausentes** (asiento del chofer vacío con gorra caída en el tablero, equipaje esparcido, cero cuerpos visibles y cero gore explícito).

| Punto / Obstáculo (`PR03_Restos`) | Coordenada Local en `BusWreck_Root` | Coordenada Mundo Exacta `(x, y, z)` | Paso Libre Verificado |
| :--- | :--- | :--- | :--- |
| **Punto A — Spawn / Despertar (`"¡Sofi!"`)** | `(0.00, 1.00, -2.80)` | `(2.13, 1.21, 297.52)` | Pasillo real `0.64 m` (cápsula `r=0.24, skin=0.025`, efectiva `0.53 m`) |
| **Obstáculo 1 — Hueco gateo (portaequipaje caído)** | `(0.00, 1.00, +0.20)` | `(1.02, 0.81, 300.28)` | **Claro `0.78 m` local (`0.737 m` vertical >= `0.70 m`) × `0.85 m` ancho** (gateo `0.64 m`, efectivo PhysX `0.696 m`) |
| **Abolladura derecha (impacto estatua)** | `(+0.96, 1.65, +2.40)` | `(1.16, 1.23, 302.90)` | Flanco derecho `+X` hundido `0.29 m`; no obstruye pasillo (`X <= +0.32`) |
| **Obstáculo 2 — Maleta/respaldo apartable `[E]`** | `(0.00, 1.00, +2.80)` | `(0.05, 0.47, 302.67)` | Desliza `-0.58 m` y abre paso de **`0.85 m`** hacia cabina |
| **Rampa de salida (parabrisas roto)** | `(0.15, 1.00→0.88, +4.70→+5.65)` | `(-0.51, 0.24, 304.48)` → `(-0.85, 0.00, 305.34)` | Pendiente suave (`<< 45°`), ancho `1.20 m` |
| **Punto B — Salida al exterior** | `(0.15, 0.97, +6.25)` | `(-1.09, 0.00, 305.90)` | Vista al **pedestal roto/vacío** en `(7.20, 0, 300.0)` y marcas hacia `-X` |
| **Corredor B → C (entre escombros)** | Mundo | `(-1.09, 0, 305.90)` → `(0.80, 0, 314.00)` | Ancho libre **`>= 3.5 m`** |
| **Punto C — Trigger Avistamiento y Desmayo** | Mundo | `(0.80, 0.00, 314.00)` | Radio libre `4.0 × 2.5 m`, línea de vista despejada hacia `+Z` |
| **Figura Danzante Yaqui (Observando)** | Mundo | **`(6.80, 0.00, 354.00)`** | A **`40.45 m`** de Punto C; ojos rojos + tenábaris + desmayo |

---

## 3. Flujo desde Menú Principal e Integración Técnica

| Módulo | Integración |
| :--- | :--- |
| `SceneTransitionManager` | `SCENE_PR01_CASA = "PR01_Casa"`, `SCENE_PR02_AUTOBUS = "PR02_Autobus"`, `SCENE_PR03_RESTOS = "PR03_Restos"` (`MainMenu → PR01_Casa → PR02_Autobus → PR03_Restos → CH01_Casa`). |
| `MainMenuController` / `MainMenuSceneBuilder` | `firstPlayableSceneName = "PR01_Casa"` al pulsar **Nueva partida**. |
| `GameSession` / `SaveSystem` | `FirstChapterScene = SCENE_PR01_CASA` y checkpoints registrados para `PR01_Casa`, `PR02_Autobus`, `PR03_Restos`, `CH01_Casa`. |
| `BuildAll` (`EditorBuildSettings`) | `Bootstrap(0) → MainMenu(1) → PR01_Casa(2) → PR02_Autobus(3) → PR03_Restos(4) → CH01_Casa(5)`. |
| `VideoCameraRig` (Hook) | Presente en Gustavo pero deshabilitado (`allowFreeToggle = false`, `requireUnlockFlag = true`, sin baterías en el prólogo). |
