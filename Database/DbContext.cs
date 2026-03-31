using Microsoft.EntityFrameworkCore;
using Mta_Project.UsersMta;
namespace Mta_Project.Database
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<UsersEntity> _UsersMTA { get; set; }

        /* protected override void OnModelCreating(ModelBuilder modelBuilder)
         {
                 modelBuilder.Entity<UsersEntity>(entity =>
                 {
                     entity.HasKey(e => e.Id);
                     entity.Property(e => e.Name).IsRequired();
                     entity.Property(e => e.Email).IsRequired();
                     entity.Property(e => e.Password).IsRequired();
                 });
         }*/
    }
}