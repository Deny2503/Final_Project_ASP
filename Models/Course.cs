using System.ComponentModel.DataAnnotations;

namespace Final_Project_ASP.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required, MinLength(3)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(1, 30)]
        public int Credits { get; set; }

        public int? InstructorId { get; set; }
        public Instructor? Instructor { get; set; }

        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
