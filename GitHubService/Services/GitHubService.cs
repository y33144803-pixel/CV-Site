using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GitHubService.Interfaces;
using GitHubService.Models;
using GitHubService.Options;
using Microsoft.Extensions.Options;
using Octokit;

namespace GitHubService.Services
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _gitHubClient;
        private readonly GitHubOptions _options;

        public GitHubService(IOptions<GitHubOptions> options)
        {
            _options = options.Value;
            _gitHubClient = new GitHubClient(new ProductHeaderValue(_options.UserAgent))
            {
                Credentials = new Credentials(_options.AccessToken)
            };
        }

        public async Task<IEnumerable<GitHubRepository>> GetPortfolioAsync()
        {
            var repositories = await _gitHubClient.Repository.GetAllForCurrent();
            var result = new List<GitHubRepository>();

            foreach (var repo in repositories)
            {
                if (repo.Fork) continue;

                var languages = await _gitHubClient.Repository.GetAllLanguages(repo.Owner.Login, repo.Name);
                var pullRequests = await _gitHubClient.PullRequest.GetAllForRepository(repo.Id);

                result.Add(new GitHubRepository
                {
                    Id = repo.Id,
                    Name = repo.Name,
                    FullName = repo.FullName,
                    Description = repo.Description,
                    HtmlUrl = repo.HtmlUrl,
                    Language = repo.Language,
                    StargazersCount = repo.StargazersCount,
                    ForksCount = repo.ForksCount,
                    OpenIssuesCount = repo.OpenIssuesCount,
                    PullRequestsCount = pullRequests.Count,
                    LastPush = repo.PushedAt?.UtcDateTime,
                    Languages = languages.ToDictionary(l => l.Name, l => l.NumberOfBytes)
                });
            }

            return result;
        }

        public async Task<IEnumerable<GitHubRepository>> SearchRepositoriesAsync(string? repoName = null, string? language = null, string? userName = null)
        {
            var request = new SearchRepositoriesRequest(repoName ?? "");

            if (!string.IsNullOrEmpty(userName))
                request.User = userName;

            if (!string.IsNullOrEmpty(language))
            {
                if (System.Enum.TryParse<Language>(language, true, out var lang))
                    request.Language = lang;
            }

            var searchResult = await _gitHubClient.Search.SearchRepo(request);
            
            return searchResult.Items.Select(repo => new GitHubRepository
            {
                Id = repo.Id,
                Name = repo.Name,
                FullName = repo.FullName,
                Description = repo.Description,
                HtmlUrl = repo.HtmlUrl,
                Language = repo.Language,
                StargazersCount = repo.StargazersCount,
                ForksCount = repo.ForksCount,
                OpenIssuesCount = repo.OpenIssuesCount,
                LastPush = repo.PushedAt?.UtcDateTime
            });
        }
    }
}