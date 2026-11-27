using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameIntroSequence : MonoBehaviour
{
    [Header("UI & Audio")]
    public Image blackOverlay;
    public Text instructionText;  // <- Add this line for regular UI Text
    public AudioSource carriageSound;

    [Header("Player Setup")]
    public GameObject player;
    public Vector3 spawnPosition;
    public float fadeDelay = 5f;
    public float fadeDuration = 1.5f;

    private CharacterController characterController;
    private Camera playerCam;

    void Start()
    {
        if (player != null)
        {
            characterController = player.GetComponent<CharacterController>();
            playerCam = player.GetComponentInChildren<Camera>();

            if (characterController != null)
                characterController.enabled = false;

            if (playerCam != null)
                playerCam.enabled = false;
        }

        StartCoroutine(PlayIntro());
    }

    private IEnumerator PlayIntro()
    {
        if (carriageSound != null)
        {
            carriageSound.Play();
            StartCoroutine(FadeOutCarriageSound(30f, 2f));
        }

        yield return new WaitForSeconds(fadeDelay);

        if (player != null)
        {
            if (characterController != null)
                characterController.enabled = false;

            player.transform.position = spawnPosition;

            if (characterController != null)
                characterController.enabled = true;
        }

        float elapsed = 0f;
        Color overlayColor = blackOverlay.color;
        Color textColor = instructionText.color;

        while (elapsed < fadeDuration)
        {
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);

            blackOverlay.color = new Color(overlayColor.r, overlayColor.g, overlayColor.b, alpha);
            instructionText.color = new Color(textColor.r, textColor.g, textColor.b, alpha);

            elapsed += Time.deltaTime;
            yield return null;
        }

        blackOverlay.color = new Color(overlayColor.r, overlayColor.g, overlayColor.b, 0f);
        instructionText.color = new Color(textColor.r, textColor.g, textColor.b, 0f);

        if (playerCam != null)
            playerCam.enabled = true;
    }

    private IEnumerator FadeOutCarriageSound(float delay, float fadeTime)
    {
        yield return new WaitForSeconds(delay);

        if (carriageSound != null)
        {
            float startVolume = carriageSound.volume;
            float t = 0f;

            while (t < fadeTime)
            {
                t += Time.deltaTime;
                carriageSound.volume = Mathf.Lerp(startVolume, 0f, t / fadeTime);
                yield return null;
            }

            carriageSound.Stop();
        }
    }
}
