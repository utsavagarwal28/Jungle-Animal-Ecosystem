using UnityEngine;

/// <summary>
/// Rotates the GameObject to face the Main Camera
/// while locking X and Z rotation (Y-axis only).
/// </summary>
public class LookAtCameraY : MonoBehaviour
{
    private Transform cam;

    void Awake()
    {
        if (Camera.main != null)
            cam = Camera.main.transform;
        else
            Debug.LogWarning("Main Camera not found.");
    }

    void LateUpdate()
    {
        if (cam == null) return;

        Vector3 direction = cam.position - transform.position;

        // Lock X and Z influence
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.0001f) return;

        // Only yaw rotation
        Quaternion yRotation = Quaternion.LookRotation(direction);

        // Explicitly lock X & Z
        transform.rotation = Quaternion.Euler(0f, yRotation.eulerAngles.y, 0f);
    }
}
