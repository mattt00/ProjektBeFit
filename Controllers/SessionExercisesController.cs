                                    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace BeFit.Controllers
{

    [Authorize]
    public class SessionExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager; 

        public SessionExercisesController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager; 
        }

        private Task<AppUser> GetCurrentUserAsync() => _userManager.GetUserAsync(HttpContext.User);
        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentUserAsync();
            if (user == null) return Challenge();

            var applicationDbContext = _context.SessionExercises
                .Include(s => s.ExerciseType)
                .Include(s => s.TrainingSession)
                .Where(s => s.UserId == user.Id); 

            return View(await applicationDbContext.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.SessionExercises == null)
            {
                return NotFound();
            }

            var sessionExercise = await _context.SessionExercises
                .Include(s => s.ExerciseType)
                .Include(s => s.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sessionExercise == null)
            {
                return NotFound();
            }

            return View(sessionExercise);
        }

        public IActionResult Create()
        {
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name");

            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions, "Id", "StartDateTime");
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Weight,Sets,Reps,ExerciseTypeId,TrainingSessionId")] SessionExercise sessionExercise)
        {
            var user = await GetCurrentUserAsync();
            if (user == null) return Challenge();

            sessionExercise.UserId = user.Id;
            ModelState.Remove("User");
            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                _context.Add(sessionExercise);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", sessionExercise.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions, "Id", "StartDateTime", sessionExercise.TrainingSessionId);
            return View(sessionExercise);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.SessionExercises == null)
            {
                return NotFound();
            }

            var sessionExercise = await _context.SessionExercises.FindAsync(id);
            if (sessionExercise == null)
            {
                return NotFound();
            }
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name");

            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions, "Id", "StartDateTime");
            return View(sessionExercise);
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Weight,Sets,Reps,ExerciseTypeId,TrainingSessionId")] SessionExercise sessionExercise)
        {
            if (id != sessionExercise.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sessionExercise);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SessionExerciseExists(sessionExercise.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name");

            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions, "Id", "StartDateTime");
            return View(sessionExercise);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.SessionExercises == null)
            {
                return NotFound();
            }

            var sessionExercise = await _context.SessionExercises
                .Include(s => s.ExerciseType)
                .Include(s => s.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sessionExercise == null)
            {
                return NotFound();
            }

            return View(sessionExercise);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.SessionExercises == null)
            {
                return Problem("Entity set 'ApplicationDbContext.SessionExercises'  is null.");
            }
            var sessionExercise = await _context.SessionExercises.FindAsync(id);
            if (sessionExercise != null)
            {
                _context.SessionExercises.Remove(sessionExercise);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SessionExerciseExists(int id)
        {
          return (_context.SessionExercises?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
