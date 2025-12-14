using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartAttendanceAPI.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Attendances",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StuID = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                    LectureCode = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    Group = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Time = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    LocationJson = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "{\"Lat\":0,\"Lng\":0}")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendances", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Doctors",
                columns: table => new
                {
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Pass = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LecturesJson = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "[]"),
                    LastLogin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctors", x => x.Email);
                });

            migrationBuilder.CreateTable(
                name: "Lectures",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    LectureName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DoctorEmail = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DurationJson = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "{\"Hours\":0,\"Minutes\":0}"),
                    LocationJson = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "{\"Lat\":0,\"Lng\":0}"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lectures", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "SavedAttendances",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LectureCode = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    LectureName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    RecordsJson = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "[]"),
                    SavedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavedAttendances", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                    Pass = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Group = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_LectureCode",
                table: "Attendances",
                column: "LectureCode");

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_StuID",
                table: "Attendances",
                column: "StuID");

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_StuID_LectureCode",
                table: "Attendances",
                columns: new[] { "StuID", "LectureCode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attendances");

            migrationBuilder.DropTable(
                name: "Doctors");

            migrationBuilder.DropTable(
                name: "Lectures");

            migrationBuilder.DropTable(
                name: "SavedAttendances");

            migrationBuilder.DropTable(
                name: "Students");
        }
    }
}
