using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PasswordGenerator.Api.Data;

namespace PasswordGenerator.Tests.UnitTests;

public class AppDbContextTests
{
    [Fact]
    public void PasswordEntryCreatesGuidAndUtcTimestamp()
    {
        var before = DateTime.UtcNow;
        var entry = new PasswordEntry();
        var after = DateTime.UtcNow;

        Assert.NotEqual(Guid.Empty, entry.Id);
        Assert.InRange(entry.CreatedAtUtc, before, after);
        Assert.Equal(DateTimeKind.Utc, entry.CreatedAtUtc.Kind);
    }

    [Fact]
    public async Task MigrationCreatesPasswordEntriesTableAsync()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);
        await context.Database.MigrateAsync();

        await using var command = connection.CreateCommand();
        command.CommandText =
            "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'PasswordEntries';";
        var tableCount = Convert.ToInt32(await command.ExecuteScalarAsync());

        Assert.Equal(1, tableCount);
    }
}
