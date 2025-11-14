using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using qlsv.Models;

namespace qlsv.Controllers
{
    public class HocPhanController : Controller
    {
        private readonly DataContext _context;

        public HocPhanController(DataContext context)
        {
            _context = context;
        }

        // ======= INDEX + SEARCH =======
        public async Task<IActionResult> Index(string searchString)
        {
            var query = _context.HocPhan.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(h =>
                    (h.TenHP ?? "").Contains(searchString) ||
                    h.MaHP.ToString().Contains(searchString)
                );
            }

            ViewBag.SearchString = searchString;
            return View(await query.ToListAsync());
        }

        // ======= DETAILS =======
        public async Task<IActionResult> Details(int id)
        {
            var hp = await _context.HocPhan.FindAsync(id);

            if (hp == null)
                return NotFound();

            return View(hp);
        }

        // ======= CREATE (GET) =======
        public IActionResult Create()
        {
            return View();
        }

        // ======= CREATE (POST) =======
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HocPhan hp)
        {
            // Bỏ validate MaHP vì nó tự tăng
            ModelState.Remove("MaHP");

            if (ModelState.IsValid)
            {
                _context.HocPhan.Add(hp);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(hp);
        }

        // ======= EDIT (GET) =======
        public async Task<IActionResult> Edit(int id)
        {
            var hp = await _context.HocPhan.FindAsync(id);
            if (hp == null)
                return NotFound();

            return View(hp);
        }

        // ======= EDIT (POST) =======
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HocPhan hp)
        {
            if (id != hp.MaHP)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(hp);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.HocPhan.Any(e => e.MaHP == id))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(hp);
        }

        // ======= DELETE (GET) =======
        public async Task<IActionResult> Delete(int id)
        {
            var hp = await _context.HocPhan.FindAsync(id);

            if (hp == null)
                return NotFound();

            return View(hp);
        }

        // ======= DELETE (POST) =======
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hp = await _context.HocPhan.FindAsync(id);

            if (hp == null)
                return NotFound();

            _context.HocPhan.Remove(hp);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
