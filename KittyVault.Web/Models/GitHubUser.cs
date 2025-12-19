namespace KittyVault.Web.Models;

public record GitHubUser(
    long Id,
    string Login,
    string Name,
    string AvatarUrl,
    string HtmlUrl,
    int PublicRepos,
    int Followers,
    int Following);