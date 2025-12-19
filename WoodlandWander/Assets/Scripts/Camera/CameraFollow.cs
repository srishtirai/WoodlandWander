using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 0.125f;
    
    // Camera view settings
    public float cameraHeight = 1.8f;
    public float lookAheadDistance = 2f;
    
    // Camera bounds
    public float minX = -5f; // Left boundary - adjust this value!
    public bool useLeftBoundary = true;
    public bool useRightBoundary = false; // Set to true if you want a right boundary too
    public float maxX = 100f; // Right boundary (if used)
    
    private Camera cam;
    
    void Start()
    {
        cam = GetComponent<Camera>();
    }
    
    void LateUpdate()
    {
        if (target == null)
            return;
            
        // Calculate look-ahead based on player direction
        float lookAheadX = target.localScale.x * lookAheadDistance;
        
        // Calculate desired position
        Vector3 desiredPosition = new Vector3(
            target.position.x + lookAheadX,
            target.position.y + cameraHeight,
            transform.position.z
        );
        
        // Apply boundaries
        if (useLeftBoundary && desiredPosition.x < minX)
        {
            desiredPosition.x = minX;
        }
        
        if (useRightBoundary && desiredPosition.x > maxX)
        {
            desiredPosition.x = maxX;
        }
        
        // Smooth follow
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}