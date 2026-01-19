using CltTest.Models;
using Microsoft.EntityFrameworkCore;

namespace CltTest.Application.Users.Queries.GetUserById;

public class GetUserByIdHandler(AppDbContext db)
{
    public async Task<UserResponse?> Handle(GetUserByIdQuery query, CancellationToken ct)
    {
        return await db.Users
            .AsNoTracking()
            .Where(u => u.Id == query.Id)
            .Select(u => new UserResponse(u.Id, u.Name, u.Email, u.IsActive))
            .FirstOrDefaultAsync(ct);
    }
}