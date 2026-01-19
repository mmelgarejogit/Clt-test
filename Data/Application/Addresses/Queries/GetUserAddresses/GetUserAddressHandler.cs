using CltTest.Models;
using Microsoft.EntityFrameworkCore;

namespace CltTest.Application.Addresses.Queries.GetUserAddresses;

public class GetUserAddressesHandler(AppDbContext db)
{
    public async Task<List<AddressResponse>> Handle(GetUserAddressesQuery q, CancellationToken ct)
    {
        return await db.Addresses
            .AsNoTracking()
            .Where(a => a.UserId == q.UserId)
            .OrderBy(a => a.Id)
            .Select(a => new AddressResponse(
                a.Id,
                a.UserId,
                a.Street,
                a.City,
                a.Country,
                a.ZipCode
            ))
            .ToListAsync(ct);
    }
}