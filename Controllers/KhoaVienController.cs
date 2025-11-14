using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using qlsv.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace qlsv.Controllers
{
    public class KhoaVienController : Controller
    {
        private readonly DataContext _context;

        public KhoaVienController(DataContext context)
        {
            _context = context;
        }

        // Hiển thị danh sách
        public async Task<IActionResult> Index()
        {
            var danhSach = await _context.KhoaViens.ToListAsync();
            return View(danhSach);
        }

        // GET: Thêm mới
        public IActionResult Create()
        {
            return View();
        }

        // POST: Thêm mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(KhoaVien model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.KhoaViens.Add(model);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        // GET: Sửa
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var khoaVien = await _context.KhoaViens.FindAsync(id);
            if (khoaVien == null) return NotFound();
            return View(khoaVien);
        }

        // POST: Sửa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, KhoaVien khoaVien)
        {
            if (id != khoaVien.MaKhoaVien) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(khoaVien);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.KhoaViens.Any(e => e.MaKhoaVien == id))
                        return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(khoaVien);
        }

        // Xóa
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var khoaVien = await _context.KhoaViens.FindAsync(id);
            if (khoaVien != null)
            {
                _context.KhoaViens.Remove(khoaVien);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}