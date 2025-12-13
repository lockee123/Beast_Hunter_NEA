using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BattleScript : MonoBehaviour
{
    private BeastTeam playerBeastTeam;
    [SerializeField] public TMP_Text playerName;
    [SerializeField] private GameObject PlayerBeastObject;

    private BeastInstance enemyBeastInstance;
    [SerializeField] public GameObject EnemyBeast;
    [SerializeField] public TMP_Text enemyName;


    [SerializeField] public GameObject SelectionMenu;
    [SerializeField] public GameObject FightMenu;
  
    private int currentHealth = 5;
    public BeastInstance PlayerBeast;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerBeastTeam = BeastTeamManager.Instance.PlayerTeam;

        if (playerBeastTeam == null || playerBeastTeam.TeamList.Count == 0)
        {
            Debug.LogError("Player team not found! Did you register it before loading the scene?");
            return;
        }

        // Load the first beast from the team
        StartPlayerBeastData(0);

        // Load enemy from RandomBeastSpawner
        GetEnemyBeast();
    }
    public void GetEnemyBeast()
    {
        enemyBeastInstance = RandomBeastSpawner.enemyBeastInstance;

        if (enemyBeastInstance == null)
        {
            Debug.LogError("Enemy beast data is NULL. Spawner failed to assign.");
            return;
        }

        enemyName.text = enemyBeastInstance.Name + "  LVL: " + enemyBeastInstance.level;

        var sr = EnemyBeast.GetComponent<SpriteRenderer>();
        if (sr != null && enemyBeastInstance.beastSprite != null)
            sr.sprite = enemyBeastInstance.beastSprite;

        var anim = EnemyBeast.GetComponent<Animator>();
        if (anim != null && enemyBeastInstance.beastIdleAnimation != null)
            anim.runtimeAnimatorController = enemyBeastInstance.beastIdleAnimation;
    }
    public void StartPlayerBeastData(int teamposition)
    {
      
            if (teamposition < 0 || teamposition >= playerBeastTeam.TeamList.Count)
            {
                Debug.LogError("Invalid team position index.");
                return;
            }
            
            PlayerBeast = playerBeastTeam.TeamList[teamposition];

            // Set the player name
            playerName.text = PlayerBeast.Name + "  LVL: " + PlayerBeast.level;

            // Set the sprite
            var sr = PlayerBeastObject.GetComponent<SpriteRenderer>();
            if (sr != null && PlayerBeast.beastSprite != null)
                sr.sprite = PlayerBeast.beastSprite;

            // Idle animation
            var anim = PlayerBeastObject.GetComponent<Animator>();
            if (anim != null && PlayerBeast.beastIdleAnimation != null)
                anim.runtimeAnimatorController = PlayerBeast.beastIdleAnimation;

            // Sound effect
            var audioSource = PlayerBeastObject.GetComponent<AudioSource>();
            if (audioSource != null && PlayerBeast.SoundAffect != null)
            {
                audioSource.clip = PlayerBeast.SoundAffect;
                audioSource.Play();
            }       
    }
    public void Attack()
    {
        SelectionMenu.SetActive(false);
        FightMenu.SetActive(true);

        Button[] fightButtons = FightMenu.GetComponentsInChildren<Button>();

        string[] playerMoves = {
        PlayerBeast.move1.moveName,
        PlayerBeast.move2.moveName,
        PlayerBeast.move3.moveName,
        PlayerBeast.move4.moveName
        };

        for (int i = 0; i < fightButtons.Length && i < playerMoves.Length; i++)
        {
            TextMeshProUGUI text = fightButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
            {
                text.text = playerMoves[i];
            }
        }
    }

    public void TakeDamage(int damage,BeastInstance beast)
    {
        
        beast.health -= damage;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }
    public void Die()
    {
        Debug.Log(enemyBeastInstance.Name + " has been defeated!");
        Destroy(gameObject, 4f);
    }
    public void run()
    {
        Debug.Log("You ran away!");
        SceneManager.LoadScene("BaseOpenWorld");
    }
}

