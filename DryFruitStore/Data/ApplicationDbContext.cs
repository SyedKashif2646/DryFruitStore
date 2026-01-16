using DryFruitStore.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace DryFruitStore.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // This creates Users table in DB
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }

        // ✅ NEW: Add these DbSets
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }


    }
}
