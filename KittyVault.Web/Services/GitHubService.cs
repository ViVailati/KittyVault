using KittyVault.Web.Models;

namespace KittyVault.Web.Services;

public interface IGitHubService
{
    Task<GitHubUser?> GetCurrentUserAsync();
    Task<IReadOnlyList<GitHubRepo>> GetRepositoriesAsync();
    Task<GitHubRepo?> GetRepositoryAsync(string owner, string repo);
}

public class GitHubService : IGitHubService
{
    
}