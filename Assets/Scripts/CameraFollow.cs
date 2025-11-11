using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Follow Settings")]
    public float followSmoothSpeed = 8f;
    public float distance = 2.0f;
    public float height = 1.0f;

    [Header("Orbit Controls")]
    public float mouseSensitivity = 4f;
    
    private float yaw = 0.0f;
    private float pitch = 30.0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        if (target == null) return;

        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;

        pitch = Mathf.Clamp(pitch, 5f, 80f);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        
        Vector3 targetPosition = target.position + new Vector3(0, height, 0);
        Vector3 desiredPosition = targetPosition - (rotation * Vector3.forward * distance);

        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, followSmoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;

        transform.rotation = rotation;
        
    }
}