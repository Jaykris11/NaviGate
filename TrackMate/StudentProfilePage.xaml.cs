namespace TrackMate
{
    public partial class StudentProfilePage : ContentPage
    {
        public StudentProfilePage(string email)
        {
            InitializeComponent();
            EmailEntry.Text = email;

            if (!string.IsNullOrEmpty(email) && email.Length >= 2)
                InitialsLabel.Text = email.Substring(0, 2).ToUpper();
        }

        private async void OnBackClicked(object sender, EventArgs e) => await Navigation.PopAsync();

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            if (await DisplayAlert("Logout", "Are you sure?", "Yes", "No"))
                Application.Current.MainPage = new MainPage();
        }
    }
}