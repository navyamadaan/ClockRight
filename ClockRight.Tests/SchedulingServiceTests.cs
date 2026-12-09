
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.EntityFrameworkCore;
using ClockRight.Data;
using ClockRight.Models;
using ClockRight.Services;

namespace ClockRight.Tests
{
    [TestClass]
    public class SchedulingServiceTests
    {
        private ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        private async Task AddExistingShift(
            ApplicationDbContext context)
        {
            var shift = new Shift
            {
                Id = 10001,
                PositionId = 1,
                StartTime = new DateTime(2026, 11, 23, 9, 0, 0),
                EndTime = new DateTime(2026, 11, 23, 17, 0, 0),
                RequiredStaff = 1
            };

            context.Shifts.Add(shift);

            context.ShiftAssignments.Add(new ShiftAssignment
            {
                ShiftId = 10001,
                EmployeeId = 90001,
                AssignedAt = DateTime.UtcNow
            });

            await context.SaveChangesAsync();
        }

        [TestMethod]
        public async Task OverlappingShift_ReturnsTrue()
        {
            using var context = CreateContext();
            await AddExistingShift(context);

            var newShift = new Shift
            {
                Id = 10002,
                StartTime = new DateTime(2026, 11, 23, 14, 0, 0),
                EndTime = new DateTime(2026, 11, 23, 18, 0, 0)
            };

            var service = new SchedulingService(context);

            bool result = await service.HasOverlappingShiftAsync(
                90001, newShift);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public async Task NonOverlappingShift_ReturnsFalse()
        {
            using var context = CreateContext();
            await AddExistingShift(context);

            var newShift = new Shift
            {
                Id = 10002,
                StartTime = new DateTime(2026, 11, 23, 17, 0, 0),
                EndTime = new DateTime(2026, 11, 23, 22, 0, 0)
            };

            var service = new SchedulingService(context);

            bool result = await service.HasOverlappingShiftAsync(
                90001, newShift);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public async Task InsufficientRest_ReturnsTrue()
        {
            using var context = CreateContext();
            await AddExistingShift(context);

            var newShift = new Shift
            {
                Id = 10002,
                StartTime = new DateTime(2026, 11, 23, 23, 0, 0),
                EndTime = new DateTime(2026, 11, 24, 7, 0, 0)
            };

            var service = new SchedulingService(context);

            bool result = await service.HasInsufficientRestAsync(
                90001, newShift);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public async Task SufficientRest_ReturnsFalse()
        {
            using var context = CreateContext();
            await AddExistingShift(context);

            var newShift = new Shift
            {
                Id = 10002,
                StartTime = new DateTime(2026, 11, 24, 2, 0, 0),
                EndTime = new DateTime(2026, 11, 24, 10, 0, 0)
            };

            var service = new SchedulingService(context);

            bool result = await service.HasInsufficientRestAsync(
                90001, newShift);

            Assert.IsFalse(result);
        }
    }
}
