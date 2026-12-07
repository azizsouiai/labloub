
using Labloub.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Labloub.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<GameSession> GameSessions { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<UserBadge> UserBadges { get; set; }
        public DbSet<Challenge> Challenges { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Seed initial badges
            builder.Entity<Badge>().HasData(
                new Badge { Id = 1, Name = "البداية الخضراء", Description = "أول 100 نقطة!", IconUrl = "🌱", PointsRequired = 100 },
                new Badge { Id = 2, Name = "بطل الرسكلة", Description = "500 نقطة!", IconUrl = "♻️", PointsRequired = 500 },
                new Badge { Id = 3, Name = "حامي البيئة", Description = "1000 نقطة!", IconUrl = "🌍", PointsRequired = 1000 }
            );
        }
    }
}