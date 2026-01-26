using Azure.Identity;
using Microsoft.Graph;

namespace ericsworld.web.Services;

/// <summary>
/// Microsoft Graph API authentication service
/// Implements OAuth 2.0 client credentials flow for app-only access
/// </summary>
/// <remarks>
/// OAuth 2.0 Client Credentials Flow:
/// 1. Application authenticates to Azure AD using client ID and secret
/// 2. Azure AD validates credentials and issues an access token
/// 3. Access token is cached and reused until expiration
/// 4. Token is automatically refreshed when needed
///
/// This flow is suitable for server-to-server communication where
/// the app accesses resources on behalf of itself, not a user.
/// </remarks>
public class GraphAuthService : IGraphAuthService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<GraphAuthService> _logger;
    private GraphServiceClient? _graphClient;

    public GraphAuthService(IConfiguration configuration, ILogger<GraphAuthService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// Gets or creates a Microsoft Graph client with authentication
    /// </summary>
    /// <returns>Authenticated GraphServiceClient instance</returns>
    /// <exception cref="InvalidOperationException">Thrown when Azure AD configuration is missing</exception>
    public GraphServiceClient GetGraphClient()
    {
        if (_graphClient != null)
        {
            return _graphClient;
        }

        // Read Azure AD configuration from appsettings.json
        var tenantId = _configuration["AzureAd:TenantId"];
        var clientId = _configuration["AzureAd:ClientId"];
        var clientSecret = _configuration["AzureAd:ClientSecret"];

        // Validate configuration
        if (string.IsNullOrEmpty(tenantId) || string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientSecret))
        {
            _logger.LogError("Azure AD configuration is missing. Please check appsettings.json");
            throw new InvalidOperationException("Azure AD configuration is incomplete. Please configure TenantId, ClientId, and ClientSecret.");
        }

        _logger.LogInformation("Initializing Microsoft Graph client with ClientCredential authentication");

        // Create ClientSecretCredential for OAuth 2.0 client credentials flow
        // This handles:
        // - Token acquisition from Azure AD
        // - Automatic token caching
        // - Token refresh when expired
        var credential = new ClientSecretCredential(
            tenantId: tenantId,
            clientId: clientId,
            clientSecret: clientSecret
        );

        // Define the scopes required for Graph API access
        // ".default" scope means "use all permissions granted to this app in Azure AD"
        var scopes = new[] { "https://graph.microsoft.com/.default" };

        // Create GraphServiceClient with the credential
        // The client will automatically request tokens with the specified scopes
        _graphClient = new GraphServiceClient(credential, scopes);

        _logger.LogInformation("Microsoft Graph client initialized successfully");

        return _graphClient;
    }

    /// <summary>
    /// Acquires an access token for Microsoft Graph API
    /// </summary>
    /// <returns>Access token string</returns>
    /// <remarks>
    /// This method uses Azure Identity library which handles:
    /// - Token acquisition from Azure AD token endpoint
    /// - Token caching in memory
    /// - Automatic token refresh before expiration
    /// - Thread-safe token management
    /// </remarks>
    public async Task<string> GetAccessTokenAsync()
    {
        try
        {
            _logger.LogDebug("Requesting access token for Microsoft Graph API");

            // Read configuration
            var tenantId = _configuration["AzureAd:TenantId"];
            var clientId = _configuration["AzureAd:ClientId"];
            var clientSecret = _configuration["AzureAd:ClientSecret"];

            // Create credential
            var credential = new ClientSecretCredential(tenantId, clientId, clientSecret);

            // Request token for Graph API scope
            // The Azure Identity library handles all OAuth 2.0 protocol details:
            // - Constructs token request to https://login.microsoftonline.com/{tenantId}/oauth2/v2.0/token
            // - Sends POST with client_id, client_secret, scope, and grant_type=client_credentials
            // - Parses token response and extracts access_token
            // - Caches token in memory until expiration (typically 1 hour)
            var tokenRequestContext = new Azure.Core.TokenRequestContext(
                new[] { "https://graph.microsoft.com/.default" }
            );

            var tokenResult = await credential.GetTokenAsync(tokenRequestContext, default);

            _logger.LogDebug("Access token acquired successfully. Expires at: {ExpiresOn}", tokenResult.ExpiresOn);

            return tokenResult.Token;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to acquire access token for Microsoft Graph API");
            throw;
        }
    }
}
