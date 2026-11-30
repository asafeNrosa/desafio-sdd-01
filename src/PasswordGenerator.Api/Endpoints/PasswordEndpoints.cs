using PasswordGenerator.Api.Services;

namespace PasswordGenerator.Api.Endpoints;

public static class PasswordEndpoints
{
    public static void MapPasswordEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/passwords", async (
            GeneratePasswordRequest? request,
            PasswordService passwordService) =>
        {
            try
            {
                var entry = await passwordService.GenerateAndSaveAsync(request?.Length);

                return Results.Created($"/passwords/{entry.Id}", new GeneratePasswordResponse(
                    entry.Id,
                    entry.Value));
            }
            catch (ArgumentOutOfRangeException exception)
            {
                return Results.ValidationProblem(
                    new Dictionary<string, string[]>
                    {
                        [nameof(request.Length)] = [exception.Message]
                    },
                    detail: exception.Message,
                    title: "Tamanho da senha inválido");
            }
        });
    }
}

public record GeneratePasswordRequest(int? Length);

public record GeneratePasswordResponse(Guid Id, string Password);
