using Microsoft.Maui.Controls.Shapes;
using TrackMate.Models;

namespace TrackMate
{
    public partial class DashboardPage : ContentPage
    {
        private string _currentUserEmail;
        private readonly FirebaseService _service;

        public DashboardPage(string email)
        {
            InitializeComponent();
            _currentUserEmail = email;
            _service = new FirebaseService();

            if (!string.IsNullOrEmpty(email))
                WelcomeLabel.Text = $"Welcome, {email.Split('@')[0]}!";

            if (!string.IsNullOrEmpty(email) && email.Length >= 2)
                InitialsLabel.Text = email.Substring(0, 2).ToUpper();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadRequests();
        }

        private async Task LoadRequests()
        {
            try
            {
                var slips = await _service.GetAdmissionSlipsAsync(_currentUserEmail);
                var gatePasses = await _service.GetGatePassesAsync(_currentUserEmail);
                var exitPasses = await _service.GetExitPassesAsync(_currentUserEmail);

                var allRequests = new List<DashboardItem>();

                foreach (var s in slips) allRequests.Add(new DashboardItem { Title = "Admission Slip", Subtitle = s.Reason, Date = s.RequestDate, Status = s.Status, Icon = "📄" });
                foreach (var g in gatePasses) allRequests.Add(new DashboardItem { Title = "Gate Pass", Subtitle = g.ItemsToBring, Date = g.RequestDate, Status = g.Status, Icon = "📦" });
                foreach (var e in exitPasses) allRequests.Add(new DashboardItem { Title = "Exit Pass", Subtitle = $"{e.ReasonCategory} ({e.PriorityLevel})", Date = e.RequestDate, Status = e.Status, Icon = "🚪" });

                RequestsList.ItemsSource = allRequests.OrderByDescending(x => x.Date).ToList();
            }
            catch (Exception ex)
            {
                // Silently fail or log error
            }
        }

        // --- DOCK HANDLERS ---
        private async void OnDockHomeClicked(object sender, TappedEventArgs e) => await LoadRequests();
        private async void OnDockTrackerClicked(object sender, TappedEventArgs e) => await Navigation.PushAsync(new RequestTrackerPage(_currentUserEmail));
        private async void OnDockReportsClicked(object sender, TappedEventArgs e) => await Navigation.PushAsync(new RequestHistoryPage(_currentUserEmail));
        private async void OnDockProfileClicked(object sender, TappedEventArgs e) => await Navigation.PushAsync(new StudentProfilePage(_currentUserEmail));

        // --- SIDEBAR MENU ANIMATION ---
        private async void OnMenuClicked(object sender, EventArgs e) { MenuOverlay.IsVisible = true; await SidebarMenu.TranslateTo(0, 0, 250, Easing.CubicOut); }
        private void OnOverlayClicked(object sender, EventArgs e) => CloseMenu();
        private async void CloseMenu() { await SidebarMenu.TranslateTo(-260, 0, 250, Easing.CubicIn); MenuOverlay.IsVisible = false; }

        // --- NAVIGATION LINKS ---

        private async void OnAdmissionSlipClicked(object sender, EventArgs e)
        {
            if (MenuOverlay.IsVisible) OnOverlayClicked(null, null);
            await Navigation.PushAsync(new AdmissionSlipPage(_currentUserEmail));
        }

        private async void OnGatePassClicked(object sender, EventArgs e)
        {
            if (MenuOverlay.IsVisible) OnOverlayClicked(null, null);
            await Navigation.PushAsync(new GatePassPage(_currentUserEmail));
        }

        private async void OnExitPassClicked(object sender, EventArgs e)
        {
            if (MenuOverlay.IsVisible) OnOverlayClicked(null, null);
            await Navigation.PushAsync(new ExitPassPage(_currentUserEmail));
        }

        private async void OnLostFoundClicked(object sender, EventArgs e)
        {
            // *** THIS IS THE FIX: Navigates to Lost & Found Page ***
            if (MenuOverlay.IsVisible) OnOverlayClicked(null, null);
            await Navigation.PushAsync(new LostAndFoundPage());
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            if (await DisplayAlert("Logout", "Are you sure you want to log out?", "Yes", "No"))
                Application.Current.MainPage = new MainPage();
        }
    }

    public class DashboardItem
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
        public string Icon { get; set; }
    }
}