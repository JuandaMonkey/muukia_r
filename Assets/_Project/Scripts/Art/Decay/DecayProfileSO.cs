using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Preset de degradación ambiental (ScriptableObject).
    /// Controla el nivel objetivo de Decay y cómo responden Dirt, Wetness, Rust, Mold y BloodStain.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_DecayProfile", menuName = "MUUKIA/Art/Decay Profile")]
    public class DecayProfileSO : ScriptableObject
    {
        [Header("Identificación")]
        [SerializeField] private string profileId = "House_Clean";

        [Header("Nivel Global de Decay")]
        [Range(0f, 1f)]
        [SerializeField] private float targetDecayLevel = 0.0f;

        [Tooltip("Velocidad de interpolación en tiempo real (unidades por segundo).")]
        [Min(0.01f)]
        [SerializeField] private float transitionSpeed = 0.35f;

        [Header("Curvas y Pesos por Capa (Evaluadas según Decay 0..1)")]
        [SerializeField] private AnimationCurve dirtCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        [Range(0f, 1f)] [SerializeField] private float dirtMaxBoost = 0.75f;

        [SerializeField] private AnimationCurve wetnessCurve = new AnimationCurve(
            new Keyframe(0f, 0f),
            new Keyframe(0.35f, 0.1f),
            new Keyframe(1f, 1f));
        [Range(0f, 1f)] [SerializeField] private float wetnessMaxBoost = 0.65f;

        [SerializeField] private AnimationCurve rustCurve = new AnimationCurve(
            new Keyframe(0f, 0f),
            new Keyframe(0.45f, 0.05f),
            new Keyframe(1f, 1f));
        [Range(0f, 1f)] [SerializeField] private float rustMaxBoost = 0.70f;

        [SerializeField] private AnimationCurve moldCurve = new AnimationCurve(
            new Keyframe(0f, 0f),
            new Keyframe(0.40f, 0.05f),
            new Keyframe(1f, 1f));
        [Range(0f, 1f)] [SerializeField] private float moldMaxBoost = 0.80f;

        [SerializeField] private AnimationCurve bloodCurve = new AnimationCurve(
            new Keyframe(0f, 0f),
            new Keyframe(0.65f, 0f),
            new Keyframe(1f, 1f));
        [Range(0f, 1f)] [SerializeField] private float bloodMaxBoost = 0.45f;

        [Header("Tinte Atmosférico Enfermizo")]
        [SerializeField] private Color sicklyTintColor = new Color(0.71f, 0.75f, 0.61f, 1f);
        [Range(0f, 1f)]
        [SerializeField] private float sicklyTintStrength = 0.25f;

        public string ProfileId => profileId;
        public float TargetDecayLevel => targetDecayLevel;
        public float TransitionSpeed => transitionSpeed;
        public Color SicklyTintColor => sicklyTintColor;
        public float SicklyTintStrength => sicklyTintStrength;

        public float EvaluateDirt(float decay) => Mathf.Clamp01(dirtCurve.Evaluate(decay)) * dirtMaxBoost;
        public float EvaluateWetness(float decay) => Mathf.Clamp01(wetnessCurve.Evaluate(decay)) * wetnessMaxBoost;
        public float EvaluateRust(float decay) => Mathf.Clamp01(rustCurve.Evaluate(decay)) * rustMaxBoost;
        public float EvaluateMold(float decay) => Mathf.Clamp01(moldCurve.Evaluate(decay)) * moldMaxBoost;
        public float EvaluateBlood(float decay) => Mathf.Clamp01(bloodCurve.Evaluate(decay)) * bloodMaxBoost;
    }
}
