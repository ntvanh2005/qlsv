using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace qlsv.Models
{
    [Table("PhanQuyen")]
    public class PhanQuyen
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Mã tài khoản")]
        public int ID { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Tên đăng nhập")]
        public string? TenDangNhap { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Mật khẩu")]
        public string? MatKhau { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Vai trò")]
        public string? VaiTro { get; set; }
    }
}
