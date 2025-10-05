using ServiceTrack.Models;

namespace ServiceTrack;

public partial class ServiceDetailsPage : ContentPage
{
    private Service _service;

    public ServiceDetailsPage(Service service)
    {
        InitializeComponent();
        _service = service;

        TitleEntry.Text = service.ItemName;
        DescriptionEditor.Text = service.Description;
        StatusPicker.SelectedItem = service.Status;
    }

    private async void OnUpdateClicked(object sender, EventArgs e)
    {
        _service.ItemName = TitleEntry.Text;
        _service.Description = DescriptionEditor.Text;
        _service.Status = StatusPicker.SelectedItem?.ToString();

        await App.Database.SaveServiceAsync(_service);
        await DisplayAlert("Updated", "Service updated successfully!", "OK");
        await Navigation.PopAsync();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        await App.Database.DeleteServiceAsync(_service);
        await DisplayAlert("Deleted", "Service deleted successfully!", "OK");
        await Navigation.PopAsync();
    }
}
