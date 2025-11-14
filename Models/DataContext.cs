using Microsoft.EntityFrameworkCore;

namespace qlsv.Models
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options)
            : base(options)
        {
        }

        public DbSet<tblMenu> tbl_Menu { get; set; }
        public DbSet<HocPhan> HocPhan { get; set; }
        public DbSet<ThongBao> ThongBao { get; set; }
        public DbSet<LopHocPhan> LopHocPhan { get; set; }
        public DbSet<KhoaVien> KhoaViens { get; set; }
        public DbSet<NganhModel> Nganhs { get; set; }
        public DbSet<SinhVien> SinhVien { get; set; }
        public DbSet<BaiTap> BaiTap { get; set; }


        // Giảng viên (SỬA TÊN DbSet)
        public DbSet<GiangVien> GiangViens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình SetNull khi xóa giảng viên
            modelBuilder.Entity<LopHocPhan>()
                .HasOne(l => l.GiangVien)
                .WithMany()
                .HasForeignKey(l => l.MaGV)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
