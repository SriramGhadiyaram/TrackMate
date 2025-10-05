using ServiceTrack.Models;

namespace ServiceTrack;

public partial class TrackRequestsPage : ContentPage
{
    public TrackRequestsPage(User currentUser)
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (App.CurrentUser != null)
        {
            var requests = await App.Database.GetRequestsByUserAsync(App.CurrentUser.Id);
            RequestsList.ItemsSource = requests;
        }
    }

}
