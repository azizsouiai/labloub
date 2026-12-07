using Labloub.Models;
using Microsoft.AspNetCore.Identity;

namespace Labloub.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? AvatarUrl { get; set; }
        public int Points { get; set; } = 0;
        public int Level { get; set; } = 1;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public ICollection<GameSession> GameSessions { get; set; } = new List<GameSession>();
        public ICollection<UserBadge> UserBadges { get; set; } = new List<UserBadge>();
    }
}