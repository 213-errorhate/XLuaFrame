using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Manager 
{
    public class SoundManager : MonoBehaviour
    {
        private AudioSource m_MusicAudio;
        private AudioSource m_SoundAudio;

        private float SoundAudio 
        {
            get { return PlayerPrefs.GetFloat("SoundVolume", 1.0f); }
            set 
            {
                m_SoundAudio.volume = value;
                PlayerPrefs.SetFloat("SoundVolume", value);
            }
        }
        private float MusicAudio
        {
            get { return PlayerPrefs.GetFloat("MusicVolume", 1.0f); }
            set
            {
                m_MusicAudio.volume = value;
                PlayerPrefs.SetFloat("MusicVolume", value);
            }
        }

        private void Awake()
        {
            m_MusicAudio = gameObject.GetComponent<AudioSource>();
            m_MusicAudio.playOnAwake = false;
            m_MusicAudio.loop = true;

            m_SoundAudio = gameObject.GetComponent<AudioSource>();
            m_SoundAudio.loop = false;
        }

        //≤•∑≈“Ù¿÷
        public void PlayMusic(string name)
        {
            if (MusicAudio < 0.1f)
                return;
            string oldName = "";
            if(m_MusicAudio.clip != null)
                oldName = m_MusicAudio.clip.name;
            //œ‡Õ¨“Ù¿÷≤ª≤•∑≈
            if (oldName == name)
                return;

            Manager.Resource.LoadMusic(name, (UnityEngine.Object obj) =>
            {
                m_MusicAudio.clip = obj as AudioClip;
                m_MusicAudio.Play();
            });
        }

        //‘›Õ£“Ù¿÷≤•∑≈
        public void PauseMusic()
        {
            m_MusicAudio.Pause();
        }

        //ºÃ–¯“Ù¿÷≤•∑≈
        public void OnUnPauseMusic()
        {
            m_MusicAudio.UnPause();
        }

        //Õ£÷π“Ù¿÷≤•∑≈
        public void StopMusic()
        {
            m_MusicAudio?.Stop();
        }

        public void PlaySound(string name)
        {
            if(SoundAudio < 0.1f)
                return;
            Manager.Resource.LoadSound(name, (UnityEngine.Object obj) =>
            {
                m_SoundAudio.PlayOneShot(obj as AudioClip);
            });
        }

        //…Ë÷√±≥æ∞“Ù¿÷“Ù¡ø
        public void SetMusicVolume(float value)
        {
            MusicAudio = value;
        }

        //…Ë÷√“Ù–ß“Ù¡ø
        public void SetSoundVolume(float value)
        {
            SoundAudio = value;
        }
    }

}