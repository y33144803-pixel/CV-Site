# CV Site API

A .NET 6 ASP.NET Core API that retrieves GitHub portfolio data and supports repository search for a personal CV or portfolio website.

## Overview
This solution exposes a lightweight API that allows a frontend application to:
- load a user's GitHub portfolio repositories
- search repositories by name, language, and owner
- return repository metadata such as stars, forks, issues, languages, and last push date
- power a modern CV or portfolio website with live GitHub data

## Technology Stack
- C#
- .NET 6
- ASP.NET Core Web API
- Swagger / OpenAPI
- Octokit GitHub API client
- MemoryCache for service-level caching

## Architecture
The project is split into two main parts:

- `CVSite.API` – ASP.NET Core application, CORS configuration, Swagger setup, and controller endpoints
- `GitHubService` – service layer responsible for GitHub integration, repository filtering, and caching

## Project Structure
```text
CVSite.sln
CVSite.API/
    Controllers/
    Extensions/
    Program.cs
    appsettings.json
GitHubService/
    Decorators/
    Extensions/
    Interfaces/
    Models/
    Options/
    Services/
README.md
```

## Prerequisites
- .NET 6 SDK
- GitHub Personal Access Token
- A GitHub username for repository search and portfolio loading

## Configuration
Add your GitHub credentials using user secrets:

```bash
dotnet user-secrets init --project CVSite.API
dotnet user-secrets set "GitHub:AccessToken" "YOUR_GITHUB_TOKEN" --project CVSite.API
dotnet user-secrets set "GitHub:UserName" "YOUR_GITHUB_USERNAME" --project CVSite.API
dotnet user-secrets set "GitHub:UserAgent" "CVSite-App" --project CVSite.API
```

You can also add the same values to `CVSite.API/appsettings.json` if you prefer app-level configuration:

```json
{
  "GitHub": {
    "UserAgent": "CVSite-App",
    "AccessToken": "YOUR_GITHUB_TOKEN",
    "UserName": "YOUR_GITHUB_USERNAME"
  }
}
```

## Running the API
From the repository root:

```bash
dotnet restore
dotnet build
dotnet run --project CVSite.API
```

Then open Swagger in the browser:

- https://localhost:5001/swagger
- or http://localhost:5000/swagger

## Available Endpoints

### Get portfolio repositories
```http
GET /api/GitHub/portfolio
```
Returns a list of the authenticated user's repositories with metadata such as:
- repository name
- full name
- description
- HTML URL
- language
- stars and forks
- open issues
- pull request count
- last push date
- language breakdown

### Search repositories
```http
GET /api/GitHub/search?repoName=dotnet&language=C%23&userName=octocat
```
Optional query parameters:
- `repoName`
- `language`
- `userName`

## Example Response
```json
[
  {
    "id": 12345,
    "name": "portfolio-project",
    "fullName": "octocat/portfolio-project",
    "description": "Sample portfolio project",
    "htmlUrl": "https://github.com/octocat/portfolio-project",
    "language": "C#",
    "stargazersCount": 42,
    "forksCount": 8,
    "openIssuesCount": 2,
    "lastPush": "2026-10-27T12:00:00Z"
  }
]
```

## GitHub Metadata

### English description
A .NET 6 GitHub portfolio API that exposes portfolio and repository-search endpoints for a personal CV site.

### Hebrew description
ממשק API ב-.NET 6 שמציג תיק עבודות GitHub ומאפשר חיפוש מאגרי קוד עבור אתר קורות חיים.

### Topics
- dotnet
- aspnet-core
- github-api
- octokit
- swagger
- csharp
- api
- portfolio

## Notes
This project is designed to support a personal portfolio website and can be extended to add authentication, filtering, filtering by topics, or a frontend integration layer.