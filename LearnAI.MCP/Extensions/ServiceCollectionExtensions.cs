using LearnAI.MCP.Client;
using LearnAI.MCP.Interfaces;
using LearnAI.MCP.Models;
using LearnAI.MCP.Services;
using LearnAI.MCP.Tools;
using Microsoft.Extensions.DependencyInjection;
using System.IO.Pipelines;

namespace LearnAI.MCP.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMcpInfrastructure(this IServiceCollection services, McpServerInfo serverInfo)
        {
            services.AddSingleton(serverInfo);

            services.AddSingleton<McpTracingService>();
            services.AddSingleton<IToolRegistry>(sp =>
            {
                var registry = new ToolRegistry();
                registry.RegisterTool(CalculatorTool.GetMetadata(), CalculatorTool.HandleExecutionAsync);
                registry.RegisterTool(WeatherTool.GetMetadata(), WeatherTool.HandleExecutionAsync);
                return registry;
            });

            services.AddSingleton<IResourceRegistry, ResourceRegistry>();
            services.AddSingleton<PromptRegistry>();
            services.AddTransient<IMcpServer, McpServer>();

            services.AddSingleton<IMcpClient>(sp =>
            {
                var tracer = sp.GetRequiredService<McpTracingService>();
                var server = sp.GetRequiredService<IMcpServer>();
                var client = new McpClient(tracer);

                if (server is McpServer concreteServer)
                {
                    var clientToServer = new Pipe();
                    var serverToClient = new Pipe();

                    _ = concreteServer.StartAsync();
                    _ = concreteServer.ProcessRequestStreamAsync(
                        clientToServer.Reader.AsStream(),
                        serverToClient.Writer.AsStream());

                    client.RegisterServerTransport(
                        serverInfo.Name,
                        clientToServer.Writer.AsStream(),
                        serverToClient.Reader.AsStream());

                    _ = client.StartListeningAsync(serverInfo.Name);
                }

                return client;
            });

            services.AddScoped<McpService>();

            return services;
        }
    }
}