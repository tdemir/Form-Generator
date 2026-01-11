using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FormGenerator.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddFieldVisibleInList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "VisibleInList",
                table: "FormFields",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VisibleInList",
                table: "FormFields");
        }
    }
}
