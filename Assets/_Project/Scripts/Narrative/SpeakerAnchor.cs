using System;
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Identifica el punto focal (cabeza/torso) de un personaje hablante para SpeakerFocusController.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SpeakerAnchor : MonoBehaviour
    {
        private static readonly List<SpeakerAnchor> RegisteredAnchors = new List<SpeakerAnchor>();

        [SerializeField] private string speakerKey = string.Empty;
        [SerializeField] private string fallbackSpeakerName = string.Empty;
        [SerializeField] private Transform focusPoint;

        public string SpeakerKey => speakerKey;
        public string FallbackSpeakerName => fallbackSpeakerName;
        public Transform FocusPoint => focusPoint != null ? focusPoint : transform;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            RegisteredAnchors.Clear();
        }

        public void Configure(string key, string fallbackName, Transform target)
        {
            speakerKey = key ?? string.Empty;
            fallbackSpeakerName = fallbackName ?? string.Empty;
            focusPoint = target;
        }

        private void OnEnable()
        {
            if (!RegisteredAnchors.Contains(this)) RegisteredAnchors.Add(this);
        }

        private void OnDisable()
        {
            RegisteredAnchors.Remove(this);
        }

        public static SpeakerAnchor FindBestMatch(string key, string displayName, Vector3 listenerPos)
        {
            SpeakerAnchor best = null;
            float bestDistSq = float.MaxValue;

            for (int i = 0; i < RegisteredAnchors.Count; i++)
            {
                SpeakerAnchor a = RegisteredAnchors[i];
                if (a == null || !a.gameObject.activeInHierarchy) continue;

                bool keyMatch = !string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(a.speakerKey)
                             && string.Equals(a.speakerKey, key, StringComparison.OrdinalIgnoreCase);
                bool nameMatch = !string.IsNullOrEmpty(displayName) && !string.IsNullOrEmpty(a.fallbackSpeakerName)
                              && displayName.IndexOf(a.fallbackSpeakerName, StringComparison.OrdinalIgnoreCase) >= 0;

                if (!keyMatch && !nameMatch) continue;

                float d2 = (a.FocusPoint.position - listenerPos).sqrMagnitude;
                if (d2 < bestDistSq)
                {
                    bestDistSq = d2;
                    best = a;
                }
            }
            return best;
        }
    }
}
