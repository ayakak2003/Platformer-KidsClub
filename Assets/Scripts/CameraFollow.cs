using UnityEngine;

// Lecture 6: the camera follows the player smoothly
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(2f, 1f, -10f);
    public float minX = 0f;

    // LateUpdate runs after the player has moved in this frame
    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 desiredPosition = target.position + offset;

        // Do not show the empty area before the start of the level
        if (desiredPosition.x < minX)
        {
            desiredPosition.x = minX;
        }

        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}
