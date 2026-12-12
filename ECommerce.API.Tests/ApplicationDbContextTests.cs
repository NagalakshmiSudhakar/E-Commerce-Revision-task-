
using ECommerce.API.Data;
using ECommerce.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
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

        var designModel = context.GetService<IDesignTimeModel>().Model;
        var userEntity = designModel.FindEntityType(typeof(User));
        Assert.NotNull(userEntity);
        Assert.Contains(userEntity!.GetIndexes(), index =>
            index.IsUnique && index.Properties.Any(property => property.Name == nameof(User.Email)));
        Assert.Contains(userEntity.GetCheckConstraints(), constraint =>
            constraint.Name == "CK_Users_Role");
    }
}
