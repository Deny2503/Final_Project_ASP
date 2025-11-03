using System.ComponentModel.DataAnnotations;

namespace Final_Project_ASP.Models
{
    public class Student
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

        [DataType(DataType.Date)]
        [Display(Name = "Дата народження")]
        public DateTime DateOfBirth { get; set; }

        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
