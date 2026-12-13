using System;
using System.ComponentModel.DataAnnotations;

namespace ConcordAcademy.Models
{
    public enum ApplicationStatus
    {
        Pending,
        Reviewed,
        Accepted,
        Rejected
    }

    // The admissions application for enrolment - matches concordacademy.co.za/applications/apply/
    public class Application
    {
        public int Id { get; set; }

        // 01 - Student personal information
        [Required, StringLength(100)]
        public string FullNames { get; set; }

        [Required, StringLength(100)]
        public string Surname { get; set; }

        [StringLength(20)]
        public string IdNumber { get; set; }

        [StringLength(20)]
        public string PassportNumber { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required, EmailAddress, StringLength(256)]
        public string Email { get; set; }

        [Required, StringLength(20)]
        public string CellphoneNumber { get; set; }

        [Required, StringLength(20)]
        public string WhatsAppNumber { get; set; }

        [Required, StringLength(250)]
        public string PhysicalAddress { get; set; }

        [Required, StringLength(100)]
        public string City { get; set; }

        [Required, StringLength(50)]
        public string Province { get; set; }

        [Required, StringLength(20)]
        public string Gender { get; set; }

        [Required]
        public bool IsInternational { get; set; }

        [Required, StringLength(100)]
        public string CountryOfCitizenship { get; set; }

        [StringLength(20)]
        public string SocioEconomicStatus { get; set; }

        [Required]
        public bool NeedsAccommodation { get; set; }

        public bool InterestedInStudentHeroLoan { get; set; }

        [StringLength(50)]
        public string ApplicationReferenceNumber { get; set; }

        // 02 - Next of kin information
        [Required, StringLength(100)]
        public string NextOfKinFullNames { get; set; }

        [Required, StringLength(100)]
        public string NextOfKinSurname { get; set; }

        [Required, StringLength(50)]
        public string NextOfKinRelationship { get; set; }

        [Required, EmailAddress, StringLength(256)]
        public string NextOfKinEmail { get; set; }

        [Required, StringLength(20)]
        public string NextOfKinCellphone { get; set; }

        // 03 - Academic background
        [Required, StringLength(150)]
        public string HighSchoolName { get; set; }

        [Required, StringLength(20)]
        public string HighestGradePassed { get; set; }

        [Required]
        public int SchoolYearPassed { get; set; }

        [StringLength(150)]
        public string TertiaryInstitutionName { get; set; }

        [Required, StringLength(100)]
        public string HighestQualification { get; set; }

        public int? TertiaryYearPassed { get; set; }

        // 04 - Enrolment information
        [Required, StringLength(150)]
        public string QualificationChoice { get; set; }

        [Required, StringLength(20)]
        public string EnrolFor { get; set; }

        [Required]
        public int EnrolmentYear { get; set; }

        [Required, StringLength(50)]
        public string LearningProgramme { get; set; }

        [Required, StringLength(50)]
        public string Tuition { get; set; }

        // 05 - Required documents - web-relative paths under ~/Uploads/Applications/{id}/
        [Required]
        public string CertifiedIdCopyPath { get; set; }

        [Required]
        public string CertifiedCertificatesPath { get; set; }

        [Required]
        public string CvPath { get; set; }

        [Required]
        public string MotivationalLetterPath { get; set; }

        public string ProofOfPaymentPath { get; set; }

        // 06 - POPI Act consent
        [Required]
        public bool PopiConsent { get; set; }

        // Office use
        public DateTime SubmittedOn { get; set; } = DateTime.UtcNow;

        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;

        public string ReviewedByUserId { get; set; }

        public DateTime? ReviewedOn { get; set; }

        public string ReviewNotes { get; set; }
    }
}
