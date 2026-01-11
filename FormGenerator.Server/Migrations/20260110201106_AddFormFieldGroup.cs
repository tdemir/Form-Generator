using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FormGenerator.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddFormFieldGroup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GroupName",
                table: "FormFields");

            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "FormFields",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FormFieldGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false),
                    FormId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormFieldGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormFieldGroups_Forms_FormId",
                        column: x => x.FormId,
                        principalTable: "Forms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FormFields_GroupId",
                table: "FormFields",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_FormFieldGroups_FormId",
                table: "FormFieldGroups",
                column: "FormId");

            migrationBuilder.AddForeignKey(
                name: "FK_FormFields_FormFieldGroups_GroupId",
                table: "FormFields",
                column: "GroupId",
                principalTable: "FormFieldGroups",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FormFields_FormFieldGroups_GroupId",
                table: "FormFields");

            migrationBuilder.DropTable(
                name: "FormFieldGroups");

            migrationBuilder.DropIndex(
                name: "IX_FormFields_GroupId",
                table: "FormFields");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "FormFields");

            migrationBuilder.AddColumn<string>(
                name: "GroupName",
                table: "FormFields",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }
    }
}
