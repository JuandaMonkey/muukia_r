# MUUKIA — Especificación Oficial de Escala y Métricas (`1 u = 1 m`)

> Documento normativo para arquitectura, mobiliario, vehículos, personajes y controlador del jugador. Todo prefab, kit modular y bloque greybox del proyecto debe respetar estas medidas exactas (`1 unidad de Unity = 1 metro`).

---

## 1. Estándar de Escena, Pivotes y Shaders

| Regla | Estándar Obligatorio |
| :--- | :--- |
| **Unidad base** | `1 u = 1.00 m` (Y-up, escala real métrica). |
| **Jerarquía de Prefabs** | Raíz en la base (`Y = 0.00`, orientación `+Z` frontal) con colliders, LODGroup y scripts; hijo directo llamado **`Visual`** que contiene las mallas/renders para permitir reemplazo directo por un FBX final sin romper scripts ni colisiones. |
| **Materiales** | `MUUKIA/Art/DecaySurface` (`MUUKIA_DecayLit.shader`), compatible con SRP Batcher, GPU Resident Drawer y `DBuffer` Decals. |
| **Presupuesto de Luces** | Máximo **3–4 luces con sombra en tiempo real simultáneas** (priorizar `Spot` sobre `Point`). Focos decorativos o bombillas ambientales sin sombras (`Shadows = None`). |
| **Saturación de escena** | Luz solar dura con polvo en suspensión por ventanas/persianas; interiores en penumbra casi negra; tono diurno cálido-sucio desaturado (ocre/tierra/polvo). |

---

## 2. Jugador (`Gustavo`, `CharacterController` y Cámara FP)

| Parámetro | Valor Canónico | Referencia en Código |
| :--- | :--- | :--- |
| **Altura cápsula (de pie)** | `1.80 m` | `CharacterController.height`, `PlayerCrouch.standingHeight` |
| **Radio cápsula** | `0.30 m` (diámetro `0.60 m`) | `CharacterController.radius` |
| **Centro cápsula (de pie)** | `(0, 0.90, 0)` | `CharacterController.center` |
| **Altura de ojos (de pie)** | `1.65 m` sobre el suelo | `Main Camera` local `Y`, `PlayerCrouch.standingCameraHeight` |
| **Altura cápsula (agachado)** | `1.10 m` | `PlayerCrouch.crouchingHeight` |
| **Altura de ojos (agachado)** | `0.95 m` sobre el suelo | `PlayerCrouch.crouchingCameraHeight` |
| **`stepOffset`** | `0.30 m` | `CharacterController.stepOffset` |
| **`slopeLimit` / `skinWidth`** | `45°` / `0.03 m` | `CharacterController` |
| **Velocidad caminar** | `1.6 m/s` | `PlayerMovement.walkSpeed` |
| **Velocidad correr** | `4.0 m/s` | `PlayerMovement.runSpeed` |
| **Velocidad agachado** | `0.8 m/s` (`0.5 × walkSpeed`) | `PlayerMovement` |
| **Salto** | **Deshabilitado** (`allowJump = false`) | `PlayerMovement.allowJump` |

### Holguras de Navegación Derivadas
- **Cruce mínimo de puerta interior:** `0.90 m` ancho (`0.60 m` diámetro cápsula + `0.15 m` margen por lado).
- **Pasillo cómodo con giros de cámara/puertas:** `1.10 – 1.20 m` ancho libre.
- **Paso bajo obstáculos (agachado):** `>= 1.20 m` altura libre sobre el suelo (`1.10 m` cápsula + `0.10 m` margen).

---

## 3. Arquitectura Residencial (Casa de Hermosillo y Kits Modulares)

