using System.Collections;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialBeast : MonoBehaviour
{
    [SerializeField] private BeastList beastList;
    [SerializeField] private TMP_Text beastText;

    private BeastInstance newBeastInstance;
    public static BeastData selectedBeast;
    public static bool playerNearby = false;
    public static bool finishedTutorial = false;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Pick a random beast when the spawner is created
        int randomIndex = Random.Range(0, beastList.commonBeastList.Count);
        selectedBeast = beastList.commonBeastList[randomIndex];
        newBeastInstance = new BeastInstance(selectedBeast);
        

        // Initialize health from data
        int currentHealth = newBeastInstance.health;

        // Apply visuals if components exist
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null && newBeastInstance.beastSprite != null)
            sr.sprite = newBeastInstance.beastSprite;

        var anim = GetComponent<Animator>();
        if (anim != null && newBeastInstance.beastIdleAnimation != null)
            anim.runtimeAnimatorController = newBeastInstance.beastIdleAnimation;

        // Set beast name text
        if (beastText != null)
        {
            var offset = new Vector3(0, sr.bounds.size.y, 0);
            beastText.transform.position = transform.position + offset;
            beastText.text = newBeastInstance.Name + " is cautions. Press → to slowly pet it.";
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.RightArrow))
        {
            beastText.text = "The beast lets you capture it. Press E to capture.";
        }
        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            
            BeastTeamManager.Instance.PlayerTeam.AddBeast(newBeastInstance);
            
            
            // Remove beast from scene`
            var sr = GetComponent<SpriteRenderer>();
            var anim = GetComponent<Animator>();
            anim.runtimeAnimatorController = null;
            sr.sprite = null;
            if (beastText != null)
                StartCoroutine(captureSequence());
                finishedTutorial = true;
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
    private IEnumerator captureSequence()
    {
        beastText.text = "You captured a tamed " + newBeastInstance.Name + "!";
        yield return new WaitForSecondsRealtime(3f);
        beastText.text = "It has been added to your team.";
        yield return new WaitForSecondsRealtime(3f);
        beastText.text = "";
    }

}
