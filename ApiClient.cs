using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
using System;

public class ApiClient : MonoBehaviour
{
    public static ApiClient Instance { get; private set; }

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

    // ── Health Check ──────────────────────────────────────────
    public void CheckHealth(Action<bool> onResult)
    {
        StartCoroutine(GetRequest(
            ApiConfig.HealthCheck,
            (success, json) => onResult?.Invoke(success)
        ));
    }

    // ── Auth ──────────────────────────────────────────────────
    public void Register(
        string username,
        string email,
        string password,
        Action<UserResponse> onSuccess,
        Action<string> onError)
    {
        var body = new UserRegisterRequest
        {
            username = username,
            email = email,
            password = password
        };

        StartCoroutine(PostRequest(
            ApiConfig.Register,
            JsonUtility.ToJson(body),
            (success, json) =>
            {
                if (success)
                    onSuccess?.Invoke(
                        JsonUtility.FromJson<UserResponse>(json)
                    );
                else
                    onError?.Invoke(json);
            }
        ));
    }

    public void Login(
        string username,
        string password,
        Action<UserResponse> onSuccess,
        Action<string> onError)
    {
        var body = new UserLoginRequest
        {
            username = username,
            password = password
        };

        StartCoroutine(PostRequest(
            ApiConfig.Login,
            JsonUtility.ToJson(body),
            (success, json) =>
            {
                if (success)
                    onSuccess?.Invoke(
                        JsonUtility.FromJson<UserResponse>(json)
                    );
                else
                    onError?.Invoke(json);
            }
        ));
    }

    // ── Player ────────────────────────────────────────────────
    public void GetProfile(
        int playerId,
        Action<UserResponse> onSuccess,
        Action<string> onError)
    {
        StartCoroutine(GetRequest(
            ApiConfig.PlayerProfile + playerId,
            (success, json) =>
            {
                if (success)
                    onSuccess?.Invoke(
                        JsonUtility.FromJson<UserResponse>(json)
                    );
                else
                    onError?.Invoke(json);
            }
        ));
    }

    public void UpdateProgress(
        int playerId,
        int loops,
        Action<UserResponse> onSuccess,
        Action<string> onError)
    {
        var body = new ProgressUpdateRequest { loops = loops };

        StartCoroutine(PutRequest(
            string.Format(ApiConfig.PlayerProgress, playerId),
            JsonUtility.ToJson(body),
            (success, json) =>
            {
                if (success)
                    onSuccess?.Invoke(
                        JsonUtility.FromJson<UserResponse>(json)
                    );
                else
                    onError?.Invoke(json);
            }
        ));
    }

    // ── Leaderboard ───────────────────────────────────────────
    public void GetLeaderboard(
        int limit,
        Action<LeaderboardEntry[]> onSuccess,
        Action<string> onError)
    {
        string url = string.Format(ApiConfig.Leaderboard, limit);

        StartCoroutine(GetRequest(
            url,
            (success, json) =>
            {
                if (success)
                {
                    // UnityEngine.JsonUtility doesn't support
                    // root-level arrays — wrap it first
                    string wrapped = $"{{\"entries\":{json}}}";
                    LeaderboardResponse response =
                        JsonUtility.FromJson<LeaderboardResponse>(wrapped);
                    onSuccess?.Invoke(response.entries);
                }
                else
                    onError?.Invoke(json);
            }
        ));
    }

    // ── Story ─────────────────────────────────────────────────
    public void GetStoryProgress(
        int playerId,
        Action<StoryProgressResponse> onSuccess,
        Action<string> onError)
    {
        StartCoroutine(GetRequest(
            ApiConfig.StoryProgress + playerId,
            (success, json) =>
            {
                if (success)
                    onSuccess?.Invoke(
                        JsonUtility.FromJson<StoryProgressResponse>(json)
                    );
                else
                    onError?.Invoke(json);
            }
        ));
    }

    public void SaveStoryChoice(
    int playerId,
    string storyState,
    string ending,
    bool isFinished,
    Action<StoryProgressResponse> onSuccess,
    Action<string> onError)
    {
        // build JSON manually to avoid JsonUtility bool serialization bug
        string json = $"{{\"story_state\":\"{storyState}\"," +
                        $"\"ending\":\"{ending}\"," +
                        $"\"is_finished\":{(isFinished ? "true" : "false")}}}";

        StartCoroutine(PutRequest(
            string.Format(ApiConfig.StoryChoice, playerId),
            json,
            (success, responseJson) =>
            {
                if (success)
                    onSuccess?.Invoke(
                        JsonUtility.FromJson<StoryProgressResponse>(responseJson)
                    );
                else
                    onError?.Invoke(responseJson);
            }
        ));
    }
    // ── HTTP Helpers ──────────────────────────────────────────
    private IEnumerator GetRequest(
        string url,
        Action<bool, string> callback)
    {
        using (UnityWebRequest req = UnityWebRequest.Get(url))
        {
            req.SetRequestHeader("Content-Type", "application/json");
            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
                callback(true, req.downloadHandler.text);
            else
            {
                Debug.LogWarning(
                    $"[ApiClient] GET {url} failed: " +
                    $"{req.responseCode} {req.downloadHandler.text}"
                );
                callback(false, req.downloadHandler.text);
            }
        }
    }

    private IEnumerator PostRequest(
        string url,
        string json,
        Action<bool, string> callback)
    {
        byte[] body = Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest req = new UnityWebRequest(url, "POST"))
        {
            req.uploadHandler = new UploadHandlerRaw(body);
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");

            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
                callback(true, req.downloadHandler.text);
            else
            {
                Debug.LogWarning(
                    $"[ApiClient] POST {url} failed: " +
                    $"{req.responseCode} {req.downloadHandler.text}"
                );
                callback(false, req.downloadHandler.text);
            }
        }
    }

    private IEnumerator PutRequest(
        string url,
        string json,
        Action<bool, string> callback)
    {
        byte[] body = Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest req = new UnityWebRequest(url, "PUT"))
        {
            req.uploadHandler = new UploadHandlerRaw(body);
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");

            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
                callback(true, req.downloadHandler.text);
            else
            {
                Debug.LogWarning(
                    $"[ApiClient] PUT {url} failed: " +
                    $"{req.responseCode} {req.downloadHandler.text}"
                );
                callback(false, req.downloadHandler.text);
            }
        }
    }
}