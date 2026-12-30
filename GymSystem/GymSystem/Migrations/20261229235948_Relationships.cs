using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymSystem.Migrations
{
    /// <inheritdoc />
    public partial class Relationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sessions_GymUser_TrainerId",
                table: "Sessions");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Plans",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "MemberShips",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "GymUser",
                type: "varchar(11)",
                maxLength: 11,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "GymUser",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "HireDate",
                table: "GymUser",
                type: "datetime2",
                nullable: true,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "GymUser",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "GymUser",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddCheckConstraint(
                name: "SessionCapacity",
                table: "Sessions",
                sql: "Capacity Between 1 and 25");

            migrationBuilder.AddCheckConstraint(
                name: "SessionEndDate",
                table: "Sessions",
                sql: "StartDate < EndDate");

            migrationBuilder.AddCheckConstraint(
                name: "PlanDurationDays",
                table: "Plans",
                sql: "DurationDays Between 1 and 365");

            migrationBuilder.CreateIndex(
                name: "IX_GymUser_Email",
                table: "GymUser",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GymUser_Phone",
                table: "GymUser",
                column: "Phone",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CheckEmail",
                table: "GymUser",
                sql: "Email LIKE '%_@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "CheckPhone",
                table: "GymUser",
                sql: "len(Phone) = 11 And Phone LIKE '010%'or Phone LIKE '011%' or Phone LIKE '012%' or Phone LIKE '015%'");

            migrationBuilder.AddForeignKey(
                name: "FK_Sessions_GymUser_TrainerId",
                table: "Sessions",
                column: "TrainerId",
                principalTable: "GymUser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sessions_GymUser_TrainerId",
                table: "Sessions");

            migrationBuilder.DropCheckConstraint(
                name: "SessionCapacity",
                table: "Sessions");

            migrationBuilder.DropCheckConstraint(
                name: "SessionEndDate",
                table: "Sessions");

            migrationBuilder.DropCheckConstraint(
                name: "PlanDurationDays",
                table: "Plans");

            migrationBuilder.DropIndex(
                name: "IX_GymUser_Email",
                table: "GymUser");

            migrationBuilder.DropIndex(
                name: "IX_GymUser_Phone",
                table: "GymUser");

            migrationBuilder.DropCheckConstraint(
                name: "CheckEmail",
                table: "GymUser");

            migrationBuilder.DropCheckConstraint(
                name: "CheckPhone",
                table: "GymUser");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Plans",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "MemberShips",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "GymUser",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(11)",
                oldMaxLength: 11);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "GymUser",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<DateTime>(
                name: "HireDate",
                table: "GymUser",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "GymUser",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "GymUser",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AddForeignKey(
                name: "FK_Sessions_GymUser_TrainerId",
                table: "Sessions",
                column: "TrainerId",
                principalTable: "GymUser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
