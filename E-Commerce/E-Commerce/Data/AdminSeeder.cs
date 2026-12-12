using ECommerce.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.API.Data;

public static class AdminSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context,
        IConfiguration configuration,
        IPasswordHasher<User> passwordHasher)
    {
        var email = configuration["Admin:Email"]?
            .Trim().ToLowerInvariant();

        var password = configuration["Admin:Password"];
        var name = configuration["Admin:Name"];

        var hasAdminConfiguration =
            !string.IsNullOrWhiteSpace(email) ||
            !string.IsNullOrWhiteSpace(password) ||
            !string.IsNullOrWhiteSpace(name);

        if (!hasAdminConfiguration)
            return;

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            password.Length < 12 ||
            string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException(
                "Configure Admin:Email, Admin:Name, and an Admin:Password of at least 12 characters.");
        }

        var existingAdmin = await context.Users
            .FirstOrDefaultAsync(u => u.Email == email);

        if (existingAdmin is not null)
        {
            if (existingAdmin.Role != UserRoles.Admin)
            {
                throw new InvalidOperationException(
                    "The configured admin email belongs to a non-admin user.");
            }

            return;
        }

        var admin = new User
        {
            Name = name.Trim(),
            Email = email,
            Role = UserRoles.Admin,
            IsActive = true
        };

        admin.PasswordHash = passwordHasher.HashPassword(
            admin, password);

        context.Users.Add(admin);

        await context.SaveChangesAsync();
    }
}