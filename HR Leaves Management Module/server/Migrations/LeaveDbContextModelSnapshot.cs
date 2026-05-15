using HrLeaves.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace HrLeaves.Api.Migrations;

[DbContext(typeof(LeaveDbContext))]
partial class LeaveDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.13");

        modelBuilder.Entity("HrLeaves.Api.Models.Employee", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd();
            b.Property<string>("Department").IsRequired().HasMaxLength(80);
            b.Property<string>("Email").IsRequired().HasMaxLength(180);
            b.Property<string>("FullName").IsRequired().HasMaxLength(120);
            b.Property<DateTime>("HireDate");
            b.HasKey("Id");
            b.HasIndex("Email").IsUnique();
        });

        modelBuilder.Entity("HrLeaves.Api.Models.LeaveType", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd();
            b.Property<decimal>("AccrualRatePerMonth").HasPrecision(8, 2);
            b.Property<int>("DefaultDays");
            b.Property<bool>("IsAccrued");
            b.Property<bool>("IsActive");
            b.Property<string>("Name").IsRequired().HasMaxLength(80);
            b.HasKey("Id");
            b.HasIndex("Name").IsUnique();
        });

        modelBuilder.Entity("HrLeaves.Api.Models.LeaveBalance", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd();
            b.Property<decimal>("AdjustedDays").HasPrecision(8, 2);
            b.Property<int>("EmployeeId");
            b.Property<decimal>("EntitledDays").HasPrecision(8, 2);
            b.Property<int>("LeaveTypeId");
            b.Property<decimal>("UsedDays").HasPrecision(8, 2);
            b.HasKey("Id");
            b.HasIndex("LeaveTypeId");
            b.HasIndex("EmployeeId", "LeaveTypeId").IsUnique();
        });

        modelBuilder.Entity("HrLeaves.Api.Models.LeaveRequest", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd();
            b.Property<DateTime>("CreatedAtUtc");
            b.Property<DateTime?>("DecidedAtUtc");
            b.Property<decimal>("DaysRequested").HasPrecision(8, 2);
            b.Property<int>("EmployeeId");
            b.Property<DateTime>("EndDate");
            b.Property<int>("LeaveTypeId");
            b.Property<string>("Reason").IsRequired().HasMaxLength(500);
            b.Property<string>("RejectionComment").HasMaxLength(500);
            b.Property<DateTime>("StartDate");
            b.Property<int>("Status");
            b.HasKey("Id");
            b.HasIndex("LeaveTypeId");
            b.HasIndex("EmployeeId", "Status", "StartDate", "EndDate");
        });

        modelBuilder.Entity("HrLeaves.Api.Models.LeaveSettlement", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd();
            b.Property<decimal>("AdjustmentDays").HasPrecision(8, 2);
            b.Property<DateTime>("CreatedAtUtc");
            b.Property<int>("EmployeeId");
            b.Property<int>("LeaveTypeId");
            b.Property<string>("Reason").IsRequired().HasMaxLength(500);
            b.HasKey("Id");
            b.HasIndex("EmployeeId");
            b.HasIndex("LeaveTypeId");
        });
    }
}
