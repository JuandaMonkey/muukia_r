# MUUKIA — Lista de Assets a Conseguir / Reemplazar (`_REEMPLAZAR.md`)

> Todo prefab del proyecto usa jerarquía **`Root (base Y=0, colliders, LODGroup, scripts)` → hijo `Visual`**, de modo que cualquier malla procedural generada por **`MUUKIA → Build → Construir TODO`** se sustituye reemplazando únicamente el contenido de `Visual` por el `.fbx` final sin romper scripts, colisiones ni animaciones.  
> Shaders de entorno y props: **`MUUKIA/Art/DecaySurface`**. Escala: **`1 u = 1 m`**.
>
> Nota tipográfica actual: se utiliza `RobotoMono-Regular.ttf` (Apache 2.0) + `CrimsonText-Regular.ttf` (SIL OFL) incluidos en el proyecto (`Assets/Fonts` y `Assets/ThirdParty/Fonts`). En futuras entregas con red se puede sustituir `RobotoMono-Regular` por `Courier Prime` / `Special Elite` (SIL OFL 1.1).

---

## 1. Personajes y Primera Persona (Humanoid Rig / BlendShapes)

| ID Asset | Rol / Descripción | Presupuesto Máx. | Texturas (PBR + Mask) | Estado |
| :--- | :--- | :--- | :--- | :--- |
| **`CHAR_Gustavo`** | Protagonista (`1.78 m`): camisa ocre doblada, vendas blancas en antebrazos, jeans desgastados, tenis. Usado como `ShadowsOnly` en FP. | `22,000 – 35,000 tris` (`LOD0`) | `256–2048 PBR + MaskMap + DecayMask` | `[GENERADO PROCEDURAL → REEMPLAZABLE POR FBX FINAL]` |
| **`CHAR_Mother`** | Mamá (`1.60 m`, cabello recogido canoso, cardigan/blusa doméstica): Humanoid Rig + BlendShape `"Smile"` en `MotherFace_Blend`. | `18,000 – 28,000 tris` (`LOD0`) | `256–2048` + BlendShape `Smile` | `[GENERADO PROCEDURAL → REEMPLAZABLE POR FBX FINAL]` |
| **`FP_Arms_Camcorder`** | Brazos FP con vendas + **Hero Camcorder** (`MESH_Hero_Camcorder_LOD0/LOD1` con ~9.6k tris suavizados, lente torneado y pantalla LCD). | `8,000 – 14,000 tris` (`Hero FP`) | `1024–2048 PBR` | `[GENERADO PROCEDURAL → REEMPLAZABLE POR FBX FINAL]` |

---

## 2. Vehículo (Escala Real `4.50 × 1.80 × 1.45 m`)

| ID Asset | Rol / Descripción | Presupuesto Máx. | Texturas | Estado |
| :--- | :--- | :--- | :--- | :--- |
| **`VEH_Sedan_Gustavo`** | Sedán compacto de finales de los 90 / inicios de 2000 desgastado por el sol y polvo sonorense; llantas separadas, puertas/ventanas legibles, faros reales. | `18,000 – 30,000 tris` (`LOD0`) | `2048×2048` carrocería + `1024×1024` vidrios/interior | `[PENDIENTE ENTREGA B → FBX FINAL]` |

---

## 3. Kit Modular Residencial (`1.0 m` grid · Altura `2.70 m`)

| ID Asset | Medidas Exactas (m) | Presupuesto (`LOD0 / LOD1`) | Texturas | Estado |
| :--- | :--- | :--- | :--- | :--- |
| `KIT_Wall_Solid_2m / 1m` | `2.0×2.7×0.15` (int) / `0.25` (ext) | `120 / 40 tris` | Trim sheet arquitectónico `2048×2048` | `[PENDIENTE ENTREGA B → FBX FINAL]` |
| `KIT_Wall_Door_Int / Ext` | Vano `0.90×2.05` / `1.00×2.10` | `240 / 80 tris` | Trim sheet `2048×2048` | `[PENDIENTE ENTREGA B → FBX FINAL]` |
| `KIT_Wall_Window` | Antepecho `0.95`, alto `1.20` | `280 / 90 tris` | Trim sheet `2048×2048` + persiana madera/PVC | `[PENDIENTE ENTREGA B → FBX FINAL]` |
| `KIT_Floor / Ceiling_2m` | `2.0 × 0.15 × 2.0` | `64 / 16 tris` | Loseta / plafón enjarre `2048×2048` | `[PENDIENTE ENTREGA B → FBX FINAL]` |
| `KIT_DoorFrame / DoorLeaf` | Hoja `0.90×2.05` / `1.00×2.10` | `450 / 160 tris` | Madera pintada + herrajes `1024×1024` | `[PENDIENTE ENTREGA B → FBX FINAL]` |
| `KIT_Baseboard_Trim` | Altura `0.10–0.12 m` | `48 / 12 tris` | Trim sheet `1024×1024` | `[PENDIENTE ENTREGA B → FBX FINAL]` |

