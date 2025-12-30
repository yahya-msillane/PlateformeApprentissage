using System.ComponentModel.DataAnnotations;

namespace PlateformeApprentissage.Models
{
    public class Quiz
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est requis")]
        [StringLength(200)]
        public string Titre { get; set; }

        [Required(ErrorMessage = "La question est requise")]
        public string Question { get; set; }

        [Required]
        public string OptionA { get; set; }

        [Required]
        public string OptionB { get; set; }

        [Required]
        public string OptionC { get; set; }

        [Required]
        public string OptionD { get; set; }

        [Required]
        [RegularExpression("^[A-D]$", ErrorMessage = "La réponse doit être A, B, C ou D")]
        public string ReponseCorrecte { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Foreign Keys
        public int UserId { get; set; }
        public User User { get; set; }

        public int? CourseId { get; set; }
        public Course Course { get; set; }
    }
}