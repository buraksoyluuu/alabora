using UnityEngine;

namespace Alabora
{
    /// <summary>Kodla uretilen sesleri calar. Tek atimlik sesler ve donguler ayri kaynaklarda.</summary>
    public class AudioHub : MonoBehaviour
    {
        AudioClip[] clips;
        AudioSource oneShot, uzak; readonly AudioSource[] perdeli = new AudioSource[4]; int perdeSira;
        AudioSource[] loops;

        public void Init()
        {
            clips = new AudioClip[AudioSynth.Count];
            loops = new AudioSource[AudioSynth.Count];
            oneShot = gameObject.AddComponent<AudioSource>();
            oneShot.playOnAwake = false;
            oneShot.spatialBlend = 0f;
            uzak = gameObject.AddComponent<AudioSource>(); uzak.playOnAwake = false; uzak.spatialBlend = 0f; uzak.pitch = 0.62f;
            for (int i = 0; i < perdeli.Length; i++) { perdeli[i] = gameObject.AddComponent<AudioSource>(); perdeli[i].playOnAwake = false; perdeli[i].spatialBlend = 0f; }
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

        /// <summary>Perdesi degisen ses: seri ateste ayni ses ust uste binip makine gibi duyulmaz.</summary>
        public void PlayPerde(Sfx s, float volume, float perde)
        {
            if (clips == null) return; AudioSource a = perdeli[perdeSira = (perdeSira + 1) % perdeli.Length]; a.pitch = Mathf.Clamp(perde, 0.4f, 2.5f); a.PlayOneShot(clips[(int)s], volume);
        }

        /// <summary>Dusman silahi: bogul ve uzakliga gore kisik; oyuncunun kendi atisiyla karismaz.</summary>
        public void PlayUzak(Sfx s, float mesafe)
        {
            if (clips == null) return;
            uzak.PlayOneShot(clips[(int)s], Mathf.Lerp(0.34f, 0.12f, Mathf.Clamp01(mesafe / 18f)));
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
