using UnityEngine;
using TMPro;
using System.Collections;
using Unity.Cinemachine;

public class TutorialBoard : MonoBehaviour
{
    [SerializeField] private GameObject tutorialPanel; // UI panel
    [SerializeField] private TextMeshProUGUI tutorialText; // text area
    [SerializeField] private string basicMessage = "TUTORIAL"; // default message
    [SerializeField] private string[] messages; // tutorial tips

    private int currentIndex = -1; // -1 means "basic message"
    private bool playerNearby = false;
    private bool isActive = false;
    void Start()
    {
        // Show the basic message at the start
        tutorialPanel.SetActive(true);
        tutorialText.text = basicMessage;
    }

    void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (!isActive)
            {
                // Player starts reading
                isActive = true;
                currentIndex = 0;
                ShowMessage();
            }
            else
            {
                // Go to next tip
                currentIndex++;
                if (currentIndex < messages.Length)
                {
                    ShowMessage();
                }
                else
                {
                    // Finished reading → go back to basic message
                    isActive = false;
                    currentIndex = -1;
                    tutorialText.text = basicMessage;
                }
            }
        }
    }

    private void ShowMessage()
    {
        tutorialText.text = messages[currentIndex];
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

            // Reset to basic message if the player leaves early
            if (isActive)
            {
                isActive = false;
                currentIndex = -1;
                tutorialText.text = basicMessage;
            }
        }
    }

}