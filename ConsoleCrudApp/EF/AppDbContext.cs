using ConsoleCrudApp.ADO;
using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace ConsoleCrudApp.EF
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString =
                ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            optionsBuilder.UseSqlServer(connectionString);
        }
    }
}