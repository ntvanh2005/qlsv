using System;
using System.ComponentModel.DataAnnotations;

namespace qlsv.Models
{
    public class ThongBao
    {
        [Key]
        public int MaTB { get; set; }
        public string? TieuDe { get; set; }
        public string? NoiDung { get; set; }
        public DateTime NgayDang { get; set; }
        public string? NguoiDang { get; set; }
    }
}
