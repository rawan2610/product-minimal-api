using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;
using ProductMinimalApi.Data; // make sure this matches the namespace of your AppDbContext

namespace ProductMinimalApi.Data
{
    // This class allows EF CLI to create AppDbContext at design-time
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            // Load configuration from appsettings.json
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Build DbContextOptions manually
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer(config.GetConnectionString("Default"));

            // Return new AppDbContext instance
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}