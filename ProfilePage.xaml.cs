using Microsoft.Maui.Controls;
using ServiceTrack.Models;
using System.Xml;

namespace ServiceTrack
{
    public partial class ProfilePage : ContentPage
    {
        private readonly User _user;

        public ProfilePage(User user)
        {
            InitializeComponent();
            _user = user;
            LoadProfile();
        }

        private void LoadProfile()
        {
            if (_user != null)
            {
                // Display info in labels
                NameLabel.Text = _user.Username ?? "-";
                PhoneLabel.Text = _user.Phone ?? "-";
                EmailLabel.Text = _user.Email ?? "-";
                RoleLabel.Text = _user.Role ?? "-";
                BusinessLabel.Text = _user.BusinessName ?? "-";

                // Fill entry fields for editing
                NameEntry.Text = _user.Username;
                BusinessEntry.Text = _user.BusinessName;
            }
            else
            {
                DisplayAlert("Error", "No user is logged in.", "OK");
            }
        }

        private void OnEditClicked(object sender, EventArgs e)
        {
            // Switch to edit mode
            NameLabel.IsVisible = false;
            BusinessLabel.IsVisible = false;

            NameEntry.IsVisible = true;
            BusinessEntry.IsVisible = true;
            SaveButton.IsVisible = true;
            EditButton.IsVisible = false;
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            _user.Username = NameEntry.Text;
            _user.BusinessName = BusinessEntry.Text;

            await App.Database.UpdateUserAsync(_user);

            NameLabel.Text = _user.Username;
            BusinessLabel.Text = _user.BusinessName;

            // Switch back to view mode
            NameLabel.IsVisible = true;
            BusinessLabel.IsVisible = true;
            NameEntry.IsVisible = false;
            BusinessEntry.IsVisible = false;
            SaveButton.IsVisible = false;
            EditButton.IsVisible = true;

            await DisplayAlert("Success", "Profile updated successfully!", "OK");
        }
    }
}
