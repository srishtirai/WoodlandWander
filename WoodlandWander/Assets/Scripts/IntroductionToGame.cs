using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroductionToGame : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "WillowWander";
    [SerializeField] private float transitionDelay = 0.5f;
    
    // Update is called once per frame
    void Update()
    {
        // Check if Enter key is pressed
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            StartCoroutine(LoadGameScene());
        }
        
        // Optional: Allow skipping with Escape key too
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            StartCoroutine(LoadGameScene());
        }
    }
    
    private System.Collections.IEnumerator LoadGameScene()
    {
        // You could add fade out effects here
        
        // Optional delay before loading the next scene
        yield return new WaitForSeconds(transitionDelay);
        
        // Load the game scene
        SceneManager.LoadScene(gameSceneName);
    }
}