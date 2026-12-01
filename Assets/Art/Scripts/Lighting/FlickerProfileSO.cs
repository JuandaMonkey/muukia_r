using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Perfil de parpadeo irregular para focos y tubos fluorescentes (ScriptableObject).
    /// </summary>
    [CreateAssetMenu(fileName = "SO_FlickerProfile", menuName = "MUUKIA/Art/Flicker Profile")]
    public class FlickerProfileSO : ScriptableObject
    {
        [Header("Curva de Intensidad (0..1 en ciclo normalizado)")]
        [SerializeField] private AnimationCurve flickerCurve = new AnimationCurve(
            new Keyframe(0.00f, 1.00f),
            new Keyframe(0.42f, 0.96f),
            new Keyframe(0.45f, 0.25f),
            new Keyframe(0.48f, 0.92f),
            new Keyframe(0.73f, 0.98f),
            new Keyframe(0.76f, 0.12f),
            new Keyframe(0.79f, 0.55f),
            new Keyframe(0.83f, 0.95f),
            new Keyframe(1.00f, 1.00f));

        [Min(0.2f)]
        [SerializeField] private float cycleDuration = 4.5f;

        [Header("Rango de Salida")]
        [Range(0f, 1f)] [SerializeField] private float minIntensityMultiplier = 0.08f;
        [Range(0.2f, 2f)] [SerializeField] private float maxIntensityMultiplier = 1.05f;

        [Header("Respuesta a Decay Global")]
        [Tooltip("Cuánto reduce la estabilidad al subir _GlobalDecayLevel.")]
        [Range(0f, 1f)] [SerializeField] private float decayInstabilityWeight = 0.65f;

        [Header("Audio de Zumbido / Chispa")]
        [SerializeField] private AudioClip buzzLoopClip;
        [Range(0f, 1f)] [SerializeField] private float buzzVolume = 0.25f;

        public float CycleDuration => cycleDuration;
        public float DecayInstabilityWeight => decayInstabilityWeight;
        public AudioClip BuzzLoopClip => buzzLoopClip;
        public float BuzzVolume => buzzVolume;

        public float EvaluateMultiplier(float normalizedTime, float currentDecay)
        {
            float curveSample = Mathf.Clamp01(flickerCurve.Evaluate(Mathf.Repeat(normalizedTime, 1f)));
            // A mayor Decay, las caídas se vuelven más profundas
            float minMul = Mathf.Lerp(minIntensityMultiplier * 2.2f, minIntensityMultiplier, Mathf.Clamp01(currentDecay * decayInstabilityWeight + (1f - decayInstabilityWeight)));
            return Mathf.Lerp(Mathf.Clamp01(minMul), maxIntensityMultiplier, curveSample);
        }
    }
}
