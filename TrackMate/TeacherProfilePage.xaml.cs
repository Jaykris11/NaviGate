namespace TrackMate
{
    public partial class TeacherProfilePage : ContentPage
    {
        public TeacherProfilePage()
        {
            InitializeComponent();
        }

        private async void OnBackClicked(object sender, EventArgs e) => await Navigation.PopAsync();

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            if (await DisplayAlert("Logout", "Sign out of Admin Panel?", "Yes", "No"))
                Application.Current.MainPage = new MainPage();
        }
    }
}