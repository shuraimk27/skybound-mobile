using UnityEngine;

namespace Skybound
{
    public enum Sfx
    {
        Jump,
        Coin,
        Hurt,
        Checkpoint,
        Win,
        Land,
        Alert,
        EnemyDefeat,
        Click,
        Death
    }

    /// <summary>
    /// All audio is synthesised at 22 kHz mono when the game starts: no .wav files,
    /// no imported music, nothing licensed. The loop and the effects share one
    /// master volume pair, so "turn the music down" is one slider.
    /// </summary>
    public sealed class AudioManager : MonoBehaviour
    {
        const int SampleRate = 22050;

        public float MusicVolume = 0.45f;
        public float SfxVolume = 0.85f;

        AudioSource musicSource;
        AudioSource sfxSource;
        AudioClip[] clips;
        bool muted;

        void Awake()
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.volume = MusicVolume;
            musicSource.spatialBlend = 0f;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;

            int count = System.Enum.GetValues(typeof(Sfx)).Length;
            clips = new AudioClip[count];
            clips[(int)Sfx.Jump] = BuildJump();
            clips[(int)Sfx.Coin] = BuildCoin();
            clips[(int)Sfx.Hurt] = BuildHurt();
            clips[(int)Sfx.Checkpoint] = BuildCheckpoint();
            clips[(int)Sfx.Win] = BuildWin();
            clips[(int)Sfx.Land] = BuildLand();
            clips[(int)Sfx.Alert] = BuildAlert();
            clips[(int)Sfx.EnemyDefeat] = BuildEnemyDefeat();
            clips[(int)Sfx.Click] = BuildClick();
            clips[(int)Sfx.Death] = BuildDeath();

            musicSource.clip = BuildMusic();
        }

        public void PlayMusic()
        {
            if (!muted && !musicSource.isPlaying) musicSource.Play();
        }

        public void Play(Sfx id, float volume)
        {
            if (muted) return;
            AudioClip clip = clips[(int)id];
            if (clip != null) sfxSource.PlayOneShot(clip, Mathf.Clamp01(SfxVolume * volume));
        }

        public void Play(Sfx id)
        {
            Play(id, 1f);
        }

        public void SetMusicVolume(float value)
        {
            MusicVolume = Mathf.Clamp01(value);
            musicSource.volume = MusicVolume;
        }

        public void SetSfxVolume(float value)
        {
            SfxVolume = Mathf.Clamp01(value);
        }

        public void SetMuted(bool value)
        {
            muted = value;
            if (muted) musicSource.Pause();
            else musicSource.UnPause();
        }

        // ------------------------------------------------------------------
        // Synthesis
        // ------------------------------------------------------------------

