using CltTest.Entities;
using CltTest.Models;
using Microsoft.EntityFrameworkCore;

namespace CltTest.Application.Addresses.Commands.CreateUserAddress;

public class CreateUserAddressHandler(AppDbContext db)
{
    public async Task<(bool ok, string? error, AddressResponse? data)>
        Handle(CreateUserAddressCommand cmd, CancellationToken ct)
    {
        var userExists = await db.Users
            .AnyAsync(u => u.Id == cmd.UserId, ct);

        if (!userExists)
            return (false, "UserNotFound", null);

        var address = new Address
        {
            UserId = cmd.UserId,
            Street = cmd.Request.Street.Trim(),
            City = cmd.Request.City.Trim(),
            Country = cmd.Request.Country.Trim(),
            ZipCode = string.IsNullOrWhiteSpace(cmd.Request.ZipCode)
                ? null
                : cmd.Request.ZipCode.Trim()
        };

        db.Addresses.Add(address);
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