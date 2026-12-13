using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace ConcordAcademy.Models
{
    public static class Roles
    {
        public const string Student = "Student";
        public const string StudentAffairs = "StudentAffairs";
    }

    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }

        // Assigned once Student Affairs enrols the applicant; null until then.
        public string StudentNumber { get; set; }

        public string Cohort { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            return userIdentity;
        }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext() : base("DefaultConnection", throwIfV1Schema: false)
        {
        }

        public DbSet<Qualification> Qualifications { get; set; }
        public DbSet<CourseModule> CourseModules { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<LessonProgress> LessonProgresses { get; set; }
        public DbSet<PortfolioItem> PortfolioItems { get; set; }
        public DbSet<PlacementRecord> PlacementRecords { get; set; }
        public DbSet<Assessment> Assessments { get; set; }
        public DbSet<Submission> Submissions { get; set; }
        public DbSet<Application> Applications { get; set; }

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Enrollment>()
                .HasRequired(e => e.Qualification)
                .WithMany(q => q.Enrollments)
                .HasForeignKey(e => e.QualificationId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CourseModule>()
                .HasRequired(m => m.Qualification)
                .WithMany(q => q.Modules)
                .HasForeignKey(m => m.QualificationId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Lesson>()
                .HasRequired(l => l.CourseModule)
                .WithMany(m => m.Lessons)
                .HasForeignKey(l => l.CourseModuleId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<LessonProgress>()
                .HasRequired(p => p.Enrollment)
                .WithMany(e => e.LessonProgresses)
                .HasForeignKey(p => p.EnrollmentId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<LessonProgress>()
                .HasRequired(p => p.Lesson)
                .WithMany()
                .HasForeignKey(p => p.LessonId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Assessment>()
                .HasRequired(a => a.CourseModule)
                .WithMany()
                .HasForeignKey(a => a.CourseModuleId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Submission>()
                .HasRequired(s => s.Assessment)
                .WithMany(a => a.Submissions)
                .HasForeignKey(s => s.AssessmentId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Submission>()
                .HasRequired(s => s.Student)
                .WithMany()
                .HasForeignKey(s => s.StudentId)
                .WillCascadeOnDelete(false);
        }
    }
}
