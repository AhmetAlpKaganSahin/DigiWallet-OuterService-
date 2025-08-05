using System.Collections.Generic;
using System.Reflection.Emit;
using DigiCard.Models;
using Microsoft.EntityFrameworkCore;

namespace DigiCard.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
           
            // Enforce unique email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Optional: if Turkish TC numbers should also be unique
            modelBuilder.Entity<User>()
                .HasIndex(u => u.NationalId)
                .IsUnique();
           
            modelBuilder.Entity<User>()
                .HasIndex(u => u.PhoneNumber)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.UserName)
                .IsUnique();
        }
    }
}
