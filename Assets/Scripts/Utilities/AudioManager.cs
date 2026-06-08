using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public AudioSource audioSourcePrefab; // Assign an AudioSource prefab in the Inspector
    public AudioClip[] deathSounds; // centralized container for all Units
    private List<AudioSource> audioSourcePool = new List<AudioSource>();

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Play a sound using a pooled AudioSource
    public void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (clip != null)
        {
            AudioSource source = GetAvailableAudioSource();
            source.PlayOneShot(clip, volume);
        }
    }

    // Get an available AudioSource or create a new one
    private AudioSource GetAvailableAudioSource()
    {
        foreach (var source in audioSourcePool)
        {
            if (!source.isPlaying)
                return source;
        }

        // No free AudioSource found; create a new one
        AudioSource newSource = Instantiate(audioSourcePrefab, transform);
        audioSourcePool.Add(newSource);
        return newSource;
    }
}
