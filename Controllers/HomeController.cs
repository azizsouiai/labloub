using System.Diagnostics;
using Labloub.Data;
using Labloub.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Labloub.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _logger = logger;
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated != true) return View();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return View();

            var earnedIds = await _context.UserBadges
                .Where(ub => ub.UserId == user.Id)
                .Select(ub => ub.BadgeId)
                .ToListAsync();
            var badges = await _context.Badges.OrderBy(b => b.PointsRequired).ToListAsync();
            var sessions = _context.GameSessions.Where(g => g.UserId == user.Id);

            return View(new DashboardViewModel
            {
                UserName = user.UserName ?? "",
                Avatar = string.IsNullOrEmpty(user.AvatarUrl) ? "👤" : user.AvatarUrl,
                Points = user.Points,
                Level = user.Level,
                // Same order as the leaderboard: points, then oldest account, then id
                Rank = await _context.Users.CountAsync(u => u.Points > user.Points
                    || (u.Points == user.Points && (u.CreatedAt < user.CreatedAt
                        || (u.CreatedAt == user.CreatedAt && u.Id.CompareTo(user.Id) < 0)))) + 1,
                GamesPlayed = await sessions.CountAsync(),
                CorrectAnswers = await sessions.SumAsync(g => g.CorrectAnswers),
                WrongAnswers = await sessions.SumAsync(g => g.WrongAnswers),
                RecentGames = await sessions.OrderByDescending(g => g.PlayedAt).Take(5).ToListAsync(),
                Badges = badges.Select(b => new DashboardBadge
                {
                    Name = b.Name,
                    Icon = b.IconUrl,
                    PointsRequired = b.PointsRequired,
                    Earned = earnedIds.Contains(b.Id)
                }).ToList()
            });
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
