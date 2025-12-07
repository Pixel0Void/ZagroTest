using UnityEngine;
using System.Collections.Generic;

namespace ZagroTest.Core
{
    public enum SFXType
    {
        Collect,
        DoorOpen
    }

    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance { get; private set; }

        [Header("General Volume")]

        [Range(0f, 1f)]
        [SerializeField] private float musicVolume = 0.7f;

        [Range(0f, 1f)]
        [SerializeField] private float sfxVolume = 1f;

        [Header("Audio Sources")]
        private AudioSource musicSource;
        private AudioSource sfxSource;

        [Header("SFX Clips")]
        [SerializeField] private AudioClip collectClip;
        [SerializeField] private AudioClip doorOpenClip;

        private readonly Dictionary<SFXType, AudioClip> sfxMap = new();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            SetupSources();
            SetupSFXMap();
        }

        private void SetupSources()
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.volume = musicVolume;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.volume = sfxVolume;
        }

        private void SetupSFXMap()
        {
            sfxMap[SFXType.Collect] = collectClip;
            sfxMap[SFXType.DoorOpen] = doorOpenClip;
        }

        public void PlaySFX(SFXType type)
        {
            if (!sfxMap.ContainsKey(type)) return;
            if (sfxMap[type] == null) return;

            sfxSource.PlayOneShot(sfxMap[type], sfxVolume);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null) return;

            musicSource.clip = clip;
            musicSource.volume = musicVolume;
            musicSource.Play();
        }

        public void SetMusicVolume(float vol)
        {
            musicVolume = vol;
            musicSource.volume = vol;
        }

        public void SetSFXVolume(float vol)
        {
            sfxVolume = vol;
            sfxSource.volume = vol;
        }
    }
}
