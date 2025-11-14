using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("BaiTap")]
public class BaiTap
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]   // TỰ TĂNG
    public int MaBT { get; set; }

    [Required(ErrorMessage = "Tên bài tập không được bỏ trống")]
    [StringLength(100)]
    public string? TenBT { get; set; }

    [StringLength(500)]
    public string? NoiDung { get; set; }

    [Required(ErrorMessage = "Hạn nộp bắt buộc")]
    [DataType(DataType.Date)]
    public DateTime? HanNop { get; set; }

    [Required(ErrorMessage = "Mã lớp học phần bắt buộc")]
    public int? MaLHP { get; set; }
}
