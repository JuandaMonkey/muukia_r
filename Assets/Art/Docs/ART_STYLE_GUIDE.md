# MUUKIA — Guía de Estilo Visual y Especificación Técnica (`Assets/Art/`)

> **Referencia de estilo:** Realismo sucio, opresivo, decadente y de luz mínima inspirado en *Outlast*, ambientado en casas, clínicas y calles del noroeste de México (Hermosillo y Ciudad Obregón, Sonora). **Referencia estética únicamente**: prohibido reutilizar assets, mapas o personajes de terceros.

---

## 1. Pipeline Gráfico Verificado (Unity 6000.6.3f1 / URP 17.6.0)

### 1.1 Rendering Path y GPU Resident Drawer
- **`Assets/Settings/PC_Renderer.asset` (`m_RenderingMode: 2`):** Corresponde a **`Forward+`** (`RenderingMode.ForwardPlus` = `2` en `UniversalRenderer.cs`), con `ClusterLightLoop` activo.
- **`Assets/Settings/PC_RPAsset.asset` (`m_GPUResidentDrawerMode: 1`):** En URP `17.6.0`, **GPU Resident Drawer** exige `Forward+` (`2`) o `Deferred+` (`3`) (cualquier renderer en `Deferred` clásico `1` o `Forward` `0` deshabilita GRD automáticamente según `IsGPUResidentDrawerSupportedBySRP`).
- **Decisión técnica:** Se mantiene **`Forward+`** como path oficial en PC porque:
  1. Soporta **GPU Resident Drawer** (`InstancedDrawing`) y **SRP Batcher** simultáneamente.
  2. El *Cluster Light Loop* permite múltiples luces puntuales/spot motivadas (linterna, focos parpadeantes, monitores) sin límite rígido de luces por objeto.
  3. **Regla estricta de materiales:** Prohibido usar `MaterialPropertyBlock` en mallas estáticas o modulares (rompe SRP Batcher y excluye al objeto de GPU Resident Drawer). Los overrides de zona usan `_MUUKIA_DecayZone*` globales en World Space o instancias de material compartidas por habitación.

### 1.2 Técnica Oficial de Decals URP: **DBuffer**
- **Configuración en `PC_Renderer.asset` → `DecalRendererFeature`:**
  - **Technique:** `DBuffer` (explícito, no `Automatic`)
  - **Surface Data:** `AlbedoNormalMAOS` (Albedo + Normal + Metallic/AO/Smoothness)
  - **Max Draw Distance:** `35 m` (Fade scale `0.9`)
  - **Use Rendering Layers:** `Enabled` (capa de decals excluye manos/cámara en 1ª persona y personajes activos salvo salpicaduras intencionales).
- **Por qué `DBuffer` y no `ScreenSpace`:** `ScreenSpace` proyecta después del pase opaco reconstruyendo normales desde profundidad, por lo que no altera correctamente `Smoothness`, `Metallic` ni `Normal` bajo luces dinámicas. `DBuffer` escribe Albedo, Normal y MAOS antes del sombreado `Forward+`, logrando que **charcos (`Smoothness 0.92`), moho mate (`Smoothness 0.08`), grietas con relieve y sangre seca respondan físicamente al haz de la linterna y al modo Night Vision**.
- **Requisito de Shader:** Todos los materiales de entorno deben usar `MUUKIA/Art/DecaySurface` o `SG_DecaySurface` con `_DBUFFER` (`ApplyDecalToSurfaceData` / *Receive Decals = On*).

### 1.3 Estética Híbrida Mundo vs. Visor de Videocámara
- **Mundo 3D:** PBR realista completo (sin *PS2 outline* ni vértice snapping).
- **Visor de Videocámara (`VideoCameraRig` equipado):** Mantiene la identidad analógica/VHS de `VHSTapePS2` (scanlines, tracking jitter, aberración cromática leve, grano y distorsión de lente) + modo **Night Vision** en Fase D.

---

## 2. Estructura Oficial de Carpetas `Assets/Art/`

