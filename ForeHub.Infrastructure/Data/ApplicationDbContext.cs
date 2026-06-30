
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ForgeHub.Domain.Model; // Missing the 'g'
// Correct spelling
namespace ForgeHub.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options) {

        }

        public DbSet<Emp> emps { get; set; }
        public DbSet<Manager> managers { get; set; }

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Emp>(e =>
            {
                e.HasOne(x => x.manager)
                .WithMany(x => x.emp)
                .HasForeignKey(x => x.mid)
                .OnDelete(DeleteBehavior.Restrict);

            });
        }
    }
}
