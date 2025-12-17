using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GitHubService.Interfaces;
using GitHubService.Models;
using GitHubService.Options;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Octokit;

namespace GitHubService.Decorators
{
    public class CachedGitHubService : IGitHubService
    {
        private readonly IGitHubService _innerService;
        private readonly IMemoryCache _cache;
        private readonly GitHubClient _gitHubClient;
        private readonly GitHubOptions _options;
        private const string PortfolioCacheKey = "GitHubPortfolio";
        private const string LastUpdateCacheKey = "GitHubPortfolioLastUpdate";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(30);

        public CachedGitHubService(IGitHubService innerService, IMemoryCache cache, IOptions<GitHubOptions> options)
        {
            _innerService = innerService;
            _cache = cache;
            _options = options.Value;
            _gitHubClient = new GitHubClient(new ProductHeaderValue(_options.UserAgent))
            {
                Credentials = new Credentials(_options.AccessToken)
            };
        }

        public async Task<IEnumerable<GitHubRepository>> GetPortfolioAsync()
        {
            // Check if we have cached data
            if (_cache.TryGetValue(PortfolioCacheKey, out IEnumerable<GitHubRepository> cachedRepositories))
            {
                // Check if data is still fresh by checking for recent activity
                var isDataFresh = await IsDataFreshAsync();
                if (isDataFresh)
                {
                    return cachedRepositories;
                }
                
                // Data is stale, clear cache and fetch fresh data
                _cache.Remove(PortfolioCacheKey);
                _cache.Remove(LastUpdateCacheKey);
            }

            // Fetch fresh data
            var repositories = await _innerService.GetPortfolioAsync();
            
            // Cache the data and current timestamp
            _cache.Set(PortfolioCacheKey, repositories, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = CacheDuration
            });
            
            _cache.Set(LastUpdateCacheKey, DateTime.UtcNow, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = CacheDuration
            });

            return repositories;
        }

        private async Task<bool> IsDataFreshAsync()
        {
            if (!_cache.TryGetValue(LastUpdateCacheKey, out DateTime lastUpdate))
            {
                return false; // No timestamp, need to fetch
            }

            try
            {
                var repositories = await _gitHubClient.Repository.GetAllForCurrent();
                if (!repositories.Any(r => r.PushedAt != null))
                    return false; // No valid repositories, need to fetch
                
                var recentUpdate = repositories
                    .Where(r => r.PushedAt != null)
                    .Max(r => new[] { r.UpdatedAt.UtcDateTime, r.PushedAt!.Value.UtcDateTime }.Max());
                
                return recentUpdate <= lastUpdate;
            }
            catch
            {
                // If we can't check activity, assume data is stale after 5 minutes
                return DateTime.UtcNow - lastUpdate < TimeSpan.FromMinutes(5);
            }
        }

        public Task<IEnumerable<GitHubRepository>> SearchRepositoriesAsync(string? repoName = null, string? language = null, string? userName = null)
        {
            // Don't cache search results
            return _innerService.SearchRepositoriesAsync(repoName, language, userName);
        }
    }
}