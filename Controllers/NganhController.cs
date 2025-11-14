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
    public class NganhController : Controller
    {
        private readonly DataContext _context;

        public NganhController(DataContext context)
        {
            _context = context;
        }

        // Danh sách ngành
        public async Task<IActionResult> Index()
        {
            var list = await _context.Nganhs.Include(x => x.KhoaVien)
                .ToListAsync();
            return View(list);
        }

        // GET: Create
        public IActionResult Create()
        {
            ViewBag.KhoaVien = _context.KhoaViens.ToList();
            return View();
        }

        // POST: Create
        [HttpPost]
        public async Task<IActionResult> Create(NganhModel model)
        {
            if (ModelState.IsValid)
            {
                _context.Nganhs.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.KhoaVien = _context.KhoaViens.ToList();
            return View(model);
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var nganh = await _context.Nganhs.FindAsync(id);
            if (nganh == null) return NotFound();

            ViewBag.KhoaVien = _context.KhoaViens.ToList();
            return View(nganh);
        }

        // POST: Edit
        [HttpPost]
        public async Task<IActionResult> Edit(NganhModel model)
        {
            if (ModelState.IsValid)
            {
                _context.Nganhs.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.KhoaVien = _context.KhoaViens.ToList();
            return View(model);
        }

        // GET: Delete Confirmation
        public async Task<IActionResult> Delete(int id)
        {
            var nganh = await _context.Nganhs.Include(x => x.KhoaVien).FirstOrDefaultAsync(x => x.MaNganh == id);
            if (nganh == null) return NotFound();

            return View(nganh);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nganh = await _context.Nganhs.FindAsync(id);
            if (nganh != null)
            {
                _context.Nganhs.Remove(nganh);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}
