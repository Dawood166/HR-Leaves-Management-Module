using System;
using HrLeaves.Api.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HrLeaves.Api.Migrations;

[DbContext(typeof(LeaveDbContext))]
[Migration("20260514190000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Employees",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true),
                FullName = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                Email = table.Column<string>(type: "TEXT", maxLength: 180, nullable: false),
                Department = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                HireDate = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Employees", x => x.Id));

        migrationBuilder.CreateTable(
            name: "LeaveTypes",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                DefaultDays = table.Column<int>(type: "INTEGER", nullable: false),
                IsAccrued = table.Column<bool>(type: "INTEGER", nullable: false),
                AccrualRatePerMonth = table.Column<decimal>(type: "TEXT", precision: 8, scale: 2, nullable: false),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_LeaveTypes", x => x.Id));

        migrationBuilder.CreateTable(
            name: "LeaveBalances",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true),
                EmployeeId = table.Column<int>(type: "INTEGER", nullable: false),
                LeaveTypeId = table.Column<int>(type: "INTEGER", nullable: false),
                EntitledDays = table.Column<decimal>(type: "TEXT", precision: 8, scale: 2, nullable: false),
                UsedDays = table.Column<decimal>(type: "TEXT", precision: 8, scale: 2, nullable: false),
                AdjustedDays = table.Column<decimal>(type: "TEXT", precision: 8, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LeaveBalances", x => x.Id);
                table.ForeignKey("FK_LeaveBalances_Employees_EmployeeId", x => x.EmployeeId, "Employees", "Id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_LeaveBalances_LeaveTypes_LeaveTypeId", x => x.LeaveTypeId, "LeaveTypes", "Id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "LeaveRequests",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true),
                EmployeeId = table.Column<int>(type: "INTEGER", nullable: false),
                LeaveTypeId = table.Column<int>(type: "INTEGER", nullable: false),
                StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                EndDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                DaysRequested = table.Column<decimal>(type: "TEXT", precision: 8, scale: 2, nullable: false),
                Reason = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                Status = table.Column<int>(type: "INTEGER", nullable: false),
                RejectionComment = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                DecidedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LeaveRequests", x => x.Id);
                table.ForeignKey("FK_LeaveRequests_Employees_EmployeeId", x => x.EmployeeId, "Employees", "Id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_LeaveRequests_LeaveTypes_LeaveTypeId", x => x.LeaveTypeId, "LeaveTypes", "Id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "LeaveSettlements",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true),
                EmployeeId = table.Column<int>(type: "INTEGER", nullable: false),
                LeaveTypeId = table.Column<int>(type: "INTEGER", nullable: false),
                AdjustmentDays = table.Column<decimal>(type: "TEXT", precision: 8, scale: 2, nullable: false),
                Reason = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LeaveSettlements", x => x.Id);
                table.ForeignKey("FK_LeaveSettlements_Employees_EmployeeId", x => x.EmployeeId, "Employees", "Id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_LeaveSettlements_LeaveTypes_LeaveTypeId", x => x.LeaveTypeId, "LeaveTypes", "Id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex("IX_Employees_Email", "Employees", "Email", unique: true);
        migrationBuilder.CreateIndex("IX_LeaveTypes_Name", "LeaveTypes", "Name", unique: true);
        migrationBuilder.CreateIndex("IX_LeaveBalances_EmployeeId_LeaveTypeId", "LeaveBalances", new[] { "EmployeeId", "LeaveTypeId" }, unique: true);
        migrationBuilder.CreateIndex("IX_LeaveBalances_LeaveTypeId", "LeaveBalances", "LeaveTypeId");
        migrationBuilder.CreateIndex("IX_LeaveRequests_EmployeeId_Status_StartDate_EndDate", "LeaveRequests", new[] { "EmployeeId", "Status", "StartDate", "EndDate" });
        migrationBuilder.CreateIndex("IX_LeaveRequests_LeaveTypeId", "LeaveRequests", "LeaveTypeId");
        migrationBuilder.CreateIndex("IX_LeaveSettlements_EmployeeId", "LeaveSettlements", "EmployeeId");
        migrationBuilder.CreateIndex("IX_LeaveSettlements_LeaveTypeId", "LeaveSettlements", "LeaveTypeId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("LeaveBalances");
        migrationBuilder.DropTable("LeaveRequests");
        migrationBuilder.DropTable("LeaveSettlements");
        migrationBuilder.DropTable("Employees");
        migrationBuilder.DropTable("LeaveTypes");
    }
}
