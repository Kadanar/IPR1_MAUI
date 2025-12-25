namespace IPR1_MAUI;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnTask1Clicked(object sender, EventArgs e)
    {
        // Навигация к странице задания 1
        await Shell.Current.GoToAsync("//ProgressPage");
    }

    private async void OnTask2Clicked(object sender, EventArgs e)
    {
        // Навигация к странице задания 2
        await Shell.Current.GoToAsync("//CurrencyConverterPage");
    }
}