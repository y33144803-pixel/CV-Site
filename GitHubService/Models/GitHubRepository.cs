using System;
using System.Collections.Generic;

namespace GitHubService.Models
{
    public class GitHubRepository
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? FullName { get; set; }
        public string? Description { get; set; }
        public string? HtmlUrl { get; set; }
        public string? Language { get; set; }
        public int StargazersCount { get; set; }
        public int ForksCount { get; set; }
        public int OpenIssuesCount { get; set; }
        public int PullRequestsCount { get; set; }
        public DateTime? LastPush { get; set; }
        public Dictionary<string, long> Languages { get; set; } = new();
    }
}