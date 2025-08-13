using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : SingletonMonobehaviour<AudioManager>
{
    [Header(" Elements ")]
    [SerializeField] private AudioSource[] musics;
    [SerializeField] private AudioSource[] sounds;
    [SerializeField] private AudioMixerGroup volumeMixer, musicMixer, soundMixer;

    [Header(" Settings ")]
    private float volumeVol;
    private float musicVol;
    private float soundVol;

    protected override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(gameObject);
    }

    public void PlayMusic(int musicToPlay)
    {
        StopMusics();

        musics[musicToPlay].Play();
    }

    public void StopMusics()
    {
        for (int i = 0; i < musics.Length; i++)
            musics[i].Stop();
    }

    public void StopSound(int soundToPlay)
    {
        sounds[soundToPlay].Stop();
    }

    public void PlaySound(int soundToPlay)
    {
        StopSound(soundToPlay);
        sounds[soundToPlay].Play();
    }

    public void SetVolumeSlider()
    {
        volumeMixer.audioMixer.SetFloat("VolumeVol", SettingsManager.Instance.volumeVolSlider.value);
        volumeVol = SettingsManager.Instance.volumeVolSlider.value;
    }

    public void SetMusicSlider()
    {
        musicMixer.audioMixer.SetFloat("MusicVol", SettingsManager.Instance.musicVolSlider.value);
        musicVol = SettingsManager.Instance.musicVolSlider.value;
    }

    public void SetSoundSlider()
    {
        soundMixer.audioMixer.SetFloat("SoundVol", SettingsManager.Instance.soundVolSlider.value);
        soundVol = SettingsManager.Instance.soundVolSlider.value;
    }

    public float GetVolumeVol()
    {
        return volumeVol;
    }

    public float GetMusicVol()
    {
        return musicVol;
    }

    public float GetSoundVol()
    {
        return soundVol;
    }
}
