using CltTest.Models;
using Microsoft.EntityFrameworkCore;

namespace CltTest.Application.Currency.Commands.CreateCurrency;

public class CreateCurrencyHandler(AppDbContext db)
{
    public async Task<(bool ok, string? error, CurrencyResponse? data)> Handle(CreateCurrencyCommand cmd, CancellationToken ct)
    {
        var code = cmd.Request.Code.Trim().ToUpperInvariant();
        var name = cmd.Request.Name.Trim();

        var exists = await db.Currencies.AnyAsync(c => c.Code.ToUpper() == code, ct);
        if (exists) return (false, "Code already exists", null);

        var currency = new Entities.Currency
        {
            Code = code,
            Name = name,
            RateToBase = cmd.Request.RateToBase
        };

        db.Currencies.Add(currency);
        await db.SaveChangesAsync(ct);

        var dto = new CurrencyResponse(currency.Id, currency.Code, currency.Name, currency.RateToBase);
        return (true, null, dto);
    }
}