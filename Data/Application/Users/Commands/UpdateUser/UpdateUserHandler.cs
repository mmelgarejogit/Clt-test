using CltTest.Models;
using Microsoft.EntityFrameworkCore;

namespace CltTest.Application.Users.Commands.UpdateUser;

public class UpdateUserHandler(AppDbContext db)
{
    public async Task<(bool ok, string? error, UserResponse? data)> Handle(UpdateUserCommand cmd, CancellationToken ct)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == cmd.Id, ct);
        if (user is null) return (false, "NotFound", null);

        var email = cmd.Request.Email.Trim().ToLowerInvariant();

        var emailTaken = await db.Users.AnyAsync(u => u.Id != cmd.Id && u.Email.ToLower() == email, ct);
        if (emailTaken) return (false, "Email already exists", null);

        user.Name = cmd.Request.Name.Trim();
        user.Email = email;
        user.IsActive = cmd.Request.IsActive;

        await db.SaveChangesAsync(ct);

        return (true, null, new UserResponse(user.Id, user.Name, user.Email, user.IsActive));
    }
}