using CltTest.Entities;
using CltTest.Models;
using Microsoft.EntityFrameworkCore;

namespace CltTest.Application.Users.Commands.CreateUser;

public class CreateUserHandler(AppDbContext db)
{
    public async Task<(bool ok, string? error, UserResponse? data)> Handle(CreateUserCommand cmd, CancellationToken ct)
    {
        var email = cmd.Request.Email.Trim().ToLowerInvariant();

        var exists = await db.Users.AnyAsync(u => u.Email.ToLower() == email, ct);
        if (exists) return (false, "Email already exists", null);
        
        var passwordHash = $"HASHED::{cmd.Request.Password}";

        var user = new User
        {
            Name = cmd.Request.Name.Trim(),
            Email = email,
            IsActive = true,
            PasswordHash = passwordHash
        };

        db.Users.Add(user);
        await db.SaveChangesAsync(ct);

        return (true, null, new UserResponse(user.Id, user.Name, user.Email, user.IsActive));
    }
}