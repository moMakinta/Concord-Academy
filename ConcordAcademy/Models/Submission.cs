using System;
using System.ComponentModel.DataAnnotations;

namespace ConcordAcademy.Models
{
    public enum SubmissionStatus
    {
        Submitted,
        Graded,
        ReturnedForRevision
    }

    public class Submission
    {
        public int Id { get; set; }

        public int AssessmentId { get; set; }
        public virtual Assessment Assessment { get; set; }

        [Required]
        public string StudentId { get; set; }
        public virtual ApplicationUser Student { get; set; }

        public string TextResponse { get; set; }

        // Relative path under ~/Uploads/Submissions/{studentId}/, if a file was attached.
        public string FilePath { get; set; }

        public DateTime SubmittedOn { get; set; } = DateTime.UtcNow;

        public SubmissionStatus Status { get; set; } = SubmissionStatus.Submitted;

        public int? Score { get; set; }

        public string Feedback { get; set; }

        public DateTime? GradedOn { get; set; }

        public string GradedByUserId { get; set; }
    }
}
