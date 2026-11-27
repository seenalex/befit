using befit.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace befit.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<ExerciseType> ExerciseTypes { get; set; }
        public DbSet<TrainingSession> TrainingSessions { get; set; }
        public DbSet<Exercise> Exercises { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<ExerciseType>().HasData(
                new ExerciseType { Id = 1, Name = "Przysiad ze sztangą" },
                new ExerciseType { Id = 2, Name = "Wyciskanie sztangi na ławce" },
                new ExerciseType { Id = 3, Name = "Martwy ciąg" });
        }
    }
}
