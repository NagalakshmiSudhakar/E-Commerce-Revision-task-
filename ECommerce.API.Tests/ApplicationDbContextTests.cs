
using ECommerce.API.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerce.API.Tests.Data;

public class ApplicationDbContextTests
{
    [Fact]
    public void DbContext_ShouldUseSqlServerProvider()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=localhost;Database=E-CommerceDB;Trusted_Connection=True;TrustServerCertificate=True;")
            .Options;

        using var context = new ApplicationDbContext(options);

        Assert.Equal(
            "Microsoft.EntityFrameworkCore.SqlServer",
            context.Database.ProviderName);
    }
}