```text
Assets/Art/
├── Docs/
│   └── ART_STYLE_GUIDE.md
├── Scenes/
│   └── ART_Lookdev.unity            # Escena de calibración de materiales (Decay 0→1), escalas 1m, LODs y luz neutra
├── Shaders/
│   ├── HLSL/                        # DecaySurfaceCore.hlsl, DecayLitInput.hlsl, DecayLitForwardPass.hlsl
│   ├── Graphs/                      # SG_DecaySurface.shadergraph, SG_GlassDirty.shadergraph
│   ├── SubGraphs/                   # SGS_DecayBlend.shadersubgraph
│   ├── Fullscreen/                  # NightVisionRendererFeature.cs, SG_NightVision.shadergraph
│   ├── MUUKIA_DecayLit.shader       # Shader URP Forward+ compilable de producción
│   └── SG_DecaySurface_Blueprint.md
├── Scripts/
│   ├── Decay/                       # DecayProfileSO.cs, GlobalDecayController.cs, DecayZone.cs
│   └── Unease/                      # UneaseManager.cs, UneaseEventSO.cs, UneaseAnchor.cs, OffscreenVisibilityUtility.cs
├── Materials/
│   ├── Architecture/
│   ├── TrimSheets/
│   ├── Props/
│   ├── Characters/
│   ├── Decals/
│   └── VFX/
├── Textures/
│   ├── Architecture/
│   ├── TrimSheets/
│   ├── Props/
│   ├── Characters/
│   ├── Decals/
│   ├── Masks/                       # Ruido triplanar grunge, goteras, manchas globales
│   └── LUTs/
├── Models/
│   ├── Architecture/                # House_Modular/, Hospital_Modular/, Street_Modular/
│   ├── Props/                       # Hero/, Furniture/, Clutter/
│   └── Characters/                  # Gustavo/, NPCs/, Entities/
├── Prefabs/
│   ├── Architecture/
│   ├── Props/                       # Clean/, Degraded/, HideSpots/
│   ├── Decals/
│   ├── Lighting/
│   └── VFX/
├── Lighting/
│   ├── Volumes/
│   ├── LightProfiles/
│   └── ReflectionProbes/
└── ScriptableObjects/
    ├── Decay/
    └── Unease/
```

---

## 3. Paleta de Color y Reglas PBR

### Regla de Albedo PBR
- **Rango sRGB permitido:** `30` (negro hollín) a `225` (yeso iluminado). **Nunca usar `#000000` ni `#FFFFFF`**.
- **Saturación máxima ambiental:** `<= 35%` HSV.

| Contexto | Rol | Hex (sRGB) | RGB (0-255) | Uso |
| :--- | :--- | :--- | :--- | :--- |
| **Casa Limpia (`Decay 0.0`)** | Yeso cálido Sonora | `#C9BEB0` | `201, 190, 176` | Muros interiores enjalbegados |
| | Mosaico / terrazo | `#9E8E7B` | `158, 142, 123` | Pisos sala/cocina |
| | Madera mezquite | `#6E4E37` | `110, 78, 55` | Marcos, puertas, muebles |
| | Acento doméstico | `#4F6A6E` | `79, 106, 110` | Cortinas, cerámica, detalles |
| **Casa Corrupta (`Decay 1.0`)** | Yeso enfermizo | `#7D7F6B` | `125, 127, 107` | Tinte verdoso-grisáceo por humedad |
| | Amarillo nicotina | `#8A7C4E` | `138, 124, 78` | Techo/muros bajo focos viejos |
| | Moho orgánico | `#353D2C` | `53, 61, 44` | Zócalos, esquinas bajas |
| | Óxido / sangre seca | `#5C2A22` | `92, 42, 34` | Bisagras, filtraciones, marcas |
| **Hospital / Clínica** | Pintura institucional | `#6C7A6E` | `108, 122, 110` | Mitad superior de muros |
| | Azulejo sanitario | `#848C82` | `132, 140, 130` | Zócalos hasta `1.4 m` |
| | Metal quirúrgico | `#5E6466` | `94, 100, 102` | Camillas, puertas, portasueros |
| **Exterior Sonora** | Tierra / adobe | `#594D41` | `89, 77, 65` | Terracería, fachadas erosionadas |
| | Concreto / asfalto | `#3B3D3E` | `59, 61, 62` | Banquetas, bardas |
| **Night Vision** | Fósforo verde IR | `#64D97B` | `100, 217, 123` | Luminancia media del visor IR |

---

## 4. Layout Custom de `MaskMap` (¡No es `URP/Lit`!)

