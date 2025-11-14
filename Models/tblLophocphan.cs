using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace qlsv.Models
{
    [Table("LopHocPhan")]
    public class LopHocPhan
    {
        [Key]
        public int MaLHP { get; set; }

        public int MaHP { get; set; }

        public int? MaGV { get; set; }

        [StringLength(20)]
        public string? HocKy { get; set; }

        [StringLength(20)]
        public string? NamHoc { get; set; }
// phải nullable mới set null được
        public GiangVien? GiangVien { get; set; }
    }
}
