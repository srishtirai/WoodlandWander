using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class CollectibleManager : MonoBehaviour
{
    [System.Serializable]
    public class OrbData
    {
        public string orbName;
        public bool isCollected;
    }

    // Singleton pattern
    public static CollectibleManager Instance { get; private set; }

    [Header("Collectible Tracking")]
    [SerializeField] private int redGemsCollected;
    [SerializeField] private int purpleGemsCollected;
    [SerializeField] private int coinsCollected;

    [SerializeField] private int orbsCollected;
    [SerializeField] private int totalScore;

    [Header("Scene References")]
    [SerializeField] private string winSceneName = "WinScene";
    [SerializeField] private string failSceneName = "FailScene";

    [Header("Audio")]
    [SerializeField] private AudioClip coinSound;
    [SerializeField] private AudioClip gemSound;
    [SerializeField] private AudioClip orbSound;
    [SerializeField] private AudioClip obstacleHitSound;
    
    private AudioSource audioSource;

    private void Awake()
    {
        // Singleton setup
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void OnEnable()
    {
        // Find all collectibles in the scene and subscribe to their events
        SubscribeToAllCollectibles();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        // Find all collectibles and unsubscribe
        UnsubscribeFromAllCollectibles();
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Find new collectibles when a new scene is loaded
        SubscribeToAllCollectibles();
    }

    // Call this when a new scene loads to find new collectibles
    public void SubscribeToAllCollectibles()
    {
        Collectible[] collectibles = FindObjectsByType<Collectible>(FindObjectsSortMode.None);
        Debug.Log($"Found {collectibles.Length} collectibles in the scene");
        foreach (Collectible collectible in collectibles)
        {
            collectible.OnCollected.RemoveListener(HandleCollectibleCollection);
            collectible.OnCollected.AddListener(HandleCollectibleCollection);
        }
    }

    private void UnsubscribeFromAllCollectibles()
    {
        Collectible[] collectibles = FindObjectsByType<Collectible>(FindObjectsSortMode.None);
        foreach (Collectible collectible in collectibles)
        {
            collectible.OnCollected.RemoveListener(HandleCollectibleCollection);
        }
    }

    // Handle collectible collection from the Collectible script's event
    private void HandleCollectibleCollection(Collectible.CollectibleType type, int value, Vector3 position)
    {
        switch (type)
        {
            case Collectible.CollectibleType.Coin:
                coinsCollected++;
                totalScore += value;
                PlaySound(coinSound);
                break;
                
            case Collectible.CollectibleType.Gem:
                // Determine if red or purple gem based on value
                if (value == 20)
                {
                    purpleGemsCollected++;
                }
                else if (value == 30)
                {
                    redGemsCollected++;
                }
                totalScore += value;
                PlaySound(gemSound);
                break;
                
            case Collectible.CollectibleType.SpiritOrb:
                orbsCollected++;
                totalScore += 100;
                PlaySound(orbSound);
                break;
        }
        
        // Notify SimpleGameManager to update UI
        if (SimpleGameManager.Instance != null)
        {
            SimpleGameManager.Instance.UpdateAllUI();
        }
    }

    // For obstacles or other point-losing events
    public void HitObstacle(int pointsLost = 10)
    {
        totalScore = Mathf.Max(0, totalScore - pointsLost);
        PlaySound(obstacleHitSound);
        
        // Check for game over condition
        if (totalScore <= 0)
        {
            PrepareFailScene();
            SceneManager.LoadScene(failSceneName);
        }
        
        // Notify SimpleGameManager to update UI
        if (SimpleGameManager.Instance != null)
        {
            SimpleGameManager.Instance.UpdateAllUI();
        }
    }

    public bool AreAllOrbsCollected()
    {
        return orbsCollected == 3;
    }

    public int GetTotalScore()
    {
        return totalScore;
    }

    public int GetTotalGemsCollected()
    {
        return redGemsCollected + purpleGemsCollected;
    }

    public int GetCoinsCollected()
    {
        return coinsCollected;
    }

    public int GetTotalItemsCollected() {
        return GetTotalGemsCollected()+GetCoinsCollected();
    }

    public int GetTotalOrbsCollected()
    {
        return orbsCollected;
    }
    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void ResetGame()
    {
        redGemsCollected = 0;
        purpleGemsCollected = 0;
        coinsCollected = 0;
        totalScore = 0;
        orbsCollected = 0;
        
        // Notify SimpleGameManager to update UI
        if (SimpleGameManager.Instance != null)
        {
            SimpleGameManager.Instance.UpdateAllUI();
        }
    }
    
    // Call this when player completes a level to load win/fail scene
    public void CompleteLevel()
    {
        if (AreAllOrbsCollected())
        {
            PrepareWinScene();
            SceneManager.LoadScene(winSceneName);
        }
        else
        {
            PrepareFailScene();
            SceneManager.LoadScene(failSceneName);
        }
    }
    
    private void PrepareWinScene()
    {
        // Save data for the win scene
        PlayerPrefs.SetInt("FinalScore", totalScore);
        PlayerPrefs.SetInt("ItemsCollected", GetTotalItemsCollected());
        PlayerPrefs.SetInt("AllSpiritOrbsCollected", 1);
    }
    
    private void PrepareFailScene()
    {
        // Save data for the fail scene
        PlayerPrefs.SetInt("FinalScore", totalScore);
        PlayerPrefs.SetInt("ItemsCollected", GetTotalItemsCollected());
        PlayerPrefs.SetInt("AllSpiritOrbsCollected", AreAllOrbsCollected() ? 1 : 0);
    }
}