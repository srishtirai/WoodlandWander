using UnityEngine;

public class CollectibleEffects : MonoBehaviour
{
    [Header("Visual Effects")]
    [SerializeField] private GameObject collectEffect;
    [SerializeField] private Color glowColor = Color.white;
    [SerializeField] private float glowIntensity = 1.0f;
    [SerializeField] private Light pointLight;
    
    [Header("Floating Animation")]
    [SerializeField] private float floatHeight = 0.3f;
    [SerializeField] private float floatSpeed = 1.0f;
    
    [Header("Rotation")]
    [SerializeField] private bool rotate = true;
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private Vector3 rotationAxis = Vector3.up;
    
    // Tracking variables
    private Vector3 startPosition;
    private float timeOffset;
    private SpriteRenderer spriteRenderer;
    private Material originalMaterial;
    private Material glowMaterial;
    
    private void Start()
    {
        // Initialize position and random time offset
        startPosition = transform.position;
        timeOffset = Random.Range(0f, Mathf.PI * 2);
        
        // Get sprite renderer
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Setup glow effect if we have a sprite renderer
        if (spriteRenderer != null)
        {
            // Store the original material
            originalMaterial = spriteRenderer.material;
            
            // Create point light if it doesn't exist
            if (pointLight == null && glowIntensity > 0)
            {
                GameObject lightObj = new GameObject("PointLight");
                lightObj.transform.parent = transform;
                lightObj.transform.localPosition = Vector3.zero;
                
                pointLight = lightObj.AddComponent<Light>();
                pointLight.type = LightType.Point;
                pointLight.intensity = glowIntensity;
                pointLight.color = glowColor;
                pointLight.range = 2f;
            }
            else if (pointLight != null)
            {
                pointLight.color = glowColor;
                pointLight.intensity = glowIntensity;
            }
        }
    }
    
    private void Update()
    {
        // Apply floating animation
        float yOffset = Mathf.Sin((Time.time + timeOffset) * floatSpeed) * floatHeight;
        transform.position = new Vector3(startPosition.x, startPosition.y + yOffset, startPosition.z);
        
        // Apply rotation if enabled
        if (rotate)
        {
            transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime);
        }
        
        // Pulse light if we have one
        if (pointLight != null)
        {
            float pulseFactor = Mathf.PingPong(Time.time * 0.5f, 0.2f);
            pointLight.intensity = glowIntensity * (0.8f + pulseFactor);
        }
    }
    
    // This can be called when the collectible is collected
    public void PlayCollectEffect()
    {
        if (collectEffect != null)
        {
            Instantiate(collectEffect, transform.position, Quaternion.identity);
        }
        
        // Disable visual components
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }
        
        if (pointLight != null)
        {
            pointLight.enabled = false;
        }
        
        // Disable this component
        enabled = false;
    }
}