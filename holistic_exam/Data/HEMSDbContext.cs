using Microsoft.EntityFrameworkCore;
using HEMS.Models;

namespace HEMS.Data
{
    public class HEMSDbContext : DbContext
    {
        public HEMSDbContext(DbContextOptions<HEMSDbContext> options)
            : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }

        public DbSet<Exam> Exams { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Choice> Choices { get; set; }

        public DbSet<StudentExam> StudentExams { get; set; }
        public DbSet<ExamAttempt> ExamAttempts { get; set; }
        public DbSet<ExamResult> ExamResults { get; set; }
        public DbSet<ExamAccess> ExamAccesses { get; set; }
        public DbSet<ExamSession> ExamSessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ✅ UNIQUE USERNAME CONSTRAINT
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();
        }
    }
}
