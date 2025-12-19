using UnityEngine;

public class PulsingCollectible : MonoBehaviour
{
    [Header("Pulse Settings")]
    [SerializeField] private float pulseSpeed = 2.0f;         // How fast it pulses
    [SerializeField] private float minScale = 0.9f;           // Minimum scale during pulse
    [SerializeField] private float maxScale = 1.1f;           // Maximum scale during pulse
    [SerializeField] private bool randomizeStartPhase = true; // Randomize starting point in pulse cycle
    
    [Header("Movement Settings")]
    [SerializeField] private float bobHeight = 0.2f;          // How high it floats up and down
    [SerializeField] private float bobSpeed = 1.0f;           // How fast it bobs
    
    // Private variables
    private Vector3 startPosition;
    private float originalScale;
    private float pulseTime;
    private float bobTime;
    
    private void Start()
    {
        startPosition = transform.position;
        originalScale = transform.localScale.x;
        
        // Randomize starting phase if enabled
        if (randomizeStartPhase)
        {
            pulseTime = Random.Range(0f, 2f * Mathf.PI);
            bobTime = Random.Range(0f, 2f * Mathf.PI);
        }
    }
    
    private void Update()
    {
        // Update timers
        pulseTime += Time.deltaTime * pulseSpeed;
        bobTime += Time.deltaTime * bobSpeed;
        
        // Calculate pulse scale factor (sin wave between min and max)
        float pulseFactor = Mathf.Lerp(minScale, maxScale, (Mathf.Sin(pulseTime) + 1f) * 0.5f);
        
        // Apply pulse scale
        transform.localScale = new Vector3(
            originalScale * pulseFactor,
            originalScale * pulseFactor,
            originalScale * pulseFactor
        );
        
        // Apply bobbing motion
        float bobOffset = Mathf.Sin(bobTime) * bobHeight;
        transform.position = startPosition + new Vector3(0, bobOffset, 0);
    }
    
    // If you want to pause the animation when collected
    public void StopAnimation()
    {
        enabled = false;
    }
}