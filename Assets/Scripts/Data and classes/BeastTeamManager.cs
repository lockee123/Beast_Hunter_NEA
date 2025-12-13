using UnityEngine;

public class BeastTeamManager : MonoBehaviour
{
    public static BeastTeamManager Instance;

    public BeastTeam PlayerTeam; // Reference to the player's BeastTeam component

    void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Set the player's beast team before changing scenes
    public void RegisterPlayerTeam(BeastTeam team)
    {
        PlayerTeam = team;
    }
}
