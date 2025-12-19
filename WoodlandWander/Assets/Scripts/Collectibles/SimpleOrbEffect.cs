using UnityEngine;

public class SimpleOrbEffect : MonoBehaviour 
{
    private SpriteRenderer spriteRenderer;
    public Color normalColor = Color.white;
    public Color collectionColor = Color.yellow;
    public float glowDuration = 0.5f;
    
    void Start() 
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = normalColor;
    }
    
    public void Collect() 
    {
        // Flash the sprite bright
        spriteRenderer.color = collectionColor;
        
        // Destroy after effect
        Destroy(gameObject, glowDuration);
    }
}