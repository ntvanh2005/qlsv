using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace qlsv.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSetNull : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LopHocPhan",
                columns: table => new
                {
                    MaLHP = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHP = table.Column<int>(type: "int", nullable: false),
                    MaGV = table.Column<int>(type: "int", nullable: true),
                    HocKy = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    NamHoc = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LopHocPhan", x => x.MaLHP);
                    table.ForeignKey(
                        name: "FK_LopHocPhan_GiangVien_MaGV",
                        column: x => x.MaGV,
                        principalTable: "GiangVien",
                        principalColumn: "MaGV",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GiangVien_MaKhoaVien",
                table: "GiangVien",
                column: "MaKhoaVien");

            migrationBuilder.CreateIndex(
                name: "IX_LopHocPhan_MaGV",
                table: "LopHocPhan",
                column: "MaGV");

            migrationBuilder.CreateIndex(
                name: "IX_Nganh_MaKhoaVien",
                table: "Nganh",
                column: "MaKhoaVien");

            migrationBuilder.CreateIndex(
                name: "IX_tblMenu_ParentID",
                table: "tblMenu",
                column: "ParentID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HocPhan");

            migrationBuilder.DropTable(
                name: "LopHocPhan");

            migrationBuilder.DropTable(
                name: "Nganh");

            migrationBuilder.DropTable(
                name: "tblMenu");

            migrationBuilder.DropTable(
                name: "ThongBao");

            migrationBuilder.DropTable(
                name: "GiangVien");

            migrationBuilder.DropTable(
                name: "KhoaVien");
        }
    }
}
