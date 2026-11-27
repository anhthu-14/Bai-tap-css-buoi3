
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _31241026521_NguyenDangAnhThu.Data;
using _31241026521_NguyenDangAnhThu.Models;

namespace _31241026521_NguyenDangAnhThu.Controllers
{
    public class GenresController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GenresController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Genres
        public async Task<IActionResult> Index()
        {
            var genres = await _context.Genres
                .OrderBy(g => g.Name)
                .ToListAsync();

            return View(genres);
        }

        // GET: Genres/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var genre = await _context.Genres
                .FirstOrDefaultAsync(g => g.ID == id);

            if (genre == null)
                return NotFound();

            return View(genre);
        }

        // GET: Genres/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Genres/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Genre genre)
        {
            if (!ModelState.IsValid)
                return View(genre);

            _context.Genres.Add(genre);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm thể loại thành công.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Genres/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var genre = await _context.Genres.FindAsync(id);

            if (genre == null)
                return NotFound();

            return View(genre);
        }

        // POST: Genres/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Genre input)
        {
            if (id != input.ID)
                return NotFound();

            if (!ModelState.IsValid)
                return View(input);

            var genre = await _context.Genres.FindAsync(id);

            if (genre == null)
                return NotFound();

            genre.Name = input.Name;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật thể loại thành công.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Genres/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var genre = await _context.Genres
                .FirstOrDefaultAsync(g => g.ID == id);

            if (genre == null)
                return NotFound();

            return View(genre);
        }

        // POST: Genres/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var genre = await _context.Genres.FindAsync(id);

            if (genre == null)
                return NotFound();

            bool hasMovies = await _context.Movies
                .AnyAsync(m => m.GenreID == id);

            if (hasMovies)
            {
                TempData["Error"] =
                    "Không thể xóa thể loại đang có phim sử dụng.";

                return RedirectToAction(nameof(Index));
            }

            _context.Genres.Remove(genre);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xóa thể loại thành công.";

            return RedirectToAction(nameof(Index));
        }
    }
}
