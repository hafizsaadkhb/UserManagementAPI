using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using UserManagementAPI.Models;
using UserManagementAPI.Repositories;
using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();

var app = builder.Build();

// Middleware pipeline order:
// 1) Error handling (catch unhandled exceptions)
// 2) Authentication (validate tokens)
// 3) Request/response logging (audit)
app.UseErrorHandling();
app.UseTokenAuthentication();
app.UseRequestResponseLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/api/users", (IUserRepository repo, ILogger<Program> logger) =>
{
    try
    {
        var users = repo.GetAll().ToArray();
        return Results.Ok(users);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to retrieve users");
        return Results.Problem("Failed to retrieve users");
    }
});

app.MapGet("/api/users/{id:guid}", (IUserRepository repo, Guid id, ILogger<Program> logger) =>
{
    try
    {
        var user = repo.GetById(id);
        return user is not null ? Results.Ok(user) : Results.NotFound(new { message = "User not found" });
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to retrieve user {UserId}", id);
        return Results.Problem("Failed to retrieve user");
    }
});

app.MapPost("/api/users", (IUserRepository repo, UserCreateDto dto, ILogger<Program> logger) =>
{
    try
    {
        // Model validation
        var validationResults = new List<ValidationResult>();
        var context = new ValidationContext(dto);
        if (!Validator.TryValidateObject(dto, context, validationResults, true))
        {
            var errors = validationResults.Select(v => v.ErrorMessage).ToArray();
            return Results.BadRequest(new { errors });
        }

        // Additional whitespace checks
        if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
        {
            return Results.BadRequest(new { errors = new[] { "FirstName and LastName must not be empty or whitespace." } });
        }

        // Ensure email uniqueness
        if (repo.GetAll().Any(u => string.Equals(u.Email, dto.Email, StringComparison.OrdinalIgnoreCase)))
        {
            return Results.Conflict(new { message = "A user with that email already exists." });
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = dto.Email.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        repo.Create(user);
        return Results.Created($"/api/users/{user.Id}", user);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to create user");
        return Results.Problem("Failed to create user");
    }
});

app.MapPut("/api/users/{id:guid}", (IUserRepository repo, Guid id, UserUpdateDto dto, ILogger<Program> logger) =>
{
    try
    {
        var existing = repo.GetById(id);
        if (existing is null) return Results.NotFound(new { message = "User not found" });

        // Validate update DTO
        var validationResults = new List<ValidationResult>();
        var context = new ValidationContext(dto);
        if (!Validator.TryValidateObject(dto, context, validationResults, true))
        {
            var errors = validationResults.Select(v => v.ErrorMessage).ToArray();
            return Results.BadRequest(new { errors });
        }

        if (!string.IsNullOrWhiteSpace(dto.FirstName)) existing.FirstName = dto.FirstName.Trim();
        if (!string.IsNullOrWhiteSpace(dto.LastName)) existing.LastName = dto.LastName.Trim();

        if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            // Check for duplicate email on other users
            if (repo.GetAll().Any(u => u.Id != id && string.Equals(u.Email, dto.Email, StringComparison.OrdinalIgnoreCase)))
            {
                return Results.Conflict(new { message = "Another user with that email already exists." });
            }

            existing.Email = dto.Email.Trim();
        }

        repo.Update(existing);
        return Results.Ok(existing);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to update user {UserId}", id);
        return Results.Problem("Failed to update user");
    }
});

app.MapDelete("/api/users/{id:guid}", (IUserRepository repo, Guid id, ILogger<Program> logger) =>
{
    try
    {
        var removed = repo.Delete(id);
        return removed ? Results.NoContent() : Results.NotFound(new { message = "User not found" });
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to delete user {UserId}", id);
        return Results.Problem("Failed to delete user");
    }
});

app.Run();
