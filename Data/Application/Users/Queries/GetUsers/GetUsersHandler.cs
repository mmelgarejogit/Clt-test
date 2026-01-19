using CltTest.Models;
using Microsoft.EntityFrameworkCore;

namespace CltTest.Application.Users.Queries.GetUsers;

public class GetUsersHandler(AppDbContext db)
{
    public async Task<List<UserResponse>> Handle(GetUsersQuery query, CancellationToken ct)
    {
        return await db.Users
            .AsNoTracking()
            .OrderBy(u => u.Id)
            .Select(u => new UserResponse(u.Id, u.Name, u.Email, u.IsActive))
            .ToListAsync(ct);
    }
}