using System;
using UnityEngine;

namespace MUUKIA
{
    [Serializable]
    public sealed class MontageAudioCueSlot
    {
        public string cueId;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 0.45f;
        public bool loop;
    }

    /// <summary>
    /// Controla música minimalista melancólica, silencios deliberados (especialmente P11)
    /// y capas ambientales por plano (sirena lejana, reloj de hospital, radio, viento, tenábaris).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MontageAudioDirector : MonoBehaviour
    {
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource ambientSource;
        [SerializeField] private AudioSource cueSource;
        [SerializeField] private float baseMusicVolume = 0.36f;
        [SerializeField] private float baseAmbientVolume = 0.24f;
        [SerializeField] private MontageAudioCueSlot[] cueSlots = Array.Empty<MontageAudioCueSlot>();

        private string lastShotId = string.Empty;
        private bool paused;

        public void Configure(AudioSource music, AudioSource ambient, AudioSource cue, MontageAudioCueSlot[] slots)
        {
            musicSource = music;
            ambientSource = ambient;
            cueSource = cue;
            cueSlots = slots ?? Array.Empty<MontageAudioCueSlot>();
        }

        public void SetPaused(bool isPaused)
        {
            if (paused == isPaused) return;
            paused = isPaused;
            ToggleSource(musicSource, isPaused);
            ToggleSource(ambientSource, isPaused);
            ToggleSource(cueSource, isPaused);
        }

        public void UpdateForShot(MontageShotData shot, float localTime, float shotDuration)
        {
            if (shot == null) return;

            if (shot.totalSilence)
            {
                FadeVolume(musicSource, 0f, 0.2f);
                FadeVolume(ambientSource, 0f, 0.2f);
                FadeVolume(cueSource, 0f, 0.2f);
                lastShotId = shot.shotId;
                return;
            }

            // Música melancólica con silencios intencionales entre beats
            bool restGap = shot.beatIndex == 2 && shot.shotId == "P4";
            float targetMusic = restGap ? baseMusicVolume * 0.25f : baseMusicVolume;
            float targetAmb = shot.shotId == "P1" ? baseAmbientVolume * Mathf.Lerp(1f, 0.25f, localTime / Mathf.Max(1f, shotDuration)) : baseAmbientVolume;

            FadeVolume(musicSource, targetMusic, 0.6f);
            FadeVolume(ambientSource, targetAmb, 0.5f);

            if (lastShotId != shot.shotId)
            {
                lastShotId = shot.shotId;
                TriggerCue(shot.audioCueId);
            }
        }

        private void TriggerCue(string cueId)
        {
            if (cueSource == null || string.IsNullOrEmpty(cueId)) return;
            for (int i = 0; i < cueSlots.Length; i++)
            {
                if (cueSlots[i] != null && cueSlots[i].cueId == cueId && cueSlots[i].clip != null)
                {
                    cueSource.Stop();
                    cueSource.clip = cueSlots[i].clip;
                    cueSource.loop = cueSlots[i].loop;
                    cueSource.volume = cueSlots[i].volume;
                    cueSource.Play();
                    return;
                }
            }
            cueSource.Stop();
        }

        private static void FadeVolume(AudioSource src, float target, float smoothSec)
        {
            if (src == null) return;
            float step = Time.deltaTime / Mathf.Max(0.05f, smoothSec);
            src.volume = Mathf.MoveTowards(src.volume, target, step);
        }

        private static void ToggleSource(AudioSource src, bool isPaused)
        {
            if (src == null) return;
            if (isPaused) src.Pause();
            else src.UnPause();
        }
    }
}
