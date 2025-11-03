using Final_Project_ASP.Models;
using Microsoft.EntityFrameworkCore;

namespace Final_Project_ASP
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Instructor> Instructors => Set<Instructor>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Instructor>().HasData(
                new Instructor { Id = 1, FirstName = "Олександр", LastName = "Петров", Email = "petrov@univ.edu", Department = "CS" },
                new Instructor { Id = 2, FirstName = "Марія", LastName = "Іванова", Email = "ivanova@univ.edu", Department = "Math" }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Title = "Algorithms", Description = "Algorithm design", Credits = 6, InstructorId = 1 },
                new Course { Id = 2, Title = "Calculus", Description = "Differential calculus", Credits = 5, InstructorId = 2 },
                new Course { Id = 3, Title = "Databases", Description = "Relational databases", Credits = 4, InstructorId = 1 }
            );

            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, FirstName = "Іван", LastName = "Коваль", Email = "ivan.koval@gmail.com", DateOfBirth = new DateTime(2000, 5, 12) },
                new Student { Id = 2, FirstName = "Олена", LastName = "Григоренко", Email = "olena@gmail.com", DateOfBirth = new DateTime(1999, 8, 23) }
            );

            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment { Id = 1, StudentId = 1, CourseId = 1, Grade = "A" },
                new Enrollment { Id = 2, StudentId = 2, CourseId = 2, Grade = "B" }
            );
        }
    }
}
