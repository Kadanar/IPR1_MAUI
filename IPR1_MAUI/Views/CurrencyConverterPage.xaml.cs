using IPR1_MAUI.Models;
using IPR1_MAUI.Services;

namespace IPR1_MAUI.Views;

public partial class CurrencyConverterPage : ContentPage
{
    private readonly IRateService _rateService;
    private List<Rate> _rates = new();
    private Rate? _selectedFromRate;
    private Rate? _selectedToRate;

    public CurrencyConverterPage(IRateService rateService)
    {
        InitializeComponent();
        _rateService = rateService;

        // Установка текущей даты
        DatePicker.Date = DateTime.Today;
        DatePicker.MaximumDate = DateTime.Today;

        // Инициализация
        InitializePickers();
    }

    private void InitializePickers()
    {
        // Добавляем белорусский рубль как базовую валюту
        var bynRate = new Rate
        {
            Id = 0,
            Abbreviation = "BYN",
            Name = "Белорусский рубль",
            Scale = 1,
            OfficialRate = 1m
        };

        _rates.Add(bynRate);

        FromCurrencyPicker.ItemsSource = _rates;
        ToCurrencyPicker.ItemsSource = _rates;

        // Устанавливаем BYN как валюту по умолчанию
        FromCurrencyPicker.SelectedItem = bynRate;

        // Ищем USD для установки как вторая валюта по умолчанию
        var usdRate = _rates.FirstOrDefault(r => r.Abbreviation == "USD");
        if (usdRate != null)
        {
            ToCurrencyPicker.SelectedItem = usdRate;
        }
    }

    private async void OnLoadRatesClicked(object sender, EventArgs e)
    {
        try
        {
            // Показать индикатор загрузки
            StatusFrame.IsVisible = true;
            LoadingIndicator.IsRunning = true;
            StatusLabel.Text = "Загрузка курсов валют...";

            // Получить курсы на выбранную дату
            var selectedDate = DatePicker.Date;
            var newRates = (await _rateService.GetRates(selectedDate)).ToList();

            if (newRates.Any())
            {
                // Обновить список курсов
                _rates.Clear();

                // Добавить BYN
                _rates.Add(new Rate
                {
                    Id = 0,
                    Abbreviation = "BYN",
                    Name = "Белорусский рубль",
                    Scale = 1,
                    OfficialRate = 1m
                });

                // Добавить загруженные курсы
                _rates.AddRange(newRates);

                // Обновить CollectionView
                RatesCollectionView.ItemsSource = _rates.Skip(1); // Пропускаем BYN
                RatesCollectionView.IsVisible = true;
                NoDataLabel.IsVisible = false;

                // Обновить пикеры
                FromCurrencyPicker.ItemsSource = _rates;
                ToCurrencyPicker.ItemsSource = _rates;

                // Установить значения по умолчанию
                FromCurrencyPicker.SelectedItem = _rates[0]; // BYN

                var usdRate = _rates.FirstOrDefault(r => r.Abbreviation == "USD");
                if (usdRate != null)
                {
                    ToCurrencyPicker.SelectedItem = usdRate;
                }

                // Показать конвертер
                var converterFrame = this.FindByName<Frame>("ConverterFrame");
                if (converterFrame != null)
                {
                    converterFrame.IsVisible = true;
                }

                StatusLabel.Text = $"Курсы загружены на {selectedDate:dd.MM.yyyy}";
                StatusLabel.TextColor = Colors.Green;
            }
            else
            {
                StatusLabel.Text = "Нет данных на выбранную дату";
                StatusLabel.TextColor = Colors.Red;
                RatesCollectionView.IsVisible = false;
                NoDataLabel.IsVisible = true;
                NoDataLabel.Text = "Нет данных о курсах на выбранную дату";
            }
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Ошибка: {ex.Message}";
            StatusLabel.TextColor = Colors.Red;

            RatesCollectionView.IsVisible = false;
            NoDataLabel.IsVisible = true;
            NoDataLabel.Text = "Ошибка загрузки данных. Проверьте подключение к интернету.";
        }
        finally
        {
            LoadingIndicator.IsRunning = false;

            // Скрыть статус через 3 секунды
            await Task.Delay(3000);
            StatusFrame.IsVisible = false;
        }
    }

