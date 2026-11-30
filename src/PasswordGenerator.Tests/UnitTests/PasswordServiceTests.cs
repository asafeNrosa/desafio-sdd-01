using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PasswordGenerator.Api.Data;
using PasswordGenerator.Api.Services;

namespace PasswordGenerator.Tests.UnitTests;

public class PasswordServiceTests
{
    [Fact]
    public async Task GenerateAndSaveAsyncStoresAndReturnsPasswordAsync()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        await using var context = await CreateContextAsync(connection);
        var service = new PasswordService(context, new PasswordGenerator.Api.Services.PasswordGenerator());

        var generated = await service.GenerateAndSaveAsync();

        Assert.NotEqual(Guid.Empty, generated.Id);
        Assert.Equal(16, generated.Value.Length);

        var saved = await service.GetByIdAsync(generated.Id);

        Assert.NotNull(saved);
        Assert.Equal(generated.Id, saved.Id);
        Assert.Equal(generated.Value, saved.Value);
    }

    [Fact]
    public async Task TwoGenerationsHaveDifferentIdsAsync()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        await using var context = await CreateContextAsync(connection);
        var service = new PasswordService(context, new PasswordGenerator.Api.Services.PasswordGenerator());

        var first = await service.GenerateAndSaveAsync();
        var second = await service.GenerateAndSaveAsync();

        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public async Task GetByIdAsyncReturnsNullForUnknownIdAsync()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        await using var context = await CreateContextAsync(connection);
        var service = new PasswordService(context, new PasswordGenerator.Api.Services.PasswordGenerator());

        var result = await service.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    private static async Task<AppDbContext> CreateContextAsync(SqliteConnection connection)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new AppDbContext(options);
        await context.Database.MigrateAsync();
        return context;
    }
}
