using System;
using Microsoft.Maui.Controls;
using ServiceTrack.Data;
using ServiceTrack.Models;

namespace ServiceTrack
{
    public partial class HomePage : ContentPage
    {
        private readonly User _currentShopkeeper;
        private readonly Database _db = App.Database;

        public HomePage(User currentShopkeeper)
        {
            InitializeComponent();
            _currentShopkeeper = currentShopkeeper ?? new User { Username = "Shopkeeper" };

            WelcomeLabel.Text = $"Welcome, {_currentShopkeeper.Username}!";
            UsernamePreview.Text = _currentShopkeeper.Username;

            CardServices.Opacity = 0;
            CardServices.TranslationY = 18;
            CardAdd.Opacity = 0;
            CardAdd.TranslationY = 18;
            CardAnalytics.Opacity = 0;
            CardAnalytics.TranslationY = 18;
           
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            uint duration = 280;
            await CardServices.FadeTo(1, duration);
            await CardServices.TranslateTo(0, 0, duration, Easing.CubicOut);

            await CardAdd.FadeTo(1, duration);
            await CardAdd.TranslateTo(0, 0, duration, Easing.CubicOut);

            await CardAnalytics.FadeTo(1, duration);
            await CardAnalytics.TranslateTo(0, 0, duration, Easing.CubicOut);

           
        }

        private async void OnViewServicesClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ServiceListPage(_currentShopkeeper));
        }

        private async void OnAddServiceClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddServicePage(_currentShopkeeper));
        }

        private async void OnProfileClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ProfilePage(_currentShopkeeper));
        }
        private async void OnAnalyticsClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AnalyticsPage(_currentShopkeeper.Username));
        }


        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Logout", "Are you sure you want to logout?", "Yes", "No");
            if (confirm)
            {
                // Navigate back to LoginPage
                await Navigation.PushAsync(new LoginPage());
            }
        }


        private async void OnHomeNavClicked(object sender, EventArgs e)
        {
            await this.FadeTo(0.98, 80);
            await this.FadeTo(1, 80);
        }

        private async void OnServicesNavClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ServiceListPage(_currentShopkeeper));
        }

        private async void OnAddNavClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddServicePage(_currentShopkeeper));
        }

        private async void OnProfileNavClicked(object sender, EventArgs e)
        {
            // ✅ FIX: Pass user here too
            await Navigation.PushAsync(new ProfilePage(_currentShopkeeper));
        }

    }
}
