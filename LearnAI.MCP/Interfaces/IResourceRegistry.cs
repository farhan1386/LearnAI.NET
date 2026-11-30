using LearnAI.MCP.Models;

namespace LearnAI.MCP.Interfaces
{
    public interface IResourceRegistry
    {
        Task<IEnumerable<McpResource>> GetResourcesAsync(CancellationToken cancellationToken = default);

        Task<string> ReadResourceAsync(string uri, CancellationToken cancellationToken = default);
    }
}
