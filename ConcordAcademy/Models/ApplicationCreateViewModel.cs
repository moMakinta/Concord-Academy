using System;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace ConcordAcademy.Models
{
    // Backs the public /applications/apply/ form. Mirrors Application, but file fields
    // are uploads here and become saved file paths once the application is created.
    public class ApplicationCreateViewModel
    {
        // 01 - Student personal information
        [Required, StringLength(100), Display(Name = "Student full names")]
        public string FullNames { get; set; }

        [Required, StringLength(100), Display(Name = "Student surname")]
        public string Surname { get; set; }

        [StringLength(20), Display(Name = "Student ID number")]
        public string IdNumber { get; set; }

        [StringLength(20), Display(Name = "Student passport number")]
        public string PassportNumber { get; set; }

        [Required, Display(Name = "Student date of birth")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Required, EmailAddress, StringLength(256), Display(Name = "Student email address")]
        public string Email { get; set; }

        [Required, StringLength(20), Display(Name = "Student cellphone number")]
        public string CellphoneNumber { get; set; }

        [Required, StringLength(20), Display(Name = "Student WhatsApp number")]
        public string WhatsAppNumber { get; set; }

        [Required, StringLength(250), Display(Name = "Student physical address")]
        public string PhysicalAddress { get; set; }

        [Required, StringLength(100), Display(Name = "Student city")]
        public string City { get; set; }

        [Required, Display(Name = "Student province")]
        public string Province { get; set; }

        [Required, Display(Name = "Student gender")]
        public string Gender { get; set; }

        [Required, Display(Name = "International student?")]
        public bool? IsInternational { get; set; }

        [Required, StringLength(100), Display(Name = "Country of citizenship")]
        public string CountryOfCitizenship { get; set; }

        [Display(Name = "Student socio-economic status")]
        public string SocioEconomicStatus { get; set; }

        [Required, Display(Name = "Student accommodation and meals")]
        public bool? NeedsAccommodation { get; set; }

        [Display(Name = "Interested in a Student Hero loan?")]
        public bool InterestedInStudentHeroLoan { get; set; }

        [StringLength(50), Display(Name = "Application reference number")]
        public string ApplicationReferenceNumber { get; set; }

        // 02 - Next of kin information
        [Required, StringLength(100), Display(Name = "Next of kin full names")]
        public string NextOfKinFullNames { get; set; }

        [Required, StringLength(100), Display(Name = "Next of kin surname")]
        public string NextOfKinSurname { get; set; }

        [Required, StringLength(50), Display(Name = "Relationship to you")]
        public string NextOfKinRelationship { get; set; }

        [Required, EmailAddress, StringLength(256), Display(Name = "Next of kin email address")]
        public string NextOfKinEmail { get; set; }

        [Required, StringLength(20), Display(Name = "Next of kin cellphone number")]
        public string NextOfKinCellphone { get; set; }

        // 03 - Academic background
        [Required, StringLength(150), Display(Name = "High school name")]
        public string HighSchoolName { get; set; }

        [Required, Display(Name = "Highest grade passed")]
        public string HighestGradePassed { get; set; }

        [Required, Display(Name = "Year passed")]
        public int? SchoolYearPassed { get; set; }

        [StringLength(150), Display(Name = "Tertiary institution name")]
        public string TertiaryInstitutionName { get; set; }

        [Required, Display(Name = "Highest qualification")]
        public string HighestQualification { get; set; }

        [Display(Name = "Year passed")]
        public int? TertiaryYearPassed { get; set; }

        // 04 - Enrolment information
        [Required, Display(Name = "Qualification choice")]
        public string QualificationChoice { get; set; }

        [Required, Display(Name = "Enrol for")]
        public string EnrolFor { get; set; }

        [Required, Display(Name = "Enrolment year")]
        public int? EnrolmentYear { get; set; }

        [Required, Display(Name = "Learning programme")]
        public string LearningProgramme { get; set; }

        [Required, Display(Name = "Tuition")]
        public string Tuition { get; set; }

        // 05 - Required documents
        [Required, Display(Name = "Certified ID copy")]
        public HttpPostedFileBase CertifiedIdCopy { get; set; }

        [Required, Display(Name = "Certified certificates")]
        public HttpPostedFileBase CertifiedCertificates { get; set; }

        [Required, Display(Name = "Curriculum vitae")]
        public HttpPostedFileBase Cv { get; set; }

        [Required, Display(Name = "Motivational letter")]
        public HttpPostedFileBase MotivationalLetter { get; set; }

        [Display(Name = "Proof of application fee payment")]
        public HttpPostedFileBase ProofOfPayment { get; set; }

        // 06 - POPI Act consent
        [Range(typeof(bool), "true", "true", ErrorMessage = "You must consent to the POPI Act processing terms to submit your application.")]
        public bool PopiConsent { get; set; }
    }
}
