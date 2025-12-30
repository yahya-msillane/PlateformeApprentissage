using System.ComponentModel.DataAnnotations;

namespace PlateformeApprentissage.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        [StringLength(100)]
        public string Nom { get; set; }

        [Required(ErrorMessage = "L'email est requis")]
        [EmailAddress(ErrorMessage = "Email invalide")]
        [StringLength(150)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Le mot de passe est requis")]
        public string MotDePasse { get; set; }

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "Student"; // Default role

        public DateTime DateInscription { get; set; } = DateTime.Now;

        // Relations
        public ICollection<Course> Courses { get; set; }
        public ICollection<Quiz> Quizzes { get; set; }
        public ICollection<Certificate> Certificates { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }
        public ICollection<QuizAttempt> QuizAttempts { get; set; }
    }
}