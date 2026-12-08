using LearnAI.Agents.Extensions;
using LearnAI.API.Options;
using LearnAI.Azure.Extensions;
using LearnAI.Chat.Extensions;
using LearnAI.Data.Context;
using LearnAI.Data.Extensions;
using LearnAI.Data.Seeding;
using LearnAI.Gateway.Extensions;
using LearnAI.Kernel.Extensions;
using LearnAI.MCP.Extensions;
using LearnAI.MCP.Models;
using LearnAI.RAG.Extensions;
using LearnAI.Tools.Extensions;
using Microsoft.AspNetCore.Http.Features;
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

var internalApiKey = builder.Configuration["InternalApi:Key"];
if (string.IsNullOrWhiteSpace(internalApiKey) || Encoding.UTF8.GetByteCount(internalApiKey) < 32)
{
    throw new InvalidOperationException("InternalApi:Key must be configured with a value of at least 32 bytes.");
}

var internalApiKeyHash = SHA256.HashData(Encoding.UTF8.GetBytes(internalApiKey));
var ragUploadOptions = builder.Configuration.GetSection("RagUpload").Get<RagUploadOptions>()
    ?? throw new InvalidOperationException("RagUpload settings are missing.");
if (!ragUploadOptions.IsValid())
{
    throw new InvalidOperationException("RagUpload settings must define positive size, page, text, and rate limits; request-body limit must exceed the upload limit.");
}

builder.Services.AddOptions<RagUploadOptions>()
    .BindConfiguration("RagUpload")
    .Validate(options => options.IsValid(), "RagUpload settings are invalid.")
    .ValidateOnStart();
builder.Services.AddSingleton(ragUploadOptions);
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = ragUploadOptions.MaxRequestBodyBytes;
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("RagProcessing", context =>
    {
        string userId = context.Request.Query["userId"].ToString();
        string partitionKey = string.IsNullOrWhiteSpace(userId)
            ? context.Connection.RemoteIpAddress?.ToString() ?? "unknown"
            : userId;

        return RateLimitPartition.GetFixedWindowLimiter(partitionKey, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = ragUploadOptions.PermitLimit,
            Window = TimeSpan.FromSeconds(ragUploadOptions.WindowSeconds),
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            QueueLimit = ragUploadOptions.QueueLimit,
            AutoReplenishment = true
        });
    });
});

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
builder.Services.AddAiRagServices();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LearnAIDbContext>();
    var candidatePaths = new[]
    {
        Path.Combine(app.Environment.ContentRootPath, "..", "LearnAI.Web", "wwwroot", "data", "curriculum-data.json"),
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "LearnAI.Web", "wwwroot", "data", "curriculum-data.json")
    };

    var jsonPath = candidatePaths.FirstOrDefault(File.Exists);
    if (jsonPath != null)
    {
        await CurriculumSeeder.SeedFromJsonAsync(db, jsonPath);
        Console.WriteLine($"[Seed] Curriculum seeded from: {Path.GetFullPath(jsonPath)}");
    }
    else
    {
        Console.WriteLine($"[Seed WARNING] curriculum-data.json not found. Checked: {string.Join(", ", candidatePaths.Select(Path.GetFullPath))}");
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors(allowSpecificOrigins);
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api") && !HttpMethods.IsOptions(context.Request.Method))
    {
        if (!context.Request.Headers.TryGetValue("X-Internal-Api-Key", out var suppliedApiKey))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        var suppliedApiKeyHash = SHA256.HashData(Encoding.UTF8.GetBytes(suppliedApiKey.ToString()));
        if (!CryptographicOperations.FixedTimeEquals(internalApiKeyHash, suppliedApiKeyHash))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }
    }

    await next();
});
app.UseRateLimiter();
app.Use(async (context, next) =>
{
    bool isUpload = HttpMethods.IsPost(context.Request.Method) &&
                    context.Request.Path.Value?.Equals("/api/rag/upload", StringComparison.OrdinalIgnoreCase) == true;
    if (isUpload)
    {
        if (context.Request.ContentLength > ragUploadOptions.MaxRequestBodyBytes)
        {
            context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
            await context.Response.WriteAsync("PDF upload request exceeds the configured request size limit.");
            return;
        }

        var sizeFeature = context.Features.Get<IHttpMaxRequestBodySizeFeature>();
        if (sizeFeature is { IsReadOnly: false })
        {
            sizeFeature.MaxRequestBodySize = ragUploadOptions.MaxRequestBodyBytes;
        }
    }

    await next();
});
app.UseAuthorization();
app.MapControllers();

app.Run();
