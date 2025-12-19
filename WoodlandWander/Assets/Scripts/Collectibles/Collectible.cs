using UnityEngine;
using UnityEngine.Events;

public class Collectible : MonoBehaviour
{
    [Header("Collectible Settings")]
    [SerializeField] private CollectibleType type = CollectibleType.Coin;
    [SerializeField] private int value = 10;
    [SerializeField] private bool autoCollect = true;
    [SerializeField] private int orbIndex = 0; // Only used if type is SpiritOrb
    
    [Header("Audio")]
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private float soundVolume = 0.7f;
    
    [Header("Visual Effects")]
    [SerializeField] private GameObject collectEffect;
    
    // Event that can be subscribed to by external scripts
    [HideInInspector] public UnityEvent<CollectibleType, int, Vector3> OnCollected;
    
    // Internal variables
    private bool collected = false;
    private PulsingCollectible pulsingEffect;
    
    // Enum for collectible types
    public enum CollectibleType
    {
        Coin,
        Gem,
        SpiritOrb
    }
    
    private void Awake()
    {
        // Initialize the event if it's null
        if (OnCollected == null)
            OnCollected = new UnityEvent<CollectibleType, int, Vector3>();
            
        // Get reference to the pulsing script if attached
        pulsingEffect = GetComponent<PulsingCollectible>();
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        
        // Check if collision is with player
        if (other.CompareTag("Player") && autoCollect)
        {
            Collect();
        }
    }
    
    // Public method for manual collection
    public void Collect()
    {
        if (collected) return;
        collected = true;
        
        // Stop the pulsing effect if it exists
        if (pulsingEffect != null)
        {
            pulsingEffect.StopAnimation();
        }
        
        // Spawn collection effect if available
        if (collectEffect != null)
        {
            Instantiate(collectEffect, transform.position, Quaternion.identity);
        }
        
        // Play sound if available
        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position, soundVolume);
        }
        
        // Invoke the collection event with all necessary information
        // This will be captured by whatever manager script you have
        OnCollected.Invoke(type, type == CollectibleType.SpiritOrb ? orbIndex : value, transform.position);
        
        // Hide the collectible immediately (vanish from view)
        GetComponent<Renderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;
        
        // Destroy after a delay (to allow effects/sounds to finish)
        Destroy(gameObject, 1f);
    }
    
    // Public getter for the value
    public int GetValue()
    {
        return value;
    }
    
    // Public getter for the type
    public CollectibleType GetCollectibleType()
    {
        return type;
    }
    
    // Public getter for the orb index
    public int GetOrbIndex()
    {
        return orbIndex;
    }
}