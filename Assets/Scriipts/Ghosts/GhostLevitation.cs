using UnityEngine;

public class GhostLevitation : MonoBehaviour
{
    public float amplitude = 0.2f;
    public float frequency = 1f;
    private float initialY;

    void Start()
    {
        initialY = transform.position.y;
    }

    void Update()
    {
        float yOffset = Mathf.Sin(Time.time * frequency) * amplitude;
        Vector3 pos = transform.position;
        pos.y = initialY + yOffset;
        transform.position = pos;
    }
}
