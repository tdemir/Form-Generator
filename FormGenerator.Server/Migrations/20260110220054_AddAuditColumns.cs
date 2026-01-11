using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FormGenerator.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Forms",
                newName: "CreatedDate");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "FormDatas",
                newName: "CreatedDate");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedDate",
                table: "Forms",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "Forms",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "FormFields",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedDate",
                table: "FormFields",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "FormFields",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "FormFieldGroups",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedDate",
                table: "FormFieldGroups",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "FormFieldGroups",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedDate",
                table: "FormDatas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "FormDatas",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedDate",
                table: "Forms");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "Forms");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "FormFields");

            migrationBuilder.DropColumn(
                name: "DeletedDate",
                table: "FormFields");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "FormFields");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "FormFieldGroups");

            migrationBuilder.DropColumn(
                name: "DeletedDate",
                table: "FormFieldGroups");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "FormFieldGroups");

            migrationBuilder.DropColumn(
                name: "DeletedDate",
                table: "FormDatas");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "FormDatas");

            migrationBuilder.RenameColumn(
                name: "CreatedDate",
                table: "Forms",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "CreatedDate",
                table: "FormDatas",
                newName: "CreatedAt");
        }
    }
}
