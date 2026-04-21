using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tekturk.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateVaccinaiton : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "DoctorId",
                table: "Vaccinations",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 21, 2, 15, 958, DateTimeKind.Utc).AddTicks(2543));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 21, 2, 15, 958, DateTimeKind.Utc).AddTicks(2546));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 21, 2, 15, 958, DateTimeKind.Utc).AddTicks(2548));

            migrationBuilder.CreateIndex(
                name: "IX_Vaccinations_DoctorId",
                table: "Vaccinations",
                column: "DoctorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Vaccinations_Doctors_DoctorId",
                table: "Vaccinations",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vaccinations_Doctors_DoctorId",
                table: "Vaccinations");

            migrationBuilder.DropIndex(
                name: "IX_Vaccinations_DoctorId",
                table: "Vaccinations");

            migrationBuilder.DropColumn(
                name: "DoctorId",
                table: "Vaccinations");

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedDate",
                value: new DateTime(2026, 4, 15, 22, 13, 11, 119, DateTimeKind.Utc).AddTicks(3837));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedDate",
                value: new DateTime(2026, 4, 15, 22, 13, 11, 119, DateTimeKind.Utc).AddTicks(3841));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "CreatedDate",
                value: new DateTime(2026, 4, 15, 22, 13, 11, 119, DateTimeKind.Utc).AddTicks(3843));
        }
    }
}
