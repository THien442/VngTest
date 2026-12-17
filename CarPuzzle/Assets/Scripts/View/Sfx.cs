using UnityEngine;

namespace CarMatch.View
{
    public static class Sfx
    {
        private static AudioSource source;
        private static AudioClip buzz, pop;

        public static void Buzz() => Play(buzz != null ? buzz : buzz = Tone("Buzz", 140f, 0.14f, true));

        public static void Pop() => Play(pop != null ? pop : pop = Tone("Pop", 880f, 0.12f, false));

        private static void Play(AudioClip clip)
        {
            if (source == null)
            {
                var go = new GameObject("Sfx");
                Object.DontDestroyOnLoad(go);
                source = go.AddComponent<AudioSource>();
                source.playOnAwake = false;
            }
            source.PlayOneShot(clip, 0.5f);
        }

        private static AudioClip Tone(string name, float frequency, float seconds, bool square)
        {
            const int rate = 22050;
            int n = Mathf.CeilToInt(rate * seconds);
            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / rate;
                float wave = Mathf.Sin(2f * Mathf.PI * frequency * (square ? 1f : 1f + t * 4f) * t);
                if (square) wave = Mathf.Sign(wave) * 0.6f;
                data[i] = wave * (1f - (float)i / n);
            }
            var clip = AudioClip.Create(name, n, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
