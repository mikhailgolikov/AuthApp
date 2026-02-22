using AuthorizationApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthorizationApplication.ApplicationContext
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options) { }

        public Context() { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Username=postgres;Database=MyDb;Password=Q3s-yLF-UZA-VCr");
            }
        }

        public DbSet<UserEntity> Users { get; set; }
    }
}
