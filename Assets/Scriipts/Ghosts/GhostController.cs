using UnityEngine;

public class GhostController : MonoBehaviour
{
    public GameObject ghostVisual; // the actual visible quad

    void Start()
    {
        // Hide the ghost at the start of the game
        ghostVisual.SetActive(false);
    }
    public void ShowGhost()
    {
        ghostVisual.SetActive(true);
    }

    public void HideGhost()
    {
        ghostVisual.SetActive(false);
    }
}
