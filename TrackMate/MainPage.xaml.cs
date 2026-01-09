using TrackMate.Models;

namespace TrackMate
{
    public partial class MainPage : ContentPage
    {
        private readonly FirebaseService _firebaseService;
        private bool _isPasswordVisible = false;

        public MainPage()
        {
            InitializeComponent();
            _firebaseService = new FirebaseService();
        }

        // Toggles the eye icon logic
        private void OnTogglePasswordTapped(object sender, EventArgs e)
        {
            _isPasswordVisible = !_isPasswordVisible;
            PasswordEntry.IsPassword = !_isPasswordVisible;

            var label = (Label)sender;
            label.TextColor = _isPasswordVisible ? Color.FromArgb("#004B8D") : Colors.Gray;
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            var user = new AppUser
            {
                Email = EmailEntry.Text,
                Password = PasswordEntry.Text
            };

            if (string.IsNullOrWhiteSpace(user.Email) || string.IsNullOrWhiteSpace(user.Password))
            {
                await DisplayAlert("Required", "Please enter credentials.", "OK");
                return;
            }

            try
            {
                LoadingSpinner.IsVisible = true;
                LoadingSpinner.IsRunning = true;
                ((Button)sender).Text = "";
                ((Button)sender).IsEnabled = false;

                string result = await _firebaseService.LoginAsync(user);

                if (result != null)
                {
                    // *** TEACHER REDIRECT LOGIC ***
                    if (result.ToLower() == "teacher@gmail.com")
                    {
                        // Go to Teacher Page
                        Application.Current.MainPage = new NavigationPage(new TeacherDashboardPage());
                    }
                    else
                    {
                        // Go to Student Dashboard
                        Application.Current.MainPage = new NavigationPage(new DashboardPage(result));
                    }
                }
                else
                {
                    await DisplayAlert("Access Denied", "Incorrect email or password.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Connection failed. Please check internet.", "OK");
            }
            finally
            {
                LoadingSpinner.IsRunning = false;
                LoadingSpinner.IsVisible = false;
                ((Button)sender).Text = "LOGIN";
                ((Button)sender).IsEnabled = true;
            }
        }
    }
}