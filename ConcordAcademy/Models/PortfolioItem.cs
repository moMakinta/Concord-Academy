using System;
using System.ComponentModel.DataAnnotations;

namespace ConcordAcademy.Models
{
    public enum PortfolioCategory
    {
        Coursework,
        Certification,
        Award,
        Other
    }

    public class PortfolioItem
    {
        public int Id { get; set; }

        [Required]
        public string StudentId { get; set; }
        public virtual ApplicationUser Student { get; set; }

        public PortfolioCategory Category { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; }

        public string Description { get; set; }

        [StringLength(150)]
        public string IssuingOrganisation { get; set; }

        public DateTime? DateAchieved { get; set; }

        // Relative path under ~/Uploads/Portfolio/ for an attached certificate/photo, if any.
        public string FilePath { get; set; }

        public bool IsPublic { get; set; } = true;

        // True when a Student Affairs staff member added this entry (e.g. issuing a certificate).
        public bool AddedByStaff { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
