

using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    public float MusicVolume {get; private set;} = 1f;
    public float SFX_Volume {get; private set;} = 1f;

    private AudioSource _music;
    private AudioSource _sfx;


    /// <summary>
    /// This class is a Type for saving audio setting in local storage...
    /// string key : AudioSetting {musicVolume and SFXVolume}
    /// </summary>
    [Serializable]
    private class AudioSettings
    {
        public float musicVolume = 1f;
        public float sfxVolume = 1f;
    }
    
    private const string AudioSettingKey = "audio.settings";

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        _music = gameObject.AddComponent<AudioSource>();
        _music.loop = true;
        _music.playOnAwake = false;

        _sfx = gameObject.AddComponent<AudioSource>();
        _sfx.loop = false;
        _sfx.playOnAwake = false;

        // TRY GET EXISTING SAVED DATA ELSE -> SAVE NEW DATA;   ß
        AudioSettings savedSetting = SaveSystem.Load(AudioSettingKey, new AudioSettings());
        MusicVolume = Mathf.Clamp01(savedSetting.musicVolume);
        SFX_Volume = Mathf.Clamp01(savedSetting.sfxVolume);

        _music.volume = MusicVolume;
    }



    // ---- Music: one looping clip at a time ----
    public void PlayMusic(AudioClip clip)
    {
        if(clip == null)
        {
            Debug.LogWarning("AudioManager: Audio clip is not defined.");
            return;
        }

        _music.clip = clip;
        _music.volume = MusicVolume;
        _music.Play();
    }


    public void StopMusic()
    {
        _music.Stop();
        _music.clip = null;
    }

    // PLAY SOUND EFFECT SUCH AS : FIRE, BLAST, DIED(AHH...😫)
    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if(clip == null)
        {
            Debug.LogWarning("AudioManager: SFX Audio clip is not defined.");
            return;
        }
        _sfx.PlayOneShot(clip, Mathf.Clamp01(SFX_Volume * volumeScale));
    }



    // ---- SAVE & SET MUSIC VOLUME----
    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);
        _music.volume = MusicVolume;
        SaveVolumes();
    }

    public void SetSfxVolume(float value)
    {
        SFX_Volume = Mathf.Clamp01(value);
        _sfx.volume = SFX_Volume;
        SaveVolumes();
    }

    private void SaveVolumes()
    {
        SaveSystem.Save(AudioSettingKey, new AudioSettings
        {
            musicVolume = MusicVolume,
            sfxVolume = SFX_Volume,
        });
    }
}