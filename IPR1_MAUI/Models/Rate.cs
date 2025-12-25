using System.Text.Json.Serialization;

namespace IPR1_MAUI.Models;

public class Rate
{
    [JsonPropertyName("Cur_ID")]
    public int Id { get; set; }

    [JsonPropertyName("Date")]
    public DateTime Date { get; set; }

    [JsonPropertyName("Cur_Abbreviation")]
    public string Abbreviation { get; set; } = string.Empty;

    [JsonPropertyName("Cur_Scale")]
    public int Scale { get; set; }

    [JsonPropertyName("Cur_Name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("Cur_OfficialRate")]
    public decimal OfficialRate { get; set; }

    // Вычисляемое свойство для курса за 1 единицу
    public decimal RatePerUnit => OfficialRate / Scale;

    // Вычисляемое свойство для отображения
    public string DisplayRate => $"{Scale} {Abbreviation} = {OfficialRate:F4} BYN";

    public string DisplayRatePerUnit => $"1 {Abbreviation} = {RatePerUnit:F4} BYN";
}