> **ADVERTENCIA CRÍTICA:** El mapa `T_*_Mask` de este proyecto usa un **empaquetado custom de 4 canales** optimizado para `MUUKIA/Art/DecaySurface` / `SG_DecaySurface` (idéntico al estándar HDRP/Substance Painter MaskMap), **NO** el layout de `Universal Render Pipeline/Lit` (donde `_MetallicGlossMap` solo usa R+A y `_OcclusionMap` va aparte).
> - **No asignar `T_*_Mask` directamente a materiales `URP/Lit`** sin re-exportar o convertir; hacerlo provocará AO perdido o metallic incorrecto.

| Textura | Formato PC | sRGB | Canales Exactos |
| :--- | :--- | :--- | :--- |
| `T_*_Albedo` | BC7 | Sí | `RGB`: BaseColor (`30–225` sRGB), `A`: Alpha/Cutout |
| `T_*_Normal` | BC5 | No | `RG`: Tangent Normal (OpenGL/Unity `+Y`) |
| `T_*_Mask` *(Custom)* | BC7 | No | **`R` = Metallic**, **`G` = Ambient Occlusion**, **`B` = Height / Micro-Cavity**, **`A` = Smoothness** (`1 - Roughness`) |
| `T_*_DecayMask` | BC7 / BC4 | No | **`R` = Dirt Mask**, **`G` = Rust / Edge Wear**, **`B` = Mold / Moisture Cavity** |

### Texel Density y Resoluciones
- **Hero 1ª Persona (Videocámara, manos, notas):** `10.24 px/cm` (`2048×2048` máx)
- **Arquitectura Interior, Trim Sheets y Muebles:** `5.12 px/cm` (`2048×2048` estándar, `4096×2048` Trim Master)
- **Props Pequeños (Clutter):** `5.12 px/cm` (`512×512` o atlas `2048×2048`)
- **Personajes / NPCs:** `7.5 px/cm` cabeza (`2048×2048`), `5.12 px/cm` cuerpo (`2048×2048`)
- **Decals DBuffer:** `5.12 px/cm` (`512×512` / `1024×1024`)

---

## 5. Presupuesto de Polígonos (PC 60 FPS)

| Categoría | LOD0 (0–10 m) | LOD1 (10–22 m) | LOD2 (22–45 m) |
| :--- | :--- | :--- | :--- |
| **Módulo Pared/Piso (1–4 m)** | `40 – 350 tris` | `20 – 150 tris` | Cull / `12 tris` |
| **Puerta + Marco + Herrajes** | `1,200 – 2,200 tris` | `500 – 900 tris` | `150 tris` |
| **Prop Pequeño** | `250 – 800 tris` | `100 – 300 tris` | Cull (`>15 m`) |
| **Prop Mediano / Mueble** | `2,000 – 6,500 tris` | `900 – 2,500 tris` | `300 – 800 tris` |
| **Hero 1ª Persona** | `8,000 – 14,000 tris` | N/A | N/A |
| **Personaje / NPC / Entidad** | `22,000 – 35,000 tris` | `10,000 – 15,000 tris` | `4,000 – 6,000 tris` |
| **Presupuesto total visible** | **`<= 650,000 tris`** | — | — |

---

## 6. Calibración en `ART_Lookdev.unity` y Control de Versiones (Git LFS)

### Escena `Assets/Art/Scenes/ART_Lookdev.unity`
Todo asset terminado antes de entrar a escenas de capítulo debe validarse en `ART_Lookdev.unity`, la cual contendrá:
1. Cubo de escala métrica (`1m × 1m × 1m` y marco puerta `0.9m × 2.1m`) + cápsula referencia de Gustavo (`1.75m`).
2. Esferas Macbeth / Albedo (`#1E1E1E` negro mínimo a `#E1E1E1` blanco máximo) y esferas Metal/Smoothness (`0.0` a `1.0`).
3. Iluminación neutra (`Directional` suave calibrada + `Reflection Probe` HDR neutra + punto de prueba con `SpotLight` tipo linterna en cuarto oscuro).
4. Slider/instancia de `GlobalDecayController` para barrer `Decay` de `0.0` a `1.0` y verificar `LOD0 → LOD1 → LOD2`.

### Reglas Git LFS (`.gitattributes`)
Todo binario pesado de arte debe rastrearse vía **Git LFS** (verificado en `.gitattributes` raíz):
- Modelos y fuentes 3D: `*.fbx`, `*.FBX`, `*.blend`, `*.obj`
- Texturas y fuentes 2D: `*.png`, `*.tga`, `*.psd`, `*.exr`, `*.hdr`, `*.tif`, `*.tiff`
- Proyectos de Substance: `*.spp`, `*.sbsar`
