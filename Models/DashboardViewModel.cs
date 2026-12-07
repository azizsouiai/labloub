namespace Labloub.Models
{
    public class DashboardViewModel
    {
        // Same rule as GameController: one level every 100 points
        public const int PointsPerLevel = 100;

        // Arabic number agreement for "point"
        public static string PointsText(int n) => n switch
        {
            1 => "نقطة واحدة",
            2 => "نقطتان",
            _ when Math.Abs(n) % 100 is >= 3 and <= 10 => $"{n} نقاط",
            _ => $"{n} نقطة"
        };

        public string UserName { get; set; } = string.Empty;
        public string Avatar { get; set; } = "👤";
        public int Points { get; set; }
        public int Level { get; set; } = 1;
        public int Rank { get; set; }
        public int GamesPlayed { get; set; }
        public int CorrectAnswers { get; set; }
        public int WrongAnswers { get; set; }
        public List<DashboardBadge> Badges { get; set; } = new();
        public List<GameSession> RecentGames { get; set; } = new();

        // Progress inside the current level (also the percentage, since a level is 100 points)
        public int LevelProgress => Math.Max(0, Points) % PointsPerLevel;
        public int PointsToNextLevel => PointsPerLevel - LevelProgress;

        public int? Accuracy => CorrectAnswers + WrongAnswers == 0
            ? null
            : (int)Math.Round(100.0 * CorrectAnswers / (CorrectAnswers + WrongAnswers));

        public int EarnedCount => Badges.Count(b => b.Earned);
        public DashboardBadge? NextBadge => Badges.FirstOrDefault(b => !b.Earned);
    }

    public class DashboardBadge
    {
        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public int PointsRequired { get; set; }
        public bool Earned { get; set; }
    }
}
