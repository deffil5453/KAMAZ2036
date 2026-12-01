using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [SerializeField] private AudioSource[] _audioSources;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    public void PlaySFX(AudioClip clip)
    {
        AudioSource audioSource = GetAudioSource();
        if (audioSource == null)
        {
            return;
        }
        audioSource.PlayOneShot(clip, 1f);
    }
    public void PlayMusic()
    {

    }
    public void PlayAudio()
    {

    }
    public void PlayButtonHoverAudio()
    {

    }
    public void PlayButtonClickAudio()
    {

    }
    private AudioSource GetAudioSource()
    {
        if (_audioSources.Length == 0)
        {
            return null;            
        }

        foreach (AudioSource audioSource in _audioSources)
        {
            if (!audioSource.isPlaying)
            {
                return audioSource;
            }
        }

        return null;
    }
}