using System.IO;
using Microsoft.EntityFrameworkCore;
using SalanAutomobila.Data;

namespace SalanAutomobila.Services
{
    public static class DatabaseService
    {
        public static async Task InitializeDatabaseAsync()
        {
            var options = new DbContextOptionsBuilder<AutomobileDbContext>()
                .UseSqlite(GetConnectionString())
                .Options;

            using var context = new AutomobileDbContext(options);
            await context.InitializeDatabaseAsync();
        }

        public static string GetConnectionString()
        {
            var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SalanAutomobila.db");
            return $"Data Source={dbPath}";
        }

        public static DbContextOptions<AutomobileDbContext> GetDbContextOptions()
        {
            return new DbContextOptionsBuilder<AutomobileDbContext>()
                .UseSqlite(GetConnectionString())
                .Options;
        }
    }
}
