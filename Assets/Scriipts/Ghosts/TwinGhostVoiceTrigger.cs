using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider))]
public class TwinGhostVoiceSwitcher : MonoBehaviour
{
    [Header("Twin A")]
    public AudioSource twinA_FirstLine;
    public AudioSource twinA_SecondLine;

    [Header("Twin B")]
    public AudioSource twinB_FirstLine;
    public AudioSource twinB_SecondLine;

    public float cooldown = 15f;

    private static bool anyGhostSpeaking = false;
    private bool hasActivated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasActivated || anyGhostSpeaking) return;

        if (other.CompareTag("Player") &&
            twinA_FirstLine && twinA_SecondLine &&
            twinB_FirstLine && twinB_SecondLine)
        {
            hasActivated = true;
            anyGhostSpeaking = true;

            StartCoroutine(PlaySwitchingTwins());
            StartCoroutine(ResetAfterDelay(cooldown));
        }
    }

    private IEnumerator PlaySwitchingTwins()
    {
        bool twinAStarts = Random.value > 0.5f;

        AudioSource first = twinAStarts ? twinA_FirstLine : twinB_FirstLine;
        AudioSource second = twinAStarts ? twinB_SecondLine : twinA_SecondLine;

        first.time = 0f;
        first.Play();

        yield return new WaitForSeconds(first.clip.length + 0.1f);

        second.time = 0f;
        second.Play();

        yield return new WaitForSeconds(second.clip.length + 0.1f);

        anyGhostSpeaking = false;
    }

    private IEnumerator ResetAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        hasActivated = false;
    }
}
