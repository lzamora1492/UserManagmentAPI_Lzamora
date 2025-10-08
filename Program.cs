using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var users = new List<User>
{
    new User { UserId = 1, UserName = "Alice", UserAge = 30 },
    new User { UserId = 2, UserName = "Bob", UserAge = 25 },
    new User { UserId = 3, UserName = "Charlie", UserAge = 35 }
};

// Create
app.MapPost("/users", (User user) =>
{
    try
    {
        if (user == null)
            return Results.BadRequest("User object is required.");
        if (string.IsNullOrWhiteSpace(user.UserName))
            return Results.BadRequest("UserName is required.");
        if (user.UserAge <= 0 || user.UserAge > 120)
            return Results.BadRequest("UserAge must be between 1 and 120.");
        if (users.Any(u => u.UserId == user.UserId))
            return Results.BadRequest("UserId already exists.");

        users.Add(user);
        return Results.Created($"/users/{user.UserId}", user);
    }
    catch (System.Exception ex)
    {
        return Results.Problem($"An error occurred: {ex.Message}");
    }
});

// Read all
app.MapGet("/users", () =>
{
    try
    {
        return Results.Ok(users);
    }
    catch (System.Exception ex)
    {
        return Results.Problem($"An error occurred: {ex.Message}");
    }
});

// Read by ID
app.MapGet("/users/{id}", (int id) =>
{
    try
    {
        if (id <= 0)
            return Results.BadRequest("Id must be positive.");

        var user = users.FirstOrDefault(u => u.UserId == id);
        return user is not null ? Results.Ok(user) : Results.NotFound();
    }
    catch (System.Exception ex)
    {
        return Results.Problem($"An error occurred: {ex.Message}");
    }
});

// Update
app.MapPut("/users/{id}", (int id, User updatedUser) =>
{
    try
    {
        if (id <= 0)
            return Results.BadRequest("Id must be positive.");
        if (updatedUser == null)
            return Results.BadRequest("User object is required.");
        if (string.IsNullOrWhiteSpace(updatedUser.UserName))
            return Results.BadRequest("UserName is required.");
        if (updatedUser.UserAge <= 0 || updatedUser.UserAge > 120)
            return Results.BadRequest("UserAge must be between 1 and 120.");

        var index = users.FindIndex(u => u.UserId == id);
        if (index == -1) return Results.NotFound();

        updatedUser.UserId = id; // Ensure ID consistency
        users[index] = updatedUser;
        return Results.Ok(updatedUser);
    }
    catch (System.Exception ex)
    {
        return Results.Problem($"An error occurred: {ex.Message}");
    }
});

// Delete
app.MapDelete("/users/{id}", (int id) =>
{
    try
    {
        if (id <= 0)
            return Results.BadRequest("Id must be positive.");

        var user = users.FirstOrDefault(u => u.UserId == id);
        if (user is null) return Results.NotFound();

        users.Remove(user);
        return Results.NoContent();
    }
    catch (System.Exception ex)
    {
        return Results.Problem($"An error occurred: {ex.Message}");
    }
});

app.Run();

public class User
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int UserAge { get; set; }
}