using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Curva de velocidad lineal por tramos e integración numérica para PR02_Autobus (duración exacta 23.5 s).
    /// Permite derivar la posición Z inicial hacia atrás desde el punto de impacto con la estatua (Z = 300.0 m).
    /// </summary>
    public static class PrologueBusMotionMath
    {
        public const float TotalSequenceDuration = 23.50f;
        public const float ImpactTime = 21.50f;
        public const float StatueFallStartTime = 17.80f;
        public const float StatueZ = 300.00f;
        public const float ImpactBusCenterZ = 297.50f;
        public const float BusLaneX = 1.75f;

        /// <summary>
        /// Construye la curva de velocidad lineal por tramos de 23.5 s sin sobreimpulsos cúbicos:
        /// 0-9 s: 16 m/s (144.00 m), 9-18 s: 16->10 m/s (117.00 m), 18-21.5 s: 10->7 m/s (29.75 m),
        /// 21.5-22.3 s: frenado/choque 7->0 m/s (2.80 m), 22.3-23.5 s: silencio (0 m/s).
        /// </summary>
        public static AnimationCurve CreateDefaultSpeedCurve()
        {
            float slope9To18 = (10.0f - 16.0f) / (18.0f - 9.0f);
            float slope18To215 = (7.0f - 10.0f) / (21.5f - 18.0f);
            float slope215To223 = (0.0f - 7.0f) / (22.3f - 21.5f);

            var keys = new[]
            {
                new Keyframe(0.0f, 16.0f, 0.0f, 0.0f),
                new Keyframe(9.0f, 16.0f, 0.0f, slope9To18),
                new Keyframe(18.0f, 10.0f, slope9To18, slope18To215),
                new Keyframe(21.5f, 7.0f, slope18To215, slope215To223),
                new Keyframe(22.3f, 0.0f, slope215To223, 0.0f),
                new Keyframe(TotalSequenceDuration, 0.0f, 0.0f, 0.0f)
            };

            return new AnimationCurve(keys);
        }

        /// <summary>
        /// Integra numéricamente la distancia recorrida (en metros) mediante la regla del trapecio.
        /// </summary>
        public static float IntegrateDistance(AnimationCurve curve, float tStart, float tEnd, int steps = 400)
        {
            if (curve == null || tEnd <= tStart || steps < 1) return 0f;

            float dt = (tEnd - tStart) / steps;
            float sum = 0.5f * (Mathf.Max(0f, curve.Evaluate(tStart)) + Mathf.Max(0f, curve.Evaluate(tEnd)));
            for (int i = 1; i < steps; i++)
            {
                float t = tStart + i * dt;
                sum += Mathf.Max(0f, curve.Evaluate(t));
            }
            return sum * dt;
        }

        /// <summary>
        /// Calcula la coordenada Z inicial del autobús hacia atrás desde el punto de impacto en t = ImpactTime.
        /// </summary>
        public static float ComputeInitialBusZ(AnimationCurve curve, float impactZ = ImpactBusCenterZ, float impactTime = ImpactTime)
        {
            return impactZ - IntegrateDistance(curve, 0f, impactTime);
        }

        /// <summary>
        /// Devuelve la duración total declarada por el último keyframe de la curva.
        /// </summary>
        public static float GetCurveDuration(AnimationCurve curve)
        {
            if (curve == null || curve.length == 0) return 0f;
            return curve.keys[curve.length - 1].time;
        }
    }
}
