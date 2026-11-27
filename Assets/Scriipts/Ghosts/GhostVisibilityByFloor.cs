using UnityEngine;

public class GhostVisibilityByFloor : MonoBehaviour
{
    public Transform player;       // Drag your player object here
    public float floorYThreshold = 14.5f;  // Y height that defines "2nd floor"
    public GameObject ghostVisual; // Quad or ghost container to enable/disable

    void Update()
    {
        bool onSecondFloor = player.position.y >= floorYThreshold;
        ghostVisual.SetActive(onSecondFloor);
    }
}
