using IPR1_MAUI.Models;

namespace IPR1_MAUI.Services;

public interface IRateService
{
    Task<IEnumerable<Rate>> GetRates(DateTime date);
    Task<IEnumerable<Rate>> GetRates(DateTime startDate, DateTime endDate);
    Task<Rate?> GetRate(string currencyCode, DateTime date);
}