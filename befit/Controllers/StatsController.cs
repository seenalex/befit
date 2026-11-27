using System.Security.Claims;
using befit.Data;
using befit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace befit.Controllers
{
    [Authorize]
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var from = DateTime.Now.AddDays(-28);
            var stats = await _context.Exercises
                .Where(e => e.UserId == userId && e.TrainingSession!.Start >= from)
                .GroupBy(e => new { e.ExerciseTypeId, e.ExerciseType!.Name })
                .Select(g => new ExerciseStats
                {
                    ExerciseTypeName = g.Key.Name,
                    Count = g.Count(),
                    TotalReps = g.Sum(e => e.Sets * e.Reps),
                    AverageWeight = g.Average(e => e.Weight),
                    MaxWeight = g.Max(e => e.Weight)
                })
                .OrderBy(s => s.ExerciseTypeName)
                .ToListAsync();
            return View(stats);
        }
    }
}
