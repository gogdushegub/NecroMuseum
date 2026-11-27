using UnityEngine;
using System.Collections;

public class TriggerDoorController : MonoBehaviour
{
    [SerializeField] private Animator myDoor = null;
    [SerializeField] private bool openTrigger = false;
    [SerializeField] private bool closeTrigger = false;

    private bool hasActivated = false;
    private static bool isDoorOpen = false; // shared state for both triggers

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (openTrigger && !hasActivated)
        {
            OpenDoor();
        }
        else if (closeTrigger && isDoorOpen)
        {
            CloseDoor();
        }
    }

    private void OpenDoor()
    {
        myDoor.Play("DoorOpens", 0, 0.0f);
        isDoorOpen = true;
        hasActivated = true;
        StartCoroutine(AutoCloseAfterDelay(5f));
    }

    private void CloseDoor()
    {
        myDoor.Play("DoorCloses", 0, 0.0f);
        isDoorOpen = false;
    }

    private IEnumerator AutoCloseAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (isDoorOpen)
        {
            CloseDoor();
        }

        // Allow future re-triggering
        hasActivated = false;
    }
}
