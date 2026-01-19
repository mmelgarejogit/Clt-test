using CltTest.Models;
using Microsoft.EntityFrameworkCore;

namespace CltTest.Application.Addresses.Queries.GetUserAddressesById;

public class GetUserAddressByIdHandler(AppDbContext db)
{
    public async Task<AddressResponse?> Handle(GetUserAddressByIdQuery q, CancellationToken ct)
    {
        return await db.Addresses
            .AsNoTracking()
            .Where(a => a.UserId == q.UserId && a.Id == q.AddressId)
            .Select(a => new AddressResponse(
                a.Id,
                a.UserId,
                a.Street,
                a.City,
                a.Country,
                a.ZipCode
            ))
            .FirstOrDefaultAsync(ct);
    }
}