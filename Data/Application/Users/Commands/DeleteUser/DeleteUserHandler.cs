using Microsoft.EntityFrameworkCore;

namespace CltTest.Application.Users.Commands.DeleteUser;

public class DeleteUserHandler(AppDbContext db)
{
    public async Task<bool> Handle(DeleteUserCommand cmd, CancellationToken ct)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == cmd.Id, ct);
        if (user is null) return false;

        db.Users.Remove(user);
        await db.SaveChangesAsync(ct);
        return true;
    }
}