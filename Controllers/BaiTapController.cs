using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using qlsv.Models;

namespace qlsv.Controllers
{
    public class BaiTapController : Controller
    {
        private readonly DataContext _context;

        public BaiTapController(DataContext context)
        {
            _context = context;
        }

        // ===== INDEX + SEARCH =====
        public async Task<IActionResult> Index(string searchString)
        {
            var query = _context.BaiTap.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(b =>
                    (b.TenBT ?? "").Contains(searchString) ||
                    b.MaBT.ToString().Contains(searchString)
                );
            }

            ViewBag.SearchString = searchString;
            return View(await query.ToListAsync());
        }

        // ===== DETAILS =====
        public async Task<IActionResult> Details(int id)
        {
            var bt = await _context.BaiTap.FindAsync(id);
            if (bt == null) return NotFound();

            return View(bt);
        }

        // ===== CREATE GET =====
        public IActionResult Create()
        {
            return View();
        }

        // ===== CREATE POST =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BaiTap bt)
        {
            ModelState.Remove("MaBT"); // Identity

            if (ModelState.IsValid)
            {
                _context.Add(bt);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(bt);
        }

        // ===== EDIT GET =====
        public async Task<IActionResult> Edit(int id)
        {
            var bt = await _context.BaiTap.FindAsync(id);
            if (bt == null) return NotFound();

            return View(bt);
        }

        // ===== EDIT POST =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BaiTap bt)
        {
            if (id != bt.MaBT) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bt);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.BaiTap.Any(x => x.MaBT == id))
                        return NotFound();

                    throw;
                } 

                return RedirectToAction(nameof(Index));
            }

            return View(bt);
        }

        // ===== DELETE GET =====
        public async Task<IActionResult> Delete(int id)
        {
            var bt = await _context.BaiTap.FindAsync(id);
            if (bt == null) return NotFound();

            return View(bt);
        }

        // ===== DELETE POST =====
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bt = await _context.BaiTap.FindAsync(id);
            if (bt == null) return NotFound();

            _context.BaiTap.Remove(bt);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
