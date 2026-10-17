using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    
    [Header("Components")]
    public AudioSource musicSource;

    [Header("Background Music")]
    public AudioClip menuMusic;
    public AudioClip balloonsMusic;
    public AudioClip ringsMusic;
    public AudioClip catchMusic;
    public AudioClip fightMusic;
    public AudioClip calibrationMusic;

    private bool isMuted = false;

    void Awake()
    {
        if (instance == null) 
        {
            instance = this;
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }
        else 
        {
            Destroy(gameObject);
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || musicSource == null) return;
        if (musicSource.clip == clip) return; 

        musicSource.clip = clip;
        musicSource.Play();
    }

    public void PlayMenuMusic()
    {
        PlayMusic(menuMusic);
    }

    public void PlayCalibrationMusic()
    {
        PlayMusic(calibrationMusic);
    }

    public void PlayGameMusic(string option)
    {
        switch (option)
        {
            case "balloons": PlayMusic(balloonsMusic); break;
            case "rings": PlayMusic(ringsMusic); break;
            case "ringCatch": PlayMusic(catchMusic); break;
            case "recordGhost": 
            case "playGhost": PlayMusic(fightMusic); break;
            case "calibration": PlayMusic(calibrationMusic); break;
        }
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;
        if (musicSource != null)
        {
            musicSource.mute = isMuted;
        }
    }
}