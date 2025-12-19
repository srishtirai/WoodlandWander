using UnityEngine;
using System.Collections.Generic;

public class BackgroundTiler : MonoBehaviour
{
    // Change this line to find player automatically
    private GameObject player;
    public GameObject backgroundPrefab; // Use a prefab of your background
    public int segmentsAhead = 2; // How many segments to show ahead
    public int segmentsBehind = 0; // Start with 0 behind (only ahead)
    
    private float segmentWidth;
    private Dictionary<int, GameObject> activeSegments = new Dictionary<int, GameObject>();
    
    // Add this line:
    private int maxSegments = 10; // Limit to prevent excessive object creation
    
    void Start()
    {

        // Add this code:
        if (backgroundPrefab == null)
        {
            Debug.LogError("Background prefab not assigned! Please assign a prefab in the inspector.");
            this.enabled = false; // Disable script if prefab missing
            return;
        }
        
        // Find player automatically
        player = GameObject.FindGameObjectWithTag("Player");
        
        if (player == null)
        {
            Debug.LogError("Player not found! Make sure your player has the 'Player' tag assigned.");
            return;
        }
        
        // Get the segment width from the prefab's sprite renderer
        segmentWidth = backgroundPrefab.GetComponent<SpriteRenderer>().bounds.size.x;
        
        // Initial setup of segments
        UpdateSegments();
    }
    
    // Rest of your code remains the same
    void Update()
    {
        // Check if we need to update segments
        UpdateSegments();
    }
    
    void UpdateSegments()
    {
        // Add this code:
        if (player == null)
        {
            Debug.LogWarning("Player reference lost. Attempting to find again.");
            player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                return; // Skip this update if player still not found
            }
        }
        
        // Calculate which segment the player is in
        int currentSegment = Mathf.FloorToInt(player.transform.position.x / segmentWidth);
        
        // Create a list to track segments that need to be removed
        List<int> segmentsToRemove = new List<int>();
        
        // Check which existing segments are now out of range
        foreach (var segment in activeSegments)
        {
            if (segment.Key < currentSegment - segmentsBehind || 
                segment.Key > currentSegment + segmentsAhead)
            {
                segmentsToRemove.Add(segment.Key);
            }
        }
        
        // Remove out-of-range segments
        foreach (int key in segmentsToRemove)
        {
            Destroy(activeSegments[key]);
            activeSegments.Remove(key);
        }
        
        // Add new segments that are now in range
        for (int i = currentSegment - segmentsBehind; i <= currentSegment + segmentsAhead; i++)
        {
            if (!activeSegments.ContainsKey(i))
            {
                float xPos = i * segmentWidth;
                GameObject newSegment = Instantiate(backgroundPrefab, 
                    new Vector3(xPos, backgroundPrefab.transform.position.y, backgroundPrefab.transform.position.z), 
                    Quaternion.identity);
                activeSegments.Add(i, newSegment);
                
                // Add this code:
                if (activeSegments.Count > maxSegments)
                {
                    Debug.LogWarning("Too many background segments created. Limiting to prevent issues.");
                    break; // Exit loop if too many segments
                }
            }
        }
    }
}