using Befit.Data;
using Befit.DTOs;
using Befit.Models;
using Humanizer;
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
    public class TrainingSessionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public TrainingSessionsController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

     

        // GET: TrainingSessions
        public async Task<IActionResult> Index()
        {
            return View(await _context.TrainingSession.Where(e => e.CreatedById == _userManager.GetUserId(User)).ToListAsync());
        }

        // GET: TrainingSessions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trainingSession = await _context.TrainingSession
                .Where(e => e.CreatedById == _userManager.GetUserId(User))
                .FirstOrDefaultAsync(m => m.Id == id);
            if (trainingSession == null)
            {
                return NotFound();
            }

            return View(trainingSession);
        }

        // GET: TrainingSessions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TrainingSessions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Start,End")] TrainingSessionDTO dto)
        {
            var userId = _userManager.GetUserId(User);

         
            var trainingSession = new TrainingSession
            {
                Start = dto.Start,
                End = dto.End,
                CreatedById = userId
            };


            if (ModelState.IsValid)
            {
                _context.Add(trainingSession);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(trainingSession);
        }

        // GET: TrainingSessions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trainingSession = await _context.TrainingSession
                .Where(t => t.CreatedById == _userManager.GetUserId(User))
                .FirstOrDefaultAsync(t => t.Id == id);
            if (trainingSession == null)
            {
                return NotFound();
            }
            return View(trainingSession);
        }

        // POST: TrainingSessions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Start,End")] TrainingSessionDTO dto)
        {
          

            var trainingSession = await _context.TrainingSession
                .Where(t => t.CreatedById == _userManager.GetUserId(User))
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trainingSession == null)
                return NotFound();

            if (ModelState.IsValid)
            {
                trainingSession.Start = dto.Start;
                trainingSession.End = dto.End;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(trainingSession);
        }

        // GET: TrainingSessions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trainingSession = await _context.TrainingSession
                .Where(e => e.CreatedById == _userManager.GetUserId(User))
                .FirstOrDefaultAsync(m => m.Id == id);
            if (trainingSession == null)
            {
                return NotFound();
            }

            return View(trainingSession);
        }

        // POST: TrainingSessions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var trainingSession = await _context.TrainingSession
                .Where(t => t.CreatedById == _userManager.GetUserId(User))
                .FirstOrDefaultAsync(t => t.Id == id);
            if (trainingSession != null)
            {
                _context.TrainingSession.Remove(trainingSession);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TrainingSessionExists(int id)
        {
            return _context.TrainingSession.Any(e => e.Id == id);
        }
    }
}
