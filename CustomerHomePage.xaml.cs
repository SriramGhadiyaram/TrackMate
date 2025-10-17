using ServiceTrack.Models;

namespace ServiceTrack;

public partial class CustomerHomePage : ContentPage
{
    private readonly User _currentUser;

    public CustomerHomePage(User currentUser)
    {
        InitializeComponent();
        _currentUser = currentUser;

        // Optional: show a welcome message
        //WelcomeLabel.Text = $"Welcome, {_currentUser.Username}!";
    }

    private async void OnTrackRequestsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TrackRequestsPage(_currentUser));
    }
}
