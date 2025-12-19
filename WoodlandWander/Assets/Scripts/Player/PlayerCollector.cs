using UnityEngine;

public class PlayerCollector : MonoBehaviour
{
    [Header("Collection Settings")]
    [SerializeField] private float magnetRadius = 2.0f;
    [SerializeField] private bool useMagnetEffect = false;
    [SerializeField] private float magnetStrength = 5.0f;
    [SerializeField] private LayerMask collectibleLayer;
    
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip coinCollectSound;
    [SerializeField] private AudioClip gemCollectSound;
    [SerializeField] private AudioClip orbCollectSound;
    [SerializeField] private AudioClip obstacleHitSound;
    
    [Header("Visual Effects")]
    [SerializeField] private ParticleSystem collectParticles;
    [SerializeField] private ParticleSystem obstacleHitParticles;
    
    [Header("Obstacle Interaction")]
    [SerializeField] private float invulnerabilityTime = 1.0f;

    private int orbsCollected = 0;
    
    // Flag to track if player is currently invulnerable after hitting an obstacle
    private bool isInvulnerable = false;
    
    // Reference to player movement for knockback
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Store the original color when the game starts
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }
    
    private void Start()
    {
        // Get audio source if not assigned
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            
            // If still not found, add one
            if (audioSource == null && (coinCollectSound != null || gemCollectSound != null || 
                                       orbCollectSound != null || obstacleHitSound != null))
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
    }
    
    private void Update()
    {
        // Apply magnet effect if enabled
        if (useMagnetEffect)
        {
            ApplyMagnetEffect();
        }
    }
    
    // Handle collision with collectibles
    private void OnTriggerEnter2D(Collider2D other)
    {
        // The Collectible script will handle its own collection
        // This is just for any additional player-side effects
        
        // Get the collectible component
        Collectible collectible = other.GetComponent<Collectible>();
        
        if (collectible != null)
        {
            // Play appropriate sound based on collectible type
            if (audioSource != null)
            {
                switch(collectible.GetCollectibleType())
                {
                    case Collectible.CollectibleType.Coin:
                        if (coinCollectSound != null)
                            audioSource.PlayOneShot(coinCollectSound);
                        break;
                        
                    case Collectible.CollectibleType.Gem:
                        if (gemCollectSound != null)
                            audioSource.PlayOneShot(gemCollectSound);
                        break;
                        
                    case Collectible.CollectibleType.SpiritOrb:
                        if (orbCollectSound != null)
                            audioSource.PlayOneShot(orbCollectSound);
                        break;
                }
            }
            
            // Play particle effect
            if (collectParticles != null)
            {
                collectParticles.transform.position = other.transform.position;
                collectParticles.Play();
            }
            if (other.CompareTag("Orb")) 
            {
                // Get the simple effect component
                SimpleOrbEffect orb = other.GetComponent<SimpleOrbEffect>();
                
                if (orb != null) 
                {
                    // Play the collection effect
                    orb.Collect();
                    
                    // Add to counter
                    orbsCollected++;
                    
                    // You can update UI here
                    Debug.Log("Orbs collected: " + orbsCollected);
                }
            }
        }
    }
    
    // New method for obstacle collision
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if we hit an obstacle
        ObstacleController obstacle = collision.gameObject.GetComponent<ObstacleController>();
        
        if (obstacle != null && !isInvulnerable)
        {
            // Play obstacle hit sound
            if (audioSource != null && obstacleHitSound != null)
            {
                audioSource.PlayOneShot(obstacleHitSound);
            }
            
            // Play obstacle hit particles
            if (obstacleHitParticles != null)
            {
                obstacleHitParticles.transform.position = collision.contacts[0].point;
                obstacleHitParticles.Play();
            }
            
            // Handle animation directly here instead of relying on PlayerController
            HandleHurtAnimation();
            
            // Start invulnerability period
            StartInvulnerability();
        }
    }
    
    // Our own hurt animation handling
    private void HandleHurtAnimation()
    {
        // Get the Animator component if it exists
        Animator animator = GetComponent<Animator>();
        
        // If there's an animator and it has an "IsHurt" parameter, set it
        if (animator != null && animator.parameterCount > 0)
        {
            // Check if the animator has an "IsHurt" parameter
            for (int i = 0; i < animator.parameterCount; i++)
            {
                if (animator.GetParameter(i).name == "IsHurt")
                {
                    animator.SetTrigger("IsHurt");
                    break;
                }
            }
        }
        
        // Visual feedback even without animator
        if (spriteRenderer != null)
        {
            // Flash red briefly - We'll handle this in the invulnerability flash now
            // No need to call a separate coroutine
        }
    }
    
    // Start invulnerability period after hitting obstacle
    private void StartInvulnerability()
    {
        isInvulnerable = true;
        
        // Visual feedback for invulnerability (flashing)
        if (spriteRenderer != null)
        {
            // Cancel any existing flash coroutines
            StopAllCoroutines();
            
            // Start flashing coroutine
            StartCoroutine(FlashSprite(invulnerabilityTime));
        }
        
        // End invulnerability after time expires
        CancelInvoke("EndInvulnerability");  // Cancel any existing invokes
        Invoke("EndInvulnerability", invulnerabilityTime);
    }
    
    // End invulnerability period
    private void EndInvulnerability()
    {
        isInvulnerable = false;
        
        // Ensure sprite returns to original color
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }
    
    // Coroutine for flashing the sprite during invulnerability
    private System.Collections.IEnumerator FlashSprite(float duration)
    {
        // Start with red to indicate hit
        spriteRenderer.color = Color.red;
        
        // Wait a moment with the red color
        yield return new WaitForSeconds(0.2f);
        
        // Then begin the flashing
        float elapsed = 0.2f;  // We already waited 0.2 seconds
        float flashRate = 0.1f; // Time between flashes
        bool isVisible = false; // Start with transparent after the red flash
        
        while (elapsed < duration)
        {
            isVisible = !isVisible;
            
            // Alternate between original color and semi-transparent
            if (isVisible)
            {
                spriteRenderer.color = originalColor;
            }
            else
            {
                spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0.5f);
            }
            
            yield return new WaitForSeconds(flashRate);
            elapsed += flashRate;
        }
        
        // Ensure we end with the sprite visible and original color
        spriteRenderer.color = originalColor;
    }
    
    // Magnet effect to pull nearby collectibles toward player
    private void ApplyMagnetEffect()
    {
        // Find nearby collectibles - Using non-deprecated method
        Collider2D[] nearbyCollectibles = Physics2D.OverlapCircleAll(transform.position, magnetRadius, collectibleLayer);
        
        foreach (Collider2D collider in nearbyCollectibles)
        {
            Collectible collectible = collider.GetComponent<Collectible>();
            
            if (collectible != null)
            {
                // Calculate direction to player
                Vector2 direction = (Vector2)transform.position - (Vector2)collider.transform.position;
                float distance = direction.magnitude;
                
                // Normalize direction and apply force based on distance
                direction.Normalize();
                
                // Move the collectible toward player
                // Stronger pull when closer
                float pullStrength = magnetStrength * (1.0f - distance / magnetRadius);
                collider.transform.position += (Vector3)(direction * pullStrength * Time.deltaTime);
            }
        }
    }
    
    // Visualization for magnet radius
    private void OnDrawGizmosSelected()
    {
        if (useMagnetEffect)
        {
            Gizmos.color = new Color(0.2f, 0.8f, 0.8f, 0.3f);
            Gizmos.DrawSphere(transform.position, magnetRadius);
        }
    }
    
    // Public method to check if player is currently invulnerable
    public bool IsInvulnerable()
    {
        return isInvulnerable;
    }
    
    // When the object is disabled or destroyed, ensure we restore the color
    private void OnDisable()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }
}