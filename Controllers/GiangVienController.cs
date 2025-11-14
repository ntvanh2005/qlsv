using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using qlsv.Models;

namespace qlsv.Controllers
{
    public class GiangVienController : Controller
    {
        private readonly DataContext _context;

        public GiangVienController(DataContext context)
        {
            _context = context;
        }

        // Hàm load Dropdown
        private void LoadKhoaVienDropdown(object? selectedValue = null)
        {
            ViewBag.MaKhoaVien = new SelectList(
                _context.KhoaViens.ToList(),
                "MaKhoaVien",
                "TenKhoaVien",
                selectedValue
            );
        }

        // GET: GiangVien
        public async Task<IActionResult> Index()
        {
            return View(await _context.GiangViens.ToListAsync());
        }

        // GET: GiangVien/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var gv = await _context.GiangViens
                .Include(k => k.KhoaVien)
                .FirstOrDefaultAsync(m => m.MaGV == id);

            if (gv == null) return NotFound();

            return View(gv);
        }

        // GET: GiangVien/Create
        public IActionResult Create()
        {
            LoadKhoaVienDropdown(); 
            return View();
        }

        // POST: GiangVien/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GiangVien gv)
        {
            if (ModelState.IsValid)
            {
                _context.Add(gv);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            LoadKhoaVienDropdown(gv.MaKhoaVien);
            return View(gv);
        }

        // GET: GiangVien/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var gv = await _context.GiangViens.FindAsync(id);
            if (gv == null) return NotFound();

            LoadKhoaVienDropdown(gv.MaKhoaVien);
            return View(gv);
        }

        // POST: GiangVien/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GiangVien gv)
        {
            if (id != gv.MaGV) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(gv);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            LoadKhoaVienDropdown(gv.MaKhoaVien);
            return View(gv);
        }

        // GET: GiangVien/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var gv = await _context.GiangViens
                .Include(k => k.KhoaVien)
                .FirstOrDefaultAsync(m => m.MaGV == id);

            if (gv == null) return NotFound();

            return View(gv);
        }

        // POST: GiangVien/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var gv = await _context.GiangViens.FindAsync(id);

            if (gv == null)
                return NotFound();

            // 🔥 KIỂM TRA: Giảng viên có lớp học phần không
            bool dangDay = await _context.LopHocPhan.AnyAsync(x => x.MaGV == id);

            if (dangDay)
            {
                // Thông báo lỗi
                ModelState.AddModelError("", "Không thể xóa! Giảng viên đang phụ trách lớp học phần.");

                // Load lại thông tin để trả về view Delete
                gv = await _context.GiangViens
                        .Include(k => k.KhoaVien)
                        .FirstOrDefaultAsync(x => x.MaGV == id);

                return View("Delete", gv);
            }

            // Nếu không liên quan lớp học phần → xóa
            _context.GiangViens.Remove(gv);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
