using UnityEngine;
using System.Collections;

public class OneShotPartialAudio : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioClip clip;                // The sound clip to play
    public float playDuration = 3.0f;     // How long to play (in seconds)
    public float volume = 1f;             // Playback volume

    private AudioSource source;

    void Awake()
    {
        // Use existing AudioSource or add one if missing
        source = GetComponent<AudioSource>();
        if (source == null)
            source = gameObject.AddComponent<AudioSource>();

        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 1.0f; // 3D sound
        source.volume = volume;
    }

    public void PlayPartial()
    {
        if (clip == null)
        {
            Debug.LogWarning("OneShotPartialAudio: No AudioClip assigned!");
            return;
        }

        StopAllCoroutines();
        StartCoroutine(PlayForSeconds(playDuration));
    }

    private IEnumerator PlayForSeconds(float duration)
    {
        source.clip = clip;
        source.time = 0f;
        source.Play();
        yield return new WaitForSeconds(duration);
        source.Stop();
    }
}
