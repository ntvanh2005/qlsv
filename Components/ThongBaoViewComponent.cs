using Microsoft.AspNetCore.Mvc;
using qlsv.Models;
using System.Linq;

public class ThongBaoViewComponent : ViewComponent
{
    private readonly DataContext _context;

    public ThongBaoViewComponent(DataContext context)
    {
        _context = context;
    }

    public IViewComponentResult Invoke()
    {
        var data = _context.ThongBao
            .OrderByDescending(x => x.NgayDang)
            .Take(5)
            .ToList();

        return View(data);
    }
}
