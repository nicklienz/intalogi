using System;
using System.Security.Cryptography;
using intalogi.Models;
using Microsoft.EntityFrameworkCore;

namespace intalogi.Data
{
    public class AppDbContext( DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Pelanggan> Pelanggans { get; set; }
        public DbSet<Barang> Barangs { get; set; }
        public DbSet<JenisBarang> JenisBarangs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlite("Data Source=intalogi.db");
        }
    }
}
