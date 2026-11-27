using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Transform cam;

    void Start()
    {
        cam = Camera.main.transform;
    }

    void LateUpdate()
    {
        Vector3 lookDirection = cam.position - transform.position;
        lookDirection.y = 0f; // Ignore vertical angle
        transform.rotation = Quaternion.LookRotation(lookDirection);
    }
}
