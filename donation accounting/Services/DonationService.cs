using donation_accounting.Models;

namespace donation_accounting.Services;

public static class DonationService
{
    private static int _nextId = 4;

    public static List<Donation> Donations { get; } = new()
    {
        new Donation { Id = 1, Date = DateTime.Today.AddDays(-30), Organization = "Красный Крест",    Amount = 1500, DonationType = "Деньги", Category = "Медицина",    Comment = "Ежемесячный взнос" },
        new Donation { Id = 2, Date = DateTime.Today.AddDays(-15), Organization = "Фонд «Учитель»",  Amount = 2000, DonationType = "Деньги", Category = "Образование",  Comment = "На учебники" },
        new Donation { Id = 3, Date = DateTime.Today.AddDays(-5),  Organization = "ЭкоРоссия",       Amount = 500,  DonationType = "Деньги", Category = "Экология",     Comment = "Посадка деревьев" },
    };

    public static decimal PersonalGoal { get; set; } = 10000;
    public static bool RemindersEnabled { get; set; } = false;

    public static decimal TotalMoneyAmount =>
        Donations.Where(d => d.DonationType == "Деньги").Sum(d => d.Amount);

    public static decimal GetTotalForPeriod(DateTime from, DateTime to) =>
        Donations
            .Where(d => d.Date >= from && d.Date <= to && d.DonationType == "Деньги")
            .Sum(d => d.Amount);

    public static Dictionary<string, decimal> GetStatsByCategory() =>
        new[] { "Медицина", "Образование", "Экология" }
            .ToDictionary(
                c => c,
                c => Donations.Where(d => d.Category == c && d.DonationType == "Деньги").Sum(d => d.Amount));

    public static Dictionary<string, decimal> GetStatsByCategoryForPeriod(DateTime from, DateTime to) =>
        new[] { "Медицина", "Образование", "Экология" }
            .ToDictionary(
                c => c,
                c => Donations.Where(d => d.Category == c && d.DonationType == "Деньги"
                                       && d.Date >= from && d.Date <= to).Sum(d => d.Amount));

    public static void Add(Donation donation)
    {
        donation.Id = _nextId++;
        Donations.Insert(0, donation);
    }

    public static void Remove(int id) => Donations.RemoveAll(d => d.Id == id);
}
