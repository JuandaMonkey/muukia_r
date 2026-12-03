#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Sintetiza y registra clips WAV placeholder (16-bit PCM mono 44.1 kHz) para el Prólogo:
    /// motor de autobús, viento de carretera, risas infantiles, choque, arrastre, espejo y tenábaris.
    /// </summary>
    public static class PrologueAudioFactory
    {
        public const string Dir = "Assets/_Project/Audio/Prologue";
        private const int SampleRate = 44100;

        public sealed class PrologueAudioLibrary
        {
            public AudioClip BusEngineLoop;
            public AudioClip HighwayWindLoop;
            public AudioClip KidsChatterLoop;
            public AudioClip TenabarisLoop;
            public AudioClip BusCrash;
            public AudioClip LuggageSlide;
            public AudioClip MirrorPick;
            public AudioClip TypewriterBlip;
        }

        public static PrologueAudioLibrary BuildAll()
        {
            BuildReflect.EnsureDir(Dir);
            AudioClip blip = AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFactory.UiDir + "/SFX_UI_Typewriter_Blip.wav");

            var lib = new PrologueAudioLibrary
            {
                BusEngineLoop = EnsureClip(Dir + "/AMB_PR_BusEngine.wav", 3.0f, true, 1101, SampleBusEngine),
                HighwayWindLoop = EnsureClip(Dir + "/AMB_PR_HighwayWind.wav", 4.0f, true, 1102, SampleHighwayWind),
                KidsChatterLoop = EnsureClip(Dir + "/AMB_PR_KidsChatter.wav", 4.0f, true, 1103, SampleKidsChatter),
                TenabarisLoop = EnsureClip(Dir + "/AMB_PR_Tenabaris_Loop.wav", 2.0f, true, 1104, SampleTenabaris),
                BusCrash = EnsureClip(Dir + "/SFX_PR_BusCrash.wav", 1.8f, false, 1201, SampleBusCrash),
                LuggageSlide = EnsureClip(Dir + "/SFX_PR_LuggageSlide.wav", 0.75f, false, 1202, SampleLuggageSlide),
                MirrorPick = EnsureClip(Dir + "/SFX_PR_MirrorPick.wav", 0.35f, false, 1203, SampleMirrorPick),
                TypewriterBlip = blip
            };

            AssetDatabase.SaveAssets();
            return lib;
        }

        private static AudioClip EnsureClip(string assetPath, float durationSec, bool isLoop, int seed, Func<float, System.Random, float> sampler)
        {
            if (!File.Exists(assetPath))
            {
                int count = Mathf.Max(512, Mathf.RoundToInt(durationSec * SampleRate));
                var rng = new System.Random(seed);
                float[] samples = new float[count];
                for (int i = 0; i < count; i++)
                {
                    samples[i] = Mathf.Clamp(sampler(i / (float)SampleRate, rng), -0.95f, 0.95f);
                }

                if (isLoop)
                {
                    int fade = Mathf.Clamp(Mathf.RoundToInt(SampleRate * 0.25f), 128, count / 4);
                    for (int i = 0; i < fade; i++)
                    {
                        float t = i / (float)fade;
                        samples[i] *= t;
                        samples[count - 1 - i] *= t;
                    }
                }

                WritePcmWav(assetPath, samples);
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            }

            return AssetDatabase.LoadAssetAtPath<AudioClip>(assetPath);
        }

        private static float SampleBusEngine(float t, System.Random rng)
        {
            float baseTone = Mathf.Sin(t * 2f * Mathf.PI * 46f) * 0.28f + Mathf.Sin(t * 2f * Mathf.PI * 92f) * 0.14f;
            float rumble = ((float)rng.NextDouble() * 2f - 1f) * 0.08f;
            return baseTone + rumble;
        }

        private static float SampleHighwayWind(float t, System.Random rng)
        {
            float mod = 0.65f + 0.35f * Mathf.Sin(t * 2f * Mathf.PI * 0.35f);
            return ((float)rng.NextDouble() * 2f - 1f) * 0.18f * mod;
        }

        private static float SampleKidsChatter(float t, System.Random rng)
        {
            float burst = Mathf.Max(0f, Mathf.Sin(t * 2f * Mathf.PI * 1.4f)) * 0.12f;
            float tone = Mathf.Sin(t * 2f * Mathf.PI * (340f + 90f * Mathf.Sin(t * 7f))) * burst;
            return tone * 0.55f;
        }

        private static float SampleTenabaris(float t, System.Random rng)
        {
            // Ritmo de pasos de danzante Yaqui (~2.2 pulsos/s con chasquido seco de capullo/semilla)
            float cycle = (t * 2.2f) % 1.0f;
            float env = cycle < 0.22f ? Mathf.Exp(-cycle * 24f) : 0f;
            float dryRattle = ((float)rng.NextDouble() * 2f - 1f) * env * 0.55f;
            float seedHigh = Mathf.Sin(t * 2f * Mathf.PI * 3800f) * env * 0.16f;
            return dryRattle + seedHigh;
        }

        private static float SampleBusCrash(float t, System.Random rng)
        {
            float thud = Mathf.Sin(t * 2f * Mathf.PI * 55f * Mathf.Exp(-t * 2.5f)) * Mathf.Exp(-t * 3.8f) * 0.80f;
            float shatter = t > 0.06f ? ((float)rng.NextDouble() * 2f - 1f) * Mathf.Exp(-(t - 0.06f) * 4.5f) * 0.55f : 0f;
            return thud + shatter;
        }

        private static float SampleLuggageSlide(float t, System.Random rng)
        {
            float env = Mathf.Sin(Mathf.Clamp01(t / 0.75f) * Mathf.PI);
            return ((float)rng.NextDouble() * 2f - 1f) * env * 0.35f;
        }

        private static float SampleMirrorPick(float t, System.Random rng)
        {
            float chime = Mathf.Sin(t * 2f * Mathf.PI * 1320f) * Mathf.Exp(-t * 18f) * 0.28f;
            float cloth = ((float)rng.NextDouble() * 2f - 1f) * Mathf.Exp(-t * 22f) * 0.22f;
            return chime + cloth;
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
            {
                bw.Write((short)Mathf.RoundToInt(Mathf.Clamp(samples[i], -1f, 1f) * 32767f));
            }
        }
    }
}
#endif