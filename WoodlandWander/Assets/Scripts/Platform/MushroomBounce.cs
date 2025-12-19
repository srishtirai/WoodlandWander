using UnityEngine;

public class MushroomBounce : MonoBehaviour 
{
    [SerializeField] private float bounceForce = 10f;
    [SerializeField] private AudioClip bounceSound;
    
    private Animator animator;
    private AudioSource audioSource;
    
    private void Start() 
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }
    
    private void OnCollisionEnter2D(Collision2D collision) 
    {
        if (collision.gameObject.CompareTag("Player")) 
        {
            // Only bounce if player hits from above
            if (collision.contacts[0].normal.y > 0.5f) 
            {
                // Get the player's Rigidbody2D
                Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
                
                if (playerRb != null) 
                {
                    // Zero out any downward velocity
                    Vector2 velocity = playerRb.linearVelocity;
                    velocity.y = 0;
                    playerRb.linearVelocity = velocity;
                    
                    // Apply bounce force
                    playerRb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);
                    
                    // Play animation
                    if (animator != null)
                        animator.SetTrigger("Bounce");
                    
                    // Play sound
                    if (audioSource != null && bounceSound != null)
                        audioSource.PlayOneShot(bounceSound);
                }
            }
        }
    }
}