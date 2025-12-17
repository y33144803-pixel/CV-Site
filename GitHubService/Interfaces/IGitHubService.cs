using System.Collections.Generic;
using System.Threading.Tasks;
using GitHubService.Models;

namespace GitHubService.Interfaces
{
    public interface IGitHubService
    {
        Task<IEnumerable<GitHubRepository>> GetPortfolioAsync();
        Task<IEnumerable<GitHubRepository>> SearchRepositoriesAsync(string? repoName = null, string? language = null, string? userName = null);
    }
}