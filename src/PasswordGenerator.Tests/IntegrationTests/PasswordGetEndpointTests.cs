using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PasswordGenerator.Api.Data;
using PasswordGenerator.Api.Endpoints;

namespace PasswordGenerator.Tests.IntegrationTests;

public class PasswordGetEndpointTests : IAsyncDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    [Fact]
    public async Task GetPasswordsReturnsExistingPasswordAsync()
    {
        await using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var createResponse = await client.PostAsJsonAsync(
            "/passwords",
            new GeneratePasswordRequest(32));
        var created = await createResponse.Content.ReadFromJsonAsync<GeneratePasswordResponse>();
        Assert.NotNull(created);

        var getResponse = await client.GetAsync($"/passwords/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var result = await getResponse.Content.ReadFromJsonAsync<GetPasswordResponse>();
        Assert.NotNull(result);
        Assert.Equal(created.Id, result.Id);
        Assert.Equal(created.Password, result.Password);
        Assert.Equal(DateTimeKind.Utc, result.CreatedAtUtc.Kind);
    }

    [Fact]
    public async Task GetPasswordsReturnsBadRequestForInvalidGuidAsync()
    {
        await using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/passwords/abc");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetPasswordsReturnsNotFoundForUnknownGuidAsync()
    {
        await using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var response = await client.GetAsync($"/passwords/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<WebApplicationFactory<Program>> CreateFactoryAsync()
    {
        await _connection.OpenAsync();

        var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var contextDescriptors = services
                        .Where(descriptor =>
                            descriptor.ServiceType == typeof(AppDbContext) ||
                            descriptor.ServiceType == typeof(DbContextOptions<AppDbContext>))
                        .ToList();

                    foreach (var descriptor in contextDescriptors)
                        services.Remove(descriptor);

                    services.AddDbContext<AppDbContext>(options =>
                        options.UseSqlite(_connection));
                });
            });

        await using var scope = factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync();

        return factory;
    }

    public async ValueTask DisposeAsync()
    {
        await _connection.DisposeAsync();
    }
}
