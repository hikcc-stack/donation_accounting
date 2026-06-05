namespace donation_accounting.Models;

public class Donation
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public string Organization { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string DonationType { get; set; } = "Деньги";
    public string Category { get; set; } = "Медицина";
    public string Comment { get; set; } = string.Empty;
    public string? ReceiptImagePath { get; set; }

    public string DisplayDate => Date.ToString("dd.MM.yyyy");
    public string DisplayAmount => DonationType switch
    {
        "Деньги" => $"{Amount:N0} ₽",
        "Время"  => Amount > 0 ? $"{Amount:N0} ч." : "Время",
        _        => "Вещи"
    };

    public Color CategoryColor => Category switch
    {
        "Медицина"   => Color.FromArgb("#E53935"),
        "Образование" => Color.FromArgb("#FFA000"),
        "Экология"   => Color.FromArgb("#00897B"),
        _            => Color.FromArgb("#512BD4")
    };
}
