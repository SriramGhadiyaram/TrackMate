using CommunityToolkit.Maui.Views;
using ServiceTrack.Models;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace ServiceTrack;

public partial class ServiceDetailPopup : Popup
{
    private Service _service;

    public ServiceDetailPopup(Service service)
    {
        InitializeComponent();
        _service = service;

        // Populate labels
        ItemNameLabel.Text = service.ItemName;
        CustomerNameLabel.Text = $"Customer: {service.CustomerName}";
        CustomerPhoneLabel.Text = $"Phone: {service.CustomerPhone}";
        DescriptionLabel.Text = service.Description; // keep original formatting
        TotalAmountLabel.Text = $"Total: ₹{service.TotalAmount}";
        AdvanceLabel.Text = $"Advance Paid: ₹{service.AdvancePaid}";
        RemainingLabel.Text = $"Remaining: ₹{service.Balance}";
        DeadlineLabel.Text = $"Deadline: {service.DeadlineString}";

        // Set status picker
        StatusPicker.SelectedItem = service.Status;
    }

    private void OnSaveStatusClicked(object sender, EventArgs e)
    {
        var newStatus = StatusPicker.SelectedItem?.ToString();
        if (!string.IsNullOrEmpty(newStatus) && newStatus != _service.Status)
        {
            _service.Status = newStatus;
            _service.CustomerNotified = false; // mark as not notified

            // Save updated service
            _ = App.Database.SaveServiceAsync(_service);

            // Show toast notification (synchronous)
            var toast = Toast.Make(
                $"Customer {_service.CustomerName} should be notified: Status changed to {_service.Status}",
                ToastDuration.Short, 12);
            toast.Show();

            Close(); // close the popup
        }
    }


    private void OnCloseClicked(object sender, EventArgs e)
    {
        Close();
    }
}
