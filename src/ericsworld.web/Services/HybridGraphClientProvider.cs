using Microsoft.Graph;
using System.Security.Claims;

namespace ericsworld.web.Services;

public class HybridGraphClientProvider : IGraphClientProvider
{
    private readonly IAuthenticationModeProvider _modeProvider;
    private readonly GraphAuthService _appOnlyAuth;
    private readonly GraphServiceClient? _userDelegatedClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IConfiguration _configuration;
    private readonly ILogger<HybridGraphClientProvider> _logger;

    public HybridGraphClientProvider(
        IAuthenticationModeProvider modeProvider,
        GraphAuthService appOnlyAuth,
        GraphServiceClient? userDelegatedClient,
        IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration,
        ILogger<HybridGraphClientProvider> logger)
    {
        _modeProvider = modeProvider;
        _appOnlyAuth = appOnlyAuth;
        _userDelegatedClient = userDelegatedClient;
        _httpContextAccessor = httpContextAccessor;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<GraphServiceClient> GetGraphClientAsync()
    {
        var mode = _modeProvider.GetCurrentMode();

        if (mode == AuthenticationMode.UserDelegated)
        {
            if (_userDelegatedClient != null && IsAuthenticated())
            {
                return _userDelegatedClient;
            }

            if (_modeProvider.IsFallbackEnabled())
            {
                _logger.LogWarning("User not authenticated, falling back to app-only mode");
                return _appOnlyAuth.GetGraphClient();
            }

            throw new UnauthorizedAccessException("User authentication required");
        }

        return _appOnlyAuth.GetGraphClient();
    }

    public bool IsAuthenticated()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated != true)
            return false;

        var requireAdmin = _configuration.GetValue<bool>("Authentication:RequireAdminAuth");
        if (requireAdmin)
        {
            var adminEmail = _configuration["Authentication:AdminUserEmail"];
            var userEmail = user.FindFirst(ClaimTypes.Email)?.Value
                         ?? user.FindFirst("preferred_username")?.Value;

            if (!string.Equals(userEmail, adminEmail, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("User {Email} is not the authorized admin", userEmail);
                return false;
            }
        }

        return true;
    }
}
