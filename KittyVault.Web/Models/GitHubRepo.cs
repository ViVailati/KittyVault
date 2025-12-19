namespace KittyVault.Web.Models;

public record GitHubRepo(
    long Id,
    string Name,
    string FullName,
    string? Description,
    string HtmlUrl,
    bool Private,
    bool Fork,
    string Language,
    int StargazersCount,
    int ForksCount,
    DateTime UpdatedAt);