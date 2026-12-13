using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ConcordAcademy.Models
{
    public enum AwardingBody
    {
        QCTO,
        Highfield
    }

    public class Qualification
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; }

        [Required, StringLength(150)]
        public string Slug { get; set; }

        [Required]
        public AwardingBody AwardingBody { get; set; }

        // e.g. "NQF Level 5" for QCTO, "Highfield Level 3" for Highfield
        [Required, StringLength(50)]
        public string QualificationLevel { get; set; }

        [StringLength(20)]
        public string SaqaId { get; set; }

        public int? Credits { get; set; }

        public int? DurationMonths { get; set; }

        public int? KnowledgeCredits { get; set; }
        public int? PracticalCredits { get; set; }
        public int? WorkExperienceCredits { get; set; }

        [Required]
        public string Summary { get; set; }

        public bool IsPublished { get; set; } = true;

        public virtual ICollection<CourseModule> Modules { get; set; } = new List<CourseModule>();
        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
