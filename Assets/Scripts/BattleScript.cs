using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class BattleScript : MonoBehaviour
{
    private BeastData EnemyBeastData;
    public GameObject EnemyBeast;
    public GameObject EnemyNameObject;
    private int currentHealth = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetEnemyBeast();
    }
    public void GetEnemyBeast() 
    {
        EnemyBeastData = RandomBeastSpawner.selectedBeast;

        // Set the enemy name
        TextMeshProUGUI enemyNameText = EnemyNameObject.GetComponent<TextMeshProUGUI>();
        enemyNameText.text = EnemyBeastData.beastName;

        // Apply visuals if components exist
        var sr = EnemyBeast.GetComponent<SpriteRenderer>();
        if (sr != null && EnemyBeastData.beastSprite != null)
            sr.sprite = EnemyBeastData.beastSprite;

        var anim = EnemyBeast.GetComponent<Animator>();
        if (anim != null && EnemyBeastData.beastIdleAnimation != null)
            anim.runtimeAnimatorController = EnemyBeastData.beastIdleAnimation;

        var audioSource = EnemyBeast.GetComponent<AudioSource>();
        if (audioSource != null && EnemyBeastData.SoundAffect != null)
        {
            audioSource.clip = EnemyBeastData.SoundAffect;
            audioSource.Play();
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, EnemyBeastData.health);
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }
    public void Die()
    {
        Debug.Log(EnemyBeastData.beastName + " has been defeated!");
        Destroy(gameObject, 4f);
    }
    public void run()
    {
        Debug.Log("You ran away!");
        SceneManager.LoadScene("BaseOpenWorld");
    }
}

