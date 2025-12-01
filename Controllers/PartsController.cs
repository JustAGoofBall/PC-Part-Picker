using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PC_Part_Picker.Data;
using PC_Part_Picker.Models;

namespace PC_Part_Picker.Controllers
{
    public class PartsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<PartsController> _logger;

        public PartsController(ApplicationDbContext context, IWebHostEnvironment env, ILogger<PartsController> logger)
        {
            _context = context;
            _env = env;
            _logger = logger;
        }

        // GET: Parts/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _context.Categories
                .AsNoTracking()
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToListAsync();

            return View(new Part());
        }

        // POST: Parts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Part part, IFormFile image, string selectedCategoryId)
        {
            // Repopulate categories for redisplay on error
            ViewBag.Categories = await _context.Categories
                .AsNoTracking()
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToListAsync();

            // Basic model validation
            if (!ModelState.IsValid)
            {
                return View(part);
            }

            // Bind selected category id (view previously used name "selectedCategoryId")
            if (!string.IsNullOrWhiteSpace(selectedCategoryId))
            {
                if (int.TryParse(selectedCategoryId, out var catId))
                {
                    // Verify category exists to avoid FK constraint failure
                    var exists = await _context.Categories.AnyAsync(c => c.Id == catId);
                    if (!exists)
                    {
                        ModelState.AddModelError("selectedCategoryId", "Selected category does not exist.");
                        return View(part);
                    }

                    part.CategoryId = catId;
                }
                else
                {
                    ModelState.AddModelError("selectedCategoryId", "Invalid category selection.");
                    return View(part);
                }
            }
            else
            {
                part.CategoryId = null; // allows "no category"
            }

            // Handle file upload
            if (image != null && image.Length > 0)
            {
                var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var uploadsRoot = Path.Combine(webRoot, "uploads", "parts");

                try
                {
                    if (!Directory.Exists(uploadsRoot))
                    {
                        Directory.CreateDirectory(uploadsRoot);
                    }

                    var ext = Path.GetExtension(image.FileName);
                    var fileName = $"{Guid.NewGuid():N}{ext}";
                    var filePath = Path.Combine(uploadsRoot, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    // Store a web-friendly relative path
                    part.ImagePath = $"/uploads/parts/{fileName}";
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error saving uploaded image for part");
                    ModelState.AddModelError(string.Empty, "Unable to save uploaded image.");
                    return View(part);
                }
            }

            try
            {
                _context.Parts.Add(part);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error creating part");
                ModelState.AddModelError(string.Empty, "Unable to save part to the database.");
                return View(part);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating part");
                ModelState.AddModelError(string.Empty, "Unexpected error occurred.");
                return View(part);
            }
        }

        // Minimal Index action so RedirectToAction works (implement list as needed)
        public async Task<IActionResult> Index()
        {
            var parts = await _context.Parts.Include(p => p.Category).AsNoTracking().ToListAsync();
            return View(parts);
        }
    }
}
