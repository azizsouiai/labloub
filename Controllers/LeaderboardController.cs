using Labloub.Data;
using Labloub.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Labloub.Controllers
{
    [Authorize]
    public class LeaderboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LeaderboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var topUsers = await _context.Users
                .OrderByDescending(u => u.Points)
                .Take(20)
                .Select(u => new LeaderboardUser
                {
                    UserName = u.UserName ?? "",
                    Points = u.Points,
                    Level = u.Level,
                    AvatarUrl = u.AvatarUrl ?? "👤"
                })
                .ToListAsync();

            return View(topUsers);
        }
    }

    public class LeaderboardUser
    {
        public string UserName { get; set; } = "";
        public int Points { get; set; }
        public int Level { get; set; }
        public string AvatarUrl { get; set; } = "👤";
    }
}

