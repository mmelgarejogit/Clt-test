using CltTest.Models;
using Microsoft.EntityFrameworkCore;

namespace CltTest.Application.Currency.Queries.GetCurrencies;

public class GetCurrenciesHandler(AppDbContext db)
{
    public async Task<List<CurrencyResponse>> Handle(GetCurrenciesQuery q, CancellationToken ct)
    {
        return await db.Currencies
            .AsNoTracking()
            .OrderBy(c => c.Code)
            .Select(c => new CurrencyResponse(c.Id, c.Code, c.Name, c.RateToBase))
            .ToListAsync(ct);
    }
}