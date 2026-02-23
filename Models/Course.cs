using System.ComponentModel.DataAnnotations;

namespace Assignment5.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public ICollection<Student> Students { get; set; }
    }
}
