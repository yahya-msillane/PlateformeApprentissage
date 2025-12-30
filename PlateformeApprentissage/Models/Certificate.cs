using System.ComponentModel.DataAnnotations;

namespace PlateformeApprentissage.Models
{
    public class Certificate
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est requis")]
        [StringLength(200)]
        public string Titre { get; set; }

        [Required(ErrorMessage = "La description est requise")]
        public string Description { get; set; }

        public DateTime DateEmission { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string NumeroCertificat { get; set; }

        // Foreign Key
        public int UserId { get; set; }
        public User User { get; set; }
    }
}