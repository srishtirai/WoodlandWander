using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreFailChecker : MonoBehaviour
{
    [SerializeField] private string failSceneName = "FailScene";
    [SerializeField] private int minimumScoreThreshold = 0;
    
    private bool gameHasStarted = false;
    private float gameStartDelay = 1.5f; // Delay before checking scores
    
    private void Start()
    {
        // Add delay before starting to check scores
        Invoke("EnableScoreChecking", gameStartDelay);
    }
    
    private void EnableScoreChecking()
    {
        gameHasStarted = true;
    }
    
    private void Update()
    {
        // Only check score if game has properly started
        if (gameHasStarted && 
            CollectibleManager.Instance != null && 
            CollectibleManager.Instance.GetTotalScore() < minimumScoreThreshold)
        {
            Debug.Log("Player score has dropped below threshold! Game over.");
            SceneManager.LoadScene(failSceneName);
        }
    }
}