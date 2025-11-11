using System.Net.Http.Headers;
using CQRS.Entities;
using Microsoft.EntityFrameworkCore;

namespace CQRS.Data
{
    public class WriteDbContext: DbContext
    {
        public WriteDbContext(DbContextOptions<WriteDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();

        public DbSet<OutBoxMessage> OutBoxMessages => Set<OutBoxMessage>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().ToTable("Products");
            modelBuilder.Entity<OutBoxMessage>().ToTable("OutboxMessages");
        }
    }    
}