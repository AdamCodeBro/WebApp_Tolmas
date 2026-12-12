using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using WebApp_Tolmas.Models;

namespace WebApp_Tolmas.Controllers {
    public class ReviewsController : Controller {
        private readonly AppDbContext _context;

        public ReviewsController(AppDbContext context) {
            _context = context;
        }

        // STEP 6: GET Index (List of records)
        public async Task<IActionResult> Index() {
            // Include the related School table, order by newest date first
            var reviews = await _context.SchoolReviews
                .Include(r => r.School)
                .OrderByDescending(r => r.VisitDate)
                .ToListAsync();

            return View(reviews);
        }

        // STEP 4: GET Create (Show the form)
        public IActionResult Create() {
            // Prepare dropdown options for the connected table
            ViewData["SchoolId"] = new SelectList(_context.Schools, "Id", "Name");

            // Create a new instance and set the default date to today
            var defaultModel = new SchoolReview {
                VisitDate = DateTime.Today
            };

            return View(defaultModel);
        }

        // STEP 5: POST Create (Save the data)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SchoolReview review) {
            if (ModelState.IsValid) {
                // 1. Add the new record
                _context.Add(review);

                // 2. Save changes to the database
                await _context.SaveChangesAsync();

                // 3. Put a success message in TempData
                TempData["Message"] = "Review successfully saved!";

                // 4. Go to the Index page
                return RedirectToAction(nameof(Index));
            }

            // 5. Not valid: prepare the dropdown list again
            ViewData["SchoolId"] = new SelectList(_context.Schools, "Id", "Name", review.SchoolId);

            // 6. Show the form again with the data the user typed
            return View(review);
        }
    }
}