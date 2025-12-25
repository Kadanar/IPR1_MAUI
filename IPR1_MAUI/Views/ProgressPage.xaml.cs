using System.Diagnostics;

namespace IPR1_MAUI.Views;

public partial class ProgressPage : ContentPage
{
    private CancellationTokenSource? _cancellationTokenSource;
    private bool _isCalculating = false;
    private Stopwatch? _stopwatch;

    public ProgressPage()
    {
        InitializeComponent();
    }

    private async void StartButton_Clicked(object sender, EventArgs e)
    {
        if (_isCalculating) return;

        // Начало вычислений
        _isCalculating = true;
        StartButton.IsEnabled = false;
        CancelButton.IsEnabled = true;
        ResultFrame.IsVisible = false;

        StatusLabel.Text = "Вычисление...";
        StatusLabel.TextColor = Color.FromArgb("#FF9800");
        LogLabel.Text = "Инициализация вычислений...\n";

        ProgressBar.Progress = 0;
        ProgressLabel.Text = "0%";

        _cancellationTokenSource = new CancellationTokenSource();
        _stopwatch = Stopwatch.StartNew();

        try
        {
            // Асинхронное вычисление интеграла
            var result = await CalculateIntegralAsync(_cancellationTokenSource.Token);

            _stopwatch.Stop();

            // Отображение результата
            ResultLabel.Text = $"∫ sin(x) dx = {result:F8}";
            ResultFrame.IsVisible = true;

            StatusLabel.Text = "Вычисление завершено!";
            StatusLabel.TextColor = Color.FromArgb("#4CAF50");

            LogLabel.Text += $"\n✓ Вычисление завершено за {_stopwatch.Elapsed.TotalSeconds:F2} секунд";
            LogLabel.Text += $"\n✓ Результат: {result:F8}";
            LogLabel.Text += $"\n✓ Шагов выполнено: 100000000";
        }
        catch (OperationCanceledException)
        {
            StatusLabel.Text = "Вычисление отменено";
            StatusLabel.TextColor = Color.FromArgb("#F44336");
            LogLabel.Text += "\n✗ Вычисление отменено пользователем";
        }
        catch (Exception ex)
        {
            StatusLabel.Text = "Ошибка вычисления";
            StatusLabel.TextColor = Color.FromArgb("#F44336");
            LogLabel.Text += $"\n✗ Ошибка: {ex.Message}";
        }
        finally
        {
            _isCalculating = false;
            StartButton.IsEnabled = true;
            CancelButton.IsEnabled = false;
        }
    }

    private void CancelButton_Clicked(object sender, EventArgs e)
    {
        if (_isCalculating && _cancellationTokenSource != null)
        {
            _cancellationTokenSource.Cancel();
            LogLabel.Text += "\n⏹ Отправлен запрос на отмену...";
        }
    }

    private async Task<double> CalculateIntegralAsync(CancellationToken cancellationToken)
    {
        return await Task.Run(() =>
        {
            const double a = 0.0;          // Начало интервала
            const double b = 1.0;          // Конец интервала
            const double step = 0.00000001; // Шаг интегрирования
            const long totalSteps = 100000000; // (b - a) / step

            double sum = 0.0;
            long completedSteps = 0;
            DateTime lastUpdateTime = DateTime.Now;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                LogLabel.Text += $"\n• Начало вычисления интеграла";
                LogLabel.Text += $"\n• Интервал: [{a}, {b}]";
                LogLabel.Text += $"\n• Шаг: {step}";
                LogLabel.Text += $"\n• Всего шагов: {totalSteps:N0}";
                LogLabel.Text += $"\n• Старт: {DateTime.Now:HH:mm:ss}";
            });

            for (long i = 0; i < totalSteps; i++)
            {
                // Проверка отмены
                cancellationToken.ThrowIfCancellationRequested();

                // Вычисление значения функции
                double x = a + i * step;
                sum += Math.Sin(x) * step;
                completedSteps++;

                // Искусственная задержка для увеличения времени вычисления
                for (int j = 0; j < 100000; j++)
                {
                    _ = 1.0 * 1.0; // Формальное вычисление
                }

                // Обновление прогресса каждые 100000 шагов (1%)
                if (i % 100000 == 0 || i == totalSteps - 1)
                {
                    double progress = (double)completedSteps / totalSteps;

                    // Обновление UI в основном потоке
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        ProgressBar.Progress = progress;
                        ProgressLabel.Text = $"{progress * 100:F1}%";

                        // Обновление лога каждые 5 секунд
                        if ((DateTime.Now - lastUpdateTime).TotalSeconds >= 5)
                        {
                            LogLabel.Text += $"\n• Прогресс: {progress * 100:F1}%";
                            lastUpdateTime = DateTime.Now;
                        }
                    });
                }
            }

            return sum;
        }, cancellationToken);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        // Отмена вычислений при закрытии страницы
        if (_isCalculating)
        {
            _cancellationTokenSource?.Cancel();
        }
    }
}