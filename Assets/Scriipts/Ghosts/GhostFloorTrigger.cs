using UnityEngine;

public class GhostFloorTrigger : MonoBehaviour
{
    public GhostController[] ghosts;
    public AudioSource horrorSound;      // Drag an AudioSource with the clip
    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;

            foreach (GhostController ghost in ghosts)
            {
                ghost.ShowGhost();
            }
            
            if (horrorSound != null)
                horrorSound.Play();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            foreach (GhostController ghost in ghosts)
            {
                ghost.HideGhost();
            }
        }
    }
}
