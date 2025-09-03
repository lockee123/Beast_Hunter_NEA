using UnityEngine;

public class MainMenu_to_MainWorld : MonoBehaviour
{
    private string sceneName = "BaseOpenWorld";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public void LoadNewGame(string sceneName)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }
    
}
