using Hiker.GUI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Hiker.GUI
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager instance = null;

        public AudioSource musicSource;
        public AudioClip mainClip;
        public AudioClip battleClip;
        public bool MusicEnable = true;
        public bool SoundEnable = true;

        private void OnEnable()
        {
            instance = this;
            LoadSoundAndMusicSetting();
        }

        public void LoadSoundAndMusicSetting()
        {
            MusicEnable = (PlayerPrefs.GetInt("MusicEnable", 1) == 1);
            SoundEnable = (PlayerPrefs.GetInt("SoundEnable", 1) == 1);

            ApplySoundAndMusicSetting();
        }

        public void SaveSoundAndMusicSetting()
        {
            if (MusicEnable)
                PlayerPrefs.SetInt("MusicEnable", 1);
            else
                PlayerPrefs.SetInt("MusicEnable", 0);

            if (SoundEnable)
                PlayerPrefs.SetInt("SoundEnable", 1);
            else
                PlayerPrefs.SetInt("SoundEnable", 0);

        }

        public void MuteAudio()
        {
            AudioListener.volume = 0;
        }

        public void UnmuteAudio()
        {
            AudioListener.volume = SoundEnable ? 1f : 0f;
        }

        public void ApplySoundAndMusicSetting()
        {
            if (MusicEnable == false)
            {
                musicSource.Stop();
                musicSource.volume = 0;
            }
            else if (GUIManager.Instance.CurrentScreen == "Main")
            {
                if (musicSource.isPlaying == false || musicSource.volume <= 0f)
                {
                    StartMainMusic();
                }
            }

            AudioListener.volume = SoundEnable ? 1f : 0f;
        }

        public void StartMainMusic()
        {
            if (MusicEnable)
            {
                //musicSource.volume = 0f;
                this.StopCoroutine("FadeInBattle");
                this.StopCoroutine("FadeInMain");
                this.StopCoroutine("FadeOutMusic");
                this.StartCoroutine("FadeInMain", 1f);
            }
        }

        public void StartFadeOutMusic()
        {
            if (MusicEnable)
            {
                //musicSource.volume = 0f;
                this.StopCoroutine("FadeInBattle");
                this.StopCoroutine("FadeInMain");
                this.StopCoroutine("FadeOutMusic");
                this.StartCoroutine("FadeOutMusic", 0.5f);
            }
        }

        public void StartBattleMusic()
        {
            if (MusicEnable)
            {
                this.StopCoroutine("FadeInBattle");
                this.StopCoroutine("FadeInMain");
                this.StopCoroutine("FadeOutMusic");
                this.StartCoroutine("FadeInBattle", 2f);
            }
        }

        public IEnumerator FadeInBattle(float FadeTime)
        {
            AudioSource audioSource = musicSource;
                        
            //Destroy(audioSource);

            float maxVolumn = 0.75f;
            audioSource.clip = battleClip;

            float upVolumnInFrame = maxVolumn * Time.unscaledDeltaTime / FadeTime;

            if (audioSource.isPlaying == false)
                audioSource.Play();

            while (audioSource.volume < maxVolumn)
            {
                audioSource.volume += upVolumnInFrame;
                yield return null;
            }
            audioSource.volume = maxVolumn;
        }

        public IEnumerator FadeOutMusic(float FadeTime)
        {
            AudioSource audioSource = musicSource;
            float startVolume = audioSource.volume;
            float downVolumnInFrame = startVolume * Time.unscaledDeltaTime / FadeTime;
            while (audioSource.volume > 0)
            {
                audioSource.volume -= downVolumnInFrame;
                yield return null;
            }
            audioSource.Stop();
            audioSource.volume = 0;
        }

        public IEnumerator FadeInMain(float FadeTime)
        {
            AudioSource audioSource = musicSource;
            
            float maxVolumn = 0.85f;            

            audioSource.clip = mainClip;

            float upVolumnInFrame = maxVolumn * Time.unscaledDeltaTime / FadeTime;

            if (audioSource.isPlaying == false)
                audioSource.Play();

            while (audioSource.volume < maxVolumn)
            {
                audioSource.volume += upVolumnInFrame;
                yield return null;
            }
            audioSource.volume = maxVolumn;
        }

        public AudioClip PlaySound(string path)
        {
            AudioClip clip = Resources.Load(path) as AudioClip;

            if (clip != null)
            {
                PlaySound(clip);
            }
            return clip;
        }

        public void PlaySound(AudioClip clip, float vol = 1f)
        {
            if (SoundEnable == false) return;

            if (clip != null)
            {
                NGUITools.PlaySound(clip, vol);
            }
        }
    }

}