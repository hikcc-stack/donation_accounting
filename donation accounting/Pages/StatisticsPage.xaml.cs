using donation_accounting.Services;

namespace donation_accounting.Pages;

public partial class StatisticsPage : ContentPage
{
    public StatisticsPage()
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
        var total = DonationService.TotalMoneyAmount;
        var goal = DonationService.PersonalGoal;
        var count = DonationService.Donations.Count;

        GrandTotalLabel.Text = $"{total:N0} ₽";
        TotalCountLabel.Text = $"Всего записей: {count}";

        var progress = goal > 0 ? (double)(total / goal) : 0;
        GoalBar.Progress = Math.Min(progress, 1.0);
        GoalProgressLabel.Text = $"{total:N0} ₽ из {goal:N0} ₽ ({progress * 100:F0}%)";

        GoalEntry.Text = goal.ToString("F0");
        RemindersSwitch.IsToggled = DonationService.RemindersEnabled;

        MoneyCountLabel.Text = DonationService.Donations.Count(d => d.DonationType == "Деньги").ToString();
        GoodsCountLabel.Text = DonationService.Donations.Count(d => d.DonationType == "Вещи").ToString();
        TimeCountLabel.Text = DonationService.Donations.Count(d => d.DonationType == "Время").ToString();

        DrawBarChart(DonationService.GetStatsByCategory());
    }

    // Гистограмма 
    private void DrawBarChart(Dictionary<string, decimal> stats)
    {
        BarChart.Children.Clear();

        string[] categories = ["Медицина", "Образование", "Экология"];
        string[] hexColors = ["#E53935", "#FFA000", "#00897B"];

        var maxVal = stats.Values.DefaultIfEmpty(0).Max();
        double chartH = 130;
        double barW = 70;
        double spacing = 25;
        double startX = 20;
        double labelY = chartH + 8;

        for (int i = 0; i < 3; i++)
        {
            var value = stats.GetValueOrDefault(categories[i]);
            double barH = maxVal > 0 ? chartH * (double)(value / maxVal) : 4;
            double x = startX + i * (barW + spacing);
            double y = chartH - barH;

            // Фоновая полоса
            var track = new BoxView
            {
                Color = Color.FromArgb("#E8E4F4"),
                CornerRadius = new CornerRadius(4, 4, 0, 0)
            };
            AbsoluteLayout.SetLayoutBounds(track, new Rect(x, 0, barW, chartH));
            BarChart.Children.Add(track);

            // Цветная полоса значения
            var bar = new BoxView
            {
                Color = Color.FromArgb(hexColors[i]),
                CornerRadius = new CornerRadius(4, 4, 0, 0)
            };
            AbsoluteLayout.SetLayoutBounds(bar, new Rect(x, y, barW, barH));
            BarChart.Children.Add(bar);

            // Надпись суммы над полосой
            var valLabel = new Label
            {
                Text = $"{value:N0}₽",
                FontSize = 10,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb(hexColors[i]),
                HorizontalTextAlignment = TextAlignment.Center
            };
            AbsoluteLayout.SetLayoutBounds(valLabel, new Rect(x - 5, y - 18, barW + 10, 16));
            BarChart.Children.Add(valLabel);

            // Подпись категории
            var catLabel = new Label
            {
                Text = categories[i],
                FontSize = 10,
                HorizontalTextAlignment = TextAlignment.Center
            };
            AbsoluteLayout.SetLayoutBounds(catLabel, new Rect(x - 5, labelY, barW + 10, 20));
            BarChart.Children.Add(catLabel);
        }
    }

    private void OnReminderToggled(object? sender, ToggledEventArgs e)
    {
        DonationService.RemindersEnabled = e.Value;
    }

    private async void OnGoalSaveClicked(object? sender, EventArgs e)
    {
        var text = GoalEntry.Text?.Trim() ?? "";
        if (decimal.TryParse(text, out var goal) && goal > 0)
        {
            DonationService.PersonalGoal = goal;
            Refresh();
            await DisplayAlertAsync("Готово", $"Цель установлена: {goal:N0} ₽", "OK");
        }
        else
        {
            await DisplayAlertAsync("Ошибка", "Введите корректное число", "OK");
        }
    }
}
