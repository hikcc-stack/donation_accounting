using donation_accounting.Services;

namespace donation_accounting;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Refresh();
    }

    private void Refresh()
    {
        DateLabel.Text = DateTime.Today.ToString("dd MMMM yyyy",
            new System.Globalization.CultureInfo("ru-RU"));

        var total = DonationService.TotalMoneyAmount;
        var goal = DonationService.PersonalGoal;

        TotalLabel.Text = $"{total:N0} ₽";
        GoalLabel.Text = $"из {goal:N0} ₽";

        var progress = goal > 0 ? (double)(total / goal) : 0;
        GoalProgressBar.Progress = Math.Min(progress, 1.0);
        ProgressPercentLabel.Text = $"{progress * 100:F0}% от цели выполнено";

        var stats = DonationService.GetStatsByCategory();
        MedLabel.Text = $"{stats.GetValueOrDefault("Медицина"):N0} ₽";
        EduLabel.Text = $"{stats.GetValueOrDefault("Образование"):N0} ₽";
        EcoLabel.Text = $"{stats.GetValueOrDefault("Экология"):N0} ₽";

        RecentList.ItemsSource = DonationService.Donations.Take(5).ToList();
    }
}
