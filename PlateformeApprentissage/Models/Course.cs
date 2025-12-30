using System.ComponentModel.DataAnnotations;

namespace PlateformeApprentissage.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est requis")]
        [StringLength(200)]
        public string Titre { get; set; }

        [Required(ErrorMessage = "La description est requise")]
        public string Description { get; set; }

        public string Contenu { get; set; }

        [Range(0, int.MaxValue)]
        public int DureeHeures { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Foreign Key
        public int UserId { get; set; }
        public User User { get; set; }

        // Relations
        public ICollection<Quiz> Quizzes { get; set; }
    }
}