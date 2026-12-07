using Labloub.Models;

namespace Labloub.Models
{
    public class Badge
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string IconUrl { get; set; } = string.Empty;
        public int PointsRequired { get; set; }

        public ICollection<UserBadge> UserBadges { get; set; } = new List<UserBadge>();
    }

    public class UserBadge
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int BadgeId { get; set; }
        public DateTime EarnedAt { get; set; } = DateTime.Now;

        public ApplicationUser? User { get; set; }
        public Badge? Badge { get; set; }
    }
}