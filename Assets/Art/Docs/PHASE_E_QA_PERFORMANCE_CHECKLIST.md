# Fase E — Checklist de Calidad Visual y Performance (PC 60 FPS)

> **Meta de rendimiento:** `>= 60 FPS` estables (`<= 16.6 ms` total frame time, objetivo interno `<= 13.5 ms`) a `1920×1080` en PC gama media (GTX 1660 / RTX 3050 / RX 6600) sobre **Unity 6 (`6000.6.3f1`) URP `17.6.0` Forward+**.

---

## 1. Profiler (`Window → Analysis → Profiler`)

| Métrica | Presupuesto Máximo | Qué Verificar en Captura (Play / Build) |
| :--- | :--- | :--- |
| **Main Thread (CPU)** | `<= 11.0 ms` | Sin picos > `16.6 ms` al cambiar `Decay`, equipar cámara o activar `NightVision` |
| **Render Thread / GPU** | `<= 13.5 ms` | Sin stalls de sincronización `Gfx.WaitForPresent` |
| **GC.Alloc por frame** | `0 B/frame` en gameplay | `GlobalDecayController`, `UneaseManager` y `NightVisionCameraController` no deben asignar memoria en `Update()` |
| **UneaseManager Visibility** | `< 0.10 ms` por ciclo (`0.25 s`) | Sin raycasts por frame; solo evalúa cuando hay eventos en cola o transiciones activas |

---

## 2. Frame Debugger (`Window → Analysis → Frame Debugger`)

Verificar el orden exacto de pases en una escena interior (`CH01_Prologo_Casa`):
1. **`DepthPrepass` / `DepthNormalsPass`:** Obligatorio para `SSAO` y `DBuffer` Decals.
2. **`DBufferRenderPass`:** Debe aparecer **antes** de `DrawOpaqueObjects`.
   - **Presupuesto GPU `DBuffer`:** `<= 0.8 ms` (máx. 8–15 decals visibles en pantalla simultáneamente; `Max Draw Distance = 35 m`; `Decal Layers` activo para omitir manos/personajes).
3. **`RenderLoop.Draw` (Forward+ Opaque):**
   - Comprobar en los materiales `MUUKIA/Art/DecaySurface` que el shader muestre **`SRP Batcher: compatible`** en el Inspector y que múltiples módulos de pared/piso aparezcan agrupados bajo **`SRP Batch`** o **`BatchRendererGroup` (GPU Resident Drawer)**.
   - Confirmar que **ninguna** malla con `MUUKIA/Art/DecaySurface` use `MaterialPropertyBlock` (solo permitido en el renderer del foco/filamento en `FlickeringLightController`).
4. **`ScreenSpaceAmbientOcclusion`:** `Downsample = Off` en Ultra / `On` en Media (`<= 0.9 ms`).
5. **`PostProcessing` (UberPost):** `FilmGrain`, `Vignette`, `ChromaticAberration`, `Bloom`, `ColorAdjustments`, `LensDistortion`.
6. **`MUUKIA_NightVisionPass`:**
   - **Apagado:** **No debe aparecer** en el Frame Debugger (`0.00 ms` de coste).
   - **Encendido:** Debe ejecutarse tras `PostProcessing`, haciendo 1 blit de copia + 1 draw procedural (`<= 0.45 ms` a 1080p).

---

## 3. Batches, SRP Batcher, GPU Resident Drawer y Luces `Forward+`

- **Batches / SetPass Calls:** `<= 250` SetPass calls y `<= 600` Draw Calls totales en interiores de Casa / Hospital.
- **Triángulos en cámara:** `<= 650,000 tris` activos (verificar con `LODGroup` + **Occlusion Culling** bakeado: `Window → Rendering → Occlusion Culling → Bake`).
- **Luces en `Forward+`:**
  - `PC_RPAsset.asset` opera con `ClusterLightLoop` (`Forward+`), lo que evita el límite por objeto de Forward clásico, pero las **sombras en tiempo real** siguen siendo el mayor cuello de botella.
  - **Regla de sombras:** Máximo **`1` luz direccional con sombras** + **`2` luces puntuales/spot con sombras en tiempo real simultáneas** (ej. linterna/ventana + 1 foco crítico). El resto de luces motivadas deben ser `Baked`/`Mixed` (Shadowmask) o `No Shadows`.
  - **Atlas de sombras (`PC_RPAsset.asset`):** `Additional Lights Shadowmap Resolution = 2048` (`Low: 256 / Med: 512 / High: 1024`).
- **Texture Streaming:** Activar `QualitySettings.streamingMipmapsActive = true` (`Memory Budget: 1024–1536 MB`) y validar que los mapas `2048×2048` tengan `Generate Mip Maps = On` y `Streaming Mip Maps = On`.

---

## 4. Stripping de Shaders y Verificación en Build Real

> **Nunca validar performance ni shaders únicamente en el Editor.**

1. **Prevenir Stripping de Shaders en Build:**
   - Verificar que [PC_Renderer.asset](file:///c:/Users/USER/muukia/Assets/Settings/PC_Renderer.asset) tenga asignados directamente `M_NightVision_Camcorder.mat` y `MUUKIA_NightVision.shader` en `NightVisionRendererFeature` (cero `Shader.Find` en runtime).
   - Verificar que todos los materiales del kit en escena usen `MUUKIA/Art/DecaySurface` (`_NORMALMAP`, `_MASKMAP`, `_DECAYMASKMAP`) y que no queden referencias perdidas a `Shader.Find`.
   - En `Project Settings → Graphics → URP Global Settings → Shader Stripping`, dejar desactivado el stripping de variantes de `DBuffer` y `ClusterLightLoop` usadas por `PC_RPAsset`.
2. **Prueba en Build (`Development Build` + `Autoconnect Profiler`):**
   - Compilar en `Windows x64` (`Build Profiles/Windows.asset`).
   - Recorrer `CH01_Prologo_Casa` con y sin videocámara (`C`) y con Night Vision (`F` / Gamepad RB) verificando:
     - Frame time estable `<= 16.6 ms` (`>= 60 FPS`).
     - Night Vision enciende y apaga sin hitches de compilación de shaders ni pérdida de efecto por stripping.
     - Al subir/bajar `Decay` o disparar un `UneaseEvent`, no hay pops visibles ni errores en `Player.log`.

---

## 5. Checklist Visual Final (Dirección de Arte)

- [ ] **Rango Albedo PBR:** Ningún muro o prop supera `#E1E1E1` (`225` sRGB) ni cae bajo `#1E1E1E` (`30` sRGB).
- [ ] **Smoothness anti-plástico:** Yeso/tela en `0.08–0.18`, madera `0.32–0.48`, charcos DBuffer `0.85–0.94`.
- [ ] **Contraste Outlast:** Sombras legibles pero opresivas en esquinas/pasillo; puntos focales guiados por luz motivada (ventana, foco, pantalla).
- [ ] **Consistencia Escena 1:** `GlobalDecayController` arranca limpio (`0.01`, techo `0.08`), Mamá, Maleta, Medicinas y Videocámara interactúan correctamente y la habitación luce cálida antes de corromperse.
- [ ] **Night Vision:** Legible en oscuridad total gracias al IR SpotLight + tinte fósforo `#64D97B`; batería `< 25%` produce parpadeo y jitter analógico claros.
