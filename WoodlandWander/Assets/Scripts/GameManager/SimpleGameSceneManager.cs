using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SimpleGameSceneManager : MonoBehaviour
{
    [Header("Scene Configuration")]
    [SerializeField] private bool isWinScene = true;
    
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI mainText;
    [SerializeField] private GameObject retryButton;
    
    [Header("Effects")]
    [SerializeField] private ParticleSystem confettiParticles;
    [SerializeField] private AudioClip sceneSound;

    [SerializeField] private string introScreen = "IntroductionScreen";
    
    // Game stats
    private int finalScore;
    private int itemsCollected;

    private int areAllOrbsCollected;
    
    // Win scene formatted text
    private string winSceneText = @"<align=""center""><color=#FFD700><size=60><b>Game Completed! You Won!</b></size></color></align>

<align=""center""><color=#A0D6B4><size=40><b>All orbs collected - you saved the forest!</b></size></color></align>

<align=""center""><color=#8B4513><size=30>Final Score: {0}</size></color></align>

<align=""center""><color=#8B4513><size=30>Coins and gems Collected: {1}</size></color></align>

<align=""center""><color=#A0D6B4><size=25><b>The Guardian Tree welcomes you as a true protector of the woodland!</b></size></color></align>";

    // Fail scene formatted text
    private string failSceneText = @"<align=""center""><color=#FF6347><size=60><b>Oops!</b></size></color></align>

<align=""center""><color=#A0D6B4><size=40><b>You didn't collect all orbs!</b></size></color></align>

<align=""center""><color=#8B4513><size=30>Final Score: {0}</size></color></align>

<align=""center""><color=#8B4513><size=30>Coins and gems Collected: {1}</size></color></align>

<align=""center""><color=#A0D6B4><size=25><b>The Guardian Tree needs all magical orbs to be awakened.</b></size></color></align>";
    
    // References
    private AudioSource audioSource;
    
    void Awake()
    {
        // Get or add audio source component
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
            
        // Configure button click event
        if (retryButton != null)
            retryButton.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(RestartGame);
    }
    
    void Start()
    {
        // Retrieve level data from PlayerPrefs
        finalScore = PlayerPrefs.GetInt("FinalScore", 0);
        itemsCollected = PlayerPrefs.GetInt("ItemsCollected", 0);
        areAllOrbsCollected = PlayerPrefs.GetInt("AllSpiritOrbsCollected", 0);

        isWinScene = areAllOrbsCollected == 1;
        
        // Set up the appropriate scene
        if (isWinScene)
            SetupWinScene();
        else
            SetupFailScene();
            
        // Play sound
        if (sceneSound != null && audioSource != null)
            audioSource.PlayOneShot(sceneSound);

        Button retryButton = GameObject.FindFirstObjectByType<Button>();
        if (retryButton != null)
        {
            retryButton.onClick.AddListener(RestartGame);
        }
    }
    
    private void SetupWinScene()
    {
        // Start confetti particles if available
        if (confettiParticles != null)
            confettiParticles.Play();
            
        // Set formatted text with score and gems values
        mainText.text = string.Format(winSceneText, finalScore, itemsCollected);
    }
    
    private void SetupFailScene()
    {
        // Check fail reason to adjust message if needed
        string formattedText = failSceneText;
        if (finalScore < 0)
        {
            // Replace the default reason with points-related reason
            formattedText = formattedText.Replace("You didn't collect all orbs!", "Your points went below 0!");
        }
        
        // Set formatted text with score and gems values
        mainText.text = string.Format(formattedText, finalScore, itemsCollected);
    }
    
    public void RestartGame()
    {
        if (CollectibleManager.Instance != null)
        {
            CollectibleManager.Instance.ResetGame();
        }
        
        // Reset player stats
        PlayerPrefs.SetInt("FinalScore", 0);
        PlayerPrefs.SetInt("ItemsCollected", 0);
        PlayerPrefs.SetInt("AllSpiritOrbsCollected", 0);
        
        // Load the first level
        SceneManager.LoadScene(introScreen);
    }

}