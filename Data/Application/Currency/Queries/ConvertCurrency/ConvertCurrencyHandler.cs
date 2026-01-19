using CltTest.Models;
using Microsoft.EntityFrameworkCore;

namespace CltTest.Application.Currency.Queries.ConvertCurrency;

public class ConvertCurrencyHandler(AppDbContext db)
{
    public async Task<(bool ok, string? error, ConvertCurrencyResponse? data)> Handle(ConvertCurrencyQuery q, CancellationToken ct)
    {
        var fromCode = q.Request.FromCurrencyCode.Trim().ToUpperInvariant();
        var toCode = q.Request.ToCurrencyCode.Trim().ToUpperInvariant();

        var from = await db.Currencies.AsNoTracking().FirstOrDefaultAsync(c => c.Code.ToUpper() == fromCode, ct);
        if (from is null) return (false, "fromCurrencyCode not found", null);

        var to = await db.Currencies.AsNoTracking().FirstOrDefaultAsync(c => c.Code.ToUpper() == toCode, ct);
        if (to is null) return (false, "toCurrencyCode not found", null);

        // Reglas del documento:
        // montoBase = amount * from.RateToBase
        // convertedAmount = montoBase / to.RateToBase
        var amount = q.Request.Amount;
        var montoBase = amount * from.RateToBase;
        var converted = montoBase / to.RateToBase;

        var dto = new ConvertCurrencyResponse(
            FromCurrency: from.Code,
            ToCurrency: to.Code,
            OriginalAmount: amount,
            ConvertedAmount: converted
        );

        return (true, null, dto);
    }
}