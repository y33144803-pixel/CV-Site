namespace GitHubService.Options
{
    public class GitHubOptions
    {
        public const string GitHub = "GitHub";
        public string UserAgent { get; set; } = "CVSite-App";
        public string? AccessToken { get; set; }
        public string? UserName { get; set; }
    }
}