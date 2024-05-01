using Microsoft.EntityFrameworkCore.Migrations;
using StatImageGen.Api.Core.Domain;
using StatImageGen.Api.Core.Domain.ValueObjects;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StatImageGen.Api.Core.Infrastructures.Migrations
{
    /// <inheritdoc />
    public partial class Seed_templates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Template",
                columns: new[] { "Id", "Description", "Hidden", "IsDefault", "Name", "Path" },
                values: new object[,]
                {
                    { 1L, "Выдается всем новичкам сервера.", false, true, "Undefined", Path.Combine(TemplateConstants.TemplatesDirectory, $"{Templates.Undefined.Value}.html") },
                    { 2L, "Выдается пользователям достигшим 5-го уровня на сервере.", false, true, "User", Path.Combine(TemplateConstants.TemplatesDirectory, $"{Templates.User.Value}.html") },
                    { 3L, "Выдается пользователям достигшим 10-го уровня на сервере.", false, true, "Junior", Path.Combine(TemplateConstants.TemplatesDirectory, $"{Templates.Junior.Value}.html")},
                    { 4L, "Выдается пользователям достигшим 15-го уровня на сервере.", false, true, "Hacker", Path.Combine(TemplateConstants.TemplatesDirectory, $"{Templates.Hacker.Value}.html") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Template",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "Template",
                keyColumn: "Id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "Template",
                keyColumn: "Id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "Template",
                keyColumn: "Id",
                keyValue: 4L);
        }
    }
}
