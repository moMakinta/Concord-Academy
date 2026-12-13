using System;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace ConcordAcademy.Models
{
    public class PortfolioItemCreateViewModel
    {
        [Required]
        public PortfolioCategory Category { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; }

        public string Description { get; set; }

        [StringLength(150), Display(Name = "Issuing organisation")]
        public string IssuingOrganisation { get; set; }

        [Display(Name = "Date achieved")]
        [DataType(DataType.Date)]
        public DateTime? DateAchieved { get; set; }

        [Display(Name = "Make visible on my public portfolio")]
        public bool IsPublic { get; set; } = true;

        [Display(Name = "Attach a photo or certificate (JPG, PNG or PDF, max 5 MB)")]
        public HttpPostedFileBase Attachment { get; set; }
    }
}
