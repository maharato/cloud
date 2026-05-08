using System;

// ── Request Bodies ────────────────────────────────────────────
[Serializable]
public class UserRegisterRequest
{
    public string username;
    public string email;
    public string password;
}

[Serializable]
public class UserLoginRequest
{
    public string username;
    public string password;
}

[Serializable]
public class ProgressUpdateRequest
{
    public int loops;
}

[Serializable]
public class StoryChoiceRequest
{
    public string story_state;
    public string ending;
    public bool is_finished;
}

// ── Responses ─────────────────────────────────────────────────
[Serializable]
public class UserResponse
{
    public int id;
    public string username;
    public string email;
    public int loops;
    public string story_state;
    public string ending;
    public bool is_finished;
}

[Serializable]
public class LeaderboardEntry
{
    public int id;
    public string username;
    public int loops;
    public string story_state;
    public string ending;
    public bool is_finished;
}

[Serializable]
public class LeaderboardResponse
{
    public LeaderboardEntry[] entries;
}

[Serializable]
public class StoryProgressResponse
{
    public int id;
    public string username;
    public int loops;
    public string story_state;
    public string ending;
    public bool is_finished;
}

// ── Story State Constants ─────────────────────────────────────
// use these strings when calling StoryChoice endpoint
public static class StoryState
{
    public const string Looping   = "looping";
    public const string Confessed = "confessed";
    public const string Denied    = "denied";
}

public static class EndingType
{
    public const string Acceptance = "confessed";
    public const string Denial     = "denied";
    public const string None       = "";
}