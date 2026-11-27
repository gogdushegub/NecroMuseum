using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] private GameObject promptObject;
    [SerializeField] private TextMeshProUGUI promptText;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        promptObject.SetActive(false);
    }

    public void TogglePrompt(bool show, string message = "")
    {
        promptObject.SetActive(show);
        if (show) promptText.text = message;
    }
}
