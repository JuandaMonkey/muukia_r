#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Sintetiza y configura todos los clips WAV (16-bit PCM mono 44.1 kHz) para MUUKIA.
    /// Todos los loops aplican crossfade de bordes para garantizar cero clicks.
    /// </summary>
    public static class AudioFactory
    {
        public const string AmbDir = "Assets/_Project/Audio/Ambience";
        public const string SfxDir = "Assets/_Project/Audio/SFX";
        public const string UiDir = "Assets/_Project/Audio/UI";
        private const int SampleRate = 44100;

        public sealed class AudioLibrary
        {
            public AudioClip RoomTone;
            public AudioClip MorningBirds;
            public AudioClip DistantTraffic;
            public AudioClip MenuWindDrone;
            public AudioClip ClockTickLoop;
            public AudioClip FridgeHumLoop;

            public AudioClip[] StepsTile;
            public AudioClip[] StepsWood;
            public AudioClip[] StepsDirt;

            public AudioClip DoorOpen;
            public AudioClip DoorClose;
            public AudioClip CabinetCreak;
            public AudioClip PickPaper;
            public AudioClip PickCloth;
            public AudioClip PickPills;
            public AudioClip PickZipper;
            public AudioClip DropWood;

            public AudioClip CamcorderPowerOn;
            public AudioClip CamcorderRecBeep;
            public AudioClip CamcorderLowBattery;
            public AudioClip NightVisionToggle;
            public AudioClip CarDoorSlam;
            public AudioClip CarEngineIdle;

            public AudioClip UiHover;
            public AudioClip UiSelect;
            public AudioClip UiBack;
            public AudioClip UiTypewriterBlip;
        }

        public static AudioLibrary BuildAllAudio(bool forceRegenerate = false)
        {
            BuildReflect.EnsureDir(AmbDir);
            BuildReflect.EnsureDir(SfxDir);
            BuildReflect.EnsureDir(UiDir);

            var lib = new AudioLibrary
            {
                RoomTone = EnsureClip(AmbDir + "/AMB_RoomTone_Interior.wav", 8.0f, true, 101, forceRegenerate, SampleRoomTone),
                MorningBirds = EnsureClip(AmbDir + "/AMB_Morning_Birds_Distant.wav", 10.0f, true, 202, forceRegenerate, SampleMorningBirds),
                DistantTraffic = EnsureClip(AmbDir + "/AMB_Distant_Traffic.wav", 10.0f, true, 303, forceRegenerate, SampleDistantTraffic),
                MenuWindDrone = EnsureClip(AmbDir + "/AMB_Menu_Wind_Drone.wav", 12.0f, true, 404, forceRegenerate, SampleMenuWind),
                ClockTickLoop = EnsureClip(AmbDir + "/AMB_Clock_Tick_Loop.wav", 2.0f, true, 505, forceRegenerate, SampleClockTick, crossfadeLoop: false),
                FridgeHumLoop = EnsureClip(AmbDir + "/AMB_Fridge_Hum_Loop.wav", 4.0f, true, 606, forceRegenerate, SampleFridgeHum, crossfadeLoop: false),

                StepsTile = new[]
                {
                    EnsureClip(SfxDir + "/SFX_Step_Tile_01.wav", 0.24f, false, 701, forceRegenerate, (t, r) => SampleStep(t, r, 165f, 0.042f, 0.25f)),
                    EnsureClip(SfxDir + "/SFX_Step_Tile_02.wav", 0.24f, false, 702, forceRegenerate, (t, r) => SampleStep(t, r, 148f, 0.046f, 0.28f))
                },
                StepsWood = new[]
                {
                    EnsureClip(SfxDir + "/SFX_Step_Wood_01.wav", 0.28f, false, 711, forceRegenerate, (t, r) => SampleStep(t, r, 112f, 0.068f, 0.35f)),
                    EnsureClip(SfxDir + "/SFX_Step_Wood_02.wav", 0.28f, false, 712, forceRegenerate, (t, r) => SampleStep(t, r, 102f, 0.072f, 0.32f))
                },
                StepsDirt = new[]
                {
                    EnsureClip(SfxDir + "/SFX_Step_Dirt_01.wav", 0.30f, false, 721, forceRegenerate, SampleDirtStep),
                    EnsureClip(SfxDir + "/SFX_Step_Dirt_02.wav", 0.30f, false, 722, forceRegenerate, SampleDirtStep)
                },

                DoorOpen = EnsureClip(SfxDir + "/SFX_Door_Open.wav", 0.72f, false, 801, forceRegenerate, SampleDoorOpen),
                DoorClose = EnsureClip(SfxDir + "/SFX_Door_Close.wav", 0.45f, false, 802, forceRegenerate, SampleDoorClose),
                CabinetCreak = EnsureClip(SfxDir + "/SFX_Cabinet_Creak.wav", 0.60f, false, 803, forceRegenerate, SampleCabinetCreak),
                PickPaper = EnsureClip(SfxDir + "/SFX_Pick_Paper.wav", 0.38f, false, 811, forceRegenerate, SamplePaperRustle),
                PickCloth = EnsureClip(SfxDir + "/SFX_Pick_Cloth.wav", 0.36f, false, 812, forceRegenerate, SampleClothRustle),
                PickPills = EnsureClip(SfxDir + "/SFX_Pick_Pills.wav", 0.65f, false, 813, forceRegenerate, SamplePillsRattle),
                PickZipper = EnsureClip(SfxDir + "/SFX_Pick_Zipper.wav", 0.42f, false, 814, forceRegenerate, SampleZipper),
                DropWood = EnsureClip(SfxDir + "/SFX_Drop_Wood.wav", 0.22f, false, 815, forceRegenerate, (t, r) => SampleStep(t, r, 128f, 0.045f, 0.20f)),

                CamcorderPowerOn = EnsureClip(SfxDir + "/SFX_Camcorder_PowerOn.wav", 0.42f, false, 821, forceRegenerate, SampleCamcorderPower),
                CamcorderRecBeep = EnsureClip(SfxDir + "/SFX_Camcorder_RecBeep.wav", 0.32f, false, 822, forceRegenerate, SampleRecBeep),
                CamcorderLowBattery = EnsureClip(SfxDir + "/SFX_Camcorder_LowBattery.wav", 0.68f, false, 823, forceRegenerate, SampleLowBatteryBeep),
                NightVisionToggle = EnsureClip(SfxDir + "/SFX_NightVision_Toggle.wav", 0.34f, false, 824, forceRegenerate, SampleNVToggle),
                CarDoorSlam = EnsureClip(SfxDir + "/SFX_Car_Door_Slam.wav", 0.55f, false, 831, forceRegenerate, SampleCarDoorSlam),
                CarEngineIdle = EnsureClip(SfxDir + "/SFX_Car_Engine_Idle.wav", 2.20f, true, 832, forceRegenerate, SampleCarEngine),

                UiHover = EnsureClip(UiDir + "/SFX_UI_Hover.wav", 0.07f, false, 901, forceRegenerate, (t, r) => SampleUiClick(t, r, 620f, 0.09f)),
                UiSelect = EnsureClip(UiDir + "/SFX_UI_Select.wav", 0.14f, false, 902, forceRegenerate, (t, r) => SampleUiClick(t, r, 940f, 0.16f)),
                UiBack = EnsureClip(UiDir + "/SFX_UI_Back.wav", 0.12f, false, 903, forceRegenerate, (t, r) => SampleUiClick(t, r, 420f, 0.14f)),
                UiTypewriterBlip = EnsureClip(UiDir + "/SFX_UI_Typewriter_Blip.wav", 0.045f, false, 904, forceRegenerate, SampleTypewriterBlip)
            };

            AssetDatabase.SaveAssets();
            return lib;
        }

        private static AudioClip EnsureClip(
            string path,
            float durationSec,
            bool isLoop,
            int seed,
            bool forceRegenerate,
            Func<float, System.Random, float> sampler,
            bool crossfadeLoop = true)
        {
            if (forceRegenerate || !File.Exists(path))
            {
                int count = Mathf.Max(256, Mathf.RoundToInt(durationSec * SampleRate));
                var rng = new System.Random(seed);
                float[] samples;

                if (isLoop && crossfadeLoop)
                {
                    int fade = Mathf.Clamp(Mathf.RoundToInt(SampleRate * 0.6f), 256, count / 3);
                    float[] raw = new float[count + fade];
                    float lowState = 0f;
                    for (int i = 0; i < raw.Length; i++)
                    {
                        float s = sampler(i / (float)SampleRate, rng);
                        lowState = Mathf.Lerp(lowState, s, 0.35f);
                        raw[i] = Mathf.Clamp(lowState, -0.95f, 0.95f);
                    }

                    samples = new float[count];
                    Array.Copy(raw, samples, count);
                    for (int i = 0; i < fade; i++)
                    {
                        float t = i / (float)fade;
                        float fadeOut = Mathf.Cos(t * Mathf.PI * 0.5f);
                        float fadeIn = Mathf.Sin(t * Mathf.PI * 0.5f);
                        samples[i] = samples[i] * fadeIn + raw[count + i] * fadeOut;
                    }
                }
                else
                {
                    samples = new float[count];
                    for (int i = 0; i < count; i++)
                    {
                        float t = i / (float)SampleRate;
                        float s = sampler(t, rng);
                        if (!isLoop)
                        {
                            float endFade = Mathf.Clamp01((durationSec - t) / 0.015f);
                            float startFade = Mathf.Clamp01(t / 0.003f);
                            s *= endFade * startFade;
                        }
                        samples[i] = Mathf.Clamp(s, -0.95f, 0.95f);
                    }
                }

                WritePcmWav(path, samples);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }

            ConfigureImporter(path, isLoop && durationSec >= 4.0f);
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }

        private static void ConfigureImporter(string path, bool streamLongLoop)
        {
            AudioImporter imp = AssetImporter.GetAtPath(path) as AudioImporter;
            if (imp == null) return;

            AudioImporterSampleSettings settings = imp.defaultSampleSettings;
            AudioClipLoadType targetLoad = streamLongLoop ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
            AudioCompressionFormat targetFormat = streamLongLoop ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.PCM;

            bool dirty = false;
            if (!imp.forceToMono) { imp.forceToMono = true; dirty = true; }
            if (settings.loadType != targetLoad) { settings.loadType = targetLoad; dirty = true; }
            if (settings.compressionFormat != targetFormat) { settings.compressionFormat = targetFormat; dirty = true; }

            if (dirty)
            {
                imp.defaultSampleSettings = settings;
                imp.SaveAndReimport();
            }
        }

        private static float SampleRoomTone(float t, System.Random rng)
        {
            float baseHum = Mathf.Sin(t * 2f * Mathf.PI * 58f) * 0.022f + Mathf.Sin(t * 2f * Mathf.PI * 116f) * 0.010f;
            float air = ((float)rng.NextDouble() * 2f - 1f) * 0.032f;
            float pulse = 0.85f + 0.15f * Mathf.Sin(t * 2f * Mathf.PI * 0.25f);
            return (baseHum + air) * pulse;
        }

        private static float SampleMorningBirds(float t, System.Random rng)
        {
            float breeze = ((float)rng.NextDouble() * 2f - 1f) * 0.024f;
            float slot = t % 2.5f;
            float chirp = 0f;
            if (slot > 0.25f && slot < 0.42f)
            {
                float lt = (slot - 0.25f) / 0.17f;
                float env = Mathf.Sin(lt * Mathf.PI);
                chirp += Mathf.Sin(t * 2f * Mathf.PI * Mathf.Lerp(2650f, 3450f, lt)) * env * 0.075f;
            }
            if (slot > 0.48f && slot < 0.62f)
            {
                float lt = (slot - 0.48f) / 0.14f;
                float env = Mathf.Sin(lt * Mathf.PI);
                chirp += Mathf.Sin(t * 2f * Mathf.PI * Mathf.Lerp(3200f, 2400f, lt)) * env * 0.065f;
            }
            float doveSlot = (t + 1.1f) % 5.0f;
            if (doveSlot < 0.45f)
            {
                float env = Mathf.Sin((doveSlot / 0.45f) * Mathf.PI);
                chirp += Mathf.Sin(t * 2f * Mathf.PI * 490f) * env * 0.045f;
            }
            return breeze + chirp;
        }

        private static float SampleDistantTraffic(float t, System.Random rng)
        {
            float rumble = Mathf.Sin(t * 2f * Mathf.PI * 42f) * 0.025f + Mathf.Sin(t * 2f * Mathf.PI * 73f) * 0.015f;
            float pass = Mathf.Sin(t * 2f * Mathf.PI * 0.2f) * 0.5f + 0.5f;
            float tires = ((float)rng.NextDouble() * 2f - 1f) * (0.02f + 0.035f * pass * pass);
            return rumble + tires;
        }

        private static float SampleMenuWind(float t, System.Random rng)
        {
            float gust = 0.55f + 0.45f * Mathf.Sin(t * 2f * Mathf.PI * 0.1667f);
            float air = ((float)rng.NextDouble() * 2f - 1f) * 0.11f * gust;
            float subDrone = Mathf.Sin(t * 2f * Mathf.PI * 44f) * 0.055f + Mathf.Sin(t * 2f * Mathf.PI * 66f) * 0.025f;
            float dissonant = Mathf.Sin(t * 2f * Mathf.PI * 98f) * 0.012f * (1f - gust * 0.4f);
            return air + subDrone + dissonant;
        }

        private static float SampleClockTick(float t, System.Random rng)
        {
            float phase = t % 1.0f;
            bool tock = t >= 1.0f;
            float freq = tock ? 1420f : 1840f;
            float env = Mathf.Exp(-phase * 105f);
            float click = ((float)rng.NextDouble() * 2f - 1f) * Mathf.Exp(-phase * 160f) * 0.32f;
            return (Mathf.Sin(phase * 2f * Mathf.PI * freq) * env * 0.42f) + click;
        }

        private static float SampleFridgeHum(float t, System.Random rng)
        {
            float h60 = Mathf.Sin(t * 2f * Mathf.PI * 60f) * 0.14f;
            float h120 = Mathf.Sin(t * 2f * Mathf.PI * 120f) * 0.08f;
            float h180 = Mathf.Sin(t * 2f * Mathf.PI * 180f) * 0.035f;
            float wobble = 0.92f + 0.08f * Mathf.Sin(t * 2f * Mathf.PI * 0.5f);
            float buzz = ((float)rng.NextDouble() * 2f - 1f) * 0.012f;
            return (h60 + h120 + h180 + buzz) * wobble;
        }

        private static float SampleStep(float t, System.Random rng, float baseFreq, float decay, float gritAmt)
        {
            float env = Mathf.Exp(-t / decay);
            float thud = Mathf.Sin(t * 2f * Mathf.PI * baseFreq * Mathf.Exp(-t * 9f)) * 0.55f;
            float grit = ((float)rng.NextDouble() * 2f - 1f) * gritAmt;
            return (thud + grit) * env;
        }

        private static float SampleDirtStep(float t, System.Random rng)
        {
            float env = Mathf.Exp(-t / 0.09f);
            float crunch = ((float)rng.NextDouble() * 2f - 1f) * (0.6f + 0.4f * Mathf.Sin(t * 155f));
            return crunch * env * 0.52f;
        }

        private static float SampleDoorOpen(float t, System.Random rng)
        {
            float latch = t < 0.09f ? Mathf.Exp(-t * 58f) * 0.42f * ((float)rng.NextDouble() * 2f - 1f) : 0f;
            float creak = t > 0.10f
                ? Mathf.Sin(t * 2f * Mathf.PI * (225f + t * 115f)) * Mathf.Sin((t - 0.1f) * 26f) * 0.10f * Mathf.Exp(-(t - 0.1f) * 2.8f)
                : 0f;
            return latch + creak;
        }

        private static float SampleDoorClose(float t, System.Random rng)
        {
            float thud = Mathf.Sin(t * 2f * Mathf.PI * 92f) * Mathf.Exp(-t * 22f) * 0.62f;
            float click = t > 0.04f ? ((float)rng.NextDouble() * 2f - 1f) * Mathf.Exp(-(t - 0.04f) * 62f) * 0.28f : 0f;
            return thud + click;
        }

        private static float SampleCabinetCreak(float t, System.Random rng)
        {
            float env = Mathf.Sin(Mathf.Clamp01(t / 0.6f) * Mathf.PI);
            float creak = Mathf.Sin(t * 2f * Mathf.PI * (310f + Mathf.Sin(t * 18f) * 35f)) * 0.12f * env;
            float knock = t < 0.06f ? Mathf.Sin(t * 2f * Mathf.PI * 140f) * Mathf.Exp(-t * 50f) * 0.35f : 0f;
            return creak + knock;
        }

        private static float SamplePaperRustle(float t, System.Random rng)
        {
            float env = Mathf.Sin(Mathf.Clamp01(t / 0.38f) * Mathf.PI);
            float crinkle = ((float)rng.NextDouble() * 2f - 1f) * (0.35f + 0.65f * Mathf.Abs(Mathf.Sin(t * 42f)));
            return crinkle * env * 0.36f;
        }

        private static float SampleClothRustle(float t, System.Random rng)
        {
            float env = Mathf.Sin(Mathf.Clamp01(t / 0.36f) * Mathf.PI);
            return ((float)rng.NextDouble() * 2f - 1f) * env * 0.28f;
        }

        private static float SamplePillsRattle(float t, System.Random rng)
        {
            float burst = Mathf.Abs(Mathf.Sin(t * 2f * Mathf.PI * 9.5f));
            float env = Mathf.Exp(-t * 4.2f) * burst;
            float rattle = Mathf.Sin(t * 2f * Mathf.PI * 2280f) * 0.22f + ((float)rng.NextDouble() * 2f - 1f) * 0.42f;
            return rattle * env * 0.48f;
        }

        private static float SampleZipper(float t, System.Random rng)
        {
            float env = Mathf.Sin(Mathf.Clamp01(t / 0.42f) * Mathf.PI);
            float teeth = Mathf.Sin(t * 2f * Mathf.PI * (420f + t * 520f)) * 0.18f;
            float scrape = ((float)rng.NextDouble() * 2f - 1f) * 0.25f;
            return (teeth + scrape) * env * 0.55f;
        }

        private static float SampleCamcorderPower(float t, System.Random rng)
        {
            float latch = ((float)rng.NextDouble() * 2f - 1f) * Mathf.Exp(-t * 72f) * 0.42f;
            float servo = Mathf.Sin(t * 2f * Mathf.PI * Mathf.Lerp(540f, 920f, Mathf.Clamp01(t * 3f))) * Mathf.Exp(-t * 9f) * 0.14f;
            return latch + servo;
        }

        private static float SampleRecBeep(float t, System.Random rng)
        {
            bool pulse1 = t >= 0.01f && t <= 0.09f;
            bool pulse2 = t >= 0.15f && t <= 0.23f;
            return (pulse1 || pulse2) ? Mathf.Sin(t * 2f * Mathf.PI * 1920f) * 0.24f : 0f;
        }

        private static float SampleLowBatteryBeep(float t, System.Random rng)
        {
            float freq = t < 0.22f ? 1480f : (t < 0.44f ? 1240f : 980f);
            float local = t % 0.22f;
            return local < 0.11f ? Mathf.Sin(t * 2f * Mathf.PI * freq) * 0.24f : 0f;
        }

        private static float SampleNVToggle(float t, System.Random rng)
        {
            float click = ((float)rng.NextDouble() * 2f - 1f) * Mathf.Exp(-t * 82f) * 0.35f;
            float whine = Mathf.Sin(t * 2f * Mathf.PI * Mathf.Lerp(1150f, 3500f, Mathf.Clamp01(t * 5f))) * Mathf.Exp(-t * 11f) * 0.20f;
            return click + whine;
        }

        private static float SampleCarDoorSlam(float t, System.Random rng)
        {
            float sub = Mathf.Sin(t * 2f * Mathf.PI * 74f) * Mathf.Exp(-t * 16f) * 0.72f;
            float steel = Mathf.Sin(t * 2f * Mathf.PI * 260f) * Mathf.Exp(-t * 28f) * 0.25f;
            float latch = t > 0.03f ? ((float)rng.NextDouble() * 2f - 1f) * Mathf.Exp(-(t - 0.03f) * 55f) * 0.30f : 0f;
            return sub + steel + latch;
        }

        private static float SampleCarEngine(float t, System.Random rng)
        {
            float crank = t < 0.55f ? Mathf.Sin(t * 2f * Mathf.PI * 14f) * 0.14f : 0f;
            float idle = Mathf.Sin(t * 2f * Mathf.PI * 36f) * 0.22f + Mathf.Sin(t * 2f * Mathf.PI * 72f) * 0.12f;
            float air = ((float)rng.NextDouble() * 2f - 1f) * 0.04f;
            return (crank + idle + air) * Mathf.Clamp01(t / 0.15f);
        }

        private static float SampleUiClick(float t, System.Random rng, float freq, float gain)
        {
            float env = Mathf.Exp(-t * 48f);
            return (Mathf.Sin(t * 2f * Mathf.PI * freq) * 0.55f + ((float)rng.NextDouble() * 2f - 1f) * 0.45f) * env * gain;
        }

        private static float SampleTypewriterBlip(float t, System.Random rng)
        {
            return ((float)rng.NextDouble() * 2f - 1f) * Mathf.Exp(-t * 130f) * 0.12f;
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
