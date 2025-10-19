using Ciberinfrastructura_web.Models;
using Microsoft.EntityFrameworkCore;

namespace Ciberinfrastructura_web.DataAccess
{
    public class PostgreSqlContext : DbContext
    {
        public DbSet<CatPersonal> catpersonales { get; set; }

        public PostgreSqlContext(DbContextOptions<PostgreSqlContext> options) : base(options){}

        public override int SaveChanges()
        {
            ChangeTracker.DetectChanges();
            return base.SaveChanges();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            modelBuilder.HasDefaultSchema("initial");
            base.OnModelCreating(modelBuilder);
        }

    }
}
