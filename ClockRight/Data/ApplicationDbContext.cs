using ClockRight.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClockRight.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<Qualification> Qualifications => Set<Qualification>();
    public DbSet<Shift> Shifts => Set<Shift>();
    public DbSet<ShiftAssignment> ShiftAssignments => Set<ShiftAssignment>();
    public DbSet<SwapRequest> SwapRequests => Set<SwapRequest>();
    public DbSet<TimeOffRequest> TimeOffRequests => Set<TimeOffRequest>();
    public DbSet<TimeEntry> TimeEntries => Set<TimeEntry>();
    public DbSet<PayPeriod> PayPeriods => Set<PayPeriod>();
    public DbSet<PayStub> PayStubs => Set<PayStub>();
    public DbSet<StatHoliday> StatHolidays => Set<StatHoliday>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Must stay first: creates the Identity tables (AspNetUsers, AspNetRoles, ...)
        base.OnModelCreating(builder);

        // ---------- Employee ----------
        builder.Entity<Employee>(e =>
        {
            e.HasIndex(x => x.Email).IsUnique();

            // Optional link to the Identity login; deleting the login keeps the employee
            e.HasOne<IdentityUser>()
             .WithMany()
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        // ---------- Position ----------
        builder.Entity<Position>()
            .HasIndex(x => x.Name).IsUnique();

        // ---------- Qualification (many-to-many Employee <-> Position) ----------
        builder.Entity<Qualification>(q =>
        {
            q.HasKey(x => new { x.EmployeeId, x.PositionId });
            q.HasOne(x => x.Employee).WithMany(x => x.Qualifications).HasForeignKey(x => x.EmployeeId);
            q.HasOne(x => x.Position).WithMany(x => x.Qualifications).HasForeignKey(x => x.PositionId);
        });

        // ---------- Shift ----------
        builder.Entity<Shift>(s =>
        {
            s.ToTable(t => t.HasCheckConstraint("CK_Shift_EndAfterStart", "[EndTime] > [StartTime]"));
            s.HasIndex(x => x.StartTime);
        });

        // ---------- ShiftAssignment ----------
        // The same employee can't be assigned to the same shift twice
        builder.Entity<ShiftAssignment>()
            .HasIndex(x => new { x.ShiftId, x.EmployeeId }).IsUnique();

        // ---------- SwapRequest (two separate links to Employee) ----------
        builder.Entity<SwapRequest>(s =>
        {
            s.HasOne(x => x.RequestedBy).WithMany().HasForeignKey(x => x.RequestedById);
            s.HasOne(x => x.AcceptedBy).WithMany().HasForeignKey(x => x.AcceptedById);
            s.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        });

        // ---------- TimeOffRequest ----------
        builder.Entity<TimeOffRequest>(t =>
        {
            t.ToTable(tb => tb.HasCheckConstraint("CK_TimeOff_EndOnOrAfterStart", "[EndDate] >= [StartDate]"));
            t.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        });

        // ---------- TimeEntry ----------
        builder.Entity<TimeEntry>(t =>
        {
            t.ToTable(tb => tb.HasCheckConstraint("CK_TimeEntry_OutAfterIn", "[ClockOut] IS NULL OR [ClockOut] > [ClockIn]"));
            t.HasIndex(x => new { x.EmployeeId, x.ClockIn });
        });

        // ---------- PayPeriod ----------
        builder.Entity<PayPeriod>(p =>
        {
            p.ToTable(tb => tb.HasCheckConstraint("CK_PayPeriod_EndAfterStart", "[EndDate] > [StartDate]"));
            p.HasIndex(x => x.StartDate).IsUnique();
            p.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        });

        // ---------- PayStub ----------
        // One pay stub per employee per pay period
        builder.Entity<PayStub>()
            .HasIndex(x => new { x.EmployeeId, x.PayPeriodId }).IsUnique();

        // ---------- StatHoliday ----------
        builder.Entity<StatHoliday>()
            .HasIndex(x => x.Date).IsUnique();

        // ---------- Delete behaviour ----------
        // Never cascade-delete between ClockRight tables: payroll and scheduling history
        // must be kept (deactivate employees with IsActive = false instead).
        // This also prevents SQL Server's "multiple cascade paths" error.
        var appNamespace = typeof(Employee).Namespace;
        foreach (var fk in builder.Model.GetEntityTypes()
                     .Where(t => t.ClrType.Namespace == appNamespace)
                     .SelectMany(t => t.GetForeignKeys())
                     .Where(fk => fk.PrincipalEntityType.ClrType.Namespace == appNamespace))
        {
            fk.DeleteBehavior = DeleteBehavior.Restrict;
        }

        // ---------- Seed data ----------
        SeedData.Seed(builder);
    }
}
