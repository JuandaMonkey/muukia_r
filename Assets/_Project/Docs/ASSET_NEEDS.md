# MUUKIA — Necesidades de Assets CC0 y Sustitución Futura (`ASSET_NEEDS.md`)

**Fecha:** `2026-12-03`  
**Alcance:** Categorías donde mallas procedurales de blockout/cápsula actuales ya pasan QA técnica y visual, pero se beneficiarían de assets CC0 (CC0 1.0 / dominio público, sin marcas reales) al entrar a pase de producción final. *No se descargó ni importó ningún paquete externo en este sprint.*

## Prioridad Alta (Mayor impacto en primera persona y cinemáticas)
1. **Personajes humanos con rig humanoide (Mamá ~58–62 años, Vecino, Danzante/Silueta)**
   - *Uso actual:* Mallas procedurales persistidas (`CharacterFactory`) para Mamá y Gustavo, y silueta por primitivas (`AddHumanSilhouette`) para `Vecino` y `Shadow_Pursuer_Abstract_NoCulturalInsignia`.
   - *Candidatos CC0 sugeridos:* Bases humanoides low/mid-poly con rig Mixamo-compatible (p. ej. packs CC0 de Quaternius o base meshes humanos CC0) para re-tarjetear respiración, bajada de mirada y caminata de Mamá en `CH01_01_Home` y `CH01_02_Clinic`.
   - *Regla de estilo:* Sin rostros estilizados "cartoon", ropa genérica en tonos tierra/oclusiones de `MUUKIA_DecayLit`.
2. **Vehículo Sedán de Gustavo y Patrulla de Obregón**
   - *Uso actual:* `MeshFactory` / `AddSedanVisual` (malla procedural simplificada de 4 ruedas + carrocería).
   - *Candidatos CC0 sugeridos:* Sedán compacto de los años 2000–2010 CC0 sin emblemas ni placas reales (< 15k tris, puertas separables para montaje/clínica).
3. **Vegetación desértica de Sonora (naranjos, palmeras abanico, arbustos creosota, mezquites)**
   - *Uso actual:* `AddPalmVisual` y `AddDesertFlora` combinados con `PF_EXT_Saguaro.prefab`.
   - *Candidatos CC0 sugeridos:* Packs de árboles/palmeras/matorrales áridos CC0 (Poly Haven / Quaternius) con LOD0 < 4k tris por árbol y textura alpha cut-out para hojas con viento suave en shader URP.

## Prioridad Media (Detalle de interiores y utilería con historia)
4. **Utilería médica y de reportero sin marcas reales (`CH01_01_Home`, `CH01_02_Clinic`)**
   - *Candidatos CC0 sugeridos:* Recepción clínica, silla de espera, laptop genérica, grabadora de mano, videocámara miniDV, maleta de viaje, frascos/pastillero semanal sin logotipos comerciales (Poly Haven / AmbientCG para PBR base).
5. **Arquitectura colonial / criptas subterráneas (`CH01_06_Pursuit`, `CH01_07_Crypts`, `CH01_End`)**
   - *Candidatos CC0 sugeridos:* Arcos de cantera desgastada, rejas de hierro forjado ornamentales, candelabros de muro y losas quebradas con mapas de normales/altura reales en AmbientCG / Poly Haven (CC0) para alimentar `MUUKIA_DecayLit`.

## Prioridad Baja (Audio y follaje menor)
6. **Foley y voces (`MONTAGE_01`, `CH01_01_Home`, `CH01_End`)**
   - *Uso actual:* Clips procedurales y placeholders para voz de Sofi y loop de tenábaris.
   - *Necesidad:* Grabaciones reales de voz (Gustavo, Mamá, Sofi) y foley limpio de tenábaris con respeto cultural (Freesound CC0 únicamente como ambiente de viento/grillos/tráfico lejano; voces y tenábaris deben ser grabación dedicada del proyecto).

## Sustitución futura específica de `CH01_02_Clinic`
- **Sedán interior/exterior:** `ClinicVehicleBuilder` usa mallas biseladas procedurales con tablero/volante/retrovisor/clúster sin marcas reales; sustituible por sedán CC0 2000–2010 con puertas animables e interior detallable (< 15k tris).
- **Follaje ornamental y fauna:** naranjos agrios, bugambilias, nopales, palomas y gata de barda usan primitivas estilizadas con LOD; sustituibles por vegetación desértica CC0 y aves animadas con alfa cutout.
- **Audio de clínica y cabina:** pasos por material (asfalto, concreto, grava), chicharras de mañana sonorense, vibración sobre tela y encendido/ralentí del sedán sintetizados por código; sustituibles por grabaciones de campo limpias.

## Sustitución futura específica de `CH01_04_Obregon`
- **Barrio, castillo y vehículos policiales/prensa:** ladrillo/cantera del castillo (20 m), casas de 1 piso, patrullas genéricas sin emblemas, camioneta de prensa y perro/árboles usan geometría procedural biselada y LOD; sustituibles por kits arquitectónicos mexicanos y patrullas genéricas CC0.
- **Audio de Obregón y tenábaris:** pulsos posicionales *"shk… shk… shk…"*, radio policial distante, murmullo de barrio y zumbido analógico de cámara sintetizados por código; sustituibles por grabación limpia respetuosa de tenábaris reales y ambiente vespertino de Sonora.

## Sustitución futura específica de `CH01_06_Pursuit` y `CH01_07_Crypts`
- **Obra negra subterránea y criptas antiguas:** muros de cimbra de concreto, rejas/portones ornamentales de hierro forjado, candelabros, veladoras derramadas, ánforas de barro, herramientas oxidadas y grabados crípticos usan mallas biseladas/texturas procedurales PBR; sustituibles por kits modulares subterráneos y mobiliario de catacumbas CC0 (Poly Haven / AmbientCG / Quaternius, sin emblemas reales ni indígenas).
- **Actuación de voces V.O. y foley:** líneas posicionales de Kike, Carlitos, Alexito, Juanda y Sofi (normal y distorsionada), eco de pasos en túnel/piedra, apagón eléctrico y estática de videocámara usan placeholders WAV sintetizados; sustituibles por voces grabadas en estudio y diseño sonoro dedicado.
