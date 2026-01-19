using CltTest.Models;
using Microsoft.EntityFrameworkCore;

namespace CltTest.Application.Addresses.Commands.UpdateUserAddress;

public class UpdateUserAddressHandler(AppDbContext db)
{
    public async Task<(bool ok, string? error, AddressResponse? data)>
        Handle(UpdateUserAddressCommand cmd, CancellationToken ct)
    {
        var address = await db.Addresses.FirstOrDefaultAsync(
            a => a.Id == cmd.AddressId && a.UserId == cmd.UserId,
            ct);

        if (address is null)
            return (false, "NotFound", null);

        address.Street = cmd.Request.Street.Trim();
        address.City = cmd.Request.City.Trim();
        address.Country = cmd.Request.Country.Trim();
        address.ZipCode = string.IsNullOrWhiteSpace(cmd.Request.ZipCode)
            ? null
            : cmd.Request.ZipCode.Trim();

        await db.SaveChangesAsync(ct);

        return (true, null, new AddressResponse(
            address.Id,
            address.UserId,
            address.Street,
            address.City,
            address.Country,
            address.ZipCode
        ));
    }
}