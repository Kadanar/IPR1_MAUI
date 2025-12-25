using System.Text.Json;
using IPR1_MAUI.Models;

namespace IPR1_MAUI.Services;

public class RateService : IRateService
{
    private readonly HttpClient _httpClient;

    public RateService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://api.nbrb.by/exrates/rates/");
    }

    public async Task<IEnumerable<Rate>> GetRates(DateTime date)
    {
        var rates = new List<Rate>();
        var currencyIds = new Dictionary<string, int>
        {
            ["RUB"] = 456,   // Российский рубль
            ["EUR"] = 292,   // Евро
            ["USD"] = 431,   // Доллар США
            ["CHF"] = 426,   // Швейцарский франк
            ["CNY"] = 462,   // Китайский юань
            ["GBP"] = 440    // Фунт стерлингов
        };

        foreach (var currency in currencyIds)
        {
            try
            {
                var url = $"{currency.Value}?parammode=2&ondate={date:yyyy-MM-dd}";
                var response = await _httpClient.GetStringAsync(url);
                var rate = JsonSerializer.Deserialize<Rate>(response);
                if (rate != null)
                {
                    rates.Add(rate);
                }
            }
            catch
            {
                // Пропускаем валюту, если не удалось получить курс
                continue;
            }
        }

        return rates;
    }

    public async Task<IEnumerable<Rate>> GetRates(DateTime startDate, DateTime endDate)
    {
        // Реализация по необходимости
        return await GetRates(endDate);
    }

    public async Task<Rate?> GetRate(string currencyCode, DateTime date)
    {
        var rates = await GetRates(date);
        return rates.FirstOrDefault(r => r.Abbreviation == currencyCode.ToUpper());
    }
}