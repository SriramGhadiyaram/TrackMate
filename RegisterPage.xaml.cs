using ServiceTrack.Models;

namespace ServiceTrack
{
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage()
        {
            InitializeComponent();
            AnimateForm();
        }

        private async void AnimateForm()
        {
            // Smooth fade-in animation
            await Task.Delay(300);
            await FormCard.FadeTo(1, 600, Easing.CubicInOut);
            await FormCard.TranslateTo(0, 0, 400, Easing.CubicOut);
        }

        private async void RegisterButton_Pressed(object sender, EventArgs e)
        {
            // Slight shrink animation on press
            await RegisterButton.ScaleTo(0.95, 100, Easing.CubicOut);
        }

        private async void RegisterButton_Released(object sender, EventArgs e)
        {
            // Return to normal scale
            await RegisterButton.ScaleTo(1, 100, Easing.CubicIn);
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            string username = UsernameEntry.Text?.Trim();
            string email = EmailEntry.Text?.Trim();
            string phone = PhoneEntry.Text?.Trim();
            string password = PasswordEntry.Text;
            string confirmPassword = ConfirmPasswordEntry.Text;
            string role = RolePicker.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword) ||
                string.IsNullOrWhiteSpace(role))
            {
                await DisplayAlert("Error", "Please fill all fields.", "OK");
                return;
            }

            if (password != confirmPassword)
            {
                await DisplayAlert("Error", "Passwords do not match.", "OK");
                return;
            }

            // Check if mobile number already exists
            var existingUser = await App.Database.GetUserByPhoneAsync(phone);
            if (existingUser != null)
            {
                await DisplayAlert("Error", "Mobile number already registered.", "OK");
                return;
            }

            var newUser = new User
            {
                Username = username,
                Email = email,
                Phone = phone,
                Password = password,
                Role = role
            };

            await App.Database.SaveUserAsync(newUser);

            await DisplayAlert("Success", "Registration successful! You can now log in.", "OK");
            await Navigation.PushAsync(new LoginPage());
        }

        private async void OnLoginTapped(object sender, TappedEventArgs e)
        {
            await Navigation.PushAsync(new LoginPage());
        }
    }
}
