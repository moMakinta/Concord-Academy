using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ConcordAcademy.Models
{
    public enum AssessmentType
    {
        Quiz,
        Written,
        Practical,
        Project
    }

    public class Assessment
    {
        public int Id { get; set; }

        public int CourseModuleId { get; set; }
        public virtual CourseModule CourseModule { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; }

        public string Instructions { get; set; }

        public AssessmentType AssessmentType { get; set; }

        public DateTime? DueDate { get; set; }

        public int MaxScore { get; set; } = 100;

        public bool IsPublished { get; set; } = true;

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public virtual ICollection<Submission> Submissions { get; set; } = new List<Submission>();
    }
}
