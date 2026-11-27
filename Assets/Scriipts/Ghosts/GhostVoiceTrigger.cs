using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider))]
public class GhostVoiceTrigger : MonoBehaviour
{
    public AudioSource ghostVoice;
    public float cooldown = 10f;

    public static bool anyGhostSpeaking = false; // GLOBAL flag
    private bool hasActivated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasActivated || anyGhostSpeaking) return;

        if (other.CompareTag("Player") && ghostVoice != null)
        {
            ghostVoice.time = 0f;
            ghostVoice.Play();
            hasActivated = true;
            anyGhostSpeaking = true;

            StartCoroutine(ResetAfterDelay(cooldown));
            StartCoroutine(UnlockSpeakingAfter(ghostVoice.clip.length));
        }
    }

    private IEnumerator ResetAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        hasActivated = false;
    }

    private IEnumerator UnlockSpeakingAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        anyGhostSpeaking = false;
    }
}
