using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace qlsv.Models
{
    [Table("tblMenu")]
    public class tblMenu
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MenuID { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Tên menu")]
        public string? MenuName { get; set; }

        [Display(Name = "Kích hoạt")]
        public bool IsActive { get; set; } = true;

        [StringLength(100)]
        [Display(Name = "Controller")]
        public string? ControllerName { get; set; }

        [StringLength(100)]
        [Display(Name = "Action")]
        public string? ActionName { get; set; }

        [Display(Name = "Cấp menu")]
        public int Levels { get; set; } = 1;

        [Display(Name = "Menu cha")]
        public int? ParentID { get; set; }

        [StringLength(200)]
        [Display(Name = "Đường dẫn")]
        public string? Link { get; set; }

        [Display(Name = "Thứ tự hiển thị")]
        public int MenuOrder { get; set; } = 1;

        [Display(Name = "Vị trí hiển thị")]
        public int Position { get; set; } = 1; // 1 = Header, 2 = Footer

        // Liên kết tự tham chiếu (Menu con - Menu cha)
        [ForeignKey("ParentID")]
        public virtual tblMenu? ParentMenu { get; set; }

        public virtual ICollection<tblMenu>? SubMenus { get; set; }
        public string? Icon { get; set; }
    }
}
