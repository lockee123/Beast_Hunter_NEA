using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject settingsMenu; // Settings Menu GameObject

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (settingsMenu.activeSelf)
            {
                settingsMenu.SetActive(false);
                Time.timeScale = 1f; // Resume the game
                AudioListener.pause = false;
            }
            else
            {
                settingsMenu.SetActive(true);
                Time.timeScale = 0f; // Pause the game
                AudioListener.pause = true;
            }
        }
    }
    public void Settings()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Settings");
    }
    public void ResumeGame()
    {
        settingsMenu.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = true;
    }
}
