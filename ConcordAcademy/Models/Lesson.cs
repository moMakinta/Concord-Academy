using System.ComponentModel.DataAnnotations;

namespace ConcordAcademy.Models
{
    public class Lesson
    {
        public int Id { get; set; }

        public int CourseModuleId { get; set; }
        public virtual CourseModule CourseModule { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; }

        // Lesson body - rendered as simple formatted text in the lesson view.
        public string Content { get; set; }

        public string ResourceUrl { get; set; }

        public int? DurationMinutes { get; set; }

        public int Order { get; set; }
    }
}
