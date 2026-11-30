using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PasswordGenerator.Api.Data;
using PasswordGenerator.Api.Endpoints;

namespace PasswordGenerator.Tests.IntegrationTests;

public class PasswordPostEndpointTests : IAsyncDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    [Fact]
    public async Task PostPasswordsReturnsCreatedWithIdAndPasswordAsync()
    {
        await using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/passwords", new GeneratePasswordRequest(32));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<GeneratePasswordResponse>();
        Assert.NotNull(body);
        Assert.NotEqual(Guid.Empty, body.Id);
        Assert.Equal(32, body.Password.Length);
    }

    [Fact]
    public async Task TwoGenerationsReturnDifferentGuidsAsync()
    {
        await using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var firstResponse = await client.PostAsJsonAsync(
            "/passwords",
            new GeneratePasswordRequest(16));
        var secondResponse = await client.PostAsJsonAsync(
            "/passwords",
            new GeneratePasswordRequest(16));

        var first = await firstResponse.Content.ReadFromJsonAsync<GeneratePasswordResponse>();
        var second = await secondResponse.Content.ReadFromJsonAsync<GeneratePasswordResponse>();

        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.NotEqual(Guid.Empty, first.Id);
        Assert.NotEqual(Guid.Empty, second.Id);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Theory]
    [InlineData(8)]
    [InlineData(100)]
    public async Task PostPasswordsReturnsValidationProblemForInvalidLengthAsync(int length)
    {
        await using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/passwords", new GeneratePasswordRequest(length));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.False(string.IsNullOrWhiteSpace(problem.Title));
        Assert.False(string.IsNullOrWhiteSpace(problem.Detail));
    }

    [Fact]
    public async Task PostPasswordsReturnsBadRequestForNonIntegerLengthAsync()
    {
        await using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"length":"abc"}""",
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync("/passwords", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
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
                    {
                        services.Remove(descriptor);
                    }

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
