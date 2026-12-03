
using ClockRight.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ClockRight.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var userManager =
            services.GetRequiredService<UserManager<IdentityUser>>();

        var roleManager =
            services.GetRequiredService<RoleManager<IdentityRole>>();

        var dbContext =
            services.GetRequiredService<ApplicationDbContext>();

        // 1. Create application roles
        string[] roles =
        {
            "Manager",
            "Employee",
            "PayrollAdmin"
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!result.Succeeded)
                {
                    throw new Exception(
                        $"Could not create role {role}: " +
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }

        // 2. Create the Manager account
        var manager = await CreateUserAsync(
            userManager,
            "manager@clockright.test",
            "Manager",
            "ClockRight!2026");

        await AssignRoleAsync(userManager, manager, "Manager");

        // 3. Create the PayrollAdmin account
        var payrollAdmin = await CreateUserAsync(
            userManager,
            "payrolladmin@clockright.test",
            "PayrollAdmin",
            "ClockRight!2026");

        await AssignRoleAsync(userManager, payrollAdmin, "PayrollAdmin");

        // 4. Create Marcus Lee's Employee login
        var marcus = await CreateUserAsync(
            userManager,
            "marcus.lee@clockright.test",
            "Marcus Lee",
            "ClockRight!2026");

        await AssignRoleAsync(userManager, marcus, "Employee");

        // 5. Connect Marcus's Identity account to Employee ID 2
        var employee = await dbContext.Employees
            .SingleOrDefaultAsync(e => e.Id == 2);

        if (employee == null)
        {
            throw new Exception("Marcus Lee (Employee ID 2) was not found.");
        }

        if (employee.UserId == null)
        {
            employee.UserId = marcus.Id;
            await dbContext.SaveChangesAsync();
        }
        else if (employee.UserId != marcus.Id)
        {
            throw new Exception(
                "Marcus's Employee record is already linked to another Identity user.");
        }
    }

    private static async Task<IdentityUser> CreateUserAsync(
        UserManager<IdentityUser> userManager,
        string email,
        string displayName,
        string password)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user != null)
        {
            return user;
        }

        user = new IdentityUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            throw new Exception(
                $"Could not create user {displayName}: " +
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        return user;
    }

    private static async Task AssignRoleAsync(
        UserManager<IdentityUser> userManager,
        IdentityUser user,
        string role)
    {
        if (!await userManager.IsInRoleAsync(user, role))
        {
            var result = await userManager.AddToRoleAsync(user, role);

            if (!result.Succeeded)
            {
                throw new Exception(
                    $"Could not assign role {role}: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}
