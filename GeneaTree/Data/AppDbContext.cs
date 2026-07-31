using GeneaTree.Models;
using Microsoft.EntityFrameworkCore;

namespace GeneaTree.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Person> Persons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Person>()
                .HasOne(p => p.Mother)
                .WithMany(p => p.ChildrenFromMother)
                .HasForeignKey(p => p.MotherId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Person>()
                .HasOne(p => p.Father)
                .WithMany(p => p.ChildrenFromFather)
                .HasForeignKey(p => p.FatherId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Person>()
                .HasOne(p => p.Spouse)
                .WithMany()
                .HasForeignKey(p => p.SpouseId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}