using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using qlsv.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace qlsv.Controllers
{
    public class PhanQuyenController : Controller
    {
        private readonly DataContext _context;

        public PhanQuyenController(DataContext context)
        {
            _context =context;
        }

        public IActionResult Index()
        {
            var mnList = _context.tbl_Menu.OrderBy(m=>m.MenuID).ToList();
            return View(mnList);
        }
    }
}