---

## 4. Props Domésticos y Narrativos (Escena 1 — Hermosillo)

| ID Asset | Medida / Referencia | Presupuesto (`LOD0`) | Texturas | Estado |
| :--- | :--- | :--- | :--- | :--- |
| `PROP_DiningTable` | `1.50 × 0.90 × 0.75 m` | `600 – 1,200 tris` | `1024×1024` | `[PENDIENTE ENTREGA B → FBX FINAL]` |
| `PROP_DiningChair` | Asiento `0.45 m`, resp. `0.88 m` | `500 – 900 tris` | `1024×1024` | `[PENDIENTE ENTREGA B → FBX FINAL]` |
| `PROP_Sofa` | Asiento `0.42 m`, `2.05 × 0.90 m` | `1,800 – 3,200 tris` | `2048×2048` | `[PENDIENTE ENTREGA B → FBX FINAL]` |
| `PROP_Bed_Single / Double` | Colchón `0.50 m` | `1,400 – 2,600 tris` | `2048×2048` | `[PENDIENTE ENTREGA B → FBX FINAL]` |
| `PROP_Refrigerator` | `1.70 × 0.65 × 0.65 m` | `900 – 1,800 tris` | `1024×1024` | `[PENDIENTE ENTREGA B → FBX FINAL]` |
| `PROP_Suitcase` | Maleta viaje mediana (`~0.65×0.42×0.26 m`) | `800 – 1,500 tris` | `1024×1024` | `[PENDIENTE ENTREGA B → FBX FINAL]` |
| `PROP_MedicineSet` | Frascos mañana/noche + caja + receta + vaso vidrio c/agua | `700 – 1,400 tris` | `1024×1024` | `[PENDIENTE ENTREGA C]` |
| `PROP_ReporterGear` | Camisas dobladas, cargadores/cables, libretas de reportero | `600 – 1,200 tris` | `1024×1024` | `[PENDIENTE ENTREGA C]` |
| `PROP_MexicanDomesticSet` | CRT TV, calendario de tienda, reloj de pared, estampas religiosas, cuadros | `400 – 1,200 tris` c/u | `512–1024` | `[PENDIENTE ENTREGA B/C]` |

---

## 5. Audio, Tipografías y Decals

| ID Asset | Detalle | Presupuesto / Licencia | Estado |
| :--- | :--- | :--- | :--- |
| `AUD_Clock_WallTick` | Loop tictac reloj doméstico analógico (mono 3D) | `WAV 48kHz / 16-bit` | `[PENDIENTE ENTREGA C]` |
| `AUD_Fridge_Compressor` | Loop compresor refrigerador (mono 3D, baja frecuencia) | `WAV 48kHz / 16-bit` | `[PENDIENTE ENTREGA C]` |
| `AUD_Desert_House_Morning` | Ambiente sutil tránsito lejano matutino en Hermosillo | `WAV 48kHz stereo/3D` | `[PENDIENTE ENTREGA C]` |
| `FONT_Typewriter_OFL` | **Courier Prime** o **Special Elite** + archivo `OFL.txt` para Menú Principal | Licencia SIL OFL 1.1 | `[PENDIENTE ENTREGA B]` |
| `DEC_House_Wear` | Manchas suaves de humedad, polvo en zócalos y grietas exteriores | `1024×1024` DBuffer | `[PENDIENTE ENTREGA B/C]` |
