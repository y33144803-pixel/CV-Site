using System.Collections.Generic;
using System.Threading.Tasks;
using GitHubService.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GitHubController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        public GitHubController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet("portfolio")]
        public async Task<IActionResult> GetPortfolio()
        {
            var repositories = await _gitHubService.GetPortfolioAsync();
            return Ok(repositories);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchRepositories(
            [FromQuery] string? repoName = null,
            [FromQuery] string? language = null,
            [FromQuery] string? userName = null)
        {
            var repositories = await _gitHubService.SearchRepositoriesAsync(repoName, language, userName);
            return Ok(repositories);
        }
    }
}