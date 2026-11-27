using UnityEngine;

public class Levitate : MonoBehaviour
{
    [Header("Levitation Settings")]
    public float amplitude = 0.2f;       // How high it floats
    public float frequency = 1f;         // Speed of bobbing

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float yOffset = Mathf.Sin(Time.time * frequency) * amplitude;
        transform.position = startPos + new Vector3(0f, yOffset, 0f);
    }
}
