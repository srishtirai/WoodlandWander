using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;
public class SimpleGameManager : MonoBehaviour
{
    // UI References
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI orbsCollectedText;
    
    // Visual feedback for point deduction
    [SerializeField] private GameObject pointDeductionTextPrefab;
    [SerializeField] private AudioClip pointDeductionSound;
    [SerializeField] private float screenShakeDuration = 0.3f;
    [SerializeField] private float screenShakeIntensity = 0.3f;
    
    // Reference to camera for screen shake
    private Camera mainCamera;
    private Vector3 originalCameraPosition;
    private float shakeTimeRemaining = 0f;
    
    // Static instance for easy access
    public static SimpleGameManager Instance { get; private set; }
    
    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        // Get main camera reference
        mainCamera = Camera.main;
        if (mainCamera != null)
        {
            originalCameraPosition = mainCamera.transform.position;
        }
        
        // Initialize UI
        UpdateAllUI();
    }
    
    private void Update()
    {
        // Handle screen shake effect
        if (shakeTimeRemaining > 0)
        {
            shakeTimeRemaining -= Time.deltaTime;
            
            if (shakeTimeRemaining > 0 && mainCamera != null)
            {
                // Apply random shake
                Vector3 shakeOffset = Random.insideUnitSphere * screenShakeIntensity;
                mainCamera.transform.position = originalCameraPosition + shakeOffset;
            }
            else if (mainCamera != null)
            {
                // Reset camera position when shake is complete
                shakeTimeRemaining = 0f;
                mainCamera.transform.position = originalCameraPosition;
            }
        }
    }
    
    // Public method for updating all UI elements
    public void UpdateAllUI()
    {
        UpdateScoreUI();
        UpdateSpiritOrbUI();
    }
    
    // Called when player hits an obstacle - now just handles visual feedback
    public void ShowHitFeedback(int pointsDeducted, Vector3 position)
    {
        // Visual feedback
        ShowPointDeduction(pointsDeducted, position);
        
        // Audio feedback
        if (pointDeductionSound != null)
        {
            AudioSource.PlayClipAtPoint(pointDeductionSound, position);
        }
        
        // Screen shake effect
        StartScreenShake();
    }
    
    // Shows floating text with point deduction amount
    private void ShowPointDeduction(int amount, Vector3 position)
    {
        if (pointDeductionTextPrefab != null)
        {
            GameObject pointText = Instantiate(pointDeductionTextPrefab, position, Quaternion.identity);
            TextMeshPro textComponent = pointText.GetComponent<TextMeshPro>();
            
            if (textComponent != null)
            {
                textComponent.text = "-" + amount;
                textComponent.color = Color.red;
                
                // Destroy after animation completes
                Destroy(pointText, 1.5f);
            }
        }
    }
    
    // Initiates camera screen shake effect
    private void StartScreenShake()
    {
        if (mainCamera != null)
        {
            // Store original position if not already shaking
            if (shakeTimeRemaining <= 0)
            {
                originalCameraPosition = mainCamera.transform.position;
            }
            
            // Set shake timer
            shakeTimeRemaining = screenShakeDuration;
        }
    }
    
    private void UpdateScoreUI()
    {
        Debug.Log(scoreText);
        if (scoreText != null && CollectibleManager.Instance != null)
        {
            scoreText.text = "Score: " + CollectibleManager.Instance.GetTotalScore();
        }
    }
    
    private void UpdateSpiritOrbUI()
    {
        if (orbsCollectedText != null && CollectibleManager.Instance != null)
        {
            orbsCollectedText.text = "Orbs: " + CollectibleManager.Instance.GetTotalOrbsCollected() + "/3";
        }
    }
    
    // Called when scene changes
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(DelayedFindReferences());
        // Reset camera reference for the new scene
        mainCamera = Camera.main;
        if (mainCamera != null)
        {
            originalCameraPosition = mainCamera.transform.position;
        }
        
        // Update UI for the new scene
        UpdateAllUI();
    }

    private IEnumerator DelayedFindReferences()
    {
        // Wait for the end of the frame to ensure all objects are initialized
        yield return new WaitForEndOfFrame();
        
        FindUIReferences();
        UpdateAllUI();
        
        // Add debug logs
        Debug.Log("After delay - scoreText reference: " + (scoreText != null ? "Found" : "Not found"));
    }

    private void FindUIReferences()
    {
        // Find UI elements by tag or name
        if (scoreText == null)
            scoreText = GameObject.FindWithTag("ScoreText")?.GetComponent<TextMeshProUGUI>();
        

        if (orbsCollectedText == null)
            orbsCollectedText = GameObject.FindWithTag("OrbsCollectedText")?.GetComponent<TextMeshProUGUI>();
        
        // Debug logs to verify references are found
        Debug.Log("scoreText: " + (scoreText != null ? "Found" : "Not found"));
        Debug.Log("orbsCollectedText: " + (orbsCollectedText != null ? "Found" : "Not found"));
    }
}