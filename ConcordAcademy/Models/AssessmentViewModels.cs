using System;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace ConcordAcademy.Models
{
    public class AssessmentCreateViewModel
    {
        [Required, Display(Name = "Module")]
        public int CourseModuleId { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; }

        [Required, Display(Name = "Instructions")]
        public string Instructions { get; set; }

        [Display(Name = "Type")]
        public AssessmentType AssessmentType { get; set; }

        [Display(Name = "Due date")]
        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }

        [Display(Name = "Max score")]
        [Range(1, 1000)]
        public int MaxScore { get; set; } = 100;
    }

    public class SubmissionCreateViewModel
    {
        [Display(Name = "Your response")]
        public string TextResponse { get; set; }

        [Display(Name = "Attach a file (PDF, Word doc, JPG or PNG, max 10 MB)")]
        public HttpPostedFileBase Attachment { get; set; }
    }

    public class GradeSubmissionViewModel
    {
        [Required]
        public int SubmissionId { get; set; }

        [Required, Range(0, 1000)]
        public int Score { get; set; }

        public string Feedback { get; set; }

        public SubmissionStatus Status { get; set; } = SubmissionStatus.Graded;
    }
}
