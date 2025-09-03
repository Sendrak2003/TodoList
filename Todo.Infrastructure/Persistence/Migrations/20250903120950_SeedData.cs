using Microsoft.EntityFrameworkCore.Migrations;
using BCrypt.Net;

#nullable disable

namespace Todo.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Добавляем тестового пользователя
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Username", "PasswordHash" },
                values: new object[] { "admin", BCrypt.Net.BCrypt.HashPassword("admin123") });

            // Добавляем тестовые задачи
            migrationBuilder.InsertData(
                table: "TodoItems",
                columns: new[] { "Title", "IsCompleted", "CreatedAtUtc", "CompletedAtUtc" },
                values: new object[,]
                {
                    { "Изучить Clean Architecture", false, DateTime.UtcNow, null },
                    { "Создать API для Todo приложения", false, DateTime.UtcNow, null },
                    { "Настроить базу данных", true, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(-1) },
                    { "Добавить аутентификацию", false, DateTime.UtcNow, null },
                    { "Написать тесты", false, DateTime.UtcNow, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Удаляем добавленные данные
            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Title",
                keyValue: "Изучить Clean Architecture");

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Title",
                keyValue: "Создать API для Todo приложения");

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Title",
                keyValue: "Настроить базу данных");

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Title",
                keyValue: "Добавить аутентификацию");

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Title",
                keyValue: "Написать тесты");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Username",
                keyValue: "admin");
        }
    }
}
