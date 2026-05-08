public static class ApiConfig
{
    // change this to your deployed URL when you go live
    public const string BaseURL = "http://13.60.97.83:8000";

    public const string Register         = BaseURL + "/auth/register";
    public const string Login            = BaseURL + "/auth/login";
    public const string PlayerProfile    = BaseURL + "/player/";
    public const string PlayerProgress   = BaseURL + "/player/{0}/progress";
    public const string Leaderboard      = BaseURL + "/leaderboard?limit={0}";
    public const string StoryProgress    = BaseURL + "/story/";
    public const string StoryChoice      = BaseURL + "/story/{0}/choice";
    public const string HealthCheck      = BaseURL + "/";
}