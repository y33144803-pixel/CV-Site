using System;
using GitHubService.Decorators;
using GitHubService.Interfaces;
using GitHubService.Options;
using GitHubService.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;

namespace GitHubService.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddGitHubService(this IServiceCollection services, Action<GitHubOptions> configureOptions)
        {
            services.Configure(configureOptions);
            services.AddMemoryCache();
            
            services.AddScoped<IGitHubService>(provider =>
            {
                var options = provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<GitHubOptions>>();
                var innerService = new Services.GitHubService(options);
                var cache = provider.GetRequiredService<IMemoryCache>();
                return new CachedGitHubService(innerService, cache, options);
            });

            return services;
        }
    }
}