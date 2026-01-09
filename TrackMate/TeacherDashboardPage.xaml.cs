using TrackMate.Models;

namespace TrackMate
{
    public partial class TeacherDashboardPage : ContentPage
    {
        private readonly FirebaseService _service;
        private List<AdminItem> _allRequests = new List<AdminItem>();

        public TeacherDashboardPage()
        {
            InitializeComponent();
            _service = new FirebaseService();
        }

        protected override async void OnAppearing() { base.OnAppearing(); await LoadAllRequests(); }

        private async Task LoadAllRequests()
        {
            try
            {
                // 1. Fetch ALL types (Now including Admission Slips)
                var admissions = await _service.GetAdmissionSlipsAsync(null);
                var gatePasses = await _service.GetGatePassesAsync(null);
                var exitPasses = await _service.GetExitPassesAsync(null);

                _allRequests.Clear();

                // 2. Map Admission Slips
                foreach (var a in admissions)
                    _allRequests.Add(new AdminItem
                    {
                        Key = a.Key,
                        Type = "AdmissionSlip",
                        Title = "Admission Slip",
                        Subtitle = a.Reason,
                        FullDetails = $"Reason: {a.Reason}\nEntry Date: {a.DateOfEntry:MM/dd/yyyy}\nSubmitted: {a.RequestDate:g}",
                        StudentEmail = a.StudentEmail,
                        Status = a.Status,
                        Date = a.RequestDate,
                        ImageUrl = a.ImageUrl
                    });

                // 3. Map Gate Passes
                foreach (var g in gatePasses)
                    _allRequests.Add(new AdminItem
                    {
                        Key = g.Key,
                        Type = "GatePass",
                        Title = "Gate Pass",
                        Subtitle = g.ItemsToBring,
                        FullDetails = $"Items to Bring: {g.ItemsToBring}\nSubmitted: {g.RequestDate:g}",
                        StudentEmail = g.StudentEmail,
                        Status = g.Status,
                        Date = g.RequestDate,
                        ImageUrl = ""
                    });

                // 4. Map Exit Passes
                foreach (var e in exitPasses)
                    _allRequests.Add(new AdminItem
                    {
                        Key = e.Key,
                        Type = "ExitPass",
                        Title = "Exit Pass",
                        Subtitle = $"{e.ReasonCategory} ({e.PriorityLevel})",
                        FullDetails = $"Reason: {e.ReasonCategory}\nPriority: {e.PriorityLevel}\nMode: {e.ExitMode}\nNote: {e.SpecificReason}\nDepart: {e.DepartureTime:t}",
                        StudentEmail = e.StudentEmail,
                        Status = e.Status,
                        Date = e.RequestDate,
                        ImageUrl = e.ImageUrl
                    });

                _allRequests = _allRequests.OrderByDescending(x => x.Date).ToList();
                AdminList.ItemsSource = _allRequests;
                UpdateStats();
            }
            catch { }
        }

        private void UpdateStats()
        {
            LblTotal.Text = _allRequests.Count.ToString();
            LblPending.Text = _allRequests.Count(x => x.Status == "Pending").ToString();
            LblApproved.Text = _allRequests.Count(x => x.Status == "Teacher Approved" || x.Status == "DO Approved").ToString();
            LblRejected.Text = _allRequests.Count(x => x.Status == "Rejected").ToString();
        }

        // --- VIEW DETAILS LOGIC (Same as before) ---
        private void OnViewDetailsClicked(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            var item = (AdminItem)btn.CommandParameter;

            DetailTitle.Text = item.Title;
            DetailEmail.Text = item.StudentEmail;
            DetailStatus.Text = item.Status;
            DetailBody.Text = item.FullDetails;

            if (item.HasImage)
            {
                DetailImage.Source = item.ImageUrl;
                DetailImage.IsVisible = true;
            }
            else
            {
                DetailImage.IsVisible = false;
            }

            BtnModalApprove.CommandParameter = item;
            BtnModalReject.CommandParameter = item;
            DetailsOverlay.IsVisible = true;
        }

        private void OnCloseDetailsClicked(object sender, EventArgs e) { DetailsOverlay.IsVisible = false; DetailImage.Source = null; }
        private async void OnMenuClicked(object sender, EventArgs e) { MenuOverlay.IsVisible = true; await SidebarMenu.TranslateTo(0, 0, 250, Easing.CubicOut); }
        private async void OnOverlayClicked(object sender, EventArgs e) => await CloseMenu();
        private async Task CloseMenu() { await SidebarMenu.TranslateTo(-260, 0, 250, Easing.CubicIn); MenuOverlay.IsVisible = false; }
        private async void OnLogoutClicked(object sender, EventArgs e) { if (await DisplayAlert("Logout", "Sign out?", "Yes", "No")) Application.Current.MainPage = new MainPage(); }

        private async void OnApproveClicked(object sender, EventArgs e) { await HandleStatus((Button)sender, "Teacher Approved"); }
        private async void OnRejectClicked(object sender, EventArgs e) { await HandleStatus((Button)sender, "Rejected"); }
        private async Task HandleStatus(Button btn, string newStatus) { var item = (AdminItem)btn.CommandParameter; if (await _service.UpdateStatusAsync(item.Type, item.Key, newStatus)) { DetailsOverlay.IsVisible = false; await LoadAllRequests(); } }

        private async void OnNavToAdmissions(object sender, EventArgs e) { await CloseMenu(); await Navigation.PushAsync(new CategoryRequestsPage("AdmissionSlip", "Admission Slips")); }
        private async void OnNavToGate(object sender, EventArgs e) { await CloseMenu(); await Navigation.PushAsync(new CategoryRequestsPage("GatePass", "Gate Passes")); }
        private async void OnNavToExit(object sender, EventArgs e) { await CloseMenu(); await Navigation.PushAsync(new CategoryRequestsPage("ExitPass", "Exit Passes")); }
        private async void OnViewPendingClicked(object sender, EventArgs e) => await Navigation.PushAsync(new PendingRequestsPage());
        private async void OnDockPendingClicked(object sender, TappedEventArgs e) => await Navigation.PushAsync(new PendingRequestsPage());
        private async void OnDockHistoryClicked(object sender, TappedEventArgs e) => await Navigation.PushAsync(new TeacherHistoryPage());
        private async void OnDockProfileClicked(object sender, TappedEventArgs e) => await Navigation.PushAsync(new TeacherProfilePage());
    }

    public class AdminItem
    {
        public string Key { get; set; }
        public string Type { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string FullDetails { get; set; }
        public string StudentEmail { get; set; }
        public string Status { get; set; }
        public DateTime Date { get; set; }
        public string ImageUrl { get; set; }
        public bool HasImage => !string.IsNullOrEmpty(ImageUrl);
    }
}