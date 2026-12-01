# Fase C — Kit Modular y Props de la Casa de Gustavo (Escena 1: Sala / Comedor)

## 1. Arquitectura Modular (`1.0 m` Grid, Altura `2.80 m`)

La casa en Hermosillo combina muros enjalbegados cálidos, loseta doméstica, vigas de madera y pasillos estrechos (`1.3 m – 1.5 m`) para que el mismo espacio pase de hogar cotidiano (`Decay ~ 0.00–0.08`) a entorno claustrofóbico y húmedo (`Decay ~ 0.85–1.00`).

| Pieza | Dimensiones (m) | Pivote | Vertex Color RGBA | LOD0 / LOD1 |
| :--- | :--- | :--- | :--- | :--- |
| `SM_Arch_Wall_2m_01` | `2.0 × 2.8 × 0.20` | Esquina inf-izq `(0,0,0)` | `R`: dirt zócalo (`0..0.45m`), `G`: mold esquinas, `A`: variación | `80 / 24 tris` |
| `SM_Arch_Wall_1m_01` | `1.0 × 2.8 × 0.20` | Esquina inf-izq `(0,0,0)` | Igual | `48 / 16 tris` |
| `SM_Arch_WallDoor_2m_01` | `2.0 × 2.8 × 0.20` (vano `0.90 × 2.15`) | Esquina inf-izq `(0,0,0)` | `R`: dirt marco/suelo | `180 / 60 tris` |
| `SM_Arch_WallWindow_2m_01` | `2.0 × 2.8 × 0.20` (antepecho `0.95m`) | Esquina inf-izq `(0,0,0)` | `G`: humedad bajo alféizar (`0.85` en antepecho) | `220 / 72 tris` |
| `SM_Arch_Floor_2m_01` | `2.0 × 0.10 × 2.0` | Esquina inf-izq `(0,0,0)` | `R`: tráfico central, `G`: humedad en perímetro | `32 / 12 tris` |
| `SM_Arch_Ceiling_2m_01` | `2.0 × 0.12 × 2.0` | Esquina inf-izq `(0,0,0)` | `G`: manchas por filtración superior | `36 / 12 tris` |
| `SM_Arch_DoorFrame_01` | `0.96 × 2.18 × 0.24` | Centro base puerta | `R`: desgaste base | `320 / 120 tris` |
| `SM_Arch_DoorLeaf_01` | `0.86 × 2.10 × 0.045` | **Eje bisagra `(0,0,0)`** | `R`: mugre alrededor del picaporte (`Y ~ 1.0m`) | `420 / 140 tris` |
| `SM_Arch_Baseboard_2m_01` | `2.0 × 0.12 × 0.03` | Esquina inf-izq `(0,0,0)` | `R`: `0.85` (acumula mugre primero) | `28 / 12 tris` |

**Decisión:** El Vertex Color pre-pintado en `R` (zócalos `0..0.45 m`) y `G` (antepechos de ventana y techos) permite que al subir `_GlobalDecayLevel` la suciedad nazca desde el suelo y las filtraciones antes de manchar el centro de los muros, sin texturas únicas por cada pared.

---

## 2. Props Narrativos de Escena 1 (Sala / Comedor)

| Asset | Prefab Limpio | Prefab Variant Degradado | Rol Narrativo & Unease |
| :--- | :--- | :--- | :--- |
| **Mamá** | `PF_Art_Mother_LivingRoom` | *(No aplica)* | En comedor/sala (`(2.0, 0, 1.4)`), inicia diálogo de despedida y recordatorio de pastillas (`MotherNPC`). |
| **Maleta de Gustavo** | `PF_Art_Suitcase_Clean` | `PFV_Art_Suitcase_Degraded` | Junto al sofá/entrada (`(-1.6, 0, -2.1)`): cerrada y lista; en variante degradada aparece semiabierta/volcada con ropa fuera. |
| **Videocámara Analógica** | `PF_Art_Camcorder_Hero` | *(Hero único)* | Sobre credenza/mesa (`(-2.3, 0.78, -2.5)`): lente, visor abatible y LED rojo; ancla de interacción y recogida. |
| **Medicinas de Mamá** | `PF_Art_Medicine_Clean` | `PFV_Art_Medicine_Degraded` | Sobre mesa de comedor (`(2.15, 0.78, 0.55)`): frasco + caja ordenados (`InteractableObject`); variante degradada con frasco caído y pastillas dispersas (`UneaseAnchor`). |
| **Sofá Sala** | `PF_Art_Sofa_Clean` | `PFV_Art_Sofa_Degraded` | Cobertura visual y punto ciego lateral (`(-3.2, 0, -1.5)`). |
| **Mesa + 4 Sillas Comedor** | `PF_Art_DiningTable_Clean` / `PF_Art_DiningChair_Clean` | `PFV_Art_DiningChair_Degraded` | Silla #2 tiene `DisplacePose` girada `115°` mirando al pasillo oscuro (`SO_UE_House_ChairShift`, solo offscreen). |
| **Foto Familiar** | `PF_Art_PhotoFrame_Clean` | `PFV_Art_PhotoFrame_Degraded` | En credenza/mesa: `DisplacePose` inclinada `14°` (`SO_UE_House_PhotoTilt`). |
| **Puerta al Pasillo** | `PF_Art_DoorHinged` | — | `InteractiveDoor` + `UneaseAnchor`: se entreabre `22°` (`SO_UE_House_BedroomDoorAjar`) revelando oscuridad del pasillo. |

---

## 3. Composición, Dirección de Mirada y Set Dressing en 7 Capas

### Set Dressing por Capas (orden obligatorio en escena)
1. **Capa 1 — Estructura (`1m`):** Pisos, muros con ventana este (luz de tarde sonorense), muro con puerta al pasillo oeste, techos con vigas.
2. **Capa 2 — Mobiliario:** Sofá, mesa de centro, credenza TV, mesa comedor y 4 sillas.
3. **Capa 3 — Props Grandes / Narrativos:** Maleta de Gustavo, televisor CRT, lámparas colgantes.
4. **Capa 4 — Props Pequeños (Clutter):** Videocámara, frasco y caja de medicinas, foto familiar, cintas VHS, libreta de reportero.
5. **Capa 5 — Suciedad y Vertex/Zonas:** `DecayZone_Window` bajo la ventana (humedad ligera si sube Decay) + `GlobalDecayController` (`Decay = 0.02` en Escena 1).
6. **Capa 6 — Decals DBuffer:** `PF_Decal_WaterStain_Wall`, `PF_Decal_Mold_Corner`, `PF_Decal_Puddle_Floor` (ocultos en `fadeFactor = 0` al inicio, revelados con fade por `UneaseManager` si la escena avanza).
7. **Capa 7 — Partículas y Audio Ambiental:** Polvo flotando en el haz cálido de ventana (`Fase D/F`).

### Dirección de Mirada y Espacios de Tensión
- **Entrada visual:** Gustavo nace mirando hacia la mesa del comedor donde la **luz cálida de la ventana** recorta la silueta de **Mamá** y resalta el frasco de **medicinas** y la **maleta** en primer término.
- **Línea de contraste:** Al girar hacia la sala (`-X`), la pantalla apagada de la TV CRT y la **videocámara** guían la vista; al fondo, la **puerta entreabierta del pasillo** crea un punto ciego oscuro en contraste con la calidez doméstica.
- **Zonas de escondite / rutas (preparado para retorno o versión corrupta):** Hueco lateral junto a la credenza/sofá, debajo de la mesa de comedor (`0.74 m` libres de altura) y cruce en L entre sala y pasillo para romper línea de vista.
