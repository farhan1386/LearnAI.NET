using LearnAI.Agents.Extensions;
using LearnAI.Azure.Extensions;
using LearnAI.Chat.Extensions;
using LearnAI.Data.Context;
using LearnAI.Data.Extensions;
using LearnAI.Data.Seeding;
using LearnAI.Gateway.Extensions;
using LearnAI.Kernel.Extensions;
using LearnAI.MCP.Extensions;
using LearnAI.MCP.Models;
using LearnAI.Tools.Extensions;

var builder = WebApplication.CreateBuilder(args);

const string allowSpecificOrigins = "_allowSpecificOrigins";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: allowSpecificOrigins,
        policy =>
        {
            policy.WithOrigins("http://localhost:55470")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var mcpServerInfo = new McpServerInfo
{
    Name = "LearnAI.Core.McpServer",
    Version = "1.0.0",
    ProtocolVersion = "2024-11-05"
};

builder.Services.AddDataInfrastructure(builder.Configuration);
builder.Services.AddAiChatServices();
builder.Services.AddAIGateway(builder.Configuration);
builder.Services.AddLearnAIToolsEngine();
builder.Services.AddSemanticKernelInfrastructure();
builder.Services.AddAgentInfrastructure();
builder.Services.AddMcpInfrastructure(mcpServerInfo);
builder.Services.AddAzureInfrastructure(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LearnAIDbContext>();
    var candidatePaths = new[]
    {
        Path.Combine(app.Environment.ContentRootPath, "..", "LearnAI.Web", "wwwroot", "data", "curriculum.json"),
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "LearnAI.Web", "wwwroot", "data", "curriculum.json")
    };

    var jsonPath = candidatePaths.FirstOrDefault(File.Exists);
    if (jsonPath != null)
    {
        await CurriculumSeeder.SeedFromJsonAsync(db, jsonPath);
        Console.WriteLine($"[Seed] Curriculum seeded from: {Path.GetFullPath(jsonPath)}");
    }
    else
    {
        Console.WriteLine($"[Seed WARNING] curriculum.json not found. Checked: {string.Join(", ", candidatePaths.Select(Path.GetFullPath))}");
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors(allowSpecificOrigins);
app.UseAuthorization();
app.MapControllers();

app.Run();
