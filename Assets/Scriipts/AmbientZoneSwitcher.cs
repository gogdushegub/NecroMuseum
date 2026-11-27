using UnityEngine;

public class AmbientZoneFader : MonoBehaviour
{
    public AudioSource forestAmbience;
    public AudioSource museumAmbience;
    public float fadeSpeed = 1f;

    private bool inMuseum = false;

    void Start()
    {
        forestAmbience.volume = 1f;
        museumAmbience.volume = 0f;

        forestAmbience.Play();
        museumAmbience.Play();
    }

    void Update()
    {
        if (inMuseum)
        {
            forestAmbience.volume = Mathf.MoveTowards(forestAmbience.volume, 0f, fadeSpeed * Time.deltaTime);
            museumAmbience.volume = Mathf.MoveTowards(museumAmbience.volume, 1f, fadeSpeed * Time.deltaTime);
        }
        else
        {
            forestAmbience.volume = Mathf.MoveTowards(forestAmbience.volume, 1f, fadeSpeed * Time.deltaTime);
            museumAmbience.volume = Mathf.MoveTowards(museumAmbience.volume, 0f, fadeSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            inMuseum = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            inMuseum = false;
        }
    }
}
