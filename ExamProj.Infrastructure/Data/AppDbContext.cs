using ExamProj.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExamProj.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Exam> Exams { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Lesson>(entity =>
            {
                entity.HasIndex(l => l.Code).IsUnique();
                entity.Property(l => l.Code).HasMaxLength(3).IsFixedLength();
            });

            modelBuilder.Entity<Exam>(entity =>
            {
                entity.HasOne(e => e.Lesson)
                      .WithMany(l => l.Exams)
                      .HasForeignKey(e => e.LessonId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Student)
                      .WithMany(s => s.Exams)
                      .HasForeignKey(e => e.StudentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
