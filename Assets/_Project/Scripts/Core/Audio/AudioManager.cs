

using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    public float MusicVolume {get; private set;} = 1f;
    public float SFX_Volume {get; private set;} = 1f;

    private AudioSource _music;
    private AudioSource _sfx;
    private AudioSource _loop;

    [Header("Background Music")]
    [SerializeField] private AudioClip _backgroundMusic;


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

        //------------------------------------------------------------------------------------
        // ---- GET AUDIO COMPONENTS ----
        _music = gameObject.AddComponent<AudioSource>();
        _music.loop = true;
        _music.playOnAwake = false;

        _sfx = gameObject.AddComponent<AudioSource>();
        _sfx.loop = false;
        _sfx.playOnAwake = false;

        _loop = gameObject.AddComponent<AudioSource>();
        _loop.loop = true;
        _loop.playOnAwake = false;
        //------------------------------------------------------------------------------------





        //------------------------------------------------------------------------------------
        // SAVE AND LOAD SAVED SETTING DATA
        AudioSettings savedSetting = SaveSystem.Load(AudioSettingKey, new AudioSettings());
        MusicVolume = Mathf.Clamp01(savedSetting.musicVolume);
        SFX_Volume = Mathf.Clamp01(savedSetting.sfxVolume);
        // Debug.Log($"LOADED MUSIC VOLUME: {MusicVolume}");
        // Debug.Log($"LOADED SFX VOLUME: {SFX_Volume}");
        //------------------------------------------------------------------------------------

        // ASSIGN SAVED SETTING TO MUSIC SETTING
        _music.volume = MusicVolume;
    }
    //------------------------------------------------------------------------------------





    //------------------------------------------------------------------------------------
    void Start()
    {
        if(_backgroundMusic != null)
        {
            PlayMusic(_backgroundMusic);
        }
    }




    //------------------------------------------------------------------------------------
    // --- PLAY SOUND AREA ----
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

    public void PlayLoop(AudioClip clip)
    {
        if(clip == null) return; 
        if(_loop.isPlaying && _loop.clip == clip) return;

        _loop.clip = clip;
        _loop.volume = SFX_Volume;
        _loop.Play();
    }
    public void PlayLoop(AudioClip clip, float volumeScale)
    {
        if(clip == null) return; 
        if(_loop.isPlaying && _loop.clip == clip) return;

        _loop.clip = clip;
        _loop.volume = Mathf.Clamp01(SFX_Volume * volumeScale);
        _loop.Play();
    }

    public void StopLoop()
    {
        if (_loop.isPlaying)
        {
            _loop.Stop();
        }
    }


    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if(clip == null)
        {
            Debug.LogWarning("AudioManager: SFX Audio clip is not defined.");
            return;
        }
        _sfx.PlayOneShot(clip, Mathf.Clamp01(SFX_Volume * volumeScale));
    }
    //------------------------------------------------------------------------------------






    //------------------------------------------------------------------------------------
    // ---- SAVE & SET  VOLUME----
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
        Debug.Log($"SET SFX VOLUME: {value}");
        SaveVolumes();
    }

    private void SaveVolumes()
    {
        SaveSystem.Save(AudioSettingKey, new AudioSettings
        {
            musicVolume = MusicVolume,
            sfxVolume = SFX_Volume,
        });

        Debug.Log($"AUDIO SETTING SAVED: audio: {MusicVolume}, SFX_Volume: {SFX_Volume}");
    }
    //------------------------------------------------------------------------------------
}