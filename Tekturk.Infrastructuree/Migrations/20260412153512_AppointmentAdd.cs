using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tekturk.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AppointmentAdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedDate",
                value: new DateTime(2026, 4, 12, 15, 35, 12, 166, DateTimeKind.Utc).AddTicks(890));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedDate",
                value: new DateTime(2026, 4, 12, 15, 35, 12, 166, DateTimeKind.Utc).AddTicks(892));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "CreatedDate",
                value: new DateTime(2026, 4, 12, 15, 35, 12, 166, DateTimeKind.Utc).AddTicks(894));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedDate",
                value: new DateTime(2026, 4, 10, 19, 13, 13, 862, DateTimeKind.Utc).AddTicks(1402));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedDate",
                value: new DateTime(2026, 4, 10, 19, 13, 13, 862, DateTimeKind.Utc).AddTicks(1405));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "CreatedDate",
                value: new DateTime(2026, 4, 10, 19, 13, 13, 862, DateTimeKind.Utc).AddTicks(1407));
        }
    }
}
