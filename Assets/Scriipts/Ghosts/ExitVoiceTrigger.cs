using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(Collider))]
public class ExitVoiceTrigger : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource ghostVoice;

    [Header("UI")]
    public Image blackOverlay;
    public Text gameOverText;

    [Header("Player")]
    public GameObject player; // Reference to your player root object

    [Header("Timings")]
    public float delayToEnable = 300f; // 5 minutes
    public float fadeDuration = 2f;
    public float movementDuration = 20f; // How long the player can move after the voice starts
    public float holdTime = 5f;

    private bool canTrigger = false;
    private bool hasActivated = false;
    private bool isGameOver = false;

    private CharacterController controller;
    private Camera playerCam;

    void Start()
    {
        if (gameOverText != null)
            gameOverText.enabled = false;

        if (blackOverlay != null)
            blackOverlay.color = new Color(0, 0, 0, 0);

        if (player != null)
        {
            controller = player.GetComponent<CharacterController>();
            playerCam = player.GetComponentInChildren<Camera>();
        }

        StartCoroutine(EnableAfterDelay(delayToEnable));
    }

    private IEnumerator EnableAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        canTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canTrigger || hasActivated || ghostVoice == null) return;
        if (!other.CompareTag("Player")) return;

        hasActivated = true;
        ghostVoice.time = 0f;
        ghostVoice.Play();

        StartCoroutine(WaitAndFade());
    }

    private IEnumerator WaitAndFade()
    {
        // Wait for movement duration while voice is playing
        yield return new WaitForSeconds(movementDuration);

        // Fade to black
        float elapsed = 0f;
        Color startColor = blackOverlay.color;

        while (elapsed < fadeDuration)
        {
            float alpha = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
            blackOverlay.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            elapsed += Time.deltaTime;
            yield return null;
        }

        blackOverlay.color = new Color(startColor.r, startColor.g, startColor.b, 1f);

        // Disable movement + camera
        if (controller != null)
            controller.enabled = false;

        if (playerCam != null)
            playerCam.enabled = false;

        // Show Game Over text
        if (gameOverText != null)
            gameOverText.enabled = true;

        isGameOver = true;

        yield return new WaitForSeconds(holdTime);
    }

    void Update()
    {
        if (isGameOver && Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
