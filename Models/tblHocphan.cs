using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("HocPhan")]
public class HocPhan
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]   // TỰ TĂNG
    public int MaHP { get; set; }

    [Required(ErrorMessage = "Tên học phần không được bỏ trống")]
    [StringLength(100, ErrorMessage = "Tên học phần tối đa 100 ký tự")]
    [RegularExpression(@"^[a-zA-Z0-9À-ỹ\s]+$", 
        ErrorMessage = "Tên học phần không được chứa ký tự đặc biệt")]
    public string? TenHP { get; set; }

    [Range(1, 10, ErrorMessage = "Số tín chỉ phải từ 1 đến 10")]
    public int? SoTinChi { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Mã khoa viện phải lớn hơn 0")]
    public int? MaKhoaVien { get; set; }
}
