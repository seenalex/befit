using System.Security.Claims;
using befit.Data;
using befit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace befit.Controllers
{
    [Authorize]
    public class TrainingSessionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrainingSessionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Index()
        {
            return View(await _context.TrainingSessions
                .Where(s => s.UserId == UserId)
                .OrderByDescending(s => s.Start)
                .ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Start,End")] TrainingSession trainingSession)
        {
            if (!ModelState.IsValid)
            {
                return View(trainingSession);
            }
            trainingSession.UserId = UserId;
            _context.Add(trainingSession);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var trainingSession = await _context.TrainingSessions.FirstOrDefaultAsync(s => s.Id == id && s.UserId == UserId);
            if (trainingSession == null)
            {
                return NotFound();
            }
            return View(trainingSession);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Start,End")] TrainingSession input)
        {
            var trainingSession = await _context.TrainingSessions.FirstOrDefaultAsync(s => s.Id == id && s.UserId == UserId);
            if (trainingSession == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(input);
            }
            trainingSession.Start = input.Start;
            trainingSession.End = input.End;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var trainingSession = await _context.TrainingSessions.FirstOrDefaultAsync(s => s.Id == id && s.UserId == UserId);
            if (trainingSession == null)
            {
                return NotFound();
            }
            _context.TrainingSessions.Remove(trainingSession);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
