using donation_accounting.Models;
using donation_accounting.Services;

namespace donation_accounting.Pages;

[QueryProperty(nameof(DonationId), "id")]
public partial class DonationDetailPage : ContentPage
{
    public DonationDetailPage()
    {
        InitializeComponent();
    }

    public string DonationId
    {
        set
        {
            if (int.TryParse(value, out var id))
                LoadDonation(id);
        }
    }

    private void LoadDonation(int id)
    {
        var d = DonationService.Donations.FirstOrDefault(x => x.Id == id);
        if (d == null) return;

        Title = d.Organization;
        OrgLabel.Text = d.Organization;
        AmountLabel.Text = d.DisplayAmount;
        DateLabel.Text = d.DisplayDate;
        TypeLabel.Text = d.DonationType;
        CategoryLabel.Text = d.Category;
        CommentLabel.Text = string.IsNullOrWhiteSpace(d.Comment) ? "—" : d.Comment;

        // Цвет бейджа категории
        CategoryBadge.BackgroundColor = d.CategoryColor;
        CategoryBadgeLabel.Text = d.Category;

        if (!string.IsNullOrEmpty(d.ReceiptImagePath))
        {
            ReceiptImage.Source = ImageSource.FromFile(d.ReceiptImagePath);
            ReceiptImage.IsVisible = true;
            NoReceiptLabel.IsVisible = false;
        }
    }
}
