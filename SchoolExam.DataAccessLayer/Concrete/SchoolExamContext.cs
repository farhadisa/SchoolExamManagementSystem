using Microsoft.EntityFrameworkCore;
using SchoolExam.EntityLayer.Entities;

namespace SchoolExam.DataAccessLayer.Concrete
{
    public class SchoolExamContext : DbContext
    {
        public SchoolExamContext(DbContextOptions<SchoolExamContext> options) : base(options)
        {
        }

        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Exam> Exams { get; set; }

        // Fluent API konfiqurasiyaları 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Lesson
            modelBuilder.Entity<Lesson>(entity =>
            {
                entity.HasKey(l => l.LessonCode);

                entity.Property(l => l.LessonCode)
                      .IsRequired()
                      .HasMaxLength(3);

                entity.Property(l => l.LessonName)
                      .IsRequired()
                      .HasMaxLength(30);

                entity.Property(l => l.Class)
                      .HasColumnType("tinyint");

                entity.Property(l => l.TeacherFirstName)
                      .IsRequired()
                      .HasMaxLength(20);

                entity.Property(l => l.TeacherLastName)
                      .IsRequired()
                      .HasMaxLength(20);
            });

            // Student
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.StudentId);

                entity.Property(s => s.FirstName)
                      .IsRequired()
                      .HasMaxLength(30);

                entity.Property(s => s.LastName)
                      .IsRequired()
                      .HasMaxLength(30);

                entity.Property(s => s.Class)
                      .HasColumnType("tinyint");
            });

            // Exam
            modelBuilder.Entity<Exam>(entity =>
            {
                entity.HasKey(e => new
                {
                    e.LessonCode,
                    e.StudentId,
                    e.ExamDate
                });

                entity.Property(e => e.LessonCode)
                      .IsRequired()
                      .HasMaxLength(3);

                entity.Property(e => e.ExamDate)
                      .HasColumnType("date");

                entity.Property(e => e.Score)
                      .HasColumnType("tinyint");

                // Lesson Relation
                entity.HasOne(e => e.Lesson)
                      .WithMany(l => l.Exams)
                      .HasForeignKey(e => e.LessonCode)
                      .OnDelete(DeleteBehavior.Restrict);

                // Student Relation
                entity.HasOne(e => e.Student)
                      .WithMany(s => s.Exams)
                      .HasForeignKey(e => e.StudentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            base.OnModelCreating(modelBuilder);
        }

    }
}
