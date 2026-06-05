using donation_accounting.Models;
using donation_accounting.Services;

namespace donation_accounting.Pages;

public partial class AddDonationPage : ContentPage
{
    public AddDonationPage()
    {
        InitializeComponent();
        CategoryPicker.SelectedIndex = 0;
    }

    private void OnTypeChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (!e.Value) return;

        if (RbMoney.IsChecked)
        {
            AmountCard.IsVisible = true;
            AmountTitleLabel.Text = "Сумма (₽)";
            AmountEntry.Placeholder = "0";
        }
        else if (RbGoods.IsChecked)
        {
            AmountCard.IsVisible = false;
        }
        else if (RbTime.IsChecked)
        {
            AmountCard.IsVisible = true;
            AmountTitleLabel.Text = "Количество часов";
            AmountEntry.Placeholder = "напр. 3";
        }
    }

    private async void OnAttachReceiptClicked(object? sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Выберите изображение чека",
                FileTypes = FilePickerFileType.Images
            });

            if (result != null)
            {
                ReceiptImage.Source = ImageSource.FromFile(result.FullPath);
                ReceiptImage.IsVisible = true;
                ReceiptLabel.Text = result.FileName;
            }
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Ошибка", "Не удалось выбрать файл", "OK");
        }
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        if (string.IsNullOrWhiteSpace(OrgEntry.Text))
        {
            ShowError("Введите название организации");
            return;
        }

        if (CategoryPicker.SelectedIndex < 0)
        {
            ShowError("Выберите категорию помощи");
            return;
        }

        var donationType = RbMoney.IsChecked ? "Деньги" :
                           RbGoods.IsChecked ? "Вещи" : "Время";

        decimal amount = 0;
        if (donationType == "Деньги")
        {
            var text = AmountEntry.Text?.Replace(",", ".").Trim() ?? "";
            if (!decimal.TryParse(text, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out amount) || amount <= 0)
            {
                ShowError("Введите корректную сумму");
                return;
            }
        }
        else if (donationType == "Время")
        {
            var text = AmountEntry.Text?.Replace(",", ".").Trim() ?? "";
            if (!decimal.TryParse(text, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out amount) || amount <= 0)
            {
                ShowError("Введите количество часов");
                return;
            }
        }

        // Показываем ActivityIndicator
        SaveBtn.IsEnabled = false;
        SaveIndicator.IsVisible = true;
        SaveIndicator.IsRunning = true;
        SavingLabel.IsVisible = true;

        await Task.Delay(500);

        DonationService.Add(new Donation
        {
            Date = DonationDate.Date ?? DateTime.Today,
            Organization = OrgEntry.Text.Trim(),
            Amount = amount,
            DonationType = donationType,
            Category = CategoryPicker.Items[CategoryPicker.SelectedIndex],
            Comment = CommentEditor.Text?.Trim() ?? string.Empty,
        });

        SaveIndicator.IsRunning = false;
        SaveIndicator.IsVisible = false;
        SavingLabel.IsVisible = false;
        SaveBtn.IsEnabled = true;

        ClearForm();
        await DisplayAlertAsync("Готово", "Взнос успешно сохранён!", "OK");
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }

    private void ClearForm()
    {
        OrgEntry.Text = string.Empty;
        AmountEntry.Text = string.Empty;
        DonationDate.Date = DateTime.Today;
        RbMoney.IsChecked = true;
        AmountCard.IsVisible = true;
        AmountTitleLabel.Text = "Сумма (₽)";
        AmountEntry.Placeholder = "0";
        CategoryPicker.SelectedIndex = 0;
        CommentEditor.Text = string.Empty;
        ReceiptImage.IsVisible = false;
        ReceiptLabel.Text = "Чек не прикреплён";
    }
}
