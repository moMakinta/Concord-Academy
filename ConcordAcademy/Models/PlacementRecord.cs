using System;
using System.ComponentModel.DataAnnotations;

namespace ConcordAcademy.Models
{
    public enum PlacementStatus
    {
        Scheduled,
        Active,
        Completed,
        Withdrawn
    }

    // Workplace Experiential Learning (W.E.L) placement, local or international (USA J1 / New Zealand).
    public class PlacementRecord
    {
        public int Id { get; set; }

        [Required]
        public string StudentId { get; set; }
        public virtual ApplicationUser Student { get; set; }

        [Required, StringLength(150)]
        public string EmployerName { get; set; }

        [Required, StringLength(100)]
        public string Location { get; set; }

        [Required, StringLength(100)]
        public string RoleTitle { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public PlacementStatus Status { get; set; } = PlacementStatus.Scheduled;

        [StringLength(150)]
        public string Supervisor { get; set; }

        public string Notes { get; set; }

        public string RecordedByUserId { get; set; }

        public DateTime RecordedOn { get; set; } = DateTime.UtcNow;
    }
}