    private void OnTodayClicked(object sender, EventArgs e)
    {
        DatePicker.Date = DateTime.Today;
    }

    private void OnConvertToCurrencyClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Rate rate)
        {
            FromCurrencyPicker.SelectedItem = _rates.FirstOrDefault(r => r.Abbreviation == "BYN");
            ToCurrencyPicker.SelectedItem = rate;

            AmountEntry.Text = "100"; // Пример суммы
            PerformConversion();
        }
    }

    private void OnConvertToBynClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Rate rate)
        {
            FromCurrencyPicker.SelectedItem = rate;
            ToCurrencyPicker.SelectedItem = _rates.FirstOrDefault(r => r.Abbreviation == "BYN");

            AmountEntry.Text = "10"; // Пример суммы
            PerformConversion();
        }
    }

    private void OnSwapCurrenciesClicked(object sender, EventArgs e)
    {
        var fromRate = FromCurrencyPicker.SelectedItem as Rate;
        var toRate = ToCurrencyPicker.SelectedItem as Rate;

        FromCurrencyPicker.SelectedItem = toRate;
        ToCurrencyPicker.SelectedItem = fromRate;

        if (!string.IsNullOrEmpty(AmountEntry.Text))
        {
            PerformConversion();
        }
    }

    private void OnConvertClicked(object sender, EventArgs e)
    {
        PerformConversion();
    }

    private void PerformConversion()
    {
        if (!decimal.TryParse(AmountEntry.Text, out decimal amount) || amount <= 0)
        {
            DisplayAlert("Ошибка", "Введите корректную сумму", "OK");
            return;
        }

        _selectedFromRate = FromCurrencyPicker.SelectedItem as Rate;
        _selectedToRate = ToCurrencyPicker.SelectedItem as Rate;

        if (_selectedFromRate == null || _selectedToRate == null)
        {
            DisplayAlert("Ошибка", "Выберите валюты для конвертации", "OK");
            return;
        }

        try
        {
            // Конвертация
            decimal result = ConvertCurrency(amount, _selectedFromRate, _selectedToRate);
            ResultLabel.Text = result.ToString("F4");

            // Показать детали конвертации
            ShowConversionDetails(amount, result, _selectedFromRate, _selectedToRate);
        }
        catch (Exception ex)
        {
            DisplayAlert("Ошибка", $"Ошибка конвертации: {ex.Message}", "OK");
        }
    }

    private decimal ConvertCurrency(decimal amount, Rate fromRate, Rate toRate)
    {
        // Конвертация через BYN
        decimal amountInByn;

        if (fromRate.Abbreviation == "BYN")
        {
            amountInByn = amount;
        }
        else
        {
            amountInByn = amount * fromRate.RatePerUnit;
        }

        if (toRate.Abbreviation == "BYN")
        {
            return amountInByn;
        }
        else
        {
            return amountInByn / toRate.RatePerUnit;
        }
    }

    private void ShowConversionDetails(decimal amount, decimal result, Rate fromRate, Rate toRate)
    {
        string details = $"💱 Конвертация:\n";
        details += $"• {amount:F2} {fromRate.Abbreviation} → {result:F4} {toRate.Abbreviation}\n";

        if (fromRate.Abbreviation != "BYN")
        {
            details += $"• Курс: 1 {fromRate.Abbreviation} = {fromRate.RatePerUnit:F4} BYN\n";
        }

        if (toRate.Abbreviation != "BYN")
        {
            details += $"• Курс: 1 {toRate.Abbreviation} = {toRate.RatePerUnit:F4} BYN\n";
        }

        details += $"• Дата курса: {DatePicker.Date:dd.MM.yyyy}";

        ConversionDetailsLabel.Text = details;
        ConversionDetailsFrame.IsVisible = true;
    }

    private void OnAmountEntryTextChanged(object sender, TextChangedEventArgs e)
    {
        if (!string.IsNullOrEmpty(e.NewTextValue) && decimal.TryParse(e.NewTextValue, out decimal amount))
        {
            PerformConversion();
        }
    }

    private void OnCurrencyPickerSelectedIndexChanged(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(AmountEntry.Text) &&
            FromCurrencyPicker.SelectedItem != null &&
            ToCurrencyPicker.SelectedItem != null)
        {
            PerformConversion();
        }
    }
}