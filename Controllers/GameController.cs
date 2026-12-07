
using Labloub.Data;
using Labloub.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Labloub.Controllers
{
    [Authorize]
    public class GameController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public GameController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Play() => View();

        [HttpPost]
        public async Task<IActionResult> SaveScore([FromBody] GameResult result)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var session = new GameSession
            {
                UserId = user.Id,
                Score = result.Score,
                CorrectAnswers = result.Correct,
                WrongAnswers = result.Wrong
            };

            user.Points += result.Score;
            user.Level = (user.Points / 100) + 1;

            _context.GameSessions.Add(session);
            
            // Check for new badges
            var earnedBadges = await CheckAndAwardBadges(user);
            
            await _context.SaveChangesAsync();

            return Json(new { 
                success = true, 
                totalPoints = user.Points, 
                level = user.Level,
                newBadges = earnedBadges
            });
        }

        private async Task<List<object>> CheckAndAwardBadges(ApplicationUser user)
        {
            var earnedBadges = new List<object>();
            var availableBadges = await _context.Badges.ToListAsync();
            
            foreach (var badge in availableBadges)
            {
                if (user.Points >= badge.PointsRequired)
                {
                    var hasBadge = await _context.UserBadges
                        .AnyAsync(ub => ub.UserId == user.Id && ub.BadgeId == badge.Id);
                    
                    if (!hasBadge)
                    {
                        _context.UserBadges.Add(new UserBadge
                        {
                            UserId = user.Id,
                            BadgeId = badge.Id
                        });
                        
                        earnedBadges.Add(new { 
                            name = badge.Name, 
                            icon = badge.IconUrl,
                            description = badge.Description
                        });
                    }
                }
            }
            
            return earnedBadges;
        }
    }

    public class GameResult
    {
        public int Score { get; set; }
        public int Correct { get; set; }
        public int Wrong { get; set; }
    }
}