using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SOLO.Models;

namespace SOLO.Data
{
        public class WarehouseDbContext : DbContext
        {
            public WarehouseDbContext(DbContextOptions<WarehouseDbContext> options)
                : base(options)
            {
            }

            public DbSet<Supplier> Suppliers { get; set; }
            public DbSet<Product> Products { get; set; }
            public DbSet<Buyer> Buyers { get; set; }
            public DbSet<Employee> Employees { get; set; }
            public DbSet<Order> Orders { get; set; }
            public DbSet<OrderItem> OrderItems { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                modelBuilder.Entity<Product>()
                    .HasOne(p => p.Supplier)
                    .WithMany(s => s.Products)
                    .HasForeignKey(p => p.IdSupplier)
                    .OnDelete(DeleteBehavior.SetNull);

                modelBuilder.Entity<Order>()
                    .HasOne(o => o.Employee)
                    .WithMany(e => e.Orders)
                    .HasForeignKey(o => o.IdEmployees)
                    .OnDelete(DeleteBehavior.SetNull);

                modelBuilder.Entity<Order>()
                    .HasOne(o => o.Buyer)
                    .WithMany(b => b.Orders)
                    .HasForeignKey(o => o.IdBuyers)
                    .OnDelete(DeleteBehavior.SetNull);

                modelBuilder.Entity<OrderItem>()
                    .HasOne(oi => oi.Order)
                    .WithMany(o => o.OrderItems)
                    .HasForeignKey(oi => oi.IdOrder)
                    .OnDelete(DeleteBehavior.Cascade);

                modelBuilder.Entity<OrderItem>()
                    .HasOne(oi => oi.Product)
                    .WithMany(p => p.OrderItems)
                    .HasForeignKey(oi => oi.IdProduct)
                    .OnDelete(DeleteBehavior.Restrict);
            }
        }
    }

