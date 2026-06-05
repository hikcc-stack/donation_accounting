using donation_accounting.Models;
using donation_accounting.Services;

namespace donation_accounting.Pages;

public partial class DonationsPage : ContentPage
{
    public DonationsPage()
    {
        InitializeComponent();
        FromDate.Date = DateTime.Today.AddMonths(-1);
        ToDate.Date = DateTime.Today;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Refresh();
    }

    private void Refresh()
    {
        DonationsList.ItemsSource = null;
        DonationsList.ItemsSource = DonationService.Donations.ToList();
        UpdateTableTotals();
    }

    private void UpdateTableTotals()
    {
        var from = FromDate.Date ?? DateTime.Today.AddMonths(-1);
        var to   = (ToDate.Date ?? DateTime.Today).AddDays(1).AddTicks(-1);

        var total = DonationService.GetTotalForPeriod(from, to);
        var stats = DonationService.GetStatsByCategoryForPeriod(from, to);

        TotalCell.Detail = $"{total:N0} ₽";
        MedCell.Detail   = $"{stats.GetValueOrDefault("Медицина"):N0} ₽";
        EduCell.Detail   = $"{stats.GetValueOrDefault("Образование"):N0} ₽";
        EcoCell.Detail   = $"{stats.GetValueOrDefault("Экология"):N0} ₽";
    }

    private void OnDateFilterChanged(object? sender, DateChangedEventArgs e) => UpdateTableTotals();

    private async void OnDonationSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Donation donation)
        {
            DonationsList.SelectedItem = null;
            await Shell.Current.GoToAsync($"donationdetail?id={donation.Id}");
        }
    }

    private void OnDeleteSwipe(object? sender, EventArgs e)
    {
        if (sender is SwipeItem { BindingContext: Donation donation })
        {
            DonationService.Remove(donation.Id);
            Refresh();
        }
    }
}
