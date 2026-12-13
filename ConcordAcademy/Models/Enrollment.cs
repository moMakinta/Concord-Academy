using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ConcordAcademy.Models
{
    public enum EnrollmentStatus
    {
        Active,
        Completed,
        Withdrawn
    }

    public class Enrollment
    {
        public int Id { get; set; }

        [Required]
        public string StudentId { get; set; }
        public virtual ApplicationUser Student { get; set; }

        public int QualificationId { get; set; }
        public virtual Qualification Qualification { get; set; }

        public DateTime EnrolledOn { get; set; } = DateTime.UtcNow;

        public DateTime? ExpectedCompletion { get; set; }

        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;

        public virtual ICollection<LessonProgress> LessonProgresses { get; set; } = new List<LessonProgress>();
    }
}
