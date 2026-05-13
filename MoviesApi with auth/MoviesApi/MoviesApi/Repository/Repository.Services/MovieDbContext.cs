using Microsoft.EntityFrameworkCore;
using MoviesApi.Repository.Repository.Models;

namespace MoviesApi.Repository.Repository.Services
{
    public class MovieDbContext : DbContext
    {
        public MovieDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Actor> Actors { get; set; }
        public DbSet<MovieActor> MovieActors { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Director> Directors { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Genre)
                .WithMany(g => g.Movies)
                .HasForeignKey(m => m.Genre_ID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Director)
                .WithMany(d => d.Movies)
                .HasForeignKey(m => m.Director_ID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<MovieActor>()
                .HasKey(ma => new { ma.Movie_ID, ma.Actor_ID });
            modelBuilder.Entity<MovieActor>()
                .HasOne(ma => ma.Movie)
                .WithMany(m => m.MovieActors)
                .HasForeignKey(ma => ma.Movie_ID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<MovieActor>()
                .HasOne(ma => ma.Actor)
                .WithMany(a => a.MovieActors)
                .HasForeignKey(ma => ma.Actor_ID)
                .OnDelete(DeleteBehavior.Cascade);


        }

    }
}
