using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FormGenerator.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddGroupStyling : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ShowBorder",
                table: "FormFieldGroups",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ShowTitle",
                table: "FormFieldGroups",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShowBorder",
                table: "FormFieldGroups");

            migrationBuilder.DropColumn(
                name: "ShowTitle",
                table: "FormFieldGroups");
        }
    }
}
