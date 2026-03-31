using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mta_Project.Migrations
{
    /// <inheritdoc />
    public partial class TkE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ResetToken",
                table: "_UsersMTA",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "TokenExpires",
                table: "_UsersMTA",
                type: "datetime(6)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResetToken",
                table: "_UsersMTA");

            migrationBuilder.DropColumn(
                name: "TokenExpires",
                table: "_UsersMTA");
        }
    }
}
