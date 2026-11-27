using UnityEngine;
using System.Collections;

public class CarriageDepart : MonoBehaviour
{
    public float speed = 3f;
    public float travelDistance = 30f;
    public float fadeDuration = 2f;

    private Vector3 startPosition;
    private AudioSource carriageAudio;
    private bool isFading = false;
    private GameObject audioHolder;

    void Start()
    {
        startPosition = transform.position;

        // Set up a detached audio holder
        if (GetComponent<AudioSource>())
        {
            carriageAudio = GetComponent<AudioSource>();

            audioHolder = new GameObject("CarriageSound");
            audioHolder.transform.position = transform.position;

            AudioSource newAudio = audioHolder.AddComponent<AudioSource>();
            newAudio.clip = carriageAudio.clip;
            newAudio.spatialBlend = carriageAudio.spatialBlend;
            newAudio.volume = carriageAudio.volume;
            newAudio.loop = false;
            newAudio.Play();

            carriageAudio = newAudio; // redirect to the detached one
        }
    }

    void Update()
    {
        if (isFading) return;

        transform.Translate(Vector3.back * speed * Time.deltaTime);

        float distanceTravelled = Vector3.Distance(startPosition, transform.position);
        if (distanceTravelled >= travelDistance)
        {
            StartCoroutine(FadeAndDestroy());
        }
    }

    private IEnumerator FadeAndDestroy()
    {
        isFading = true;

        float t = 0f;
        float startVolume = carriageAudio != null ? carriageAudio.volume : 1f;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            if (carriageAudio != null)
                carriageAudio.volume = Mathf.Lerp(startVolume, 0f, t / fadeDuration);
            yield return null;
        }

        if (audioHolder != null)
            Destroy(audioHolder);

        Destroy(gameObject); // now safe to destroy carriage
    }
}
