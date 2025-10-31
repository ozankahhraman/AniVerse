using AniVerse.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace AniVerse.Data.Context
{
    public class Context : DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=AniVerseDb; integrated security=true;");
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>()
                .HasMany(c=> c.Movies)
                .WithMany(m=> m.Categories)
                .UsingEntity(j => j.ToTable("CategoryMovies"));
            base.OnModelCreating(modelBuilder);
        }
    }
}
