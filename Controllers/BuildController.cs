using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PC_Part_Picker.Data;

namespace PC_Part_Picker.Controllers
{
    public class BuildController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BuildController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Eager-load parts for the view
            var builds = await _context.Builds
                .Include(b => b.Parts)
                .ToListAsync();

            return View(builds);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var build = await _context.Builds
                .Include(b => b.Parts)
                .FirstOrDefaultAsync(b => b.Id == id.Value);

            if (build == null) return NotFound();
            return View(build);
        }
    }
}
