using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MindTraining.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPageSectionVideoUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VideoUrl",
                table: "PageSections",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VideoUrl",
                table: "PageSections");
        }
    }
}
