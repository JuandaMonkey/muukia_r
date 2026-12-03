# MUUKIA — Especificación de Parámetros de Animator (`Animator.StringToHash`)

| Controller | Parámetro | Tipo | Script | Notas |
| :--- | :--- | :--- | :--- | :--- |
| `AC_Gustavo` | `Speed`, `IsCrouching` | `Float`, `Bool` | `FootstepAudioController` | Walk `1.6 m/s`, Run `3.0 m/s`, Crouch `1.10 m`. |
| `AC_Mother` | `IsSeated`, `IsWalking`, `LookDown`, `Smile` | `Bool`, `Bool`, `Bool`, `Trigger` | `MotherLookAtController` / `MotherNPC` | BlendShape `Smile` index `0` en `MotherFace_Blend`. |
| `AC_FP_Arms` | `EquipCamera` | `Bool` | `VideoCameraRig` | Levanta/baja videocámara (`C`, transición `0.45 s`). |
