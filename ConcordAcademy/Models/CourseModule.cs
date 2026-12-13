using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ConcordAcademy.Models
{
    public enum ModuleType
    {
        Knowledge,
        Practical,
        WorkExperience
    }

    // Named CourseModule to avoid colliding with System's own Module type.
    public class CourseModule
    {
        public int Id { get; set; }

        public int QualificationId { get; set; }
        public virtual Qualification Qualification { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; }

        public string Description { get; set; }

        public int Order { get; set; }

        public ModuleType ModuleType { get; set; }

        public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    }
}
