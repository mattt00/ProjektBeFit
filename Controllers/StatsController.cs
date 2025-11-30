using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace BeFit.Controllers
{
    [Authorize] 
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public StatsController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var exercises = await _context.ExerciseTypes
                .Include(e => e.SessionExercises)
                .ThenInclude(s => s.TrainingSession)
                .ToListAsync();

            var statsList = exercises.Select(e => new ExerciseStatsViewModel
            {
                ExerciseName = e.Name,

                FrequencyLast4Weeks = e.SessionExercises
                    .Count(s => s.UserId == user.Id && 
                                s.TrainingSession != null &&
                                s.TrainingSession.EndDateTime >= DateTime.Now.AddDays(-28)),

                TotalReps = e.SessionExercises
                    .Where(s => s.UserId == user.Id)
                    .Sum(s => s.Sets * s.Reps),

                AvgWeight = e.SessionExercises.Any(s => s.UserId == user.Id)
                    ? Math.Round(e.SessionExercises.Where(s => s.UserId == user.Id).Average(s => s.Weight), 2)
                    : 0,

                MaxWeight = e.SessionExercises.Any(s => s.UserId == user.Id)
                    ? e.SessionExercises.Where(s => s.UserId == user.Id).Max(s => s.Weight)
                    : 0
            }).ToList();

           

            return View(statsList);
        }
    }
    }
