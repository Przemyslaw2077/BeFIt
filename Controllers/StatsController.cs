using Befit.Data;
using Befit.Models;
using Befit.Models.VievModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Befit.Controllers
{
    [Authorize]
    public class StatsController : Controller
    {

        private readonly UserManager<AppUser> _userManager;
        private readonly ApplicationDbContext _context;

        public StatsController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index()
        {
            var fourWeeksAgo = DateTime.Now.AddDays(-28);

            var stats = await _context.ExcerciseEntry
                .Where(e => e.TrainingSession.Start >= fourWeeksAgo && e.CreatedById == _userManager.GetUserId(User))
                .GroupBy(e => e.ExcerciseType.Name)
                .Select(g => new ExerciseStats
                {
                    ExerciseName = g.Key,
                    TotalTimes = g.Count(),
                    TotalReps = g.Sum(e => e.sets * e.Repeat),
                    AverageWeight = g.Average(e => e.weight),
                    MaxWeight = g.Max(e => e.weight)
                })
                .ToListAsync();

            return View(stats);
        }
    }
}
