using Microsoft.AspNetCore.Authentication;

namespace KittyVault.Web.Services;

public interface ITokenService
{
    Task<string?> GetAccessTokenAsync(string provider = "GitHub");
}

public class TokenService(IHttpContextAccessor httpContextAccessor) : ITokenService
{
    public async Task<string?> GetAccessTokenAsync(string provider = "GitHub")
    {
        var context = httpContextAccessor.HttpContext;

        if (context?.User.Identity?.IsAuthenticated != true) return null;

        // retrieve the stored access token
        return await context.GetTokenAsync("access_token");
    }
}