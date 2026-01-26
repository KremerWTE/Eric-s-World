using Microsoft.Graph;

namespace ericsworld.web.Services;

public interface IGraphClientProvider
{
    Task<GraphServiceClient> GetGraphClientAsync();
    bool IsAuthenticated();
}
