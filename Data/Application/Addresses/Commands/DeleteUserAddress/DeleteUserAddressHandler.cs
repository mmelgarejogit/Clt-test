using Microsoft.EntityFrameworkCore;

namespace CltTest.Application.Addresses.Commands.DeleteUserAddress;

public class DeleteUserAddressHandler(AppDbContext db)
{
    public async Task<bool> Handle(DeleteUserAddressCommand cmd, CancellationToken ct)
    {
        var address = await db.Addresses.FirstOrDefaultAsync(a => a.UserId == cmd.UserId && a.Id == cmd.AddressId, ct);
        if (address is null) return false;

        db.Addresses.Remove(address);
        await db.SaveChangesAsync(ct);
        return true;
    }
}