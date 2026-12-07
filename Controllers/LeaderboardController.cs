using System.Security.Claims;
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
            var ranked = _context.Users
                .OrderByDescending(u => u.Points)
                .ThenBy(u => u.CreatedAt)
                .ThenBy(u => u.Id)
                .Select(u => new LeaderboardUser
                {
                    Id = u.Id,
                    UserName = u.UserName ?? "",
                    Points = u.Points,
                    Level = u.Level,
                    AvatarUrl = u.AvatarUrl ?? "👤"
                });

            var topUsers = await ranked.Take(20).ToListAsync();
            for (var i = 0; i < topUsers.Count; i++) topUsers[i].Rank = i + 1;

            // Mark the signed-in player, and add their row if they are below the top 20
            var myId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var me = topUsers.FirstOrDefault(u => u.Id == myId);
            if (me == null)
            {
                var all = await ranked.ToListAsync();
                var index = all.FindIndex(u => u.Id == myId);
                if (index >= 0)
                {
                    me = all[index];
                    me.Rank = index + 1;
                    topUsers.Add(me);
                }
            }
            if (me != null) me.IsMe = true;

            return View(topUsers);
        }
    }

    public class LeaderboardUser
    {
        public string Id { get; set; } = "";
        public int Rank { get; set; }
        public bool IsMe { get; set; }
        public string UserName { get; set; } = "";
        public int Points { get; set; }
        public int Level { get; set; }
        public string AvatarUrl { get; set; } = "👤";
    }
}

