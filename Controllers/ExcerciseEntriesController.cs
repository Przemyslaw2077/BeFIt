using Befit.Data;
using Befit.DTOs;
using Befit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Befit.Controllers
{
    [Authorize]
    public class ExcerciseEntriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public ExcerciseEntriesController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        // GET: ExcerciseEntries
        public async Task<IActionResult> Index()
        {

            var applicationDbContext = _context.ExcerciseEntry.Include(e => e.ExcerciseType).Include(e => e.TrainingSession).Where(e => e.CreatedById == _userManager.GetUserId(User));
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: ExcerciseEntries/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var excerciseEntry = await _context.ExcerciseEntry
                .Include(e => e.ExcerciseType)
                .Include(e => e.TrainingSession)
                .Where(e => e.CreatedById == _userManager.GetUserId(User))
                .FirstOrDefaultAsync(m => m.Id == id);
            if (excerciseEntry == null)
            {
                return NotFound();
            }

            return View(excerciseEntry);
        }

        // GET: ExcerciseEntries/Create
        public IActionResult Create()
        {
            var userId = _userManager.GetUserId(User);

            var sessions = _context.TrainingSession
                .Where(s => s.CreatedById == userId && s.Start != null)
                .ToList();


            ViewBag.TrainingSessionId = sessions.Any()
                ? new SelectList(sessions, "Id", "Start")
                : new SelectList(new List<TrainingSession>(), "Id", "Start");


            var exercises = _context.ExcerciseType.ToList();
            ViewBag.ExerciseTypeId = exercises.Any()
                ? new SelectList(exercises, "Id", "Name")
                : new SelectList(new List<ExcerciseType>(), "Id", "Name");

            return View(); 
        }

        // POST: ExcerciseEntries/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ExerciseTypeId,TrainingSessionId,Sets,Repeat,Weight")] ExerciseEntryDTO dto)
        {
            Console.WriteLine($"ExerciseTypeId = {dto.ExerciseTypeId}");
            Console.WriteLine($"TrainingSessionId = {dto.TrainingSessionId}");

            var userId = _userManager.GetUserId(User);

            var excerciseEntry = new ExcerciseEntry
            {
                excerciseTypeId = dto.ExerciseTypeId,
                trainingSessionId = dto.TrainingSessionId,
                sets = dto.Sets,
                Repeat = dto.Repeat,
                weight = dto.Weight,
                CreatedById = userId
            };




            if (ModelState.IsValid)
            {
                _context.Add(excerciseEntry);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }


            ViewBag.ExerciseTypeId = new SelectList(_context.ExcerciseType.ToList(), "Id", "Name");
            ViewBag.TrainingSessionId = new SelectList(
                _context.TrainingSession
                    .Where(s => s.CreatedById == _userManager.GetUserId(User))
                    .ToList(),
                "Id",
                "StartTime"
            );
            return View(excerciseEntry);
        }

        // GET: ExcerciseEntries/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var excerciseEntry = await _context.ExcerciseEntry.FindAsync(id);
            if (excerciseEntry == null)
            {
                return NotFound();
            }
            ViewData["trainingSessionId"] = new SelectList(
                _context.TrainingSession.Where(s => s.CreatedById == _userManager.GetUserId(User)),
                "Id",
                "StartTime",
                excerciseEntry.trainingSessionId
            );

            ViewData["excerciseTypeId"] = new SelectList(
                _context.ExcerciseType,
                "Id",
                "Name",
                excerciseEntry.excerciseTypeId
            );
            return View(excerciseEntry);
        }

        // POST: ExcerciseEntries/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,weight,sets,repeat,trainingSessionId,excerciseTypeId")] ExcerciseEntry excerciseEntry)
        {
            if (id != excerciseEntry.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(excerciseEntry);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExcerciseEntryExists(excerciseEntry.Id))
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
            ViewData["trainingSessionId"] = new SelectList(
                _context.TrainingSession.Where(s => s.CreatedById == _userManager.GetUserId(User)),
                "Id",
                "StartTime",
                excerciseEntry.trainingSessionId
            );

            ViewData["excerciseTypeId"] = new SelectList(
                _context.ExcerciseType,
                "Id",
                "Name",
                excerciseEntry.excerciseTypeId
            );
            return View(excerciseEntry);
        }

        // GET: ExcerciseEntries/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var excerciseEntry = await _context.ExcerciseEntry
                .Include(e => e.ExcerciseType)
                .Include(e => e.TrainingSession)
                .Where(e => e.CreatedById == _userManager.GetUserId(User))
                .FirstOrDefaultAsync(m => m.Id == id);
            if (excerciseEntry == null)
            {
                return NotFound();
            }

            return View(excerciseEntry);
        }

        // POST: ExcerciseEntries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var excerciseEntry = await _context.ExcerciseEntry.FindAsync(id);
            if (excerciseEntry != null)
            {
                _context.ExcerciseEntry.Remove(excerciseEntry);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ExcerciseEntryExists(int id)
        {
            return _context.ExcerciseEntry.Any(e => e.Id == id);
        }
    }
}
