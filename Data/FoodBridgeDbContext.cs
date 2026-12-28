using FoodBridge.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodBridge.Data
{
    public class FoodBridgeDbContext : DbContext
    {
        public FoodBridgeDbContext(DbContextOptions<FoodBridgeDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ItemType> ItemTypes { get; set; }
        public DbSet<Suburb> Suburbs { get; set; }
        public DbSet<Storage> Storages { get; set; }
        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<Claim> Claims { get; set; }
        public DbSet<Donation> Donations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ItemType to Category
            modelBuilder.Entity<ItemType>()
                .HasOne(it => it.Category)
                .WithMany(c => c.ItemTypes)
                .HasForeignKey(it => it.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            //FoodItem relationships
            modelBuilder.Entity<FoodItem>()
                .HasOne(f => f.Category)
                .WithMany(c => c.FoodItems)
                .HasForeignKey(f => f.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FoodItem>()
                .HasOne(f => f.ItemType)
                .WithMany(it => it.FoodItems)
                .HasForeignKey(f => f.ItemTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FoodItem>()
                .HasOne(f => f.Suburb)
                .WithMany(s => s.FoodItems)
                .HasForeignKey(f => f.SuburbId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FoodItem>()
                .HasOne(f => f.Storage)
                .WithMany(s => s.FoodItems)
                .HasForeignKey(f => f.StorageId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FoodItem>()
                .HasOne(f => f.PostedByUser)
                .WithMany(u => u.PostedItems)
                .HasForeignKey(f => f.PostedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            //Claims
            modelBuilder.Entity<Claim>()
                .HasOne(c => c.FoodItem)
                .WithOne(f => f.Claim)
                .HasForeignKey<Claim>(c => c.FoodItemId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Claim>()
                .HasOne(c => c.ClaimedByUser)
                .WithMany(u => u.Claims)
                .HasForeignKey(c => c.ClaimedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            //Donations
            modelBuilder.Entity<Donation>()
                .HasOne(d => d.User)
                .WithMany(u => u.Donations)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}