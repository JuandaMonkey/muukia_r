using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MUUKIA
{
    public enum MontageTransitionType
    {
        None = 0,
        FadeBlack = 1,
        CrossFade = 2,
        PhotoFillToScene = 3,
        NewspaperPageTurn = 4,
        TapeGlitchWipe = 5,
        DustLightDissolve = 6,
        MatchCutMirror = 7
    }

    public enum MontageCameraMoveType
    {
        StaticHold = 0,
        SlowPushIn = 1,
        DollyTrack = 2,
        SlowPan = 3,
        HandheldFollow = 4,
        LateralParallax = 5,
        RackFocusHold = 6,
        LimitedPovLook = 7
    }

    [Serializable]
    public sealed class MontageShotData
    {
        public string shotId = "P1";
        [Range(1, 3)] public int beatIndex = 1;
        [Min(0.5f)] public float durationSeconds = 6f;
        public int setIndex;
        public MontageCameraMoveType moveType = MontageCameraMoveType.SlowPushIn;

        [Header("Cámara y Lente (relativo a SetRoot)")]
        public Vector3 camStartLocalPos;
        public Vector3 camEndLocalPos;
        public Vector3 camStartLocalLook;
        public Vector3 camEndLocalLook;
        [Range(14f, 80f)] public float fovStart = 42f;
        [Range(14f, 80f)] public float fovEnd = 40f;

        [Header("Enfoque / DoF y Mano")]
        public float focusDistanceStart = 8f;
        public float focusDistanceEnd = 8f;
        [Range(1.4f, 16f)] public float aperture = 5.6f;
        [Range(0f, 0.08f)] public float handheldAmplitude = 0.008f;
        [Range(0f, 0.03f)] public float breathAmplitude = 0.004f;
        public bool reducedMotionStaticHold;

        [Header("Transiciones y Tarjetas")]
        public MontageTransitionType entryTransition = MontageTransitionType.FadeBlack;
        public MontageTransitionType exitTransition = MontageTransitionType.CrossFade;
        [Range(0.15f, 2.0f)] public float transitionDuration = 0.55f;
        public string captionKey = string.Empty;
        public string fallbackCaption = string.Empty;
        [Min(0.5f)] public float cardDuration = 3.0f;
        public bool useTitleCardComposition;
        public bool showSecondaryTitleAtEnd;
        public string secondaryTitleKey = string.Empty;
        public string secondaryTitleFallback = string.Empty;

        [Header("Audio y Ambiente")]
        public string audioCueId = string.Empty;
        public bool totalSilence;
        public float sunPitch = 18f;
        public float sunYaw = 165f;
        public Color sunColor = new Color(1.0f, 0.80f, 0.56f, 1f);
        public float sunIntensity = 2.4f;
        public Color fogColor = new Color(0.28f, 0.23f, 0.19f, 1f);
        public float fogDensity = 0.011f;
        public VolumeProfile postProfile;
    }

    /// <summary>
    /// Lista guiada por datos con los 12 planos de MONTAGE_01 (85 s objetivo, editable sin recompilar hasta 120 s).
    /// </summary>
    [CreateAssetMenu(fileName = "SO_Montage_ShotList", menuName = "MUUKIA/Narrative/Montage Shot List")]
    public sealed class MontageShotListSO : ScriptableObject
    {
        public float minTotalDuration = 80f;
        public float maxTotalDuration = 120f;
        public List<MontageShotData> shots = new List<MontageShotData>();

        public float TotalDuration
        {
            get
            {
                float sum = 0f;
                for (int i = 0; i < shots.Count; i++)
                {
                    if (shots[i] != null) sum += Mathf.Max(0f, shots[i].durationSeconds);
                }
                return sum;
            }
        }

        public float GetShotStartTime(int index)
        {
            float t = 0f;
            int count = Mathf.Min(index, shots.Count);
            for (int i = 0; i < count; i++)
            {
                if (shots[i] != null) t += Mathf.Max(0f, shots[i].durationSeconds);
            }
            return t;
        }

        public int GetShotIndexAtTime(float timeSec, out float localTime, out float normalizedTime)
        {
            localTime = 0f;
            normalizedTime = 0f;
            if (shots.Count == 0) return -1;

            float accum = 0f;
            for (int i = 0; i < shots.Count; i++)
            {
                MontageShotData s = shots[i];
                if (s == null) continue;
                float dur = Mathf.Max(0.1f, s.durationSeconds);
                if (timeSec < accum + dur || i == shots.Count - 1)
                {
                    localTime = Mathf.Clamp(timeSec - accum, 0f, dur);
                    normalizedTime = Mathf.Clamp01(localTime / dur);
                    return i;
                }
                accum += dur;
            }
            return shots.Count - 1;
        }
    }
}
