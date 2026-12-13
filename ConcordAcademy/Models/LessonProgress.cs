using System;

namespace ConcordAcademy.Models
{
    public class LessonProgress
    {
        public int Id { get; set; }

        public int EnrollmentId { get; set; }
        public virtual Enrollment Enrollment { get; set; }

        public int LessonId { get; set; }
        public virtual Lesson Lesson { get; set; }

        public DateTime CompletedOn { get; set; } = DateTime.UtcNow;
    }
}
