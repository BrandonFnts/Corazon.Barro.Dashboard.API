using Corazon.Barro.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Corazon.Barro.Infraestructure.DataContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<OrderHeader> OrderHeaders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<OrderHeader>().ToTable("OrderHeaders");
            modelBuilder.Entity<OrderDetail>().ToTable("OrderDetails");
        }
    }
}
