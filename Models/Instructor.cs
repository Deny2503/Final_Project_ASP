using System.ComponentModel.DataAnnotations;

namespace Final_Project_ASP.Models
{
    public class Instructor
    {
        public int Id { get; set; }

        [Required, MinLength(2)]
        [Display(Name = "Ім'я")]
        public string FirstName { get; set; } = string.Empty;

        [Required, MinLength(2)]
        [Display(Name = "Прізвище")]
        public string LastName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? Department { get; set; }

        public ICollection<Course>? Courses { get; set; }
    }
}
