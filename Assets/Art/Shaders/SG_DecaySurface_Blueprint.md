# Blueprint de Shader Graph: `SG_DecaySurface.shadergraph` & `SGS_DecayBlend.shadersubgraph`

Además del shader de producción compilable `MUUKIA/Art/DecaySurface` ([MUUKIA_DecayLit.shader](file:///c:/Users/USER/muukia/Assets/Art/Shaders/MUUKIA_DecayLit.shader)), si el equipo de arte desea editar variantes visuales en Shader Graph (vidrio sucio, tela rasgada, etc.), sigue exactamente esta configuración conectando [DecaySurfaceCore.hlsl](file:///c:/Users/USER/muukia/Assets/Art/Shaders/HLSL/DecaySurfaceCore.hlsl).

---

## 1. Graph Settings (`SG_DecaySurface.shadergraph`)
- **Active Targets:** `Universal` → **Lit**
- **Workflow Mode:** `Metallic`
- **Surface Type:** `Opaque` (duplicar con `Alpha Clipping: On` para papel tapiz desprendido o cortinas)
- **Normal Dropoff Space:** `Tangent`
- **Receive Decals:** `On` *(Obligatorio para que `DBuffer` Decals proyecten humedad/moho/sangre sobre el material)*
- **Receive Shadows:** `On`
- **Precision:** `Float` (o `Half` usando `EvaluateDecaySurface_half`)
- **Allow Material Override:** `Off` (mantener limpio para SRP Batcher y GPU Resident Drawer)

---

## 2. Blackboard Properties (Nombres de Referencia Exactos)

| Display Name | Reference (Exacto) | Type | Default | Notas |
| :--- | :--- | :--- | :--- | :--- |
| `Albedo` | `_BaseMap` | Texture2D | White | sRGB On |
| `Base Color` | `_BaseColor` | Color | `#C7BFB2` | Multiplicador |
| `Normal Map` | `_BumpMap` | Texture2D (Normal) | Bump | sRGB Off |
| `Normal Strength` | `_BumpScale` | Float (Slider `0..2`) | `1.0` | |
| `Custom MaskMap` | `_MaskMap` | Texture2D | White | **R:Metal G:AO B:Height A:Smooth** |
| `Decay Mask` | `_DecayMaskMap` | Texture2D | Grey | **R:Dirt G:Rust B:Mold** |
| `Grunge Triplanar` | `_GrungeMap` | Texture2D | Grey | Noise tileable |
| `Grunge Scale` | `_GrungeScale` | Float (`0.05..4`) | `0.45` | Escala World Space |
| `Dirt` | `_Dirt` | Float (Slider `0..1`) | `0.0` | |
| `Wetness` | `_Wetness` | Float (Slider `0..1`) | `0.0` | |
| `Rust` | `_Rust` | Float (Slider `0..1`) | `0.0` | |
| `Mold` | `_Mold` | Float (Slider `0..1`) | `0.0` | |
| `BloodStain` | `_BloodStain` | Float (Slider `0..1`) | `0.0` | |
| `Decay` | `_Decay` | Float (Slider `0..1`) | `0.0` | Override local |
| `Local Decay Mix` | `_LocalDecayMix` | Float (Slider `0..1`) | `0.0` | `0=Global/Zonas`, `1=Local` |

---

## 3. Cableado del SubGraph (`SGS_DecayBlend.shadersubgraph`)

1. **Muestreos de entrada:**
   - `Sample Texture 2D (_BaseMap)` → multiplica RGB por `_BaseColor` → `baseAlbedo`.
   - `Sample Texture 2D (_BumpMap, Type: Normal)` → nodo `Normal Strength (_BumpScale)` → `baseNormalTS`.
   - `Sample Texture 2D (_MaskMap)` → `customMaskRGBA` (`R=Metal, G=AO, B=Height, A=Smooth`).
   - `Sample Texture 2D (_DecayMaskMap)` → `decayMaskRGB`.
   - `Triplanar Node (_GrungeMap, Space: World, Tile: _GrungeScale)` → `R` → `grungeSample`.
   - `Vertex Color` → `vertexColorRGBA`.
   - `Position Node (Space: World)` → `positionWS`.
2. **Custom Function Node (`File` mode):**
   - **Source:** `Assets/Art/Shaders/HLSL/DecaySurfaceCore.hlsl`
   - **Name:** `EvaluateDecaySurface`
   - **Inputs (14 en orden exacto):** `baseAlbedo (Vector3)`, `baseNormalTS (Vector3)`, `customMaskRGBA (Vector4)`, `decayMaskRGB (Vector3)`, `vertexColorRGBA (Vector4)`, `grungeSample (Float)`, `positionWS (Vector3)`, `dirtParam (Float)`, `wetnessParam (Float)`, `rustParam (Float)`, `moldParam (Float)`, `bloodParam (Float)`, `localDecayOverride (Float)`, `localDecayMix (Float)`.
   - **Outputs (5):** `outAlbedo (Vector3)`, `outNormalTS (Vector3)`, `outMetallic (Float)`, `outSmoothness (Float)`, `outOcclusion (Float)`.
3. **Salidas al Fragment Master Stack (`Lit`):**
   - `outAlbedo` → `Base Color`
   - `outNormalTS` → `Normal (Tangent Space)`
   - `outMetallic` → `Metallic`
   - `outSmoothness` → `Smoothness`
   - `outOcclusion` → `Ambient Occlusion`
