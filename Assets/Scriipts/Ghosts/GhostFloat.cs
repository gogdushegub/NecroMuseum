using UnityEngine;

public class GhostFloat : MonoBehaviour
{
    public float amplitude = 1.7f;  // height of floating
    public float frequency = 1.3f;     // speed of floating

    private Vector3 startPos;
    private float offset;

    void Start()
    {
        startPos = transform.localPosition;
        offset = Random.Range(0f, Mathf.PI * 2);
    }

    void Update()
    {
        float y = Mathf.Sin(Time.time * frequency) * amplitude;
        transform.localPosition = startPos + new Vector3(0, y, 0);
    }
}
