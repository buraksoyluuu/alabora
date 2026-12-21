using UnityEngine;

namespace Alabora
{
    /// <summary>Kodla uretilen sesleri calar. Tek atimlik sesler ve donguler ayri kaynaklarda.</summary>
    public class AudioHub : MonoBehaviour
    {
        AudioClip[] clips;
        AudioSource oneShot;
        AudioSource[] loops;

        public void Init()
        {
            clips = new AudioClip[AudioSynth.Count];
            loops = new AudioSource[AudioSynth.Count];
            oneShot = gameObject.AddComponent<AudioSource>();
            oneShot.playOnAwake = false;
            oneShot.spatialBlend = 0f;
            for (int i = 0; i < AudioSynth.Count; i++)
            {
                Sfx s = (Sfx)i;
                float[] data = AudioSynth.Make(s);
                AudioClip clip = AudioClip.Create(s.ToString(), data.Length, 1, AudioSynth.Rate, false);
                clip.SetData(data, 0);
                clips[i] = clip;
                if (AudioSynth.IsLoop(s))
                {
                    AudioSource src = gameObject.AddComponent<AudioSource>();
                    src.playOnAwake = false; src.loop = true; src.clip = clip; src.volume = 0f; src.spatialBlend = 0f;
                    loops[i] = src;
                }
            }
        }

        public void Play(Sfx s, float volume = 1f)
        {
            if (clips == null) return;
            oneShot.PlayOneShot(clips[(int)s], volume);
        }

        /// <summary>Dongu sesinin siddetini ayarlar; sifira yakinsa durdurur.</summary>
        public void Loop(Sfx s, float volume)
        {
            if (loops == null) return;
            AudioSource src = loops[(int)s];
            if (src == null) return;
            src.volume = volume;
            if (volume > 0.01f) { if (!src.isPlaying) src.Play(); }
            else if (src.isPlaying) src.Stop();
        }

        public void StopLoops()
        {
            if (loops == null) return;
            for (int i = 0; i < loops.Length; i++)
                if (loops[i] != null && loops[i].isPlaying) loops[i].Stop();
        }
    }
}
