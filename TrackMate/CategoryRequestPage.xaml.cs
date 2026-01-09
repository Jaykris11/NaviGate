using TrackMate.Models;

namespace TrackMate
{
    public partial class CategoryRequestsPage : ContentPage
    {
        private readonly FirebaseService _service;
        private readonly string _categoryType;
        private List<AdminItem> _items = new List<AdminItem>();

        public CategoryRequestsPage(string type, string title)
        {
            InitializeComponent();
            _service = new FirebaseService();
            _categoryType = type;
            PageTitleLabel.Text = title;
        }

        protected override async void OnAppearing() { base.OnAppearing(); await LoadData(); }

        private async Task LoadData()
        {
            try
            {
                _items.Clear();

                if (_categoryType == "AdmissionSlip")
                {
                    var slips = await _service.GetAdmissionSlipsAsync(null);
                    foreach (var s in slips)
                        _items.Add(new AdminItem
                        {
                            Key = s.Key,
                            Type = "AdmissionSlip",
                            Title = "Admission Slip",
                            Subtitle = s.Reason,
                            FullDetails = $"Reason: {s.Reason}\nEntry Date: {s.DateOfEntry:MM/dd/yyyy}",
                            StudentEmail = s.StudentEmail,
                            Status = s.Status,
                            Date = s.RequestDate,
                            ImageUrl = s.ImageUrl
                        });
                }
                else if (_categoryType == "GatePass")
                {
                    var gate = await _service.GetGatePassesAsync(null);
                    foreach (var g in gate)
                        _items.Add(new AdminItem
                        {
                            Key = g.Key,
                            Type = "GatePass",
                            Title = "Gate Pass",
                            Subtitle = g.ItemsToBring,
                            FullDetails = $"Items to Bring: {g.ItemsToBring}",
                            StudentEmail = g.StudentEmail,
                            Status = g.Status,
                            Date = g.RequestDate,
                            ImageUrl = ""
                        });
                }
                else if (_categoryType == "ExitPass")
                {
                    var exit = await _service.GetExitPassesAsync(null);
                    foreach (var e in exit)
                        _items.Add(new AdminItem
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
                }

                _items = _items.OrderByDescending(x => x.Date).ToList();
                RequestsList.ItemsSource = _items;
                UpdateStats();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Failed to load data.", "OK");
            }
        }

        private void UpdateStats()
        {
            LblTotal.Text = _items.Count.ToString();
            LblPending.Text = _items.Count(x => x.Status == "Pending").ToString();
            LblApproved.Text = _items.Count(x => x.Status == "Teacher Approved" || x.Status == "DO Approved").ToString();
            LblRejected.Text = _items.Count(x => x.Status == "Rejected").ToString();
        }

        // --- DETAILS OVERLAY LOGIC (New) ---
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
                NoImageLabel.IsVisible = false;
            }
            else
            {
                DetailImage.IsVisible = false;
                NoImageLabel.IsVisible = true;
            }

            BtnModalApprove.CommandParameter = item;
            BtnModalReject.CommandParameter = item;
            DetailsOverlay.IsVisible = true;
        }

        private void OnCloseDetailsClicked(object sender, EventArgs e)
        {
            DetailsOverlay.IsVisible = false;
            DetailImage.Source = null;
        }

        private async void OnBackClicked(object sender, EventArgs e) => await Navigation.PopAsync();

        // --- APPROVAL LOGIC ---
        private async void OnApproveClicked(object sender, EventArgs e) { await HandleStatus((Button)sender, "Teacher Approved"); }
        private async void OnRejectClicked(object sender, EventArgs e) { await HandleStatus((Button)sender, "Rejected"); }

        private async Task HandleStatus(Button btn, string newStatus)
        {
            var item = (AdminItem)btn.CommandParameter;
            if (await _service.UpdateStatusAsync(item.Type, item.Key, newStatus))
            {
                DetailsOverlay.IsVisible = false; // Close modal if open
                await LoadData();
            }
        }

        // --- DOCK LOGIC ---
        private async void OnDockPendingClicked(object sender, TappedEventArgs e) { await Navigation.PushAsync(new PendingRequestsPage()); }
        private async void OnDockHistoryClicked(object sender, TappedEventArgs e) { await Navigation.PushAsync(new TeacherHistoryPage()); }
        private async void OnDockProfileClicked(object sender, TappedEventArgs e) { await Navigation.PushAsync(new TeacherProfilePage()); }
    }
}