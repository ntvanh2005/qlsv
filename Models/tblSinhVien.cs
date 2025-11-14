using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("SinhVien")]
public class SinhVien
{
    [Key]
    [Display(Name = "Mã sinh viên")]
    public int MaSV { get; set; }

    [Required(ErrorMessage = "Họ tên không được để trống")]
    [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự")]
    [RegularExpression(@"^[a-zA-ZÀ-ỹ\s]+$", ErrorMessage = "Họ tên không được chứa số hoặc ký tự đặc biệt")]
    [Display(Name = "Họ tên")]
    public string? HoTen { get; set; }

    [Required(ErrorMessage = "Ngày sinh không được để trống")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày sinh")]
    public DateTime NgaySinh { get; set; }

    [Required(ErrorMessage = "Giới tính không được để trống")]
    [StringLength(10)]
    [Display(Name = "Giới tính")]
    public string? GioiTinh { get; set; }

    [Required(ErrorMessage = "Email không được để trống")]
    [StringLength(100)]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Số điện thoại không được để trống")]
    [StringLength(15)]
    [RegularExpression(@"^(0|\+84)(\d{9})$", ErrorMessage = "Số điện thoại không hợp lệ (vd: 0987654321 hoặc +84987654321)")]
    [Display(Name = "Số điện thoại")]
    public string? SDT { get; set; }

    [Required(ErrorMessage = "Mã lớp không được để trống")]
    [Range(1, int.MaxValue, ErrorMessage = "Mã lớp phải là số dương")]
    [Display(Name = "Mã lớp")]
    public int MaLop { get; set; }
}
