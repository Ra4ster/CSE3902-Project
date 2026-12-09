using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;
using Byte.Projectile;
using System.Collections.ObjectModel;

namespace Byte.Sounds
{
    public class SoundManager
    {
        private static readonly SoundManager instance = new();
        public static SoundManager Instance => instance;
        public SoundEffectInstance LowhealthSound { get; private set; } = null!;

        private static readonly string[] EffectNames =
        {
            "Arrow_Boomerang", "Bomb_Blow", "Bomb_Drop", "Boss_Hit",
            "Boss_Scream1", "Boss_Scream2", "Boss_Scream3",
            "Candle", "Door_Unlock", "Enemy_Die", "Enemy_Hit",
            "Fanfare", "Get_Heart", "Get_Item", "Get_Rupee",
            "Key_Appear", "Link_Die", "Link_Hurt", "LowHealth",
            "MagicalRod", "Recorder", "Refill_Loop", "Secret",
            "Shield", "Shore", "Stairs", "Sword_Combined",
            "Sword_Shoot", "Sword_Slash", "Text", "Text_Slow",
        };

        private readonly Dictionary<string, SoundEffect> effects = new();

        public Song? currentSong { get; private set; }
        public Song dungeonTheme { get; private set; } = null!;
        public Collection<SoundEffectInstance> soundEffects = new Collection<SoundEffectInstance>();
        public Dictionary<IProjectile, SoundEffectInstance> boomerangSounds
    = new Dictionary<IProjectile, SoundEffectInstance>();

        private readonly List<SoundEffectInstance> pausedSounds = new();
        private bool isPaused;
        private bool musicWasPlaying;

        public void LoadSound(ContentManager Content)
        {
            foreach (string name in EffectNames)
                effects[name] = Content.Load<SoundEffect>($"Sounds/LOZ_{name}");

            dungeonTheme = Content.Load<Song>("Sounds/Dungeon_Theme");

            LowhealthSound = effects["LowHealth"].CreateInstance();
            LowhealthSound.IsLooped = true;

        }
        public void PlayMusic()
        {
            MediaPlayer.Play(dungeonTheme);
            currentSong = dungeonTheme;
            MediaPlayer.IsRepeating = true;
        }
        public void PauseMusic()
        {
            MediaPlayer.Pause();
        }

        public void PlaySound(string soundName)
        {
            if (!effects.TryGetValue(soundName, out SoundEffect? effect))
            {
                System.Diagnostics.Debug.WriteLine("$Unknown sound '{soundName}'");
                return;
            }

            SoundEffectInstance instance = effect.CreateInstance();
            instance.Play();
            soundEffects.Add(instance);
        }

        public void Update()
        {
            for (int i = soundEffects.Count - 1; i >= 0; i--)
            {
                SoundEffectInstance sound = soundEffects[i];

                if (sound == null || sound.State == SoundState.Stopped)
                {
                    soundEffects.RemoveAt(i);
                    if (sound != null)
                        sound.Dispose();
                }
            }
        }
        public void PlayBoomerangSound(IProjectile boomerang)
        {
            if (boomerangSounds.ContainsKey(boomerang))
                return;

            SoundEffectInstance instance = effects["Arrow_Boomerang"].CreateInstance();
            instance.IsLooped = true;
            instance.Play();

            boomerangSounds.Add(boomerang, instance);
            soundEffects.Add(instance);
        }

        public void StopBoomerangSound(IProjectile boomerang)
        {
            if (boomerangSounds.TryGetValue(boomerang, out SoundEffectInstance? instance))
            {
                instance.Stop();
                instance.Dispose();

                _ = soundEffects.Remove(instance);
                _ = boomerangSounds.Remove(boomerang);
            }
        }
        public void PlayLowHealthSound()
        {
            LowhealthSound.Play();
        }
        public void StopLowHealthSound()
        {
            LowhealthSound.Stop();
        }
        public void PauseAllSounds()
        {
            if (isPaused) return;
            isPaused = true;
            musicWasPlaying = (MediaPlayer.State == MediaState.Playing);
            MediaPlayer.Pause();

            foreach (var sound in soundEffects.Append(LowhealthSound))
                if (sound.State == SoundState.Playing)
                {
                    sound.Pause(); // Boomerang loops are in soundEffects so they do not need to be covered here
                    pausedSounds.Add(sound);
                }
        }
        public void ResumeAllSounds()
        {
            if (!isPaused) return;
            isPaused = false;

            if (musicWasPlaying) MediaPlayer.Resume();

            foreach (var sound in pausedSounds)
                if (!sound.IsDisposed && sound.State == SoundState.Paused)
                    sound.Resume();
            pausedSounds.Clear();
        }

        public void ResetAudio()
        {
            foreach (SoundEffectInstance sound in soundEffects)
            {
                sound.Stop();
                sound.Dispose();
            }
            soundEffects.Clear();
            boomerangSounds.Clear();
            LowhealthSound.Stop();
            pausedSounds.Clear();
            isPaused = false;
            PlayMusic();
        }
    }
}
