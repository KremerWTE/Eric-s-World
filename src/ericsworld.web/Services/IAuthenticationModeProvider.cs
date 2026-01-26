namespace ericsworld.web.Services;

public interface IAuthenticationModeProvider
{
    AuthenticationMode GetCurrentMode();
    bool IsFallbackEnabled();
}

public enum AuthenticationMode
{
    AppOnly,
    UserDelegated
}
