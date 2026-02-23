using System.ComponentModel.DataAnnotations;

namespace Assignment5.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Range(18, 60)]
        public int Age { get; set; }

        public int CourseId { get; set; }

        public Course Course { get; set; }
    }
}
