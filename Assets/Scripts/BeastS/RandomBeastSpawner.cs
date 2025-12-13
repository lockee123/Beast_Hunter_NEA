using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class RandomBeastSpawner : MonoBehaviour
{
    [SerializeField] private BeastList beastList;
    [SerializeField] private TMP_Text beastText;
    public static BeastInstance enemyBeastInstance;

    private bool playerNearby = false;

    //Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Pick a random beast when the spawner is created
        int randomIndex = Random.Range(0, beastList.commonBeastList.Count);
        
        enemyBeastInstance = new BeastInstance(beastList.commonBeastList[randomIndex]);

        // Initialize health from data
        int currentHealth = enemyBeastInstance.health;

        // Apply visuals if components exist
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null && enemyBeastInstance.beastSprite != null)
        {
            sr.sprite = enemyBeastInstance.beastSprite;
        }

        var anim = GetComponent<Animator>();
        if (anim != null && enemyBeastInstance.beastIdleAnimation != null)
        {
        anim.runtimeAnimatorController = enemyBeastInstance.beastIdleAnimation;
        
        // Set beast name text
        if (beastText != null)
        {
            var offset = new Vector3(0, sr.bounds.size.y, 0);
            beastText.transform.position = transform.position + offset;
            beastText.text = enemyBeastInstance.Name;
        }
    }
}

    // Update is called once per frame
    void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            float playerX = GameObject.FindWithTag("Player").transform.position.x;
            float playerY = GameObject.FindWithTag("Player").transform.position.y;

            BeastTeam playerTeam = GameObject.FindWithTag("Player").GetComponent<BeastTeam>();

            BeastTeamManager.Instance.RegisterPlayerTeam(playerTeam);

            GameObject playerObject = GameObject.FindWithTag("Player");
            
            SpriteRenderer playerSR = playerObject.GetComponent<SpriteRenderer>();
            
            if (playerObject != null)
            {
                playerSR.enabled = false;
            }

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
