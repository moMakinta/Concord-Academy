using System;
using System.ComponentModel.DataAnnotations;

namespace ConcordAcademy.Models
{
    public class CreateStudentViewModel
    {
        [Required, StringLength(150), Display(Name = "Full name")]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, StringLength(50), Display(Name = "Student number")]
        public string StudentNumber { get; set; }

        [StringLength(50)]
        public string Cohort { get; set; }

        [Required, DataType(DataType.Password)]
        public string TemporaryPassword { get; set; }
    }

    public class EnrollStudentViewModel
    {
        [Required]
        public string StudentId { get; set; }

        [Required, Display(Name = "Qualification")]
        public int QualificationId { get; set; }

        [Display(Name = "Expected completion")]
        [DataType(DataType.Date)]
        public DateTime? ExpectedCompletion { get; set; }
    }

    public class RecordPlacementViewModel
    {
        [Required]
        public string StudentId { get; set; }

        [Required, StringLength(150), Display(Name = "Employer")]
        public string EmployerName { get; set; }

        [Required, StringLength(100)]
        public string Location { get; set; }

        [Required, StringLength(100), Display(Name = "Role")]
        public string RoleTitle { get; set; }

        [Required, Display(Name = "Start date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Display(Name = "End date")]
        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        public PlacementStatus Status { get; set; } = PlacementStatus.Scheduled;

        [StringLength(150)]
        public string Supervisor { get; set; }

        public string Notes { get; set; }
    }

    public class IssueCertificateViewModel
    {
        [Required]
        public string StudentId { get; set; }

        [Required, StringLength(150), Display(Name = "Certificate / award title")]
        public string Title { get; set; }

        [StringLength(150), Display(Name = "Issuing organisation")]
        public string IssuingOrganisation { get; set; }

        [Display(Name = "Date achieved")]
        [DataType(DataType.Date)]
        public DateTime? DateAchieved { get; set; }

        public string Description { get; set; }
    }
}
