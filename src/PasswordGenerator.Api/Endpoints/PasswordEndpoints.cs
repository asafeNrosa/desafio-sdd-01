using Microsoft.AspNetCore.Mvc;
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

        app.MapGet("/passwords/{id}", async (
            string id,
            PasswordService passwordService) =>
        {
            if (!Guid.TryParse(id, out var passwordId))
            {
                return Results.ValidationProblem(
                    new Dictionary<string, string[]>
                    {
                        ["id"] = ["O identificador deve estar no formato GUID."]
                    },
                    detail: "O identificador informado não está no formato GUID.",
                    title: "Identificador inválido");
            }

            var entry = await passwordService.GetByIdAsync(passwordId);

            if (entry is null)
                return Results.NotFound(new ProblemDetails
                {
                    Title = "Senha não encontrada",
                    Detail = $"Não existe uma senha associada ao identificador {passwordId}.",
                    Status = StatusCodes.Status404NotFound
                });

            return Results.Ok(new GetPasswordResponse(
                entry.Id,
                entry.Value,
                DateTime.SpecifyKind(entry.CreatedAtUtc, DateTimeKind.Utc)));
        });
    }
}

public record GeneratePasswordRequest(int? Length);

public record GeneratePasswordResponse(Guid Id, string Password);

public record GetPasswordResponse(Guid Id, string Password, DateTime CreatedAtUtc);
