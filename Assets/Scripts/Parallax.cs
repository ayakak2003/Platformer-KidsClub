using UnityEngine;

// Lecture 6 challenge (optional): background moves slower than the camera
public class Parallax : MonoBehaviour
{
    public Transform cam;
    public float factor = 0.8f;

    private Vector3 startPosition;
    private float camStartX;

    void Start()
    {
        startPosition = transform.position;
        camStartX = cam.position.x;
    }

    void LateUpdate()
    {
        float distance = (cam.position.x - camStartX) * factor;
        transform.position = new Vector3(startPosition.x + distance, startPosition.y, startPosition.z);
    }
}
