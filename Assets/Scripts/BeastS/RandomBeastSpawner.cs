using UnityEngine;
using UnityEngine.SceneManagement;

public class RandomBeastSpawner : MonoBehaviour
{
    public BeastData[] beastList;

    public static BeastData selectedBeast;
    
    private bool playerNearby = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Pick a random beast when the spawner is created
        int randomIndex = Random.Range(0, beastList.Length); 
        selectedBeast = beastList[randomIndex];;
        BeastData beastData = selectedBeast;
        
        // Initialize health from data
        int currentHealth = beastData.health;

        // Apply visuals if components exist
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null && beastData.beastSprite != null)
            sr.sprite = beastData.beastSprite;

        var anim = GetComponent<Animator>();
        if (anim != null && beastData.beastIdleAnimation != null)
            anim.runtimeAnimatorController = beastData.beastIdleAnimation;
    }

    // Update is called once per frame
    void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            float playerX = GameObject.FindWithTag("Player").transform.position.x;
            float playerY = GameObject.FindWithTag("Player").transform.position.y;
            
            // Transition to battle scene
            SceneManager.LoadScene("BattleScene");
            
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }
}
