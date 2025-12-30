using System.ComponentModel.DataAnnotations;

namespace PlateformeApprentissage.Models
{
    public class QuizAttempt
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int QuizId { get; set; }
        public string SelectedAnswer { get; set; }
        public bool IsCorrect { get; set; }
        public DateTime AttemptDate { get; set; } = DateTime.Now;
        public int Score { get; set; }

        // Navigation properties
        public User User { get; set; }
        public Quiz Quiz { get; set; }
    }
}