| Elemento | Dimensión Exacta (m) | Notas de Construcción / Grid |
| :--- | :--- | :--- |
| **Altura libre de techo** | `2.70 m` | De nivel terminado de piso (`0.00`) a plafón inferior (`2.70`). Losa/techo superior espesor `0.15 m` (nivel superior `2.85 m`). |
| **Muros interiores** | Espesor `0.15 m` | Altura `2.70 m`; módulo base `1.00 m` / `2.00 m` de ancho. |
| **Muros exteriores** | Espesor `0.25 m` | Block/enjarre/adobe; altura `2.70 m` (+ pretil/losa exterior). |
| **Puerta interior (vano/hoja)** | `0.90 × 2.05 m` | Hoja `0.90 × 2.05 × 0.045 m`, pivote en bisagra (`Y = 0`), dintel a `2.05 m`. |
| **Puerta exterior (vano/hoja)** | `1.00 × 2.10 m` | Acceso principal/patio, dintel a `2.10 m`. |
| **Ventanas** | Antepecho `0.95 m`, Alto `1.20 m` | Borde inferior a `0.95 m`, dintel superior a `2.15 m` (alineado bajo cerramiento/viga a `2.70 m`). Anchos modulares: `1.20 / 1.40 / 1.60 / 1.80 m`. |
| **Pasillos** | Ancho libre `1.10 – 1.20 m` | Pasillo principal `1.20 m` entre caras interiores; alcoba/pasillo secundario `1.10 m`. |

---

## 4. Mobiliario Doméstico

| Prop / Mueble | Medida Canónica (m) | Referencia Ergonómica |
| :--- | :--- | :--- |
| **Mesa (comedor / trabajo)** | Altura cubierta `0.75 m` | Comedor `1.50 × 0.90 × 0.75 m`; escritorio `1.20 × 0.65 × 0.75 m`. |
| **Silla** | Altura asiento `0.45 m` | Huella `0.45 × 0.45 m`, respaldo total `0.88 m`. |
| **Sofá** | Altura asiento `0.42 m` | Largo `2.05 m × 0.90 m` fondo × respaldo `0.82 m`. |
| **Cama** | Altura colchón `0.50 m` | Individual `1.00 × 2.00 × 0.50 m`; matrimonial `1.45 × 2.00 × 0.50 m`. |
| **Refrigerador** | `1.70 × 0.65 × 0.65 m` (`H × W × D`) | Volumen cerrado + rejilla trasera / puerta con radio audio 3D de compresor. |

---

## 5. Vehículos y Personajes

| Asset | Medida Exacta (m) | Referencia |
| :--- | :--- | :--- |
| **Sedán realista** | `4.50 m (L) × 1.80 m (W) × 1.45 m (H)` | Bahía libre de cochera mínima: `>= 3.00 m` ancho × `>= 5.50 m` largo. |
| **Gustavo** | `1.80 m` | Rig humanoide completo (cabeza 2K, cuerpo 2K, 22–35k tris en Entrega B). |
| **Mamá** | `1.60 m` (de pie) | Sentada en silla `0.45 m` frente a mesa `0.75 m` (ojos ~`1.12 m` sobre suelo). |

---

## 6. Validación en `Assets/_Project/Scenes/Test/ART_ScaleTest.unity`

Al ejecutar **Play** en `ART_ScaleTest`:
1. Gustavo (`1.80 m`, radio `0.30 m`, ojos `1.65 m`) camina a `1.6 m/s` y corre a `4.0 m/s`, sin salto.
2. Cruza libremente los pasillos de `1.10 m` y `1.20 m` y las puertas de `0.90 × 2.05 m` y `1.00 × 2.10 m`.
3. Al agacharse (`Ctrl`, `1.10 m` / ojos `0.95 m`), atraviesa la viga de prueba a `1.20 m` de altura libre y recupera altura al salir sin engancharse.
4. Sube los escalones de prueba de `0.15 m` y `0.30 m` (`stepOffset = 0.30 m`), quedando bloqueado en el bloque de `0.45 m`.
5. La línea de visión a `1.65 m` coincide de forma natural con el hueco de ventana (`0.95 m` a `2.15 m`), la altura del refrigerador (`1.70 m`), las mesas (`0.75 m`) y la silueta del sedán (`4.50 × 1.80 × 1.45 m`).
