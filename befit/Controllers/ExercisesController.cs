using System.Security.Claims;
using befit.Data;
using befit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace befit.Controllers
{
    [Authorize]
    public class ExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExercisesController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private async Task FillSelectListsAsync()
        {
            ViewData["ExerciseTypeId"] = new SelectList(await _context.ExerciseTypes.OrderBy(e => e.Name).ToListAsync(), "Id", "Name");
            ViewData["TrainingSessionId"] = new SelectList(await _context.TrainingSessions.Where(s => s.UserId == UserId).OrderByDescending(s => s.Start).ToListAsync(), "Id", "Start");
        }

        private Task<bool> OwnsSessionAsync(int trainingSessionId)
        {
            return _context.TrainingSessions.AnyAsync(s => s.Id == trainingSessionId && s.UserId == UserId);
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Exercises
                .Include(e => e.ExerciseType)
                .Include(e => e.TrainingSession)
                .Where(e => e.UserId == UserId)
                .OrderByDescending(e => e.TrainingSession!.Start)
                .ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            await FillSelectListsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TrainingSessionId,ExerciseTypeId,Weight,Sets,Reps")] Exercise exercise)
        {
            if (!ModelState.IsValid)
            {
                await FillSelectListsAsync();
                return View(exercise);
            }
            if (!await OwnsSessionAsync(exercise.TrainingSessionId))
            {
                return NotFound();
            }
            exercise.UserId = UserId;
            _context.Add(exercise);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var exercise = await _context.Exercises.FirstOrDefaultAsync(e => e.Id == id && e.UserId == UserId);
            if (exercise == null)
            {
                return NotFound();
            }
            await FillSelectListsAsync();
            return View(exercise);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TrainingSessionId,ExerciseTypeId,Weight,Sets,Reps")] Exercise input)
        {
            var exercise = await _context.Exercises.FirstOrDefaultAsync(e => e.Id == id && e.UserId == UserId);
            if (exercise == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                await FillSelectListsAsync();
                return View(input);
            }
            if (!await OwnsSessionAsync(input.TrainingSessionId))
            {
                return NotFound();
            }
            exercise.TrainingSessionId = input.TrainingSessionId;
            exercise.ExerciseTypeId = input.ExerciseTypeId;
            exercise.Weight = input.Weight;
            exercise.Sets = input.Sets;
            exercise.Reps = input.Reps;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var exercise = await _context.Exercises.FirstOrDefaultAsync(e => e.Id == id && e.UserId == UserId);
            if (exercise == null)
            {
                return NotFound();
            }
            _context.Exercises.Remove(exercise);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
