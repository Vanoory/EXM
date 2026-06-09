using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EXAM_EF.Migrations
{
    /// <inheritdoc />
    public partial class AddReservedFor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ReservedFor",
                table: "Books",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReservedFor",
                table: "Books");
        }
    }
}
