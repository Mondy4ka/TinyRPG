using UnityEngine;

public class SoundManager : SingletonBehaviour<SoundManager>
{
    [SerializeField] private AudioSource _sfxAudioSource;
    [SerializeField] private AudioSource _musicAudioSource;

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || _sfxAudioSource == null) return;

        _sfxAudioSource.PlayOneShot(clip);
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || _musicAudioSource == null) return;

        _musicAudioSource.clip = clip;
    }
}