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

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException(
                "Admin configuration is missing.");
        }

        var existingAdmin = await context.Users
            .AnyAsync(u => u.Email == email);

        if (existingAdmin)
            return;

        var admin = new User
        {
            Name = name,
            Email = email,
            Role = "Admin",
            IsActive = true
        };

        admin.PasswordHash = passwordHasher.HashPassword(
            admin, password);

        context.Users.Add(admin);

        await context.SaveChangesAsync();
    }
}