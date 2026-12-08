using CommunityToolkit.VectorData.InMemory;
using LearnAI.Kernel.Services;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel;

namespace LearnAI.Kernel.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddSemanticKernelInfrastructure(this IServiceCollection services)
        {
            services.AddSingleton<KernelFactory>();

            services.AddSingleton<VectorStore, InMemoryVectorStore>();

            services.AddTransient<IEmbeddingGenerator<string, Embedding<float>>>(sp =>
            {
                var factory = sp.GetRequiredService<KernelFactory>();
                var kernel = factory.CreateKernel();
                return kernel.GetRequiredService<IEmbeddingGenerator<string, Embedding<float>>>();
            });

            services.AddScoped<KernelMemoryService>();

            services.AddScoped<MultiStepPlanner>();

            services.AddScoped<StepWiseWorkflowHandler>();

            services.AddTransient<Microsoft.SemanticKernel.Kernel>(sp =>
            {
                var factory = sp.GetRequiredService<KernelFactory>();
                return factory.CreateKernel();
            });

            return services;
        }
    }
}