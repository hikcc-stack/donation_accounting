namespace donation_accounting;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("donationdetail", typeof(Pages.DonationDetailPage));
    }
}
