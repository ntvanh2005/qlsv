using System.Linq;
using Microsoft.AspNetCore.Mvc;
using qlsv.Models;

namespace qlsv.Controllers
{
    public class LopHocPhanController : Controller
    {
        private readonly DataContext _context;

        public LopHocPhanController(DataContext context)
        {
            _context = context;
        }

        // 📋 Danh sách
        public IActionResult Index()
        {
            var data = _context.LopHocPhan.ToList();
            return View(data);
        }

        // ➕ Thêm mới
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(LopHocPhan model)
        {
            if (ModelState.IsValid)
            {
                _context.LopHocPhan.Add(model);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // ✏️ Sửa
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var lhp = _context.LopHocPhan.FirstOrDefault(x => x.MaLHP == id);
            if (lhp == null) return NotFound();
            return View(lhp);
        }

        [HttpPost]
        public IActionResult Edit(LopHocPhan model)
        {
            if (ModelState.IsValid)
            {
                _context.LopHocPhan.Update(model);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // ❌ Xóa
        public IActionResult Delete(int id)
        {
            var lhp = _context.LopHocPhan.FirstOrDefault(x => x.MaLHP == id);
            if (lhp != null)
            {
                _context.LopHocPhan.Remove(lhp);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
