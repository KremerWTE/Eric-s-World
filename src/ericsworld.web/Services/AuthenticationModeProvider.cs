namespace ericsworld.web.Services;

public class AuthenticationModeProvider : IAuthenticationModeProvider
{
    private readonly IConfiguration _configuration;

    public AuthenticationModeProvider(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public AuthenticationMode GetCurrentMode()
    {
        var mode = _configuration["Authentication:Mode"];
        return mode?.ToLower() switch
        {
            "userdelegated" => AuthenticationMode.UserDelegated,
            _ => AuthenticationMode.AppOnly
        };
    }

    public bool IsFallbackEnabled()
    {
        return _configuration.GetValue<bool>("Authentication:EnableFallback");
    }
}
