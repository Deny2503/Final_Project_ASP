using System.ComponentModel.DataAnnotations;

namespace Final_Project_ASP.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        [Required]
        public int CourseId { get; set; }
        public Course? Course { get; set; }

        [StringLength(5)]
        public string? Grade { get; set; }
    }
}
