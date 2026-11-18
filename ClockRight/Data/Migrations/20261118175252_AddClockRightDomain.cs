using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClockRight.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddClockRightDomain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    HourlyRate = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    HireDate = table.Column<DateOnly>(type: "date", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employees_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "PayPeriods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayPeriods", x => x.Id);
                    table.CheckConstraint("CK_PayPeriod_EndAfterStart", "[EndDate] > [StartDate]");
                });

            migrationBuilder.CreateTable(
                name: "Positions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Positions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StatHolidays",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatHolidays", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TimeOffRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RequestedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeOffRequests", x => x.Id);
                    table.CheckConstraint("CK_TimeOff_EndOnOrAfterStart", "[EndDate] >= [StartDate]");
                    table.ForeignKey(
                        name: "FK_TimeOffRequests_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PayStubs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    PayPeriodId = table.Column<int>(type: "int", nullable: false),
                    RegularHours = table.Column<decimal>(type: "decimal(6,2)", nullable: false),
                    OvertimeHours = table.Column<decimal>(type: "decimal(6,2)", nullable: false),
                    HourlyRate = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    RegularPay = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    OvertimePay = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    HolidayPay = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    GrossPay = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    GeneratedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayStubs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PayStubs_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PayStubs_PayPeriods_PayPeriodId",
                        column: x => x.PayPeriodId,
                        principalTable: "PayPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Qualifications",
                columns: table => new
                {
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    PositionId = table.Column<int>(type: "int", nullable: false),
                    QualifiedOn = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Qualifications", x => new { x.EmployeeId, x.PositionId });
                    table.ForeignKey(
                        name: "FK_Qualifications_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Qualifications_Positions_PositionId",
                        column: x => x.PositionId,
                        principalTable: "Positions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Shifts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PositionId = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequiredStaff = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shifts", x => x.Id);
                    table.CheckConstraint("CK_Shift_EndAfterStart", "[EndTime] > [StartTime]");
                    table.ForeignKey(
                        name: "FK_Shifts_Positions_PositionId",
                        column: x => x.PositionId,
                        principalTable: "Positions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ShiftAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShiftId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShiftAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShiftAssignments_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ShiftAssignments_Shifts_ShiftId",
                        column: x => x.ShiftId,
                        principalTable: "Shifts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TimeEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    ShiftId = table.Column<int>(type: "int", nullable: true),
                    ClockIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClockOut = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeEntries", x => x.Id);
                    table.CheckConstraint("CK_TimeEntry_OutAfterIn", "[ClockOut] IS NULL OR [ClockOut] > [ClockIn]");
                    table.ForeignKey(
                        name: "FK_TimeEntries_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TimeEntries_Shifts_ShiftId",
                        column: x => x.ShiftId,
                        principalTable: "Shifts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SwapRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShiftAssignmentId = table.Column<int>(type: "int", nullable: false),
                    RequestedById = table.Column<int>(type: "int", nullable: false),
                    AcceptedById = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DecidedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ManagerNote = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SwapRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SwapRequests_Employees_AcceptedById",
                        column: x => x.AcceptedById,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SwapRequests_Employees_RequestedById",
                        column: x => x.RequestedById,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SwapRequests_ShiftAssignments_ShiftAssignmentId",
                        column: x => x.ShiftAssignmentId,
                        principalTable: "ShiftAssignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "Email", "FirstName", "HireDate", "HourlyRate", "IsActive", "LastName", "Phone", "UserId" },
                values: new object[,]
                {
                    { 1, "priya.sharma@clockright.test", "Priya", new DateOnly(2022, 3, 14), 24.00m, true, "Sharma", "905-555-0101", null },
                    { 2, "marcus.lee@clockright.test", "Marcus", new DateOnly(2024, 6, 1), 18.00m, true, "Lee", "905-555-0102", null },
                    { 3, "jordan.smith@clockright.test", "Jordan", new DateOnly(2025, 1, 20), 18.00m, true, "Smith", "905-555-0103", null },
                    { 4, "sofia.martinez@clockright.test", "Sofia", new DateOnly(2024, 9, 9), 18.50m, true, "Martinez", "905-555-0104", null },
                    { 5, "daniel.okafor@clockright.test", "Daniel", new DateOnly(2023, 5, 2), 20.00m, true, "Okafor", "905-555-0105", null },
                    { 6, "emily.chen@clockright.test", "Emily", new DateOnly(2024, 2, 12), 19.50m, true, "Chen", "905-555-0106", null },
                    { 7, "liam.brown@clockright.test", "Liam", new DateOnly(2025, 8, 18), 19.00m, true, "Brown", "905-555-0107", null },
                    { 8, "aisha.khan@clockright.test", "Aisha", new DateOnly(2021, 11, 1), 23.00m, true, "Khan", "905-555-0108", null }
                });

            migrationBuilder.InsertData(
                table: "PayPeriods",
                columns: new[] { "Id", "EndDate", "ProcessedAt", "StartDate", "Status" },
                values: new object[,]
                {
                    { 1, new DateOnly(2026, 11, 29), null, new DateOnly(2026, 11, 16), "Open" },
                    { 2, new DateOnly(2026, 12, 13), null, new DateOnly(2026, 11, 30), "Open" },
                    { 3, new DateOnly(2026, 12, 27), null, new DateOnly(2026, 12, 14), "Open" }
                });

            migrationBuilder.InsertData(
                table: "Positions",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Front counter and payments", "Cashier" },
                    { 2, "Kitchen and food preparation", "Cook" },
                    { 3, "Runs the shift, handles cash-outs and escalations", "Supervisor" }
                });

            migrationBuilder.InsertData(
                table: "StatHolidays",
                columns: new[] { "Id", "Date", "Name" },
                values: new object[,]
                {
                    { 1, new DateOnly(2026, 12, 25), "Christmas Day" },
                    { 2, new DateOnly(2026, 12, 26), "Boxing Day" },
                    { 3, new DateOnly(2027, 1, 1), "New Year's Day" },
                    { 4, new DateOnly(2027, 2, 15), "Family Day" },
                    { 5, new DateOnly(2027, 3, 26), "Good Friday" }
                });

            migrationBuilder.InsertData(
                table: "Qualifications",
                columns: new[] { "EmployeeId", "PositionId", "QualifiedOn" },
                values: new object[,]
                {
                    { 1, 1, new DateOnly(2022, 3, 14) },
                    { 1, 3, new DateOnly(2022, 3, 14) },
                    { 2, 1, new DateOnly(2024, 6, 1) },
                    { 3, 1, new DateOnly(2025, 1, 20) },
                    { 4, 1, new DateOnly(2024, 9, 9) },
                    { 5, 2, new DateOnly(2023, 5, 2) },
                    { 6, 2, new DateOnly(2024, 2, 12) },
                    { 7, 1, new DateOnly(2025, 10, 1) },
                    { 7, 2, new DateOnly(2025, 8, 18) },
                    { 8, 1, new DateOnly(2021, 11, 1) },
                    { 8, 3, new DateOnly(2021, 11, 1) }
                });

            migrationBuilder.InsertData(
                table: "Shifts",
                columns: new[] { "Id", "EndTime", "Notes", "PositionId", "RequiredStaff", "StartTime" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 23, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, new DateTime(2026, 11, 23, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, new DateTime(2026, 11, 23, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, new DateTime(2026, 11, 23, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, new DateTime(2026, 11, 23, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, new DateTime(2026, 11, 23, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, new DateTime(2026, 11, 23, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, new DateTime(2026, 11, 23, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, new DateTime(2026, 11, 23, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, new DateTime(2026, 11, 23, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, new DateTime(2026, 11, 23, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, new DateTime(2026, 11, 23, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, new DateTime(2026, 11, 24, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, new DateTime(2026, 11, 24, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, new DateTime(2026, 11, 24, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, new DateTime(2026, 11, 24, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, new DateTime(2026, 11, 24, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, new DateTime(2026, 11, 24, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, new DateTime(2026, 11, 24, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, new DateTime(2026, 11, 24, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, new DateTime(2026, 11, 24, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, new DateTime(2026, 11, 24, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, new DateTime(2026, 11, 24, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, new DateTime(2026, 11, 24, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 13, new DateTime(2026, 11, 25, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, new DateTime(2026, 11, 25, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 14, new DateTime(2026, 11, 25, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, new DateTime(2026, 11, 25, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 15, new DateTime(2026, 11, 25, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, new DateTime(2026, 11, 25, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 16, new DateTime(2026, 11, 25, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, new DateTime(2026, 11, 25, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 17, new DateTime(2026, 11, 25, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, new DateTime(2026, 11, 25, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 18, new DateTime(2026, 11, 25, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, new DateTime(2026, 11, 25, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 19, new DateTime(2026, 11, 26, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, new DateTime(2026, 11, 26, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 20, new DateTime(2026, 11, 26, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, new DateTime(2026, 11, 26, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 21, new DateTime(2026, 11, 26, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, new DateTime(2026, 11, 26, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 22, new DateTime(2026, 11, 26, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, new DateTime(2026, 11, 26, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 23, new DateTime(2026, 11, 26, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, new DateTime(2026, 11, 26, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 24, new DateTime(2026, 11, 26, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, new DateTime(2026, 11, 26, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 25, new DateTime(2026, 11, 27, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, new DateTime(2026, 11, 27, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 26, new DateTime(2026, 11, 27, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, new DateTime(2026, 11, 27, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 27, new DateTime(2026, 11, 27, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, new DateTime(2026, 11, 27, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 28, new DateTime(2026, 11, 27, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, new DateTime(2026, 11, 27, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 29, new DateTime(2026, 11, 27, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, new DateTime(2026, 11, 27, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 30, new DateTime(2026, 11, 27, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, new DateTime(2026, 11, 27, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 31, new DateTime(2026, 11, 28, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, new DateTime(2026, 11, 28, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 32, new DateTime(2026, 11, 28, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, new DateTime(2026, 11, 28, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 33, new DateTime(2026, 11, 28, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, new DateTime(2026, 11, 28, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 34, new DateTime(2026, 11, 28, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, new DateTime(2026, 11, 28, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 35, new DateTime(2026, 11, 28, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, new DateTime(2026, 11, 28, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 36, new DateTime(2026, 11, 28, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, new DateTime(2026, 11, 28, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 37, new DateTime(2026, 11, 29, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, new DateTime(2026, 11, 29, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 38, new DateTime(2026, 11, 29, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, new DateTime(2026, 11, 29, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 39, new DateTime(2026, 11, 29, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, new DateTime(2026, 11, 29, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 40, new DateTime(2026, 11, 29, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, new DateTime(2026, 11, 29, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 41, new DateTime(2026, 11, 29, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, new DateTime(2026, 11, 29, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 42, new DateTime(2026, 11, 29, 22, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, new DateTime(2026, 11, 29, 14, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "TimeEntries",
                columns: new[] { "Id", "ClockIn", "ClockOut", "EmployeeId", "ShiftId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 16, 6, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 16, 14, 0, 0, 0, DateTimeKind.Unspecified), 2, null },
                    { 2, new DateTime(2026, 11, 17, 6, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 17, 14, 0, 0, 0, DateTimeKind.Unspecified), 2, null },
                    { 3, new DateTime(2026, 11, 18, 6, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 18, 14, 0, 0, 0, DateTimeKind.Unspecified), 2, null },
                    { 4, new DateTime(2026, 11, 19, 6, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 19, 14, 0, 0, 0, DateTimeKind.Unspecified), 2, null },
                    { 5, new DateTime(2026, 11, 20, 6, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 14, 0, 0, 0, DateTimeKind.Unspecified), 2, null },
                    { 6, new DateTime(2026, 11, 21, 6, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 21, 14, 0, 0, 0, DateTimeKind.Unspecified), 2, null },
                    { 7, new DateTime(2026, 11, 16, 14, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 16, 22, 0, 0, 0, DateTimeKind.Unspecified), 3, null },
                    { 8, new DateTime(2026, 11, 17, 14, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 17, 22, 0, 0, 0, DateTimeKind.Unspecified), 3, null },
                    { 9, new DateTime(2026, 11, 18, 14, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 18, 22, 0, 0, 0, DateTimeKind.Unspecified), 3, null },
                    { 10, new DateTime(2026, 11, 19, 14, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 19, 22, 0, 0, 0, DateTimeKind.Unspecified), 3, null },
                    { 11, new DateTime(2026, 11, 16, 6, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 16, 14, 0, 0, 0, DateTimeKind.Unspecified), 5, null },
                    { 12, new DateTime(2026, 11, 17, 6, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 17, 14, 0, 0, 0, DateTimeKind.Unspecified), 5, null },
                    { 13, new DateTime(2026, 11, 18, 6, 15, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 18, 14, 0, 0, 0, DateTimeKind.Unspecified), 5, null },
                    { 14, new DateTime(2026, 11, 19, 6, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 19, 14, 0, 0, 0, DateTimeKind.Unspecified), 5, null },
                    { 15, new DateTime(2026, 11, 20, 6, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 14, 0, 0, 0, DateTimeKind.Unspecified), 5, null }
                });

            migrationBuilder.InsertData(
                table: "TimeOffRequests",
                columns: new[] { "Id", "EmployeeId", "EndDate", "Reason", "RequestedAt", "StartDate", "Status" },
                values: new object[,]
                {
                    { 1, 3, new DateOnly(2026, 11, 28), "Family event", new DateTime(2026, 11, 10, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(2026, 11, 28), "Approved" },
                    { 2, 5, new DateOnly(2026, 12, 6), "Out of town", new DateTime(2026, 11, 15, 9, 30, 0, 0, DateTimeKind.Unspecified), new DateOnly(2026, 12, 4), "Pending" }
                });

            migrationBuilder.InsertData(
                table: "ShiftAssignments",
                columns: new[] { "Id", "AssignedAt", "EmployeeId", "ShiftId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, 1 },
                    { 2, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, 7 },
                    { 3, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, 13 },
                    { 4, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, 19 },
                    { 5, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, 25 },
                    { 6, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, 31 },
                    { 7, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 3, 2 },
                    { 8, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 3, 8 },
                    { 9, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 3, 14 },
                    { 10, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 3, 20 },
                    { 11, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 4, 26 },
                    { 12, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 4, 32 },
                    { 13, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 4, 38 },
                    { 14, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 5, 3 },
                    { 15, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 5, 9 },
                    { 16, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 5, 15 },
                    { 17, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 5, 21 },
                    { 18, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 5, 27 },
                    { 19, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 6, 33 },
                    { 20, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 6, 39 },
                    { 21, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 6, 4 },
                    { 22, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 6, 10 },
                    { 23, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 6, 16 },
                    { 24, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 6, 22 },
                    { 25, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 7, 28 },
                    { 26, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 7, 34 },
                    { 27, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 7, 40 },
                    { 28, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, 5 },
                    { 29, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, 11 },
                    { 30, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, 17 },
                    { 31, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, 23 },
                    { 32, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, 29 },
                    { 33, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 8, 35 },
                    { 34, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 8, 41 },
                    { 35, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 8, 12 },
                    { 36, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 8, 18 },
                    { 37, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 8, 24 },
                    { 38, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), 8, 30 }
                });

            migrationBuilder.InsertData(
                table: "SwapRequests",
                columns: new[] { "Id", "AcceptedById", "CreatedAt", "DecidedAt", "ManagerNote", "RequestedById", "ShiftAssignmentId", "Status" },
                values: new object[] { 1, null, new DateTime(2026, 11, 17, 18, 30, 0, 0, DateTimeKind.Unspecified), null, null, 2, 6, "Open" });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Email",
                table: "Employees",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_UserId",
                table: "Employees",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PayPeriods_StartDate",
                table: "PayPeriods",
                column: "StartDate",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PayStubs_EmployeeId_PayPeriodId",
                table: "PayStubs",
                columns: new[] { "EmployeeId", "PayPeriodId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PayStubs_PayPeriodId",
                table: "PayStubs",
                column: "PayPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_Positions_Name",
                table: "Positions",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Qualifications_PositionId",
                table: "Qualifications",
                column: "PositionId");

            migrationBuilder.CreateIndex(
                name: "IX_ShiftAssignments_EmployeeId",
                table: "ShiftAssignments",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ShiftAssignments_ShiftId_EmployeeId",
                table: "ShiftAssignments",
                columns: new[] { "ShiftId", "EmployeeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Shifts_PositionId",
                table: "Shifts",
                column: "PositionId");

            migrationBuilder.CreateIndex(
                name: "IX_Shifts_StartTime",
                table: "Shifts",
                column: "StartTime");

            migrationBuilder.CreateIndex(
                name: "IX_StatHolidays_Date",
                table: "StatHolidays",
                column: "Date",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SwapRequests_AcceptedById",
                table: "SwapRequests",
                column: "AcceptedById");

            migrationBuilder.CreateIndex(
                name: "IX_SwapRequests_RequestedById",
                table: "SwapRequests",
                column: "RequestedById");

            migrationBuilder.CreateIndex(
                name: "IX_SwapRequests_ShiftAssignmentId",
                table: "SwapRequests",
                column: "ShiftAssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeEntries_EmployeeId_ClockIn",
                table: "TimeEntries",
                columns: new[] { "EmployeeId", "ClockIn" });

            migrationBuilder.CreateIndex(
                name: "IX_TimeEntries_ShiftId",
                table: "TimeEntries",
                column: "ShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeOffRequests_EmployeeId",
                table: "TimeOffRequests",
                column: "EmployeeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PayStubs");

            migrationBuilder.DropTable(
                name: "Qualifications");

            migrationBuilder.DropTable(
                name: "StatHolidays");

            migrationBuilder.DropTable(
                name: "SwapRequests");

            migrationBuilder.DropTable(
                name: "TimeEntries");

            migrationBuilder.DropTable(
                name: "TimeOffRequests");

            migrationBuilder.DropTable(
                name: "PayPeriods");

            migrationBuilder.DropTable(
                name: "ShiftAssignments");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Shifts");

            migrationBuilder.DropTable(
                name: "Positions");
        }
    }
}
