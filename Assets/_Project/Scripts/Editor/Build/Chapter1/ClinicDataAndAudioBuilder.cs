#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Genera los clips de audio WAV dedicados de CH01_02_Clinic dentro de
    /// Assets/_Project/Scenes/Chapter1/CH01_02_Clinic/Audio/ y enlaza el buzzer en SO_PhoneMsg_Ramirez.
    /// </summary>
    public static class ClinicDataAndAudioBuilder
    {
        public const string SceneRoot = "Assets/_Project/Scenes/Chapter1/CH01_02_Clinic";
        public const string AudioDir = SceneRoot + "/Audio";
        public const string DataDir = SceneRoot + "/Data";
        public const string TimelineDir = SceneRoot + "/Timelines";
        private const int SampleRate = 44100;

        public sealed class ClinicAudioBundle
        {
            public AudioClip MorningAmbience;
            public AudioClip DistantTrafficWind;
            public AudioClip GlassDoorOpen;
            public AudioClip GlassDoorClose;
            public AudioClip PhoneBuzzCloth;
            public AudioClip KeyTurn;
            public AudioClip EngineCrank;
            public AudioClip EngineIdle;
            public AudioClip StepAsphalt;
            public AudioClip StepConcrete;
            public AudioClip StepGravel;
            public AudioClip PostMessagePad;
        }

        public static ClinicAudioBundle BuildAllAudio(bool forceRegenerate = false)
        {
            BuildReflect.EnsureDir(AudioDir);
            BuildReflect.EnsureDir(DataDir);
            BuildReflect.EnsureDir(TimelineDir);

            var bundle = new ClinicAudioBundle
            {
                MorningAmbience = EnsureClip(AudioDir + "/AMB_Clinic_MorningPad.wav", 10.0f, true, 901, forceRegenerate, SampleMorningClinicAmbience),
                DistantTrafficWind = EnsureClip(AudioDir + "/AMB_Clinic_WindTraffic.wav", 10.0f, true, 902, forceRegenerate, SampleWindTraffic),
                GlassDoorOpen = EnsureClip(AudioDir + "/SFX_Clinic_GlassDoorOpen.wav", 0.55f, false, 903, forceRegenerate, (t, r) => SampleGlassDoor(t, r, true)),
                GlassDoorClose = EnsureClip(AudioDir + "/SFX_Clinic_GlassDoorClose.wav", 0.45f, false, 904, forceRegenerate, (t, r) => SampleGlassDoor(t, r, false)),
                PhoneBuzzCloth = EnsureClip(AudioDir + "/SFX_Clinic_PhoneBuzzCloth.wav", 0.72f, false, 905, forceRegenerate, SamplePhoneBuzzCloth),
                KeyTurn = EnsureClip(AudioDir + "/SFX_Clinic_KeyTurn.wav", 0.32f, false, 906, forceRegenerate, SampleKeyTurn),
                EngineCrank = EnsureClip(AudioDir + "/SFX_Clinic_EngineCrank.wav", 0.85f, false, 907, forceRegenerate, SampleEngineCrank),
                EngineIdle = EnsureClip(AudioDir + "/AMB_Clinic_EngineIdle.wav", 4.0f, true, 908, forceRegenerate, SampleEngineIdle),
                StepAsphalt = EnsureClip(AudioDir + "/SFX_Clinic_StepAsphalt.wav", 0.22f, false, 909, forceRegenerate, (t, r) => SampleSurfaceStep(t, r, 150f, 0.045f, 0.24f)),
                StepConcrete = EnsureClip(AudioDir + "/SFX_Clinic_StepConcrete.wav", 0.22f, false, 910, forceRegenerate, (t, r) => SampleSurfaceStep(t, r, 195f, 0.036f, 0.20f)),
                StepGravel = EnsureClip(AudioDir + "/SFX_Clinic_StepGravel.wav", 0.26f, false, 911, forceRegenerate, SampleGravelStep),
                PostMessagePad = EnsureClip(AudioDir + "/MUS_Clinic_PostMsgPad.wav", 12.0f, true, 912, forceRegenerate, SamplePostMsgPad)
            };

            var ramirezMsg = AssetDatabase.LoadAssetAtPath<PhoneMessageSO>(DataDir + "/SO_PhoneMsg_Ramirez.asset");
            if (ramirezMsg != null)
            {
                BuildReflect.SetObj(ramirezMsg, "vibrateClip", bundle.PhoneBuzzCloth);
                EditorUtility.SetDirty(ramirezMsg);
            }

            AssetDatabase.SaveAssets();
            return bundle;
        }

        private static AudioClip EnsureClip(
            string path, float durationSec, bool loop, int seed, bool force,
            Func<float, System.Random, float> sampler)
        {
            if (force || !File.Exists(path))
            {
                int count = Mathf.Max(256, Mathf.RoundToInt(durationSec * SampleRate));
                var samples = new float[count];
                var rng = new System.Random(seed);
                for (int i = 0; i < count; i++)
                {
                    float t = i / (float)SampleRate;
                    samples[i] = Mathf.Clamp(sampler(t, rng), -0.98f, 0.98f);
                }

                if (loop)
                {
                    int fade = Mathf.Min(count / 8, SampleRate / 3);
                    for (int i = 0; i < fade; i++)
                    {
                        float w = i / (float)fade;
                        int tail = count - fade + i;
                        samples[tail] = samples[tail] * (1f - w) + samples[i] * w;
                    }
                }
                WritePcmWav(path, samples);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip != null) clip.name = Path.GetFileNameWithoutExtension(path);
            return clip;
        }

        private static float SampleMorningClinicAmbience(float t, System.Random rng)
        {
            float air = ((float)rng.NextDouble() * 2f - 1f) * 0.035f;
            float cicadaEnv = 0.5f + 0.5f * Mathf.Sin(t * 2f * Mathf.PI * 0.35f);
            float cicada = Mathf.Sin(t * 2f * Mathf.PI * 4450f) * 0.012f * cicadaEnv;
            float birdMod = Mathf.Exp(-Mathf.Pow((t % 3.1f) - 0.55f, 2f) * 48f);
            float bird = Mathf.Sin(t * 2f * Mathf.PI * (2450f + Mathf.Sin(t * 22f) * 320f)) * 0.045f * birdMod;
            return air + cicada + bird;
        }

        private static float SampleWindTraffic(float t, System.Random rng)
        {
            float n = ((float)rng.NextDouble() * 2f - 1f) * 0.055f;
            float rumble = Mathf.Sin(t * 2f * Mathf.PI * 48f) * 0.045f + Mathf.Sin(t * 2f * Mathf.PI * 76f) * 0.025f;
            float swell = 0.65f + 0.35f * Mathf.Sin(t * 2f * Mathf.PI * 0.12f);
            return (n + rumble) * swell;
        }

        private static float SampleGlassDoor(float t, System.Random rng, bool open)
        {
            float clickPos = open ? 0.04f : 0.30f;
            float click = Mathf.Exp(-Mathf.Abs(t - clickPos) * 90f) * (((float)rng.NextDouble() * 2f - 1f) * 0.25f + Mathf.Sin(t * 2f * Mathf.PI * 620f) * 0.20f);
            float glassPing = Mathf.Exp(-Mathf.Abs(t - clickPos) * 28f) * Mathf.Sin(t * 2f * Mathf.PI * 1380f) * 0.09f;
            float seal = Mathf.Exp(-t * 8f) * ((float)rng.NextDouble() * 2f - 1f) * 0.04f;
            return click + glassPing + seal;
        }

        private static float SamplePhoneBuzzCloth(float t, System.Random rng)
        {
            bool pulseA = t < 0.24f;
            bool pulseB = t >= 0.36f && t < 0.62f;
            float active = (pulseA || pulseB) ? 1f : 0f;
            float buzz = Mathf.Sin(t * 2f * Mathf.PI * 172f) * 0.22f + Mathf.Sin(t * 2f * Mathf.PI * 344f) * 0.11f;
            float cloth = ((float)rng.NextDouble() * 2f - 1f) * 0.06f;
            return (buzz + cloth) * active;
        }

        private static float SampleKeyTurn(float t, System.Random rng)
        {
            float tumbler = Mathf.Exp(-t * 75f) * (((float)rng.NextDouble() * 2f - 1f) * 0.32f + Mathf.Sin(t * 2f * Mathf.PI * 1650f) * 0.24f);
            float latch = t > 0.12f ? Mathf.Exp(-(t - 0.12f) * 65f) * Mathf.Sin(t * 2f * Mathf.PI * 980f) * 0.18f : 0f;
            return tumbler + latch;
        }

        private static float SampleEngineCrank(float t, System.Random rng)
        {
            float pulse = Mathf.Max(0f, Mathf.Sin(t * 2f * Mathf.PI * 11f));
            float starter = t < 0.55f ? pulse * (Mathf.Sin(t * 2f * Mathf.PI * 124f) * 0.18f + ((float)rng.NextDouble() * 2f - 1f) * 0.08f) : 0f;
            float catchGrowl = t >= 0.38f ? (Mathf.Sin(t * 2f * Mathf.PI * 52f) * 0.28f + Mathf.Sin(t * 2f * Mathf.PI * 104f) * 0.14f) * Mathf.Clamp01((t - 0.38f) / 0.22f) : 0f;
            return starter + catchGrowl;
        }

        private static float SampleEngineIdle(float t, System.Random rng)
        {
            float baseTone = Mathf.Sin(t * 2f * Mathf.PI * 34f) * 0.22f + Mathf.Sin(t * 2f * Mathf.PI * 68f) * 0.12f + Mathf.Sin(t * 2f * Mathf.PI * 102f) * 0.05f;
            float air = ((float)rng.NextDouble() * 2f - 1f) * 0.025f;
            return baseTone + air;
        }

        private static float SampleSurfaceStep(float t, System.Random rng, float thumpHz, float decayRate, float gain)
        {
            float thump = Mathf.Sin(t * 2f * Mathf.PI * thumpHz) * Mathf.Exp(-t / decayRate) * gain;
            float grit = ((float)rng.NextDouble() * 2f - 1f) * Mathf.Exp(-t / (decayRate * 0.7f)) * (gain * 0.55f);
            return thump + grit;
        }

        private static float SampleGravelStep(float t, System.Random rng)
        {
            float burst = Mathf.Exp(-t * 24f) + 0.5f * Mathf.Exp(-Mathf.Abs(t - 0.09f) * 32f);
            float crunch = ((float)rng.NextDouble() * 2f - 1f) * 0.26f;
            float low = Mathf.Sin(t * 2f * Mathf.PI * 115f) * Mathf.Exp(-t * 36f) * 0.18f;
            return crunch * burst + low;
        }

        private static float SamplePostMsgPad(float t, System.Random _)
        {
            float s1 = Mathf.Sin(t * 2f * Mathf.PI * 110f) * 0.045f;
            float s2 = Mathf.Sin(t * 2f * Mathf.PI * 164.81f) * 0.032f;
            float slow = 0.6f + 0.4f * Mathf.Sin(t * 2f * Mathf.PI * 0.083f);
            return (s1 + s2) * slow;
        }

        private static void WritePcmWav(string path, float[] samples)
        {
            using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
            using var bw = new BinaryWriter(fs);
            int byteLength = samples.Length * 2;
            bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            bw.Write(36 + byteLength);
            bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
            bw.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
            bw.Write(16);
            bw.Write((short)1);
            bw.Write((short)1);
            bw.Write(SampleRate);
            bw.Write(SampleRate * 2);
            bw.Write((short)2);
            bw.Write((short)16);
            bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            bw.Write(byteLength);
            for (int i = 0; i < samples.Length; i++)
                bw.Write((short)Mathf.RoundToInt(Mathf.Clamp(samples[i], -1f, 1f) * 32767f));
        }
    }
}
#endif
