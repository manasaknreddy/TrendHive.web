using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrendHive.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddDescriptionToHomeSlider : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "HomeSliders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "HomeSliders");
        }
    }
}
