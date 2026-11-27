using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider))]
public class SoloVoiceTrigger : MonoBehaviour
{
    public AudioSource ghostVoice;
    private bool hasActivated = false;
    

    private void OnTriggerEnter(Collider other)
    {
        if (hasActivated) return;

        if (other.CompareTag("Player") && ghostVoice != null)
        {
            ghostVoice.time = 0f;
            ghostVoice.Play();
            hasActivated = true;

            GhostVoiceTrigger.anyGhostSpeaking = true;
            StartCoroutine(UnlockGlobalSpeaking(ghostVoice.clip.length));
        }
    }

    private IEnumerator UnlockGlobalSpeaking(float delay)
    {
        yield return new WaitForSeconds(delay);
        GhostVoiceTrigger.anyGhostSpeaking = false;
    }
}
