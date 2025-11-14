using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace qlsv.Models
{
    [Table("Nganh")]
    public class NganhModel
    {
        [Key]
        public int MaNganh { get; set; }

        [Required]
        [StringLength(100)]
        public string? TenNganh { get; set; }

        [Required]
        [Display(Name = "Khoa Viện")]
        public int MaKhoaVien { get; set; }

        // Khóa ngoại
        [ForeignKey("MaKhoaVien")]
        public  KhoaVien?   KhoaVien{ get; set; }
    }
}
