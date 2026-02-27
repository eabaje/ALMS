using ALMS.Core;
using ALMS.Core.Models;
using ALMS.Infrastructure.DbContexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Infrastructure.DbInitializer
{
    public class DbInitializer : IDbInitializer
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly ApplicationDbContext _db;

        public DbInitializer(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            ApplicationDbContext db)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _db = db;
        }

        // ✅ Return Task, not void — prevents silent exceptions and context disposal
        public async Task InitializeAsync()
        {
            try
            {
                // ✅ Apply pending migrations asynchronously
                if ((await _db.Database.GetPendingMigrationsAsync()).Any())
                {
                    await _db.Database.MigrateAsync();
                }
                else
                {
                    await _db.Database.EnsureCreatedAsync();
                }

                // ✅ Create roles asynchronously (no blocking)
                var roles = new[]
                {
                AppRole.Role_Customer,
                AppRole.Role_LabAdmin,
                AppRole.Role_LabTech,
                AppRole.Role_SysAdmin
            };

                foreach (var role in roles)
                {
                    if (!await _roleManager.RoleExistsAsync(role))
                    {
                        await _roleManager.CreateAsync(new ApplicationRole(role));
                        Console.WriteLine($"✅ Created role: {role}");
                    }
                }

                // ✅ Define users to seed
                var usersToCreate = new List<ApplicationUser>
            {
                new() { UserName = "admin@almsng.com", Email = "admin@almsng.com", EmailConfirmed = true, IsEmployee = false },
                new() { UserName = "labadmin@almsng.com", Email = "labadmin@almsng.com", EmailConfirmed = true, IsEmployee = true },
                new() { UserName = "labtech@almsng.com", Email = "labtech@almsng.com", EmailConfirmed = true, IsEmployee = true }
            };

                // ✅ Create users and assign roles
                foreach (var user in usersToCreate)
                {
                    var existingUser = await _userManager.FindByEmailAsync(user.Email);
                    if (existingUser != null)
                    {
                        Console.WriteLine($"ℹ️ User already exists: {user.Email}");
                        continue;
                    }

                    var createResult = await _userManager.CreateAsync(user, "Web@2017");
                    if (!createResult.Succeeded)
                    {
                        Console.WriteLine($"❌ Failed to create {user.Email}: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
                        continue;
                    }

                    string roleToAssign = user.Email switch
                    {
                        "admin@almsng.com" => AppRole.Role_SysAdmin,
                        "labadmin@almsng.com" => AppRole.Role_LabAdmin,
                        "labtech@almsng.com" => AppRole.Role_LabTech,
                        _ => null
                    };

                    if (roleToAssign != null)
                    {
                        await _userManager.AddToRoleAsync(user, roleToAssign);
                        Console.WriteLine($"✅ Assigned {roleToAssign} to {user.Email}");
                    }
                    else
                    {
                        Console.WriteLine($"⚠️ No matching role for {user.Email}");
                    }
                }

                Console.WriteLine("✅ Database initialization completed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Database initialization failed: {ex.Message}");
            }
        }
    }
}
