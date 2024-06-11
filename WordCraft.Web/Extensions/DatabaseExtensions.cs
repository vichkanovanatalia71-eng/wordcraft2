using Microsoft.EntityFrameworkCore;
using WordCraft.Data.DbContexts;

namespace WordCraft.Web.Extensions;

public static class DatabaseExtensions
{
    public static void AddDatabaseContexts(this IServiceCollection service, IConfiguration configuration)
    {
        service.AddDbContext<WordCraftDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("WordCraftConnection"));
        });
    }
}