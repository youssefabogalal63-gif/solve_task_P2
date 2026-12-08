using Microsoft.EntityFrameworkCore;
using solve_task_P2.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace solve_task_P2.Data
{
    internal class SalesDbContext: DbContext
    {
        public DbSet<customer> Customers { get; set; }
        public DbSet<product> Products { get; set; }
        public DbSet<sale> Sales { get; set; }
        public DbSet<store> Stores { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.;initial catalog = Task_P2;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<product>()
                .Property(p => p.Description)
                .HasDefaultValue("No description");
        }


    }

}
