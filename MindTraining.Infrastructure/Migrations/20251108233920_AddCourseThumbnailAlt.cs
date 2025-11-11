using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MindTraining.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseThumbnailAlt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ThumbnailAltHe",
                table: "Courses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1"),
                column: "ThumbnailAltHe",
                value: "תמונת קורס אימון מנטלי למטפלים");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ThumbnailAltHe",
                table: "Courses");
        }
    }
}