        static AudioClip Make(string name, float[] data)
        {
            AudioClip clip = AudioClip.Create(name, data.Length, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static float[] Buffer(float seconds)
        {
            return new float[Mathf.Max(1, Mathf.RoundToInt(seconds * SampleRate))];
        }

        static void AddTone(float[] data, float start, float duration, float frequency, float amplitude, int wave)
        {
            int first = Mathf.RoundToInt(start * SampleRate);
            int length = Mathf.RoundToInt(duration * SampleRate);
            for (int i = 0; i < length; i++)
            {
                int index = first + i;
                if (index < 0 || index >= data.Length) continue;

                float t = (float)i / SampleRate;
                float phase = t * frequency;
                float value;
                if (wave == 0) value = Mathf.Sin(phase * Mathf.PI * 2f);
                else if (wave == 1) value = Mathf.Sign(Mathf.Sin(phase * Mathf.PI * 2f));
                else value = 2f * Mathf.Abs(2f * (phase - Mathf.Floor(phase + 0.5f))) - 1f;

                float envelope = Mathf.Min(1f, t * 90f) * Mathf.Pow(1f - (float)i / length, 1.6f);
                data[index] += value * amplitude * envelope;
            }
        }

        static void AddSweep(float[] data, float start, float duration, float from, float to, float amplitude, int wave)
        {
            int first = Mathf.RoundToInt(start * SampleRate);
            int length = Mathf.RoundToInt(duration * SampleRate);
            float phase = 0f;
            for (int i = 0; i < length; i++)
            {
                int index = first + i;
                if (index < 0 || index >= data.Length) continue;

                float t = (float)i / length;
                float frequency = Mathf.Lerp(from, to, t);
                phase += frequency / SampleRate;

                float value;
                if (wave == 0) value = Mathf.Sin(phase * Mathf.PI * 2f);
                else if (wave == 1) value = Mathf.Sign(Mathf.Sin(phase * Mathf.PI * 2f));
                else value = 2f * Mathf.Abs(2f * (phase - Mathf.Floor(phase + 0.5f))) - 1f;

                float envelope = Mathf.Min(1f, t * 60f) * Mathf.Pow(1f - t, 1.8f);
                data[index] += value * amplitude * envelope;
            }
        }

        static void AddNoise(float[] data, float start, float duration, float amplitude, float decay)
        {
            int first = Mathf.RoundToInt(start * SampleRate);
            int length = Mathf.RoundToInt(duration * SampleRate);
            float last = 0f;
            System.Random random = new System.Random(first);
            for (int i = 0; i < length; i++)
            {
                int index = first + i;
                if (index < 0 || index >= data.Length) continue;
                float white = (float)(random.NextDouble() * 2.0 - 1.0);
                last = Mathf.Lerp(last, white, 0.35f);
                float t = (float)i / length;
                data[index] += last * amplitude * Mathf.Pow(1f - t, decay);
            }
        }

        static AudioClip Finish(string name, float[] data, float gain)
        {
            float peak = 0.0001f;
            for (int i = 0; i < data.Length; i++) peak = Mathf.Max(peak, Mathf.Abs(data[i]));
            float scale = gain / peak;
            for (int i = 0; i < data.Length; i++) data[i] *= scale;
            return Make(name, data);
        }

        static AudioClip BuildJump()
        {
            float[] data = Buffer(0.16f);
            AddSweep(data, 0f, 0.16f, 340f, 760f, 0.5f, 2);
            return Finish("sfx_jump", data, 0.8f);
        }

        static AudioClip BuildCoin()
        {
            float[] data = Buffer(0.18f);
            AddTone(data, 0f, 0.07f, 988f, 0.4f, 1);
            AddTone(data, 0.06f, 0.12f, 1319f, 0.4f, 1);
            return Finish("sfx_coin", data, 0.75f);
        }

        static AudioClip BuildHurt()
        {
            float[] data = Buffer(0.3f);
            AddSweep(data, 0f, 0.28f, 460f, 110f, 0.5f, 1);
            AddNoise(data, 0f, 0.16f, 0.35f, 2f);
            return Finish("sfx_hurt", data, 0.85f);
        }

        static AudioClip BuildCheckpoint()
        {
            float[] data = Buffer(0.5f);
            AddTone(data, 0f, 0.4f, 523.25f, 0.28f, 2);
            AddTone(data, 0.04f, 0.4f, 659.25f, 0.24f, 2);
            AddTone(data, 0.08f, 0.4f, 783.99f, 0.2f, 2);
            return Finish("sfx_checkpoint", data, 0.7f);
        }

        static AudioClip BuildWin()
        {
            float[] data = Buffer(1f);
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f };
            for (int i = 0; i < notes.Length; i++)
            {
                AddTone(data, i * 0.12f, 0.35f, notes[i], 0.3f, 1);
                AddTone(data, i * 0.12f, 0.35f, notes[i] * 0.5f, 0.16f, 2);
            }
            AddTone(data, 0.5f, 0.45f, 1046.5f, 0.25f, 2);
            return Finish("sfx_win", data, 0.8f);
        }

        static AudioClip BuildLand()
        {
            float[] data = Buffer(0.1f);
            AddNoise(data, 0f, 0.08f, 0.5f, 3f);
            AddTone(data, 0f, 0.06f, 120f, 0.3f, 0);
            return Finish("sfx_land", data, 0.5f);
        }

        static AudioClip BuildAlert()
        {
            float[] data = Buffer(0.2f);
            AddTone(data, 0f, 0.06f, 1180f, 0.35f, 1);
            AddTone(data, 0.08f, 0.08f, 1480f, 0.3f, 1);
            return Finish("sfx_alert", data, 0.5f);
        }

        static AudioClip BuildEnemyDefeat()
        {
            float[] data = Buffer(0.24f);
            AddNoise(data, 0f, 0.12f, 0.4f, 2.5f);
            AddSweep(data, 0.02f, 0.2f, 620f, 160f, 0.35f, 1);
            return Finish("sfx_enemy", data, 0.65f);
        }

        static AudioClip BuildClick()
        {
            float[] data = Buffer(0.06f);
            AddTone(data, 0f, 0.05f, 900f, 0.3f, 1);
            return Finish("sfx_click", data, 0.4f);
        }

        static AudioClip BuildDeath()
        {
            float[] data = Buffer(0.75f);
            AddSweep(data, 0f, 0.6f, 700f, 70f, 0.4f, 1);
            AddNoise(data, 0f, 0.3f, 0.3f, 1.6f);
            return Finish("sfx_death", data, 0.85f);
        }

        /// <summary>
        /// The music loop: four bars in A minor at 112 BPM, a square bass, a triangle
        /// arpeggio and a noise hat. Eight and a half seconds, seamless.
        /// </summary>
        static AudioClip BuildMusic()
        {
            const float bpm = 112f;
            int beats = 16;
            float beat = 60f / bpm;
            float[] data = Buffer(beat * beats);

            float[] roots = { 110f, 87.31f, 130.81f, 98f };
            float[][] chords =
            {
                new[] { 220f, 261.63f, 329.63f },
                new[] { 174.61f, 220f, 261.63f },
                new[] { 261.63f, 329.63f, 392f },
                new[] { 196f, 246.94f, 293.66f }
            };

            for (int bar = 0; bar < 4; bar++)
            {
                for (int beatInBar = 0; beatInBar < 4; beatInBar++)
                {
                    float start = (bar * 4 + beatInBar) * beat;

                    AddTone(data, start, beat * 0.85f, roots[bar], 0.16f, 1);
                    if (beatInBar % 2 == 1)
                        AddTone(data, start, beat * 0.4f, roots[bar] * 2f, 0.08f, 1);

                    for (int step = 0; step < 2; step++)
                    {
                        float note = chords[bar][(beatInBar * 2 + step) % 3];
                        AddTone(data, start + step * beat * 0.5f, beat * 0.42f, note * 2f, 0.055f, 2);
                    }

                    AddNoise(data, start + beat * 0.5f, 0.035f, 0.12f, 3f);
                    AddNoise(data, start, 0.025f, 0.06f, 3f);
                }
            }

            // Fade the first and last 12 ms so the loop point is inaudible.
            int fade = Mathf.RoundToInt(0.012f * SampleRate);
            for (int i = 0; i < fade; i++)
            {
                float t = (float)i / fade;
                data[i] *= t;
                data[data.Length - 1 - i] *= t;
            }

            return Finish("music_skybound", data, 0.55f);
        }
    }
}
