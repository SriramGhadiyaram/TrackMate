using ServiceTrack.Models;

namespace ServiceTrack;

public partial class AddServicePage : ContentPage
{
    private User _currentShopkeeper;

    public AddServicePage(User currentShopkeeper)
    {
        InitializeComponent();
        _currentShopkeeper = currentShopkeeper;

        // Update balance as user types
        AdvanceEntry.TextChanged += (s, e) => UpdateBalance();
        TotalAmountEntry.TextChanged += (s, e) => UpdateBalance();

        // Set initial timestamp
        TimestampLabel.Text = $"Today: {DateTime.Now:dd MMM yyyy HH:mm}";
    }

    private void UpdateBalance()
    {
        if (decimal.TryParse(TotalAmountEntry.Text, out var total) &&
           decimal.TryParse(AdvanceEntry.Text, out var advance))
        {
            BalanceLabel.Text = $"Balance: ₹{total - advance}";
        }
        else
        {
            BalanceLabel.Text = "Balance: ₹0.00";
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        // Basic input validation
        if (string.IsNullOrWhiteSpace(CustomerNameEntry.Text) ||
           string.IsNullOrWhiteSpace(PhoneEntry.Text) ||
           string.IsNullOrWhiteSpace(ItemEntry.Text))
        {
            await DisplayAlert("Error", "Please fill in all required fields.", "OK");
            return;
        }

        var service = new Service
        {
            ItemName = ItemEntry.Text,
            CustomerName = CustomerNameEntry.Text,
            CustomerPhone = PhoneEntry.Text,
            Description = DescriptionEditor.Text,
            TotalAmount = decimal.TryParse(TotalAmountEntry.Text, out var total) ? total : 0,
            AdvancePaid = decimal.TryParse(AdvanceEntry.Text, out var advance) ? advance : 0,
            Deadline = DeadlinePicker.Date,
            Status = "Pending",
            ShopkeeperName = _currentShopkeeper.Username,
            ShopkeeperPhone = _currentShopkeeper.Phone,
            CreatedAt = DateTime.Now // optional if you have a field in your Service model
        };

        await App.Database.SaveServiceAsync(service);

        // Update timestamp label after saving
        TimestampLabel.Text = $"Saved on: {DateTime.Now:dd MMM yyyy HH:mm}";

        await DisplayAlert("Success", "Service saved!", "OK");
        await Navigation.PopAsync();
    }
}
