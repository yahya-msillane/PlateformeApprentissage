using System.ComponentModel.DataAnnotations;

namespace PlateformeApprentissage.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
        public bool IsCompleted { get; set; } = false;
        public DateTime? CompletionDate { get; set; }
        public decimal? Grade { get; set; }

        // Navigation properties
        public User User { get; set; }
        public Course Course { get; set; }
    }
}