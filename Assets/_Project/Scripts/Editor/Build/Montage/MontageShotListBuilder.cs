#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Crea y persiste los VolumeProfiles derivados del estilo MainMenu (3 beats) y el
    /// ScriptableObject SO_Montage_ShotList.asset con los 12 planos (25 / 25 / 35 s = 85 s objetivo).
    /// </summary>
    public static class MontageShotListBuilder
    {
        public const string ShotListPath = "Assets/_Project/Scenes/Montage/MONTAGE_01/SO_Montage_ShotList.asset";
        public const string VpBeat1Path = LightingSetup.VolumeDir + "/VP_Montage_Beat1.asset";
        public const string VpBeat2Path = LightingSetup.VolumeDir + "/VP_Montage_Beat2.asset";
        public const string VpBeat3Path = LightingSetup.VolumeDir + "/VP_Montage_Beat3.asset";

        public static MontageShotListSO BuildOrUpdate(out VolumeProfile vp1, out VolumeProfile vp2, out VolumeProfile vp3)
        {
            // Perfiles derivados de MainMenu / ART_STYLE_GUIDE: ámbar/ocre -> neutro polvo -> frío melancólico
            CH01V2EnvHelper.CreateSceneVolume(VpBeat1Path, 0.25f, 18f, -14f, new Color(1.00f, 0.88f, 0.72f), 0.22f, 0.28f, 0.30f, 0.05f);
            CH01V2EnvHelper.CreateSceneVolume(VpBeat2Path, 0.20f, 16f, -24f, new Color(0.95f, 0.89f, 0.78f), 0.26f, 0.32f, 0.24f, 0.06f);
            CH01V2EnvHelper.CreateSceneVolume(VpBeat3Path, 0.16f, 20f, -34f, new Color(0.84f, 0.87f, 0.94f), 0.30f, 0.36f, 0.22f, 0.08f);

            vp1 = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VpBeat1Path);
            vp2 = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VpBeat2Path);
            vp3 = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VpBeat3Path);

            MontageShotListSO list = AssetDatabase.LoadAssetAtPath<MontageShotListSO>(ShotListPath);
            if (list == null)
            {
                list = ScriptableObject.CreateInstance<MontageShotListSO>();
                list.name = "SO_Montage_ShotList";
                AssetDatabase.CreateAsset(list, ShotListPath);
            }

            list.minTotalDuration = 80f;
            list.maxTotalDuration = 120f;
            list.shots.Clear();

            Color warmSun = new Color(1.0f, 0.79f, 0.54f, 1f);
            Color noonDust = new Color(0.96f, 0.86f, 0.70f, 1f);
            Color coldOvercast = new Color(0.76f, 0.82f, 0.90f, 1f);
            Color warmFog = new Color(0.32f, 0.26f, 0.20f, 1f);
            Color archiveFog = new Color(0.18f, 0.15f, 0.12f, 1f);
            Color coldFog = new Color(0.14f, 0.16f, 0.19f, 1f);

            // BEAT 1 (25 s): P1 (8) + P2 (9) + P3 (8)
            list.shots.Add(new MontageShotData
            {
                shotId = "P1", beatIndex = 1, durationSeconds = 8f, setIndex = 0,
                moveType = MontageCameraMoveType.SlowPushIn,
                camStartLocalPos = new Vector3(-0.35f, 1.38f, -3.5f), camEndLocalPos = new Vector3(0.20f, 1.52f, 2.2f),
                camStartLocalLook = new Vector3(1.55f, 1.25f, 34f), camEndLocalLook = new Vector3(1.55f, 1.35f, 54f),
                fovStart = 44f, fovEnd = 40f, focusDistanceStart = 18f, focusDistanceEnd = 36f, aperture = 8f,
                handheldAmplitude = 0.005f, breathAmplitude = 0.003f,
                entryTransition = MontageTransitionType.FadeBlack, exitTransition = MontageTransitionType.CrossFade,
                transitionDuration = 0.65f, captionKey = "montage.beat1.caption",
                fallbackCaption = "MONTAJE — AÑOS POSTERIORES AL ACCIDENTE", cardDuration = 3.0f,
                useTitleCardComposition = true, audioCueId = "siren",
                sunPitch = 16f, sunYaw = 158f, sunColor = warmSun, sunIntensity = 2.6f, fogColor = warmFog, fogDensity = 0.009f, postProfile = vp1
            });
            list.shots.Add(new MontageShotData
            {
                shotId = "P2", beatIndex = 1, durationSeconds = 9f, setIndex = 1,
                moveType = MontageCameraMoveType.SlowPushIn,
                camStartLocalPos = new Vector3(-1.35f, 1.32f, -2.05f), camEndLocalPos = new Vector3(0.15f, 1.22f, -0.75f),
                camStartLocalLook = new Vector3(1.85f, 1.06f, 0.25f), camEndLocalLook = new Vector3(1.85f, 1.04f, 0.28f),
                fovStart = 40f, fovEnd = 34f, focusDistanceStart = 3.8f, focusDistanceEnd = 2.2f, aperture = 4.2f,
                handheldAmplitude = 0.004f, breathAmplitude = 0.003f,
                entryTransition = MontageTransitionType.CrossFade, exitTransition = MontageTransitionType.CrossFade,
                transitionDuration = 0.55f, audioCueId = "clock",
                sunPitch = 26f, sunYaw = -90f, sunColor = warmSun, sunIntensity = 1.6f, fogColor = warmFog, fogDensity = 0.014f, postProfile = vp1
            });
            list.shots.Add(new MontageShotData
            {
                shotId = "P3", beatIndex = 1, durationSeconds = 8f, setIndex = 2,
                moveType = MontageCameraMoveType.LateralParallax,
                camStartLocalPos = new Vector3(-4.2f, 1.65f, -2.1f), camEndLocalPos = new Vector3(3.8f, 1.72f, 0.6f),
                camStartLocalLook = new Vector3(0.8f, 1.32f, 13.5f), camEndLocalLook = new Vector3(1.6f, 1.35f, 14.5f),
                fovStart = 46f, fovEnd = 44f, focusDistanceStart = 14f, focusDistanceEnd = 13f, aperture = 7.1f,
                handheldAmplitude = 0.010f, breathAmplitude = 0.005f,
                entryTransition = MontageTransitionType.CrossFade, exitTransition = MontageTransitionType.PhotoFillToScene,
                transitionDuration = 0.60f, audioCueId = "radio",
                sunPitch = 14f, sunYaw = 145f, sunColor = warmSun, sunIntensity = 2.2f, fogColor = warmFog, fogDensity = 0.010f, postProfile = vp1
            });

            // BEAT 2 (25 s): P4 (8) + P5 (9) + P6 (8)
            list.shots.Add(new MontageShotData
            {
                shotId = "P4", beatIndex = 2, durationSeconds = 8f, setIndex = 3,
                moveType = MontageCameraMoveType.RackFocusHold,
                camStartLocalPos = new Vector3(-0.92f, 1.50f, 2.48f), camEndLocalPos = new Vector3(-0.74f, 1.52f, 2.58f),
                camStartLocalLook = new Vector3(-0.95f, 1.48f, 3.66f), camEndLocalLook = new Vector3(0.30f, 1.40f, 34f),
                fovStart = 34f, fovEnd = 38f, focusDistanceStart = 1.25f, focusDistanceEnd = 26f, aperture = 2.8f,
                handheldAmplitude = 0.004f, breathAmplitude = 0.003f,
                entryTransition = MontageTransitionType.PhotoFillToScene, exitTransition = MontageTransitionType.CrossFade,
                transitionDuration = 0.55f, captionKey = "montage.beat2.caption",
                fallbackCaption = "Búsqueda sin resultados — Fotografía y carteles de Sofía", cardDuration = 3.2f,
                audioCueId = "wind",
                sunPitch = 28f, sunYaw = 130f, sunColor = noonDust, sunIntensity = 2.7f, fogColor = warmFog, fogDensity = 0.008f, postProfile = vp2
            });
            list.shots.Add(new MontageShotData
            {
                shotId = "P5", beatIndex = 2, durationSeconds = 9f, setIndex = 3,
                moveType = MontageCameraMoveType.SlowPan,
                camStartLocalPos = new Vector3(-1.85f, 1.58f, 23.8f), camEndLocalPos = new Vector3(1.65f, 1.54f, 24.0f),
                camStartLocalLook = new Vector3(-1.05f, 1.52f, 26.3f), camEndLocalLook = new Vector3(1.15f, 1.48f, 26.3f),
                fovStart = 38f, fovEnd = 36f, focusDistanceStart = 2.6f, focusDistanceEnd = 2.4f, aperture = 4.5f,
                handheldAmplitude = 0.006f, breathAmplitude = 0.003f,
                entryTransition = MontageTransitionType.CrossFade, exitTransition = MontageTransitionType.NewspaperPageTurn,
                transitionDuration = 0.55f, audioCueId = "wind",
                sunPitch = 24f, sunYaw = 120f, sunColor = noonDust, sunIntensity = 2.3f, fogColor = warmFog, fogDensity = 0.009f, postProfile = vp2
            });
            list.shots.Add(new MontageShotData
            {
                shotId = "P6", beatIndex = 2, durationSeconds = 8f, setIndex = 4,
                moveType = MontageCameraMoveType.SlowPushIn,
                camStartLocalPos = new Vector3(0.32f, 1.56f, -0.35f), camEndLocalPos = new Vector3(0.06f, 1.24f, 0.14f),
                camStartLocalLook = new Vector3(0.02f, 0.80f, 0.60f), camEndLocalLook = new Vector3(0.02f, 0.80f, 0.62f),
                fovStart = 42f, fovEnd = 34f, focusDistanceStart = 1.2f, focusDistanceEnd = 0.72f, aperture = 3.5f,
                handheldAmplitude = 0.004f, breathAmplitude = 0.002f,
                entryTransition = MontageTransitionType.NewspaperPageTurn, exitTransition = MontageTransitionType.TapeGlitchWipe,
                transitionDuration = 0.60f, audioCueId = "radio",
                sunPitch = 20f, sunYaw = 150f, sunColor = noonDust, sunIntensity = 0.6f, fogColor = archiveFog, fogDensity = 0.018f, postProfile = vp2
            });

            // BEAT 3 (35 s): P7 (6) + P8 (5) + P9 (6) + P10 (6) + P11 (4) + P12 (8)
            list.shots.Add(new MontageShotData
            {
                shotId = "P7", beatIndex = 3, durationSeconds = 6f, setIndex = 5,
                moveType = MontageCameraMoveType.DollyTrack,
                camStartLocalPos = new Vector3(0.14f, 1.48f, -0.35f), camEndLocalPos = new Vector3(0.06f, 1.48f, 2.55f),
                camStartLocalLook = new Vector3(-0.08f, 1.32f, 7.6f), camEndLocalLook = new Vector3(-0.08f, 1.30f, 11.2f),
                fovStart = 42f, fovEnd = 38f, focusDistanceStart = 4.5f, focusDistanceEnd = 5.5f, aperture = 5.0f,
                handheldAmplitude = 0.006f, breathAmplitude = 0.004f,
                entryTransition = MontageTransitionType.TapeGlitchWipe, exitTransition = MontageTransitionType.CrossFade,
                transitionDuration = 0.55f, captionKey = "montage.beat3.missing",
                fallbackCaption = "La desaparición de Sofía y de los demás niños nunca fue esclarecida.", cardDuration = 3.5f,
                audioCueId = "steps",
                sunPitch = 25f, sunYaw = 180f, sunColor = coldOvercast, sunIntensity = 0.45f, fogColor = coldFog, fogDensity = 0.016f, postProfile = vp3
            });
            list.shots.Add(new MontageShotData
            {
                shotId = "P8", beatIndex = 3, durationSeconds = 5f, setIndex = 6,
                moveType = MontageCameraMoveType.SlowPushIn,
                camStartLocalPos = new Vector3(0.82f, 1.28f, -1.15f), camEndLocalPos = new Vector3(0.54f, 1.04f, -0.18f),
                camStartLocalLook = new Vector3(0.32f, 0.66f, 1.04f), camEndLocalLook = new Vector3(0.32f, 0.62f, 1.04f),
                fovStart = 38f, fovEnd = 32f, focusDistanceStart = 2.2f, focusDistanceEnd = 1.3f, aperture = 3.2f,
                handheldAmplitude = 0.004f, breathAmplitude = 0.003f,
                entryTransition = MontageTransitionType.CrossFade, exitTransition = MontageTransitionType.CrossFade,
                transitionDuration = 0.45f, captionKey = "montage.beat3.mother",
                fallbackCaption = "Con el paso de los años, la madre de Gustavo comienza a presentar problemas psicológicos severos como consecuencia del trauma, el duelo y la incertidumbre que nunca pudo resolver. Su estado deteriora su vida cotidiana y necesita atención psiquiátrica.",
                cardDuration = 4.2f, audioCueId = "wind",
                sunPitch = 18f, sunYaw = -90f, sunColor = warmSun, sunIntensity = 1.4f, fogColor = archiveFog, fogDensity = 0.016f, postProfile = vp3
            });
            list.shots.Add(new MontageShotData
            {
                shotId = "P9", beatIndex = 3, durationSeconds = 6f, setIndex = 6,
                moveType = MontageCameraMoveType.SlowPushIn,
                camStartLocalPos = new Vector3(0.86f, 1.26f, -0.62f), camEndLocalPos = new Vector3(0.42f, 1.16f, -0.05f),
                camStartLocalLook = new Vector3(-0.26f, 1.04f, 0.25f), camEndLocalLook = new Vector3(-0.28f, 1.02f, 0.25f),
                fovStart = 36f, fovEnd = 30f, focusDistanceStart = 1.5f, focusDistanceEnd = 0.95f, aperture = 2.8f,
                handheldAmplitude = 0.005f, breathAmplitude = 0.003f,
                entryTransition = MontageTransitionType.CrossFade, exitTransition = MontageTransitionType.DustLightDissolve,
                transitionDuration = 0.55f, audioCueId = "tenabaris",
                sunPitch = 18f, sunYaw = -90f, sunColor = warmSun, sunIntensity = 1.3f, fogColor = archiveFog, fogDensity = 0.017f, postProfile = vp3
            });
            list.shots.Add(new MontageShotData
            {
                shotId = "P10", beatIndex = 3, durationSeconds = 6f, setIndex = 7,
                moveType = MontageCameraMoveType.SlowPan,
                camStartLocalPos = new Vector3(-0.18f, 1.32f, -1.15f), camEndLocalPos = new Vector3(0.46f, 1.24f, -0.35f),
                camStartLocalLook = new Vector3(-0.78f, 1.12f, 0.45f), camEndLocalLook = new Vector3(0.56f, 0.92f, 1.36f),
                fovStart = 42f, fovEnd = 38f, focusDistanceStart = 2.0f, focusDistanceEnd = 1.75f, aperture = 4.0f,
                handheldAmplitude = 0.003f, breathAmplitude = 0.002f,
                entryTransition = MontageTransitionType.DustLightDissolve, exitTransition = MontageTransitionType.CrossFade,
                transitionDuration = 0.50f, audioCueId = "wind",
                sunPitch = 22f, sunYaw = -90f, sunColor = warmSun, sunIntensity = 1.6f, fogColor = warmFog, fogDensity = 0.015f, postProfile = vp3
            });
            list.shots.Add(new MontageShotData
            {
                shotId = "P11", beatIndex = 3, durationSeconds = 4f, setIndex = 7,
                moveType = MontageCameraMoveType.SlowPushIn,
                camStartLocalPos = new Vector3(0.52f, 1.18f, 0.25f), camEndLocalPos = new Vector3(0.56f, 1.04f, 0.80f),
                camStartLocalLook = new Vector3(0.56f, 0.85f, 1.36f), camEndLocalLook = new Vector3(0.56f, 0.85f, 1.36f),
                fovStart = 32f, fovEnd = 28f, focusDistanceStart = 1.15f, focusDistanceEnd = 0.65f, aperture = 2.8f,
                handheldAmplitude = 0.002f, breathAmplitude = 0.002f, reducedMotionStaticHold = true,
                entryTransition = MontageTransitionType.CrossFade, exitTransition = MontageTransitionType.MatchCutMirror,
                transitionDuration = 0.50f, totalSilence = true, audioCueId = "",
                sunPitch = 22f, sunYaw = -90f, sunColor = warmSun, sunIntensity = 1.45f, fogColor = warmFog, fogDensity = 0.016f, postProfile = vp3
            });
            list.shots.Add(new MontageShotData
            {
                shotId = "P12", beatIndex = 3, durationSeconds = 8f, setIndex = 8,
                moveType = MontageCameraMoveType.SlowPushIn,
                camStartLocalPos = new Vector3(0.05f, 1.44f, -0.45f), camEndLocalPos = new Vector3(0.02f, 1.60f, -0.10f),
                camStartLocalLook = new Vector3(0f, 1.36f, 1.85f), camEndLocalLook = new Vector3(0f, 1.65f, 1.85f),
                fovStart = 36f, fovEnd = 33f, focusDistanceStart = 2.3f, focusDistanceEnd = 1.95f, aperture = 3.5f,
                handheldAmplitude = 0.003f, breathAmplitude = 0.002f,
                entryTransition = MontageTransitionType.MatchCutMirror, exitTransition = MontageTransitionType.FadeBlack,
                transitionDuration = 0.65f, captionKey = "montage.beat3.grows_guilt",
                fallbackCaption = "Gustavo crece.\nY con él, la culpa.", cardDuration = 3.0f,
                showSecondaryTitleAtEnd = true, secondaryTitleKey = "montage.beat3.chapter",
                secondaryTitleFallback = "CAPÍTULO 1 — EL REGRESO", useTitleCardComposition = true, audioCueId = "wind",
                sunPitch = 12f, sunYaw = 195f, sunColor = coldOvercast, sunIntensity = 0.55f, fogColor = coldFog, fogDensity = 0.015f, postProfile = vp3
            });

            EditorUtility.SetDirty(list);
            AssetDatabase.SaveAssets();
            return list;
        }
    }
}
#endif
