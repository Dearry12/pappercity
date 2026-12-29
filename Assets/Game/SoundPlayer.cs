using System.Collections.Generic;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // Plays sounds and music. Stays alive while scenes load, so the music does not break off.
    public sealed class SoundPlayer : MonoBehaviour
    {
        private const int VoiceCount = 10;

        private static SoundPlayer instance;

        private readonly Dictionary<SoundId, Sound> library = new Dictionary<SoundId, Sound>();
        private readonly Dictionary<SoundId, int> lastClips = new Dictionary<SoundId, int>();
        private readonly List<AudioSource> voices = new List<AudioSource>();
        private GameSounds sounds;
        private AudioSource music;
        private int nextVoice;

        public static SoundPlayer Get(GameSounds sounds)
        {
            if (instance != null) return instance;
            var root = new GameObject("Sound player");
            DontDestroyOnLoad(root);
            instance = root.AddComponent<SoundPlayer>();
            instance.Setup(sounds);
            return instance;
        }

        private void Setup(GameSounds gameSounds)
        {
            sounds = gameSounds;
            foreach (Sound sound in gameSounds.sounds) library[sound.id] = sound;
            for (int i = 0; i < VoiceCount; i++) voices.Add(CreateSource());
            music = CreateSource();
            music.loop = true;
        }

        private AudioSource CreateSource()
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            return source;
        }

        public void Play(SoundId id, float pitch = 1f)
        {
            if (!GameSettings.IsSoundOn || !library.TryGetValue(id, out Sound sound)) return;
            AudioSource voice = voices[nextVoice];
            nextVoice = (nextVoice + 1) % voices.Count;
            voice.clip = PickClip(id, sound.clips);
            voice.volume = sound.volume;
            voice.pitch = pitch * Random.Range(1f - sound.pitchSpread, 1f + sound.pitchSpread);
            voice.Play();
        }

        private AudioClip PickClip(SoundId id, AudioClip[] clips)
        {
            if (clips.Length == 1) return clips[0];
            int last = lastClips.TryGetValue(id, out int index) ? index : 0;
            int next = (last + Random.Range(1, clips.Length)) % clips.Length;
            lastClips[id] = next;
            return clips[next];
        }

        public void PlayMusic(AudioClip clip)
        {
            music.pitch = 1f;
            if (music.clip != clip)
            {
                music.clip = clip;
                music.Play();
            }
            RefreshMusic();
        }

        public void PlayMenuMusic()
        {
            PlayMusic(sounds.menuMusic);
        }

        // The music speeds up during the panic.
        public void SetPanic(bool isPanic)
        {
            music.pitch = isPanic ? sounds.panicPitch : 1f;
        }

        public void RefreshMusic()
        {
            music.volume = GameSettings.IsMusicOn ? sounds.musicVolume : 0f;
        }
    }
}
