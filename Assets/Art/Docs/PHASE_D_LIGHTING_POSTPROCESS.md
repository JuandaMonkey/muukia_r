# Fase D — Iluminación, Post-Proceso, Decals DBuffer y Night Vision

## 1. Renderer Features (`Assets/Settings/PC_Renderer.asset`)
1. **`DecalRendererFeature`:**
   - `Technique`: **`DBuffer`**
   - `Surface Data`: **`AlbedoNormalMAOS`**
   - `Max Draw Distance`: `35 m`
   - `Decal Layers`: `true` (para excluir manos/videocámara y NPCs mediante Rendering Layers).
2. **`NightVisionRendererFeature`** ([NightVisionRendererFeature.cs](file:///c:/Users/USER/muukia/Assets/Art/Scripts/Camera/NightVisionRendererFeature.cs)):
   - `Injection Point`: `AfterRenderingPostProcessing`
   - Utiliza **RenderGraph** (`RecordRenderGraph` + `AddRasterRenderPass`) y el shader [MUUKIA_NightVision.shader](file:///c:/Users/USER/muukia/Assets/Art/Shaders/Fullscreen/MUUKIA_NightVision.shader).
   - **Coste 0 ms apagado:** solo encola el pase cuando `NightVisionRendererFeature.IsNightVisionEnabled == true`.

---

## 2. Night Vision y Visor por Eventos (Sin Polling en `Update`)
- [VideoCameraRig.cs](file:///c:/Users/USER/muukia/Assets/Scripts/Player/VideoCameraRig.cs) implementa `IVideoCameraStateProvider` ([IVideoCameraStateProvider.cs](file:///c:/Users/USER/muukia/Assets/Art/Scripts/Camera/IVideoCameraStateProvider.cs)), usa la `InputAction` **`Player/NightVision`** de [InputSystem_Actions.inputactions](file:///c:/Users/USER/muukia/Assets/InputSystem_Actions.inputactions) (`<Keyboard>/f` / `<Gamepad>/rightShoulder`, sin `Input.GetKeyDown`) y emite eventos `OnCameraToggled`, `OnNightVisionToggled` y `OnBatteryChanged` hacia `VideoCameraEventsBridge`.
- [NightVisionRendererFeature.cs](file:///c:/Users/USER/muukia/Assets/Art/Scripts/Camera/NightVisionRendererFeature.cs) mantiene referencia serializada directa tanto al material `M_NightVision_Camcorder.mat` como al shader `MUUKIA_NightVision.shader` (sin `Shader.Find` en runtime), evitando que el shader sea eliminado en el build.
- [NightVisionCameraController.cs](file:///c:/Users/USER/muukia/Assets/Art/Scripts/Camera/NightVisionCameraController.cs) escucha únicamente esos eventos (cero `Update()`) y controla:
  - Activación de `NightVisionRendererFeature`
  - Fade (`0.16 s`) de `Volume_CameraViewfinder` y `Volume_NightVisionIR`
  - Luz IR motivada (`Camcorder_IR_SpotLight`, `14 m`, `68°`, `#BFFFCC`) con caída suave bajo `25%` de batería
  - Uniform `_MUUKIA_NightVisionBattery` en el shader para parpadeo/jitter de batería baja.

---

## 3. Volumes URP y Valores Concretos

| Volume Profile | Uso | Parámetros clave |
| :--- | :--- | :--- |
| `VP_House_Clean` | Base casa Escena 1 (`weight 1`, `prio 1`) | `PostExposure: 0.05`, `Contrast: 12`, `Saturation: -16`, `Bloom: 0.35 @ 1.05`, `Vignette: 0.24`, `FilmGrain: 0.18`, `ChromaticAberration: 0.06` |
| `VP_House_Corrupt` | Casa corrupta / retorno | `PostExposure: -0.35`, `Contrast: 24`, `Saturation: -38`, `ColorFilter: #D4DEC8`, `Bloom: 0.55 @ 0.90`, `Vignette: 0.38`, `FilmGrain: 0.38`, `LensDistortion: -0.06` |
| `VP_Camera_Viewfinder` | Al equipar cámara (`prio 10`) | `Contrast: 16`, `Saturation: -24`, `Vignette: 0.40`, `FilmGrain: 0.42`, `ChromaticAberration: 0.28`, `LensDistortion: -0.22` |
| `VP_NightVision_IR` | Modo Night Vision (`prio 20`) | `Bloom: 0.85 @ 0.72` (tint `#7FFF94`), `Vignette: 0.46`, `FilmGrain: 0.55` |

---

## 4. Focos con Parpadeo (`ScriptableObject`), Bake GI e Iluminación en `CH01_Prologo_Casa.unity`
- [FlickerProfileSO.cs](file:///c:/Users/USER/muukia/Assets/Art/Scripts/Lighting/FlickerProfileSO.cs) + [FlickeringLightController.cs](file:///c:/Users/USER/muukia/Assets/Art/Scripts/Lighting/FlickeringLightController.cs) modulan `Light.intensity`, `_EmissionColor` (vía `MaterialPropertyBlock`) y `AudioSource` según una `AnimationCurve`.
  - **Regla estricta de `MaterialPropertyBlock`:** El campo `emissiveBulbRenderer` está restringido **únicamente a los renderers de los focos/filamentos** (el script rechaza materiales con `MUUKIA/Art/DecaySurface` para no romper SRP Batcher ni GPU Resident Drawer).
- [PhaseDLightingAndRendererBuilder.cs](file:///c:/Users/USER/muukia/Assets/Art/Editor/PhaseDLightingAndRendererBuilder.cs) aplica la iluminación realista (`AmbientIntensity 0.65`, fog `0.012`, luces `Mixed`, `ReflectionProbe` box-projected `256px`, `LightProbeGroup`, Volumes, `LP_House_Interior.giparams` y `LS_House_Interior.lighting`) sobre `Assets/Scenes/Chapter1/Scenes/CH01_Prologo_Casa.unity`.

### Pasos para `Generate Lighting` (Bake GI Interior)
1. Ejecuta en orden: **`Fase C`** → **`Fase C.5`** → **`Fase D`** desde el menú `MUUKIA → Art`.
2. Abre `Assets/Scenes/Chapter1/Scenes/CH01_Prologo_Casa.unity`.
3. Verifica en Inspector que `01_Architecture_1m_Static` y el mobiliario fijo tengan `Contribute GI` + `Occluder/Occludee Static`, y que los props de `UneaseAnchor` (`Chair2`, `Photo`, `Suitcase`, `Medicine`, `DoorLeaf`) **no** tengan `Contribute GI`.
4. Abre **`Window → Rendering → Lighting`** y confirma `Lighting Settings Asset: LS_House_Interior` (`Progressive GPU`, `Mixed: Shadowmask`, `Lightmap Resolution: 24`, `Max Size: 1024`, `Lightmap Parameters: LP_House_Interior`).
5. Haz clic en **`Generate Lighting`**.
6. Al finalizar, selecciona la `ReflectionProbe_HouseInterior` y verifica que refleje el interior calibrado (`Baked`), luego guarda la escena (`Ctrl+S`).
