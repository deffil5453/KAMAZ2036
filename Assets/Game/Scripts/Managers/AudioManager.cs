using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [SerializeField] private AudioSource[] _audioSources;
    [SerializeField, Range(0F,1F)] private float _volume = 0F;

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
        audioSource.PlayOneShot(clip, _volume);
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