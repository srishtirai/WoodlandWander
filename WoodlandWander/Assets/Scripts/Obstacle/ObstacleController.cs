using UnityEngine;

public class ObstacleController : MonoBehaviour 
{
    [SerializeField] private int pointsToDeduct = 20;
    [SerializeField] private bool knockbackPlayer = true;
    [SerializeField] private float knockbackForce = 5f;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private GameObject hitEffectPrefab;
    
    private AudioSource audioSource;
    private bool cooldownActive = false;
    [SerializeField] private float hitCooldown = 1f; // Prevent multiple hits at once
    
    private void Start() 
    {
        audioSource = GetComponent<AudioSource>();
    }
    
    // Use this for physical collisions if collider is not a trigger
    private void OnCollisionEnter2D(Collision2D collision) 
    {
        if (collision.gameObject.CompareTag("Player") && !cooldownActive) 
        {
            HandlePlayerContact(collision.gameObject);
        }
    }
    
    // Use this if your collider is set as trigger
    private void OnTriggerEnter2D(Collider2D collider) 
    {
        if (collider.CompareTag("Player") && !cooldownActive) 
        {
            HandlePlayerContact(collider.gameObject);
        }
    }
    
    private void HandlePlayerContact(GameObject player) 
    {
        // Start cooldown to prevent multiple hits
        cooldownActive = true;
        Invoke("ResetCooldown", hitCooldown);
        
        // Deduct points through CollectibleManager
        if (CollectibleManager.Instance != null)
        {
            CollectibleManager.Instance.HitObstacle(pointsToDeduct);
        }
        
        // Show visual/audio feedback through SimpleGameManager
        if (SimpleGameManager.Instance != null)
        {
            SimpleGameManager.Instance.ShowHitFeedback(pointsToDeduct, player.transform.position);
        }
        
        // Apply knockback if enabled
        if (knockbackPlayer) 
        {
            Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
            if (playerRb != null) 
            {
                // Reset velocity before applying knockback for more consistent effects
                playerRb.linearVelocity = Vector2.zero;
                
                Vector2 knockbackDirection = (player.transform.position - transform.position).normalized;
                playerRb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);
            }
        }
        
        // Spawn hit effect
        if (hitEffectPrefab != null)
        {
            Instantiate(hitEffectPrefab, player.transform.position, Quaternion.identity);
        }
        
        // Try to trigger animation if there's an animator
        Animator animator = player.GetComponent<Animator>();
        if (animator != null)
        {
            // Try to trigger a hurt animation if the parameter exists
            foreach (AnimatorControllerParameter param in animator.parameters)
            {
                if (param.name == "IsHurt" || param.name == "Hurt")
                {
                    if (param.type == AnimatorControllerParameterType.Trigger)
                    {
                        animator.SetTrigger(param.name);
                    }
                    else if (param.type == AnimatorControllerParameterType.Bool)
                    {
                        animator.SetBool(param.name, true);
                        
                        // Set a timer to turn it off
                        StartCoroutine(ResetAnimationBool(animator, param.name, 0.5f));
                    }
                    break;
                }
            }
        }
    }
    
    // Coroutine to reset animation boolean parameters
    private System.Collections.IEnumerator ResetAnimationBool(Animator animator, string paramName, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        if (animator != null)
        {
            animator.SetBool(paramName, false);
        }
    }
    
    private void ResetCooldown()
    {
        cooldownActive = false;
    }
}