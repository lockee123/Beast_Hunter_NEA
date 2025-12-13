using UnityEngine;

public class BreakableBarriers : MonoBehaviour
{
    [SerializeField] ParticleSystem particles;
    [SerializeField] AudioSource breakSound;
    
    private bool playerNearby = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.E) && TutorialBeast.finishedTutorial)
        {
            // Play break sound
            if (breakSound != null)
            {
                breakSound.Play();
            }
            // Play particle effect
            if (particles != null)
            {
                particles.Play();
            }
            // Destroy barrier after a short delay to allow sound and particles to play
            Destroy(gameObject, 0.5f);
        }
        else if (playerNearby && Input.GetKeyDown(KeyCode.E) && !TutorialBeast.finishedTutorial)
        {
            // Prompt player to finish tutorial first
            Debug.Log("You must complete the tutorial before breaking barriers!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("collion detected");
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }
}
