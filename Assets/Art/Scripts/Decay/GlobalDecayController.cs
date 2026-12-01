using System;
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Controlador global del sistema de Degradación (Decay) en tiempo real.
    /// Empuja uniformes globales a DecaySurfaceCore.hlsl manteniendo compatibilidad
    /// total con SRP Batcher y GPU Resident Drawer.
    /// </summary>
    [ExecuteAlways]
    public class GlobalDecayController : MonoBehaviour
    {
        public static GlobalDecayController Instance { get; private set; }

        public const int MaxShaderZones = 8;

        // IDs cacheados de propiedades globales del shader
        private static readonly int GlobalDecayLevelId = Shader.PropertyToID("_GlobalDecayLevel");
        private static readonly int GlobalDirtBoostId = Shader.PropertyToID("_GlobalDirtBoost");
        private static readonly int GlobalWetnessBoostId = Shader.PropertyToID("_GlobalWetnessBoost");
        private static readonly int GlobalRustBoostId = Shader.PropertyToID("_GlobalRustBoost");
        private static readonly int GlobalMoldBoostId = Shader.PropertyToID("_GlobalMoldBoost");
        private static readonly int GlobalBloodBoostId = Shader.PropertyToID("_GlobalBloodBoost");
        private static readonly int GlobalDecayTintId = Shader.PropertyToID("_GlobalDecayTint");

        private static readonly int DecayZoneCountId = Shader.PropertyToID("_MUUKIA_DecayZoneCount");
        private static readonly int DecayZoneBoundsId = Shader.PropertyToID("_MUUKIA_DecayZoneBounds");
        private static readonly int DecayZoneParamsId = Shader.PropertyToID("_MUUKIA_DecayZoneParams");

        [Header("Perfil Activo")]
        [SerializeField] private DecayProfileSO activeProfile;

        [Header("Estado en Tiempo Real")]
        [Range(0f, 1f)]
        [SerializeField] private float currentDecayLevel = 0.0f;
        [Range(0f, 1f)]
        [SerializeField] private float targetDecayLevel = 0.0f;
        [Min(0.01f)]
        [SerializeField] private float overrideTransitionSpeed = 0.35f;

        [Header("Fallback sin Perfil")]
        [SerializeField] private Color fallbackSicklyTint = new Color(0.71f, 0.75f, 0.61f, 0.25f);

        public float CurrentDecayLevel => currentDecayLevel;
        public float TargetDecayLevel => targetDecayLevel;
        public DecayProfileSO ActiveProfile => activeProfile;

        public event Action<float> OnDecayChanged;

        private readonly List<DecayZone> registeredZones = new List<DecayZone>(MaxShaderZones);
        private readonly Vector4[] zoneBoundsBuffer = new Vector4[MaxShaderZones];
        private readonly Vector4[] zoneParamsBuffer = new Vector4[MaxShaderZones];

        private bool globalsDirty = true;
        private bool zonesDirty = true;
        private float lastNotifiedDecay = -1f;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this && Application.isPlaying)
            {
                Destroy(gameObject);
                return;
            }

            if (activeProfile != null && Application.isPlaying)
            {
                targetDecayLevel = activeProfile.TargetDecayLevel;
                currentDecayLevel = targetDecayLevel;
            }

            globalsDirty = true;
            zonesDirty = true;
        }

        private void OnEnable()
        {
            if (Instance == null) Instance = this;
            RefreshZoneRegistry();
            PushShaderGlobals();
            PushZonesToShader();
        }

        private void OnDisable()
        {
            ResetShaderGlobals();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                ResetShaderGlobals();
                Instance = null;
            }
        }

        public static void ResetShaderGlobals()
        {
            Shader.SetGlobalFloat(GlobalDecayLevelId, 0f);
            Shader.SetGlobalFloat(GlobalDirtBoostId, 0f);
            Shader.SetGlobalFloat(GlobalWetnessBoostId, 0f);
            Shader.SetGlobalFloat(GlobalRustBoostId, 0f);
            Shader.SetGlobalFloat(GlobalMoldBoostId, 0f);
            Shader.SetGlobalFloat(GlobalBloodBoostId, 0f);
            Shader.SetGlobalVector(GlobalDecayTintId, new Vector4(1f, 1f, 1f, 0f));
            Shader.SetGlobalFloat(DecayZoneCountId, 0f);
        }

        private void Update()
        {
            if (Application.isPlaying)
            {
                if (!Mathf.Approximately(currentDecayLevel, targetDecayLevel))
                {
                    float speed = activeProfile != null ? activeProfile.TransitionSpeed : overrideTransitionSpeed;
                    currentDecayLevel = Mathf.MoveTowards(currentDecayLevel, targetDecayLevel, speed * Time.deltaTime);
                    globalsDirty = true;
                }
            }

            if (globalsDirty)
            {
                PushShaderGlobals();
            }

            if (zonesDirty)
            {
                PushZonesToShader();
            }
        }

        public void TransitionToProfile(DecayProfileSO profile, bool immediate = false)
        {
            if (profile == null) return;

            activeProfile = profile;
            targetDecayLevel = Mathf.Clamp01(profile.TargetDecayLevel);

            if (immediate)
            {
                currentDecayLevel = targetDecayLevel;
            }

            globalsDirty = true;
            if (immediate) PushShaderGlobals();
        }

        public void SetTargetDecay(float target, bool immediate = false)
        {
            targetDecayLevel = Mathf.Clamp01(target);
            if (immediate)
            {
                currentDecayLevel = targetDecayLevel;
            }

            globalsDirty = true;
            if (immediate) PushShaderGlobals();
        }

        public void AddDecayDelta(float delta, bool immediate = false)
        {
            SetTargetDecay(targetDecayLevel + delta, immediate);
        }

        public void RegisterZone(DecayZone zone)
        {
            if (zone != null && !registeredZones.Contains(zone))
            {
                registeredZones.Add(zone);
                zonesDirty = true;
            }
        }

        public void UnregisterZone(DecayZone zone)
        {
            if (zone != null && registeredZones.Remove(zone))
            {
                zonesDirty = true;
            }
        }

        public DecayZone FindZone(string zoneId)
        {
            if (string.IsNullOrEmpty(zoneId)) return null;
            for (int i = 0; i < registeredZones.Count; i++)
            {
                if (registeredZones[i] != null && registeredZones[i].ZoneId == zoneId)
                {
                    return registeredZones[i];
                }
            }
            return null;
        }

        public void MarkZonesDirty()
        {
            zonesDirty = true;
        }

        private void RefreshZoneRegistry()
        {
            DecayZone[] found = FindObjectsByType<DecayZone>();
            for (int i = 0; i < found.Length; i++)
            {
                if (found[i] != null && found[i].isActiveAndEnabled && !registeredZones.Contains(found[i]))
                {
                    registeredZones.Add(found[i]);
                }
            }
            zonesDirty = true;
        }

        private void PushShaderGlobals()
        {
            globalsDirty = false;
            float d = Mathf.Clamp01(currentDecayLevel);

            float dirtBoost = activeProfile != null ? activeProfile.EvaluateDirt(d) : d * 0.70f;
            float wetBoost = activeProfile != null ? activeProfile.EvaluateWetness(d) : d * 0.55f;
            float rustBoost = activeProfile != null ? activeProfile.EvaluateRust(d) : d * 0.60f;
            float moldBoost = activeProfile != null ? activeProfile.EvaluateMold(d) : d * 0.75f;
            float bloodBoost = activeProfile != null ? activeProfile.EvaluateBlood(d) : Mathf.Max(0f, d - 0.55f) * 0.8f;

            Color tint = activeProfile != null
                ? new Color(activeProfile.SicklyTintColor.r, activeProfile.SicklyTintColor.g, activeProfile.SicklyTintColor.b, activeProfile.SicklyTintStrength)
                : fallbackSicklyTint;

            Shader.SetGlobalFloat(GlobalDecayLevelId, d);
            Shader.SetGlobalFloat(GlobalDirtBoostId, dirtBoost);
            Shader.SetGlobalFloat(GlobalWetnessBoostId, wetBoost);
            Shader.SetGlobalFloat(GlobalRustBoostId, rustBoost);
            Shader.SetGlobalFloat(GlobalMoldBoostId, moldBoost);
            Shader.SetGlobalFloat(GlobalBloodBoostId, bloodBoost);
            Shader.SetGlobalVector(GlobalDecayTintId, tint);

            if (Mathf.Abs(d - lastNotifiedDecay) >= 0.001f)
            {
                lastNotifiedDecay = d;
                OnDecayChanged?.Invoke(d);
            }
        }

        private void PushZonesToShader()
        {
            zonesDirty = false;

            int activeCount = 0;
            for (int i = 0; i < registeredZones.Count && activeCount < MaxShaderZones; i++)
            {
                DecayZone z = registeredZones[i];
                if (z == null || !z.isActiveAndEnabled) continue;

                Vector3 pos = z.transform.position;
                zoneBoundsBuffer[activeCount] = new Vector4(pos.x, pos.y, pos.z, z.Radius);
                zoneParamsBuffer[activeCount] = new Vector4(z.TargetDecay, z.BlendWeight, z.ExtraWetness, z.ExtraMold);
                activeCount++;
            }

            Shader.SetGlobalFloat(DecayZoneCountId, activeCount);
            Shader.SetGlobalVectorArray(DecayZoneBoundsId, zoneBoundsBuffer);
            Shader.SetGlobalVectorArray(DecayZoneParamsId, zoneParamsBuffer);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!Application.isPlaying)
            {
                targetDecayLevel = currentDecayLevel;
            }
            globalsDirty = true;
            zonesDirty = true;
        }
#endif
    }
}
