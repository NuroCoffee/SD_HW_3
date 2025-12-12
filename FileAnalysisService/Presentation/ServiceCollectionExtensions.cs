using Microsoft.EntityFrameworkCore;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlite("Data Source=/data/analysis.db");
        });

        services.AddScoped<IWorkRepository, WorkRepository>();

        services.AddScoped<IFileHashProvider, FileHashProvider>();

        services.AddScoped<IPlagiarismChecker, HashPlagiarismChecker>();

        services.AddScoped<AnalyzeWorkHandler>();

        services.AddHostedService<DatabaseMigrator>();

        return services;
    }
}