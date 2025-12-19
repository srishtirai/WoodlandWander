using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip walkClip;
    public AudioClip landClip;

    [Header("Settings")]
    public float walkVolume = 0.3f;
    public float landVolume = 0.4f;

    private AudioSource walkAudioSource;
    private AudioSource landAudioSource;
    private Rigidbody2D rb;
    private bool wasGrounded;

    void Start()
    {
        AudioSource[] audioSources = GetComponents<AudioSource>();
        if (audioSources.Length < 2)
        {
            Debug.LogError("Player needs two AudioSources! One for walk, one for land.");
            return;
        }

        walkAudioSource = audioSources[0];
        landAudioSource = audioSources[1];

        walkAudioSource.clip = walkClip;
        walkAudioSource.volume = walkVolume;
        walkAudioSource.loop = true;

        rb = GetComponent<Rigidbody2D>();
        wasGrounded = IsGrounded();
    }

    void Update()
    {
        bool isGrounded = IsGrounded();
        float horizontal = Input.GetAxisRaw("Horizontal");

        // WALK SOUND
        if (isGrounded && Mathf.Abs(horizontal) > 0.1f)
        {
            if (!walkAudioSource.isPlaying)
                walkAudioSource.Play();
        }
        else
        {
            if (walkAudioSource.isPlaying)
                walkAudioSource.Stop();
        }

        // LAND SOUND
        if (!wasGrounded && isGrounded)
        {
            landAudioSource.PlayOneShot(landClip, landVolume);
        }

        wasGrounded = isGrounded;
    }

    bool IsGrounded()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 0.2f, LayerMask.GetMask("Ground"));
        return hit.collider != null;
    }
}
