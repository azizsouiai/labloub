using Labloub.Models;

namespace Labloub.Models
{
    public class GameSession
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int Score { get; set; }
        public int CorrectAnswers { get; set; }
        public int WrongAnswers { get; set; }
        public DateTime PlayedAt { get; set; } = DateTime.Now;

        public ApplicationUser? User { get; set; }
    }
}