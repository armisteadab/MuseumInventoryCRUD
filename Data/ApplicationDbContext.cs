using Microsoft.EntityFrameworkCore;
using MuseumInventoryCRUD.Models;

namespace MuseumInventoryCRUD.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<ListSetup> ListSetup { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure InvUPC as the primary key
            modelBuilder.Entity<InventoryItem>()
                .HasKey(i => i.InvUPC);

            // Configure the Id property
            modelBuilder.Entity<InventoryItem>()
                .Property(i => i.Id)
                .IsRequired();
        }
    }
}
