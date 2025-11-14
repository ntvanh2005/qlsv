using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace qlsv.Models
{
    [Table("KhoaVien")]

    public class KhoaVien
    {
        [Key]
        public int MaKhoaVien { get; set; }

        [Required(ErrorMessage = "Tên khoa không được để trống!")]
        [StringLength(100, ErrorMessage = "Tên khoa không được vượt quá 100 ký tự!")]
        [Display(Name = "Tên Khoa")]
        public string? TenKhoaVien { get; set; }

        [Required(ErrorMessage = "Mô tả không được để trống!")]
        [Display(Name = "Mô Tả")]
        public string? MoTa { get; set; }
    }
}