using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using qlsv.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace qlsv.Controllers
{
     public class ThongBaoController : Controller
    {
        private readonly DataContext _context;

        public ThongBaoController(DataContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? keyword)
        {
            var data = _context.ThongBao.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
                data = data.Where(x => x.TieuDe!.Contains(keyword));

            return View(data.OrderByDescending(x => x.NgayDang).ToList());
        }

        public IActionResult Delete(int id)
        {
            var tb = _context.ThongBao.FirstOrDefault(x => x.MaTB == id);
            if (tb != null)
            {
                _context.ThongBao.Remove(tb);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}