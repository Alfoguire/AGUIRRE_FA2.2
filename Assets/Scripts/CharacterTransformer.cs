using UnityEngine;

public class CharacterTransformer : MonoBehaviour
{
    [Header("Dependencies")]
    public Transform cameraTransform; // Assign your Main Camera or CameraContainer here

    [Header("Movement (Translation)")]
    public float moveSpeed = 5f;

    [Header("Rotation")]
    public float rotationSpeed = 120f;

    [Header("Scaling")]
    public float scaleRate = 0.5f;
    
    void Start()
    {
        if (cameraTransform == null)
        {
            Debug.LogError("Camera Transform is not assigned in CharacterTransformer!");
        }
    }

    void Update()
    {
        ApplyTranslation();

        ApplyRotation();

        ApplyScaling();
    }

    private void ApplyTranslation()
    {
        float horizontalInput = Input.GetAxis("Horizontal"); 
        float verticalInput = Input.GetAxis("Vertical");     

        Vector3 moveInput = new Vector3(horizontalInput, 0, verticalInput);

        if (moveInput.magnitude < 0.1f)
        {
            return;
        }
        
        if (cameraTransform == null) return; 

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveVector = (camForward * verticalInput + camRight * horizontalInput).normalized;

        transform.position += moveVector * moveSpeed * Time.deltaTime;
        
    }

    private void ApplyRotation()
    {
        float keyboardRotation = 0f;
        
        if (Input.GetKey(KeyCode.E))
        {
            keyboardRotation = rotationSpeed;
        }
        if (Input.GetKey(KeyCode.Q))
        {
            keyboardRotation = -rotationSpeed;
        }

        if (keyboardRotation != 0f)
        {
             transform.Rotate(Vector3.up, keyboardRotation * Time.deltaTime);
        }
    }

    private void ApplyScaling()
    {
        float scaleDirection = 0f;

        if (Input.GetMouseButton(0))
        {
            scaleDirection = 1f;
        }

        if (Input.GetMouseButton(1))
        {
            scaleDirection = -1f;
        }
        
        if (scaleDirection != 0f)
        {
            Vector3 scaleChange = Vector3.one * scaleDirection * scaleRate * Time.deltaTime;
            
            transform.localScale += scaleChange;

            if (transform.localScale.x < 0.1f)
            {
                transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
            }
        }
    }
}