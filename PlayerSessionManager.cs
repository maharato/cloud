using UnityEngine;

public class PlayerSessionManager : MonoBehaviour
{
    public static PlayerSessionManager Instance { get; private set; }

    // current logged-in player data
    public int    PlayerID    { get; private set; }
    public string Username    { get; private set; }
    public string Email       { get; private set; }
    public bool   IsLoggedIn  { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetPlayer(UserResponse user)
    {
        PlayerID   = user.id;
        Username   = user.username;
        Email      = user.email;
        IsLoggedIn = true;

        // keep username available for GameSessionTracker
        if (GameSessionTracker.Instance != null)
            GameSessionTracker.Instance.PlayerName = user.username;

        Debug.Log($"[PlayerSession] Logged in as: {user.username} " +
                  $"(ID: {user.id})");
    }

    public void ClearSession()
    {
        PlayerID   = 0;
        Username   = "";
        Email      = "";
        IsLoggedIn = false;
        Debug.Log("[PlayerSession] Session cleared.");
    }
}