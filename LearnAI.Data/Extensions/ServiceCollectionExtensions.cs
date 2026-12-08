using LearnAI.Data.Context;
using LearnAI.Data.Interfaces;
using LearnAI.Data.Repositories;
using LearnAI.Data.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using LearnAI.Data.UnitOfWork;

namespace LearnAI.Data.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDataInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? "Data Source=localhost\\SQLEXPRESS;Initial Catalog=LearnAIDb;Integrated Security=True;Persist Security Info=True;Pooling=False;MultipleActiveResultSets=False;Connect Timeout=60;Encrypt=True;TrustServerCertificate=True;Command Timeout=60";

            services.AddDbContext<LearnAIDbContext>(options =>
            {
                options.UseSqlServer(connectionString)
                       .UseSeeding((context, _) =>
                       {
                           if (context is LearnAIDbContext db)
                           {
                               string jsonPath = FindCurriculumJson();
                               CurriculumSeeder.SeedFromJsonAsync(db, jsonPath).GetAwaiter().GetResult();
                           }
                       })
                       .UseAsyncSeeding(async (context, _, cancellationToken) =>
                       {
                           if (context is LearnAIDbContext db)
                           {
                               string jsonPath = FindCurriculumJson();
                               await CurriculumSeeder.SeedFromJsonAsync(db, jsonPath);
                           }
                       });
            });

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            services.AddScoped<ICurriculumWeekRepository, CurriculumWeekRepository>();
            services.AddScoped<ICurriculumDayRepository, CurriculumDayRepository>();
            services.AddScoped<ICurriculumSectionRepository, CurriculumSectionRepository>();
            services.AddScoped<ICurriculumItemRepository, CurriculumItemRepository>();
            services.AddScoped<IUserItemProgressRepository, UserItemProgressRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUnitOfWork, LearnAI.Data.UnitOfWork.UnitOfWork>();

            return services;
        }

        private static string FindCurriculumJson()
        {
            string[] candidates =
            [
                Path.Combine(Directory.GetCurrentDirectory(), "..", "LearnAI.Web", "wwwroot", "data", "curriculum-data.json"),
                Path.Combine(AppContext.BaseDirectory, "SeedData", "curriculum-data.json"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "curriculum-data.json")
            ];

            foreach (var path in candidates)
            {
                if (File.Exists(path))
                {
                    return path;
                }
            }

            throw new FileNotFoundException(
                $"Could not find curriculum-data.json. Checked: {string.Join(", ", candidates.Select(Path.GetFullPath))}");
        }
    }
}