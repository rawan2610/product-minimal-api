using Microsoft.EntityFrameworkCore;
using ProductMinimalApi.Models;
//using System.Data.Entity; --> (used in .NET Framework, not .NET Core)

namespace ProductMinimalApi.Data
{
    public class AppDbContext : DbContext
    {
        
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {

        }

        public DbSet<Product>? Products { get; set; }

        public static DbContextOptions<AppDbContext> GetOptions(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Default")
                ?? throw new ArgumentNullException("Connection string 'Default' not found.");

            return new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(connectionString)
                .Options;
        }
    }
}
