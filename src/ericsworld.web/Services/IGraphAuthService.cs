namespace ericsworld.web.Services;

/// <summary>
/// Interface for Microsoft Graph API authentication
/// Handles OAuth 2.0 token acquisition and management
/// </summary>
public interface IGraphAuthService
{
    /// <summary>
    /// Acquires an access token for Microsoft Graph API
    /// Uses client credentials flow (app-only authentication)
    /// </summary>
    /// <returns>Access token string for Graph API calls</returns>
    Task<string> GetAccessTokenAsync();
}
