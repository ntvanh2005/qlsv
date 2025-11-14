using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using qlsv.Models;

public class SinhVienController : Controller
{
    private readonly DataContext _context;

    public SinhVienController(DataContext context)
    {
        _context = context;
    }

    // GET: SinhVien
    public async Task<IActionResult> Index()
    {
        return View(await _context.SinhVien.ToListAsync());
    }

    // GET: Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SinhVien sv)
    {
        // ❌ Kiểm tra tuổi >= 17
        if ((DateTime.Now.Year - sv.NgaySinh.Year) < 17)
        {
            ModelState.AddModelError("NgaySinh", "Sinh viên phải từ 17 tuổi trở lên.");
        }

        // ❌ Kiểm tra trùng email
        bool emailExists = await _context.SinhVien
            .AnyAsync(x => x.Email == sv.Email);

        if (emailExists)
        {
            ModelState.AddModelError("Email", "Email đã tồn tại trong hệ thống.");
        }

        if (ModelState.IsValid)
        {
            _context.Add(sv);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(sv);
    }

    // GET: Edit
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var sv = await _context.SinhVien.FindAsync(id);
        if (sv == null) return NotFound();

        return View(sv);
    }

    // POST: Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SinhVien sv)
    {
        if (id != sv.MaSV) return NotFound();

        // ❌ Kiểm tra tuổi >= 17
        if ((DateTime.Now.Year - sv.NgaySinh.Year) < 17)
        {
            ModelState.AddModelError("NgaySinh", "Sinh viên phải từ 17 tuổi trở lên.");
        }

        // ❌ Kiểm tra trùng email (ngoại trừ chính sinh viên đó)
        bool emailExists = await _context.SinhVien
            .AnyAsync(x => x.Email == sv.Email && x.MaSV != sv.MaSV);

        if (emailExists)
        {
            ModelState.AddModelError("Email", "Email đã được sử dụng bởi sinh viên khác.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(sv);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.SinhVien.Any(e => e.MaSV == sv.MaSV))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(sv);
    }

    // GET: Delete
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var sv = await _context.SinhVien.FirstOrDefaultAsync(m => m.MaSV == id);
        if (sv == null) return NotFound();

        return View(sv);
    }

    // POST: Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var sv = await _context.SinhVien.FindAsync(id);
        if (sv != null)
        {
            _context.SinhVien.Remove(sv);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: Details
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var sv = await _context.SinhVien.FirstOrDefaultAsync(m => m.MaSV == id);
        if (sv == null) return NotFound();

        return View(sv);
    }
}
