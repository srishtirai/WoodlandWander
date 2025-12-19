using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GuardianTree : MonoBehaviour
{
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private GameObject sparkleEffect;
    
    private bool playerInRange = false;
    
    private void Start()
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }
        
        if (sparkleEffect != null)
        {
            sparkleEffect.SetActive(false);
        }
        
    }
    
    private void Update()
    {
        if (playerInRange)
        {
            CollectibleManager.Instance.CompleteLevel();
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            
            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(true);
            }
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            
            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(false);
            }
        }
    }
}