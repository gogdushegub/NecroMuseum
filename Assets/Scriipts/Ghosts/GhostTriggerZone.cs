using UnityEngine;

public class GhostTriggerZone : MonoBehaviour
{
    public GameObject ghostVisual;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ghostVisual.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ghostVisual.SetActive(false);
        }
    }
}
