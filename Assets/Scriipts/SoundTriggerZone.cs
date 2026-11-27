using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider))]
public class DoorSoundTrigger : MonoBehaviour
{
    [Header("Sound Settings")]
    public AudioSource doorSound;
    public float playDuration = 1.2f;

    private bool hasActivated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasActivated) return;

        if (other.CompareTag("Player") && doorSound != null)
        {
            doorSound.time = 0f;
            doorSound.Play();
            hasActivated = true;

            StartCoroutine(DeactivateAfter(playDuration));
        }
    }

    private IEnumerator DeactivateAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        gameObject.SetActive(false); // Optional: disable this trigger if it's one-time only
    }
}
